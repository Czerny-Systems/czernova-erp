// ============================================================================
// Purpose: Dashboard, engineering, CRM, reports, admin, integrations, search,
//          notifications, approvals, reference data, and health routes.
//          Every KPI is computed from the seeded demo data; nothing invented.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;
using CzernovaErp.Api.Configuration;
using CzernovaErp.Api.Data;
using CzernovaErp.Api.Domain;
using CzernovaErp.Api.Dtos;
using CzernovaErp.Api.Services;
using CzernovaErp.Api.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Options;

// ===== Core Logic =====
namespace CzernovaErp.Api.Endpoints;

public static class PlatformEndpoints
{
    public static void MapDashboard(this RouteGroupBuilder api)
    {
        api.MapGet("/health", (IErpStore store, IOptions<ProductOptions> product) => Results.Ok(new
        {
            Status = "Healthy",
            Product = product.Value.Name,
            Company = product.Value.Company,
            Website = product.Value.Website,
            DemoMode = product.Value.DemoMode,
            DemoCompany = product.Value.DemoCompany,
            Timestamp = DateTime.UtcNow,
            Counts = new
            {
                Items = store.Items.Count, WorkOrders = store.WorkOrders.Count,
                PurchaseOrders = store.PurchaseOrders.Count, SalesOrders = store.SalesOrders.Count,
            },
        })).WithTags("Platform");

        api.MapGet("/dashboard/kpis", (IErpStore store) =>
        {
            var inventoryValue = store.Items.Sum(i => i.OnHand * i.UnitCost);
            var openSales = store.SalesOrders.Where(s => s.Status is "Open" or "Allocated" or "PartiallyShipped");
            var openPurchases = store.PurchaseOrders.Where(p => p.Status is "Open" or "PartiallyReceived");
            return Results.Ok(new
            {
                Demo = true,
                InventoryValue = Math.Round(inventoryValue, 2),
                OpenWorkOrders = store.WorkOrders.Count(w => w.Status is "Planned" or "Released" or "InProgress"),
                OpenSalesOrderValue = openSales.Sum(s => s.Total),
                OpenPurchaseOrderValue = openPurchases.Sum(p => p.Total),
                LowStockItems = store.Items.Count(i => InventoryMath.NeedsReorder(i.OnHand, i.Allocated, i.ReorderPoint)),
                OpenNcrs = store.Ncrs.Count(n => n.Status != "Closed"),
                OverdueInvoices = store.Invoices.Count(i => i.Status == "Overdue"),
                AccountsReceivable = store.Invoices.Where(i => i.Type == "AR").Sum(i => i.Outstanding),
                AccountsPayable = store.Invoices.Where(i => i.Type == "AP").Sum(i => i.Outstanding),
                ActiveEmployees = store.Employees.Count(e => e.Status == "Active"),
                AssetsDown = store.Assets.Count(a => a.Status == "Down"),
                PendingApprovals = store.Approvals.Count(a => a.Status == "Pending"),
                UnreadNotifications = store.Notifications.Count(n => !n.IsRead),
            });
        }).WithTags("Dashboard");

        api.MapGet("/dashboard/charts", (IErpStore store) => Results.Ok(new
        {
            Demo = true,
            WorkOrdersByStatus = store.WorkOrders.GroupBy(w => w.Status)
                .Select(g => new { Label = g.Key, Value = g.Count() }).ToList(),
            InventoryValueByCategory = store.Items.GroupBy(i => i.Category)
                .Select(g => new { Label = g.Key, Value = Math.Round(g.Sum(i => i.OnHand * i.UnitCost), 2) })
                .OrderByDescending(x => x.Value).ToList(),
            SalesOrdersByStatus = store.SalesOrders.GroupBy(s => s.Status)
                .Select(g => new { Label = g.Key, Value = g.Count() }).ToList(),
            DowntimeByWorkCenter = store.Downtime.GroupBy(d => d.WorkCenterId)
                .Select(g => new { Label = g.Key, Value = g.Sum(d => d.Minutes) }).ToList(),
            PipelineByStage = store.Opportunities.GroupBy(o => o.Stage)
                .Select(g => new { Label = g.Key, Value = g.Sum(o => o.Value) }).ToList(),
        })).WithTags("Dashboard");
    }

