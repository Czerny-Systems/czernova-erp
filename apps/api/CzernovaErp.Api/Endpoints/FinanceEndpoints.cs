// ============================================================================
// Purpose: Finance, HR, and maintenance routes (/api/v1). Journal entries must
//          balance; payments cannot exceed the outstanding invoice amount.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;
using CzernovaErp.Api.Data;
using CzernovaErp.Api.Domain;
using CzernovaErp.Api.Dtos;
using CzernovaErp.Api.Services;
using CzernovaErp.Api.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

// ===== Core Logic =====
namespace CzernovaErp.Api.Endpoints;

public static class FinanceEndpoints
{
    public static void MapFinance(this RouteGroupBuilder api)
    {
        api.MapGet("/finance/accounts", (IErpStore store)
            => Results.Ok(store.Accounts.OrderBy(a => a.Code).ToList())).WithTags("Finance");

        api.MapGet("/finance/journal", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Journal.OrderByDescending(j => j.Date), ctx)))
            .WithTags("Finance");

        api.MapPost("/finance/journal", (JournalCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Description, "description")
                .Check(req.Lines is { Count: >= 2 }, "A journal entry needs at least two lines.")
                .Check(req.Lines is null || GlService.IsBalanced(req.Lines),
                    "Journal entry must balance: total debits must equal total credits.")
                .Check(req.Lines is null || !GlService.HasNegativeAmounts(req.Lines),
                    "Journal amounts must not be negative.")
                .Check(req.Lines is null || req.Lines.All(l => !GlService.LineHasBothSides(l)),
                    "A journal line cannot carry both a debit and a credit.")
                .Check(req.Lines is null || req.Lines.All(l => store.Accounts.Any(a => a.Code == l.AccountCode)),
                    "Every journal line must reference an existing GL account.");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("JE");
            var entry = new JournalEntry
            {
                Id = number, Number = number, Date = EndpointHelpers.Today(),
                Description = req.Description, Status = "Posted", Lines = req.Lines,
            };
            lock (store.Sync)
            {
                store.Journal.Add(entry);
                foreach (var line in entry.Lines)
                {
                    var account = store.Accounts.First(a => a.Code == line.AccountCode);
                    account.Balance += account.NormalBalance == "Debit"
                        ? line.Debit - line.Credit
                        : line.Credit - line.Debit;
                }
            }
            EndpointHelpers.Audit(store, ctx, "post", "JournalEntry", entry.Id, $"total {entry.TotalDebit}");
            return Results.Created($"/api/v1/finance/journal/{entry.Id}", entry);
        }).WithTags("Finance");

        api.MapGet("/finance/ap", (IErpStore store) => Results.Ok(Aging(store, "AP"))).WithTags("Finance");
        api.MapGet("/finance/ar", (IErpStore store) => Results.Ok(Aging(store, "AR"))).WithTags("Finance");

        api.MapGet("/finance/invoices", (IErpStore store, HttpContext ctx, string? type) =>
        {
            IEnumerable<Invoice> query = store.Invoices;
            if (!string.IsNullOrWhiteSpace(type)) query = query.Where(i => i.Type == type);
            return Results.Ok(EndpointHelpers.Page(query.OrderByDescending(i => i.IssueDate), ctx));
        }).WithTags("Finance");

        api.MapPost("/finance/invoices", (InvoiceCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            if (EndpointHelpers.IdempotentReplay<Invoice>(store, ctx, "invoices",
                    id => store.Invoices.FirstOrDefault(i => i.Id == id)) is { } replay)
                return replay;
            var validation = new Validator()
                .OneOf(req.Type, "type", "AR", "AP")
                .Required(req.PartnerId, "partnerId")
                .Positive(req.Amount, "amount");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("INV");
            var invoice = new Invoice
            {
                Id = number, Number = $"{number}-{req.Type}", Type = req.Type,
                PartnerId = req.PartnerId, PartnerName = req.PartnerName ?? "",
                Amount = req.Amount, PaidAmount = 0m, Status = "Open",
                IssueDate = EndpointHelpers.Today(), DueDate = req.DueDate ?? "",
            };
            lock (store.Sync) store.Invoices.Add(invoice);
            EndpointHelpers.RememberIdempotency(store, ctx, "invoices", invoice.Id);
            EndpointHelpers.Audit(store, ctx, "create", "Invoice", invoice.Id, $"{req.Type} {req.Amount}");
            return Results.Created($"/api/v1/finance/invoices/{invoice.Id}", invoice);
        }).WithTags("Finance");

        api.MapPost("/finance/payments", (PaymentRequest req, IErpStore store, HttpContext ctx) =>
        {
            var invoice = store.Invoices.FirstOrDefault(i => i.Id == req.InvoiceId);
            if (invoice is null) return Problems.NotFound("Invoice", req.InvoiceId);
            var validation = new Validator()
                .Positive(req.Amount, "amount")
                .Check(req.Amount <= invoice.Outstanding,
                    $"Payment {req.Amount:C} exceeds the outstanding amount {invoice.Outstanding:C}.");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("PAY");
            var payment = new Payment
            {
                Id = number, Number = number, InvoiceId = invoice.Id, Amount = req.Amount,
                Method = req.Method ?? "ACH", Date = EndpointHelpers.Today(), Status = "Recorded",
            };
            lock (store.Sync)
            {
                store.Payments.Add(payment);
                invoice.PaidAmount += req.Amount;
                invoice.Status = invoice.Outstanding <= 0 ? "Paid" : "PartiallyPaid";
                invoice.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "pay", "Invoice", invoice.Id, $"{req.Amount} via {payment.Method}");
            return Results.Created($"/api/v1/finance/payments/{payment.Id}",
                new { Payment = payment, Invoice = invoice });
        }).WithTags("Finance");

        api.MapGet("/finance/variance", (IErpStore store) =>
        {
            var rows = store.Items
                .Where(i => i.Type == "Finished")
                .Select(item =>
                {
                    var itemsById = store.Items.ToDictionary(x => x.Id);
                    var bomsByItem = store.Boms.Where(b => b.Status == "Active")
                        .GroupBy(b => b.ItemId).ToDictionary(g => g.Key, g => g.First());
                    var rolled = Math.Round(BomCostRollup.Rollup(item.Id, itemsById, bomsByItem), 2);
                    var variance = VarianceCalculator.PriceVariance(rolled, item.UnitCost, 1m);
                    return new
                    {
                        item.Id, item.Sku, item.Name,
                        StandardCost = item.UnitCost, ActualRolledCost = rolled,
                        VariancePerUnit = Math.Round(variance, 2),
                        VariancePercent = Math.Round(VarianceCalculator.VariancePercent(rolled, item.UnitCost), 1),
                        Favorability = VarianceCalculator.Favorability(variance),
                    };
                }).ToList();
            return Results.Ok(new
            {
                Rows = rows,
                TrialBalanceTies = GlService.TrialBalanceTies(store.Accounts),
                Note = "Standard vs rolled BOM cost (demo data).",
            });
        }).WithTags("Finance");
    }

    private static object Aging(IErpStore store, string type)
    {
        var invoices = store.Invoices.Where(i => i.Type == type).ToList();
        return new
        {
            Type = type,
            TotalOutstanding = invoices.Sum(i => i.Outstanding),
            Open = invoices.Where(i => i.Status == "Open").Sum(i => i.Outstanding),
            PartiallyPaid = invoices.Where(i => i.Status == "PartiallyPaid").Sum(i => i.Outstanding),
            Overdue = invoices.Where(i => i.Status == "Overdue").Sum(i => i.Outstanding),
            Paid = invoices.Where(i => i.Status == "Paid").Sum(i => i.Amount),
            Invoices = invoices.OrderBy(i => i.DueDate).ToList(),
        };
    }

    public static void MapHr(this RouteGroupBuilder api)
    {
        api.MapGet("/employees", (IErpStore store, HttpContext ctx, string? departmentId) =>
        {
            IEnumerable<Employee> query = store.Employees;
            if (!string.IsNullOrWhiteSpace(departmentId))
                query = query.Where(e => e.DepartmentId == departmentId);
            return Results.Ok(EndpointHelpers.Page(query.OrderBy(e => e.LastName), ctx));
        }).WithTags("HR");

        api.MapPost("/employees", (EmployeeCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.FirstName, "firstName").Required(req.LastName, "lastName");
            if (validation.ToProblem() is { } problem) return problem;
            var id = store.NextNumber("EMP");
            var employee = new Employee
            {
                Id = id, Code = id, FirstName = req.FirstName.Trim(), LastName = req.LastName.Trim(),
                DepartmentId = req.DepartmentId ?? "DEPT-01", Title = req.Title ?? "Operator",
                Shift = req.Shift ?? "First", Status = "Active",
                HireDate = EndpointHelpers.Today(), Plant = req.Plant ?? "Derry Plant",
                Email = $"{req.FirstName.ToLowerInvariant()}.{req.LastName.ToLowerInvariant()}@example-apex.test",
            };
            lock (store.Sync) store.Employees.Add(employee);
            EndpointHelpers.Audit(store, ctx, "create", "Employee", employee.Id);
            return Results.Created($"/api/v1/employees/{employee.Id}", employee);
        }).WithTags("HR");

        api.MapGet("/departments", (IErpStore store) =>
            Results.Ok(store.Departments.Select(d => new
            {
                d.Id, d.Code, d.Name, d.Manager,
                Headcount = store.Employees.Count(e => e.DepartmentId == d.Id && e.Status == "Active"),
            }).ToList())).WithTags("HR");

        api.MapGet("/hr/shifts", (IErpStore store) => Results.Ok(store.Shifts)).WithTags("HR");

        api.MapGet("/hr/attendance", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Attendance.OrderByDescending(a => a.Date), ctx)))
            .WithTags("HR");

        api.MapPost("/hr/attendance", (AttendanceCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Check(store.Employees.Any(e => e.Id == req.EmployeeId), $"Employee '{req.EmployeeId}' does not exist.")
                .Required(req.Date, "date")
                .Range(req.Hours, 0m, 24m, "hours");
            if (validation.ToProblem() is { } problem) return problem;
            var attendance = new Attendance
            {
                EmployeeId = req.EmployeeId, Date = req.Date,
                ClockIn = req.ClockIn ?? "", ClockOut = req.ClockOut ?? "",
                Hours = req.Hours, Status = req.Hours > 0 ? "Present" : "Absent",
            };
            lock (store.Sync) store.Attendance.Add(attendance);
            EndpointHelpers.Audit(store, ctx, "record", "Attendance", attendance.Id, req.EmployeeId);
            return Results.Created($"/api/v1/hr/attendance/{attendance.Id}", attendance);
        }).WithTags("HR");

        api.MapGet("/hr/skills", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Skills, ctx))).WithTags("HR");
    }

    public static void MapMaintenance(this RouteGroupBuilder api)
    {
        api.MapGet("/assets", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Assets.OrderBy(a => a.Code), ctx)))
            .WithTags("Maintenance");

        api.MapPost("/assets", (AssetCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Name, "name").NonNegative(req.Value, "value")
                .OneOf(req.Criticality, "criticality", "Low", "Medium", "High");
            if (validation.ToProblem() is { } problem) return problem;
            var id = store.NextNumber("AST");
            var asset = new Asset
            {
                Id = id, Code = id, Name = req.Name.Trim(), Plant = req.Plant ?? "Derry Plant",
                Location = req.Location ?? "", Status = "Running",
                PurchaseDate = EndpointHelpers.Today(), Value = req.Value,
                Criticality = req.Criticality ?? "Medium",
            };
            lock (store.Sync) store.Assets.Add(asset);
            EndpointHelpers.Audit(store, ctx, "create", "Asset", asset.Id);
            return Results.Created($"/api/v1/assets/{asset.Id}", asset);
        }).WithTags("Maintenance");

        api.MapGet("/maintenance/schedules", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.MaintenanceSchedules.OrderBy(m => m.NextDue), ctx)))
            .WithTags("Maintenance");

        api.MapPost("/maintenance/schedules", (MaintenanceScheduleCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Task, "task")
                .Check(store.Assets.Any(a => a.Id == req.AssetId), $"Asset '{req.AssetId}' does not exist.")
                .Check(req.FrequencyDays > 0, "frequencyDays must be greater than zero.");
            if (validation.ToProblem() is { } problem) return problem;
            var schedule = new MaintenanceSchedule
            {
                AssetId = req.AssetId, Task = req.Task, FrequencyDays = req.FrequencyDays,
                NextDue = DateTime.UtcNow.AddDays(req.FrequencyDays).ToString("yyyy-MM-dd"),
                Status = "Scheduled", AssignedTo = req.AssignedTo ?? "",
            };
            lock (store.Sync) store.MaintenanceSchedules.Add(schedule);
            EndpointHelpers.Audit(store, ctx, "create", "MaintenanceSchedule", schedule.Id);
            return Results.Created($"/api/v1/maintenance/schedules/{schedule.Id}", schedule);
        }).WithTags("Maintenance");

        api.MapGet("/maintenance/requests", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.MaintenanceRequests.OrderByDescending(m => m.Date), ctx)))
            .WithTags("Maintenance");

        api.MapPost("/maintenance/requests", (MaintenanceRequestCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Title, "title")
                .Check(store.Assets.Any(a => a.Id == req.AssetId), $"Asset '{req.AssetId}' does not exist.");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("MR");
            var request = new MaintenanceRequest
            {
                Id = number, Number = number, AssetId = req.AssetId, Title = req.Title,
                Priority = req.Priority ?? "Normal", Status = "Open",
                RequestedBy = req.RequestedBy ?? EndpointHelpers.Actor(ctx),
                Date = EndpointHelpers.Today(),
            };
            lock (store.Sync) store.MaintenanceRequests.Add(request);
            EndpointHelpers.Audit(store, ctx, "create", "MaintenanceRequest", request.Id);
            return Results.Created($"/api/v1/maintenance/requests/{request.Id}", request);
        }).WithTags("Maintenance");

        api.MapGet("/maintenance/spares", (IErpStore store) =>
            Results.Ok(store.Items.Where(i => i.Category == "Spares").ToList()))
            .WithTags("Maintenance");
    }
}
