// ============================================================================
// Purpose: Seeded in-memory store for the labelled demo. Deterministic
//          fictional data (Apex Fabrication Works). Production replaces this
//          with PostgreSQL behind IErpStore; see Configuration/ProductOptions.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;
using CzernovaErp.Api.Domain;

// ===== Core Logic =====
namespace CzernovaErp.Api.Data;

public sealed class InMemoryErpStore : IErpStore
{
    private readonly Dictionary<string, int> _counters = new();

    public InMemoryErpStore()
    {
        SeedData.Populate(this);
    }

    public object Sync { get; } = new();
    public List<Item> Items { get; } = new();
    public List<StockLocation> Locations { get; } = new();
    public List<Lot> Lots { get; } = new();
    public List<CycleCount> CycleCounts { get; } = new();
    public List<Bom> Boms { get; } = new();
    public List<WorkCenter> WorkCenters { get; } = new();
    public List<Routing> Routings { get; } = new();
    public List<WorkOrder> WorkOrders { get; } = new();
    public List<DowntimeEvent> Downtime { get; } = new();
    public List<ClockEvent> ClockEvents { get; } = new();
    public List<Supplier> Suppliers { get; } = new();
    public List<Customer> Customers { get; } = new();
    public List<PurchaseOrder> PurchaseOrders { get; } = new();
    public List<SalesOrder> SalesOrders { get; } = new();
    public List<Quote> Quotes { get; } = new();
    public List<Shipment> Shipments { get; } = new();
    public List<Rfq> Rfqs { get; } = new();
    public List<Inspection> Inspections { get; } = new();
    public List<Ncr> Ncrs { get; } = new();
    public List<Capa> Capas { get; } = new();
    public List<Certificate> Certificates { get; } = new();
    public List<GlAccount> Accounts { get; } = new();
    public List<JournalEntry> Journal { get; } = new();
    public List<Invoice> Invoices { get; } = new();
    public List<Payment> Payments { get; } = new();
    public List<Department> Departments { get; } = new();
    public List<Employee> Employees { get; } = new();
    public List<Shift> Shifts { get; } = new();
    public List<Attendance> Attendance { get; } = new();
    public List<Skill> Skills { get; } = new();
    public List<Asset> Assets { get; } = new();
    public List<MaintenanceSchedule> MaintenanceSchedules { get; } = new();
    public List<MaintenanceRequest> MaintenanceRequests { get; } = new();
    public List<Ecr> Ecrs { get; } = new();
    public List<Eco> Ecos { get; } = new();
    public List<Document> Documents { get; } = new();
    public List<Lead> Leads { get; } = new();
    public List<Opportunity> Opportunities { get; } = new();
    public List<Activity> Activities { get; } = new();
    public List<PickList> PickLists { get; } = new();
    public List<Carrier> Carriers { get; } = new();
    public List<Plant> Plants { get; } = new();
    public List<User> Users { get; } = new();
    public List<Role> Roles { get; } = new();
    public List<AuditEntry> AuditLog { get; } = new();
    public List<Notification> Notifications { get; } = new();
    public List<Approval> Approvals { get; } = new();
    public List<Webhook> Webhooks { get; } = new();
    public List<ReportDef> Reports { get; } = new();
    public List<Setting> Settings { get; } = new();
    public Dictionary<string, string> IdempotencyKeys { get; } = new();

    public void AddAudit(string actor, string action, string entityName, string entityId, string details = "")
    {
        lock (Sync)
        {
            AuditLog.Add(new AuditEntry
            {
                Id = Guid.NewGuid().ToString("N"),
                Timestamp = DateTime.UtcNow,
                Actor = string.IsNullOrWhiteSpace(actor) ? "demo-operator" : actor,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Details = details,
            });
        }
    }

    public string NextNumber(string prefix)
    {
        lock (Sync)
        {
            _counters.TryGetValue(prefix, out var current);
            var next = current + 1;
            _counters[prefix] = next;
            return $"{prefix}-{1000 + next}";
        }
    }

    /// <summary>Seed helper so document numbers continue after seeded ranges.</summary>
    internal void PrimeCounter(string prefix, int value) => _counters[prefix] = value;
}