    public static void MapEngineering(this RouteGroupBuilder api)
    {
        api.MapGet("/ecrs", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Ecrs.OrderByDescending(e => e.Date), ctx)))
            .WithTags("Engineering");

        api.MapPost("/ecrs", (EcrCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator().Required(req.Title, "title");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("ECR");
            var ecr = new Ecr
            {
                Id = number, Number = number, Title = req.Title, ItemId = req.ItemId ?? "",
                Status = "Open", RequestedBy = req.RequestedBy ?? EndpointHelpers.Actor(ctx),
                Date = EndpointHelpers.Today(), Reason = req.Reason ?? "",
            };
            lock (store.Sync) store.Ecrs.Add(ecr);
            EndpointHelpers.Audit(store, ctx, "create", "Ecr", ecr.Id);
            return Results.Created($"/api/v1/ecrs/{ecr.Id}", ecr);
        }).WithTags("Engineering");

        api.MapGet("/ecos", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Ecos, ctx))).WithTags("Engineering");

        api.MapPost("/ecos", (EcoCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Title, "title")
                .Check(store.Ecrs.Any(e => e.Id == req.EcrId), $"ECR '{req.EcrId}' does not exist.");
            if (validation.ToProblem() is { } problem) return problem;
            var number = store.NextNumber("ECO");
            var eco = new Eco
            {
                Id = number, Number = number, EcrId = req.EcrId, Title = req.Title,
                Status = "Draft", EffectiveDate = req.EffectiveDate ?? "",
            };
            lock (store.Sync) store.Ecos.Add(eco);
            EndpointHelpers.Audit(store, ctx, "create", "Eco", eco.Id);
            return Results.Created($"/api/v1/ecos/{eco.Id}", eco);
        }).WithTags("Engineering");

        api.MapGet("/documents", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Documents, ctx))).WithTags("Engineering");
    }

    public static void MapCrm(this RouteGroupBuilder api)
    {
        api.MapGet("/leads", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Leads.OrderByDescending(l => l.Score), ctx)))
            .WithTags("CRM");

        api.MapPost("/leads", (LeadCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator().Required(req.Name, "name").Email(req.Email, "email");
            if (validation.ToProblem() is { } problem) return problem;
            var lead = new Lead
            {
                Name = req.Name.Trim(), Company = req.Company ?? "", Email = req.Email ?? "",
                Source = req.Source ?? "Website", Status = "New", Score = 40,
            };
            lock (store.Sync) store.Leads.Add(lead);
            EndpointHelpers.Audit(store, ctx, "create", "Lead", lead.Id);
            return Results.Created($"/api/v1/leads/{lead.Id}", lead);
        }).WithTags("CRM");

        api.MapGet("/opportunities", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Opportunities.OrderByDescending(o => o.Value), ctx)))
            .WithTags("CRM");

        api.MapPost("/opportunities", (OpportunityCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Name, "name").NonNegative(req.Value, "value")
                .Range(req.Probability, 0m, 100m, "probability");
            if (validation.ToProblem() is { } problem) return problem;
            var opportunity = new Opportunity
            {
                Name = req.Name.Trim(), CustomerId = req.CustomerId ?? "", Stage = "Qualification",
                Value = req.Value, Probability = req.Probability,
                CloseDate = req.CloseDate ?? "", Owner = EndpointHelpers.Actor(ctx),
            };
            lock (store.Sync) store.Opportunities.Add(opportunity);
            EndpointHelpers.Audit(store, ctx, "create", "Opportunity", opportunity.Id);
            return Results.Created($"/api/v1/opportunities/{opportunity.Id}", opportunity);
        }).WithTags("CRM");

        api.MapGet("/activities", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.Activities.OrderBy(a => a.DueDate), ctx)))
            .WithTags("CRM");

        api.MapPost("/activities", (ActivityCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator().Required(req.Subject, "subject").Required(req.Type, "type");
            if (validation.ToProblem() is { } problem) return problem;
            var activity = new Activity
            {
                Type = req.Type, Subject = req.Subject, RelatedTo = req.RelatedTo ?? "",
                Owner = EndpointHelpers.Actor(ctx), DueDate = req.DueDate ?? "", Status = "Open",
            };
            lock (store.Sync) store.Activities.Add(activity);
            EndpointHelpers.Audit(store, ctx, "create", "Activity", activity.Id);
            return Results.Created($"/api/v1/activities/{activity.Id}", activity);
        }).WithTags("CRM");
    }

    public static void MapReports(this RouteGroupBuilder api)
    {
        api.MapGet("/reports", (IErpStore store) => Results.Ok(store.Reports)).WithTags("Reports");

        api.MapPost("/reports/run", (ReportRunRequest req, IErpStore store, HttpContext ctx) =>
        {
            var report = store.Reports.FirstOrDefault(r => r.Code == req.ReportCode);
            if (report is null) return Problems.NotFound("Report", req.ReportCode);
            EndpointHelpers.Audit(store, ctx, "run", "Report", report.Code);
            return Results.Ok(new
            {
                report.Code, report.Name, report.Module,
                GeneratedAt = DateTime.UtcNow, Demo = true,
                Rows = ReportRows(store, report.Code),
            });
        }).WithTags("Reports");

        api.MapGet("/reports/export/{id}.csv", (string id, IErpStore store) =>
        {
            var report = store.Reports.FirstOrDefault(r => r.Code == id || r.Id == id);
            if (report is null) return Problems.NotFound("Report", id);
            var rows = ReportRows(store, report.Code);
            var header = rows.Count > 0 ? rows[0].Keys.ToList() : new List<string> { "value" };
            return EndpointHelpers.Csv($"{report.Code}.csv", header,
                rows.Select(r => header.Select(h => (object?)r[h])));
        }).WithTags("Reports");
    }

    /// <summary>Report row sets computed from live store data, keyed by report code.</summary>
    private static List<Dictionary<string, object?>> ReportRows(IErpStore store, string code)
    {
        Dictionary<string, object?> Row(params (string Key, object? Value)[] cells)
            => cells.ToDictionary(c => c.Key, c => c.Value);
        return code switch
        {
            "INV-VAL" => store.Items.Select(i => Row(
                ("sku", i.Sku), ("name", i.Name), ("onHand", i.OnHand),
                ("unitCost", i.UnitCost), ("value", Math.Round(i.OnHand * i.UnitCost, 2)))).ToList(),
            "INV-ABC" => AbcClassifier.Classify(store.Items.Select(i => (i.Sku, i.AnnualUsage * i.UnitCost)))
                .Select(kv => Row(("sku", kv.Key), ("class", kv.Value))).ToList(),
            "MRP-SHORT" => store.Items
                .Where(i => InventoryMath.NeedsReorder(i.OnHand, i.Allocated, i.ReorderPoint))
                .Select(i => Row(("sku", i.Sku), ("available", i.Available), ("reorderPoint", i.ReorderPoint))).ToList(),
            "PROD-OEE" => store.WorkCenters.Select(wc => Row(
                ("workCenter", wc.Name),
                ("downtimeMinutes", store.Downtime.Where(d => d.WorkCenterId == wc.Id).Sum(d => d.Minutes)))).ToList(),
            "QUAL-NCR" => store.Ncrs.Where(n => n.Status != "Closed")
                .Select(n => Row(("number", n.Number), ("severity", n.Severity), ("status", n.Status), ("date", n.Date))).ToList(),
            "PUR-SPEND" => store.Suppliers.Select(s => Row(
                ("supplier", s.Name),
                ("spend", store.PurchaseOrders.Where(p => p.SupplierId == s.Id).Sum(p => p.Total)))).ToList(),
            "SALES-BACKLOG" => store.SalesOrders.Where(s => s.Status is "Open" or "Allocated" or "PartiallyShipped")
                .Select(s => Row(("number", s.Number), ("customerId", s.CustomerId), ("total", s.Total), ("dueDate", s.DueDate))).ToList(),
            "FIN-TRIAL" => store.Accounts.OrderBy(a => a.Code)
                .Select(a => Row(("code", a.Code), ("name", a.Name), ("type", a.Type), ("balance", a.Balance))).ToList(),
            "FIN-APAR" => store.Invoices.Where(i => i.Outstanding > 0)
                .Select(i => Row(("number", i.Number), ("type", i.Type), ("partner", i.PartnerName), ("outstanding", i.Outstanding))).ToList(),
            "HR-HEADCOUNT" => store.Departments.Select(d => Row(
                ("department", d.Name),
                ("headcount", store.Employees.Count(e => e.DepartmentId == d.Id)))).ToList(),
            "MAINT-DUE" => store.MaintenanceSchedules.OrderBy(m => m.NextDue)
                .Select(m => Row(("assetId", m.AssetId), ("task", m.Task), ("nextDue", m.NextDue), ("status", m.Status))).ToList(),
            "CRM-PIPELINE" => store.Opportunities
                .Select(o => Row(("name", o.Name), ("stage", o.Stage), ("value", o.Value), ("probability", o.Probability))).ToList(),
            _ => new List<Dictionary<string, object?>>(),
        };
    }

    public static void MapAdmin(this RouteGroupBuilder api)
    {
        api.MapGet("/users", (IErpStore store) => Results.Ok(store.Users)).WithTags("Admin");
        api.MapGet("/roles", (IErpStore store) => Results.Ok(store.Roles)).WithTags("Admin");

        api.MapGet("/audit-log", (IErpStore store, HttpContext ctx)
            => Results.Ok(EndpointHelpers.Page(store.AuditLog.OrderByDescending(a => a.Timestamp), ctx)))
            .WithTags("Admin");

        api.MapGet("/settings", (IErpStore store) => Results.Ok(store.Settings)).WithTags("Admin");

        api.MapPut("/settings", (SettingsUpdateRequest req, IErpStore store, HttpContext ctx) =>
        {
            if (!string.Equals(EndpointHelpers.Role(ctx), "Admin", StringComparison.OrdinalIgnoreCase)
                && ctx.Request.Headers.ContainsKey("X-Role"))
                return Problems.Forbidden("Only the Admin role may change settings.");
            lock (store.Sync)
            {
                foreach (var incoming in req.Settings)
                {
                    var existing = store.Settings.FirstOrDefault(s => s.Key == incoming.Key);
                    if (existing is null) store.Settings.Add(incoming);
                    else { existing.Value = incoming.Value; existing.UpdatedAt = DateTime.UtcNow; }
                }
            }
            EndpointHelpers.Audit(store, ctx, "update", "Settings", "all", $"{req.Settings.Count} keys");
            return Results.Ok(store.Settings);
        }).WithTags("Admin");

        api.MapGet("/plants", (IErpStore store) => Results.Ok(store.Plants)).WithTags("Admin");
    }

    public static void MapIntegrations(this RouteGroupBuilder api)
    {
        api.MapGet("/webhooks", (IErpStore store) => Results.Ok(store.Webhooks)).WithTags("Integrations");

        api.MapPost("/webhooks", (WebhookCreateRequest req, IErpStore store, HttpContext ctx) =>
        {
            var validation = new Validator()
                .Required(req.Name, "name").Required(req.Event, "event")
                .Check(Uri.TryCreate(req.Url, UriKind.Absolute, out var uri) && uri.Scheme == "https",
                    "url must be an absolute https URL.");
            if (validation.ToProblem() is { } problem) return problem;
            var webhook = new Webhook
            {
                Name = req.Name, Url = req.Url, Event = req.Event,
                Status = "Active", SecretConfigured = false,
            };
            lock (store.Sync) store.Webhooks.Add(webhook);
            EndpointHelpers.Audit(store, ctx, "create", "Webhook", webhook.Id, req.Event);
            return Results.Created($"/api/v1/webhooks/{webhook.Id}", webhook);
        }).WithTags("Integrations");

        api.MapPost("/import/{entity}", (string entity, ImportRequest req, IErpStore store, HttpContext ctx) =>
        {
            // Demo import: validates shape and reports row counts; a production
            // importer maps columns per entity inside a transaction.
            var known = new[] { "items", "suppliers", "customers", "employees" };
            if (!known.Contains(entity.ToLowerInvariant()))
                return Problems.Unprocessable($"Import is not supported for '{entity}'. Supported: {string.Join(", ", known)}.");
            var errors = new List<string>();
            for (var i = 0; i < req.Rows.Count; i++)
                if (req.Rows[i].Count == 0) errors.Add($"Row {i + 1} is empty.");
            EndpointHelpers.Audit(store, ctx, "import", entity, "batch", $"{req.Rows.Count} rows, {errors.Count} errors");
            return Results.Ok(new
            {
                Entity = entity, Received = req.Rows.Count,
                Accepted = req.Rows.Count - errors.Count, Errors = errors, Demo = true,
            });
        }).WithTags("Integrations");

        api.MapGet("/export/{entity}.csv", (string entity, IErpStore store) =>
        {
            switch (entity.ToLowerInvariant())
            {
                case "items":
                    return EndpointHelpers.Csv("items.csv",
                        new[] { "id", "sku", "name", "type", "uom", "onHand", "unitCost", "price" },
                        store.Items.Select(i => new object?[] { i.Id, i.Sku, i.Name, i.Type, i.Uom, i.OnHand, i.UnitCost, i.Price }));
                case "suppliers":
                    return EndpointHelpers.Csv("suppliers.csv",
                        new[] { "id", "code", "name", "city", "leadTimeDays", "rating" },
                        store.Suppliers.Select(s => new object?[] { s.Id, s.Code, s.Name, s.City, s.LeadTimeDays, s.Rating }));
                case "customers":
                    return EndpointHelpers.Csv("customers.csv",
                        new[] { "id", "code", "name", "city", "creditLimit", "balance" },
                        store.Customers.Select(c => new object?[] { c.Id, c.Code, c.Name, c.City, c.CreditLimit, c.Balance }));
                case "employees":
                    return EndpointHelpers.Csv("employees.csv",
                        new[] { "id", "code", "name", "title", "departmentId", "shift", "plant" },
                        store.Employees.Select(e => new object?[] { e.Id, e.Code, e.FullName, e.Title, e.DepartmentId, e.Shift, e.Plant }));
                case "work-orders":
                    return EndpointHelpers.Csv("work-orders.csv",
                        new[] { "number", "itemId", "quantity", "completed", "status", "dueDate" },
                        store.WorkOrders.Select(w => new object?[] { w.Number, w.ItemId, w.Quantity, w.CompletedQuantity, w.Status, w.DueDate }));
                case "invoices":
                    return EndpointHelpers.Csv("invoices.csv",
                        new[] { "number", "type", "partner", "amount", "paid", "outstanding", "status" },
                        store.Invoices.Select(i => new object?[] { i.Number, i.Type, i.PartnerName, i.Amount, i.PaidAmount, i.Outstanding, i.Status }));
                default:
                    return Problems.NotFound("Export entity", entity);
            }
        }).WithTags("Integrations");
    }

    public static void MapPlatform(this RouteGroupBuilder api)
    {
        api.MapGet("/search", (string? q, IErpStore store) =>
        {
            if (string.IsNullOrWhiteSpace(q)) return Results.Ok(Array.Empty<object>());
            bool Hit(string? text) => text is not null && text.Contains(q, StringComparison.OrdinalIgnoreCase);
            var results = new List<object>();
            results.AddRange(store.Items.Where(i => Hit(i.Sku) || Hit(i.Name))
                .Select(i => (object)new { Type = "Item", i.Id, Title = $"{i.Sku} - {i.Name}", Link = $"/items/{i.Id}" }));
            results.AddRange(store.Customers.Where(c => Hit(c.Name))
                .Select(c => (object)new { Type = "Customer", c.Id, Title = c.Name, Link = "/customers" }));
            results.AddRange(store.Suppliers.Where(s => Hit(s.Name))
                .Select(s => (object)new { Type = "Supplier", s.Id, Title = s.Name, Link = "/suppliers" }));
            results.AddRange(store.WorkOrders.Where(w => Hit(w.Number))
                .Select(w => (object)new { Type = "WorkOrder", w.Id, Title = w.Number, Link = "/work-orders" }));
            results.AddRange(store.SalesOrders.Where(s => Hit(s.Number))
                .Select(s => (object)new { Type = "SalesOrder", s.Id, Title = s.Number, Link = "/sales-orders" }));
            results.AddRange(store.PurchaseOrders.Where(p => Hit(p.Number))
                .Select(p => (object)new { Type = "PurchaseOrder", p.Id, Title = p.Number, Link = "/purchasing" }));
            results.AddRange(store.Employees.Where(e => Hit(e.FullName))
                .Select(e => (object)new { Type = "Employee", e.Id, Title = e.FullName, Link = "/employees" }));
            results.AddRange(store.Assets.Where(a => Hit(a.Name) || Hit(a.Code))
                .Select(a => (object)new { Type = "Asset", a.Id, Title = a.Name, Link = "/maintenance" }));
            return Results.Ok(results.Take(50).ToList());
        }).WithTags("Platform");

        api.MapGet("/notifications", (IErpStore store)
            => Results.Ok(store.Notifications.OrderBy(n => n.IsRead).ThenByDescending(n => n.CreatedAt).ToList()))
            .WithTags("Platform");

        api.MapPost("/notifications/{id}/read", (string id, IErpStore store, HttpContext ctx) =>
        {
            var notification = store.Notifications.FirstOrDefault(n => n.Id == id);
            if (notification is null) return Problems.NotFound("Notification", id);
            lock (store.Sync) notification.IsRead = true;
            EndpointHelpers.Audit(store, ctx, "read", "Notification", id);
            return Results.Ok(notification);
        }).WithTags("Platform");

        api.MapGet("/approvals", (IErpStore store, string? status) =>
        {
            IEnumerable<Approval> query = store.Approvals;
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(a => a.Status == status);
            return Results.Ok(query.OrderByDescending(a => a.CreatedAt).ToList());
        }).WithTags("Platform");

        api.MapPost("/approvals/{id}/decide", (string id, ApprovalDecisionRequest req, IErpStore store, HttpContext ctx) =>
        {
            var approval = store.Approvals.FirstOrDefault(a => a.Id == id);
            if (approval is null) return Problems.NotFound("Approval", id);
            var role = EndpointHelpers.Role(ctx);
            if (!ApprovalFlow.CanDecide(approval.Status, role, approval.RequiredRole))
                return Problems.Forbidden(
                    approval.Status != "Pending"
                        ? $"Approval is already {approval.Status}."
                        : $"Role {role} cannot decide an approval requiring {approval.RequiredRole}.");
            string next;
            try { next = ApprovalFlow.NextStatus(req.Decision); }
            catch (ArgumentException ex) { return Problems.Unprocessable(ex.Message); }
            lock (store.Sync)
            {
                approval.Status = next;
                approval.DecidedBy = EndpointHelpers.Actor(ctx);
                approval.DecisionNote = req.Note ?? "";
                approval.UpdatedAt = DateTime.UtcNow;
            }
            EndpointHelpers.Audit(store, ctx, "decide", "Approval", approval.Id, next);
            return Results.Ok(approval);
        }).WithTags("Platform");

        api.MapGet("/reference/uom", () => Results.Ok(new[]
        {
            new { Code = "EA", Name = "Each" }, new { Code = "LB", Name = "Pound" },
            new { Code = "FT", Name = "Foot" }, new { Code = "GAL", Name = "Gallon" },
            new { Code = "HR", Name = "Hour" }, new { Code = "BOX", Name = "Box" },
        })).WithTags("Reference");

        api.MapGet("/reference/currencies", () => Results.Ok(new[]
        {
            new { Code = "USD", Name = "US Dollar", Symbol = "$" },
            new { Code = "CAD", Name = "Canadian Dollar", Symbol = "$" },
            new { Code = "EUR", Name = "Euro", Symbol = "€" },
        })).WithTags("Reference");

        api.MapGet("/reference/tax-codes", () => Results.Ok(new[]
        {
            new { Code = "NH-0", Name = "New Hampshire (no sales tax)", RatePercent = 0m },
            new { Code = "MA-625", Name = "Massachusetts sales tax", RatePercent = 6.25m },
            new { Code = "EXEMPT", Name = "Tax exempt / resale", RatePercent = 0m },
        })).WithTags("Reference");
    }
}
