// ============================================================================
// Purpose: Repository-style store contract. Endpoints/services depend only on
//          this interface, so the seeded in-memory demo store can be swapped
//          for a PostgreSQL implementation (canonical DB, UUID PKs, FKs,
//          indexes, versioned migrations) without changing callers.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System.Collections.Generic;
using CzernovaErp.Api.Domain;

// ===== Types / Interfaces =====
namespace CzernovaErp.Api.Data;

/// <summary>
/// Unit-of-work style access to every aggregate. A PostgreSQL implementation
/// would map each list to a table (items, boms, bom_lines, work_orders,
/// purchase_orders, sales_orders, journal_entries, audit_log, ...) with
/// foreign keys between them and row-version optimistic concurrency.
/// </summary>
public interface IErpStore
{
    object Sync { get; }
    List<Item> Items { get; }
    List<StockLocation> Locations { get; }
    List<Lot> Lots { get; }
    List<CycleCount> CycleCounts { get; }
    List<Bom> Boms { get; }
    List<WorkCenter> WorkCenters { get; }
    List<Routing> Routings { get; }
    List<WorkOrder> WorkOrders { get; }
    List<DowntimeEvent> Downtime { get; }
    List<ClockEvent> ClockEvents { get; }
    List<Supplier> Suppliers { get; }
    List<Customer> Customers { get; }
    List<PurchaseOrder> PurchaseOrders { get; }
    List<SalesOrder> SalesOrders { get; }
    List<Quote> Quotes { get; }
    List<Shipment> Shipments { get; }
    List<Rfq> Rfqs { get; }
    List<Inspection> Inspections { get; }
    List<Ncr> Ncrs { get; }
    List<Capa> Capas { get; }
    List<Certificate> Certificates { get; }
    List<GlAccount> Accounts { get; }
    List<JournalEntry> Journal { get; }
    List<Invoice> Invoices { get; }
    List<Payment> Payments { get; }
    List<Department> Departments { get; }
    List<Employee> Employees { get; }
    List<Shift> Shifts { get; }
    List<Attendance> Attendance { get; }
    List<Skill> Skills { get; }
    List<Asset> Assets { get; }
    List<MaintenanceSchedule> MaintenanceSchedules { get; }
    List<MaintenanceRequest> MaintenanceRequests { get; }
    List<Ecr> Ecrs { get; }
    List<Eco> Ecos { get; }
    List<Document> Documents { get; }
    List<Lead> Leads { get; }
    List<Opportunity> Opportunities { get; }
    List<Activity> Activities { get; }
    List<PickList> PickLists { get; }
    List<Carrier> Carriers { get; }
    List<Plant> Plants { get; }
    List<User> Users { get; }
    List<Role> Roles { get; }
    List<AuditEntry> AuditLog { get; }
    List<Notification> Notifications { get; }
    List<Approval> Approvals { get; }
    List<Webhook> Webhooks { get; }
    List<ReportDef> Reports { get; }
    List<Setting> Settings { get; }

    /// <summary>Idempotency-Key -> created entity id, scoped per endpoint.</summary>
    Dictionary<string, string> IdempotencyKeys { get; }

    /// <summary>Append an audit record. Called on every mutation.</summary>
    void AddAudit(string actor, string action, string entityName, string entityId, string details = "");

    /// <summary>Next human-readable document number, e.g. WO-1042.</summary>
    string NextNumber(string prefix);
}
