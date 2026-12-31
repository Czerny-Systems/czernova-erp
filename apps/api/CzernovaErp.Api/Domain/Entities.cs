// ============================================================================
// Purpose: Domain entities for every ERP module. Plain, serializable classes;
//          the backend (not the client) owns stock/cash/status truth.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// Demo data for the sample company (Apex Fabrication Works) and labelled as such.
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;

// ===== Types / Interfaces =====
namespace CzernovaErp.Api.Domain;

/// <summary>Base identity + audit timestamps for persisted entities.</summary>
public abstract class Entity
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

// ----- Inventory -----
public sealed class Item : Entity
{
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public string Type { get; set; } = "Raw"; // Raw | Wip | Finished
    public string Uom { get; set; } = "EA";
    public decimal UnitCost { get; set; }
    public decimal Price { get; set; }
    public decimal OnHand { get; set; }
    public decimal Allocated { get; set; }
    public decimal SafetyStock { get; set; }
    public decimal ReorderPoint { get; set; }
    public int LeadTimeDays { get; set; }
    public string SupplierId { get; set; } = "";
    public string LocationId { get; set; } = "";
    public string Plant { get; set; } = "Derry Plant";
    public string Status { get; set; } = "Active";
    public decimal AnnualUsage { get; set; }
    public decimal Available => OnHand - Allocated;
}

public sealed class StockLocation : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Plant { get; set; } = "Derry Plant";
    public string Zone { get; set; } = "";
    public decimal Capacity { get; set; }
    public decimal Used { get; set; }
}

public sealed class Lot : Entity
{
    public string LotNumber { get; set; } = "";
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public string ExpiryDate { get; set; } = "";
    public string Status { get; set; } = "Available";
    public string LocationId { get; set; } = "";
}

public sealed class CycleCount : Entity
{
    public string Number { get; set; } = "";
    public string LocationId { get; set; } = "";
    public string ItemId { get; set; } = "";
    public decimal Expected { get; set; }
    public decimal Counted { get; set; }
    public decimal Variance => Counted - Expected;
    public string Status { get; set; } = "Open";
    public string Date { get; set; } = "";
}

// ----- BOM / engineering -----
public sealed class BomLine
{
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Uom { get; set; } = "EA";
    public decimal ScrapPercent { get; set; }
    public int Sequence { get; set; }
}

public sealed class Bom : Entity
{
    public string ItemId { get; set; } = "";
    public string Revision { get; set; } = "A";
    public string Status { get; set; } = "Active";
    public List<BomLine> Lines { get; set; } = new();
}

// ----- Production -----
public sealed class WorkCenter : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Plant { get; set; } = "Derry Plant";
    public decimal CapacityHoursPerWeek { get; set; }
    public decimal Efficiency { get; set; } = 0.85m;
    public string Status { get; set; } = "Active";
}

public sealed class RoutingOperation
{
    public int Sequence { get; set; }
    public string WorkCenterId { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal SetupMinutes { get; set; }
    public decimal RunMinutesPerUnit { get; set; }
}

public sealed class Routing : Entity
{
    public string ItemId { get; set; } = "";
    public string Revision { get; set; } = "A";
    public List<RoutingOperation> Operations { get; set; } = new();
}

public sealed class WorkOrder : Entity
{
    public string Number { get; set; } = "";
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal CompletedQuantity { get; set; }
    public decimal ScrapQuantity { get; set; }
    public string Status { get; set; } = "Planned"; // Planned|Released|InProgress|Completed|OnHold
    public string Priority { get; set; } = "Normal";
    public string StartDate { get; set; } = "";
    public string DueDate { get; set; } = "";
    public string WorkCenterId { get; set; } = "";
    public string Plant { get; set; } = "Derry Plant";
}

public sealed class DowntimeEvent : Entity
{
    public string WorkCenterId { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Category { get; set; } = "Unplanned";
    public decimal Minutes { get; set; }
    public string Date { get; set; } = "";
}

public sealed class ClockEvent : Entity
{
    public string EmployeeId { get; set; } = "";
    public string WorkOrderId { get; set; } = "";
    public string Type { get; set; } = "ClockIn";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

// ----- Partners -----
public sealed class Supplier : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Contact { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string City { get; set; } = "";
    public int LeadTimeDays { get; set; }
    public decimal Rating { get; set; }
    public string Status { get; set; } = "Active";
    public string PaymentTerms { get; set; } = "Net30";
}

public sealed class Customer : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Contact { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string City { get; set; } = "";
    public decimal CreditLimit { get; set; }
    public decimal Balance { get; set; }
    public string Status { get; set; } = "Active";
    public string Terms { get; set; } = "Net30";
}

// ----- Orders (shared line shape) -----
public sealed class OrderLine
{
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal ShippedQuantity { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
}

public sealed class PurchaseOrder : Entity
{
    public string Number { get; set; } = "";
    public string SupplierId { get; set; } = "";
    public string Status { get; set; } = "Open"; // Open|PartiallyReceived|Received|Closed|Cancelled
    public string OrderDate { get; set; } = "";
    public string DueDate { get; set; } = "";
    public List<OrderLine> Lines { get; set; } = new();
    public decimal Total => Lines.Sum(l => l.LineTotal);
}

public sealed class SalesOrder : Entity
{
    public string Number { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string Status { get; set; } = "Open"; // Open|Allocated|PartiallyShipped|Shipped|Closed|Cancelled
    public string OrderDate { get; set; } = "";
    public string DueDate { get; set; } = "";
    public List<OrderLine> Lines { get; set; } = new();
    public decimal Total => Lines.Sum(l => l.LineTotal);
}

public sealed class Quote : Entity
{
    public string Number { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string Status { get; set; } = "Draft";
    public string ValidUntil { get; set; } = "";
    public List<OrderLine> Lines { get; set; } = new();
    public decimal Total => Lines.Sum(l => l.LineTotal);
}

public sealed class Shipment : Entity
{
    public string Number { get; set; } = "";
    public string SalesOrderId { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string Carrier { get; set; } = "";
    public string TrackingNumber { get; set; } = "";
    public string Status { get; set; } = "Pending"; // Pending|Packed|Shipped|Delivered
    public string ShipDate { get; set; } = "";
    public List<OrderLine> Lines { get; set; } = new();
}

public sealed class Rfq : Entity
{
    public string Number { get; set; } = "";
    public string SupplierId { get; set; } = "";
    public string ItemId { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Status { get; set; } = "Open";
    public string DueDate { get; set; } = "";
    public decimal QuotedPrice { get; set; }
}

// ----- Quality -----
public sealed class Inspection : Entity
{
    public string Number { get; set; } = "";
    public string ItemId { get; set; } = "";
    public string Type { get; set; } = "Incoming";
    public string Inspector { get; set; } = "";
    public string Result { get; set; } = "Pass";
    public int SampleSize { get; set; }
    public int Defects { get; set; }
    public string Date { get; set; } = "";
    public string Status { get; set; } = "Closed";
}

public sealed class Ncr : Entity
{
    public string Number { get; set; } = "";
    public string ItemId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Severity { get; set; } = "Major";
    public string Status { get; set; } = "Open";
    public decimal QuantityAffected { get; set; }
    public string Date { get; set; } = "";
    public string Owner { get; set; } = "";
}

public sealed class Capa : Entity
{
    public string Number { get; set; } = "";
    public string NcrId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Status { get; set; } = "Open";
    public string Owner { get; set; } = "";
    public string DueDate { get; set; } = "";
    public string Action { get; set; } = "";
}

public sealed class Certificate : Entity
{
    public string Number { get; set; } = "";
    public string ItemId { get; set; } = "";
    public string Type { get; set; } = "Certificate of Conformance";
    public string IssuedDate { get; set; } = "";
    public string Status { get; set; } = "Issued";
}

// ----- Finance -----
public sealed class GlAccount : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "Asset"; // Asset|Liability|Equity|Revenue|Expense
    public decimal Balance { get; set; }
    public string NormalBalance { get; set; } = "Debit";
}

public sealed class JournalLine
{
    public string AccountCode { get; set; } = "";
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string Memo { get; set; } = "";
}

public sealed class JournalEntry : Entity
{
    public string Number { get; set; } = "";
    public string Date { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "Posted";
    public List<JournalLine> Lines { get; set; } = new();
    public decimal TotalDebit => Lines.Sum(l => l.Debit);
    public decimal TotalCredit => Lines.Sum(l => l.Credit);
    public bool IsBalanced => TotalDebit == TotalCredit && TotalDebit > 0;
}

public sealed class Invoice : Entity
{
    public string Number { get; set; } = "";
    public string Type { get; set; } = "AR"; // AR | AP
    public string PartnerId { get; set; } = "";
    public string PartnerName { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public string Status { get; set; } = "Open"; // Open|PartiallyPaid|Paid|Overdue
    public string IssueDate { get; set; } = "";
    public string DueDate { get; set; } = "";
    public decimal Outstanding => Amount - PaidAmount;
}

public sealed class Payment : Entity
{
    public string Number { get; set; } = "";
    public string InvoiceId { get; set; } = "";
    public decimal Amount { get; set; }
    public string Method { get; set; } = "ACH";
    public string Date { get; set; } = "";
    public string Status { get; set; } = "Recorded";
}

// ----- HR -----
public sealed class Department : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Manager { get; set; } = "";
}

public sealed class Employee : Entity
{
    public string Code { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string FullName => FirstName + " " + LastName;
    public string DepartmentId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Shift { get; set; } = "First";
    public string Status { get; set; } = "Active";
    public string HireDate { get; set; } = "";
    public string Email { get; set; } = "";
    public string Plant { get; set; } = "Derry Plant";
}

public sealed class Shift : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";
    public string Plant { get; set; } = "Derry Plant";
}

public sealed class Attendance : Entity
{
    public string EmployeeId { get; set; } = "";
    public string Date { get; set; } = "";
    public string ClockIn { get; set; } = "";
    public string ClockOut { get; set; } = "";
    public decimal Hours { get; set; }
    public string Status { get; set; } = "Present";
}

public sealed class Skill : Entity
{
    public string EmployeeId { get; set; } = "";
    public string SkillName { get; set; } = "";
    public int Level { get; set; }
    public string CertifiedDate { get; set; } = "";
    public string ExpiryDate { get; set; } = "";
}

// ----- Maintenance -----
public sealed class Asset : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Plant { get; set; } = "Derry Plant";
    public string Location { get; set; } = "";
    public string Status { get; set; } = "Running";
    public string PurchaseDate { get; set; } = "";
    public decimal Value { get; set; }
    public string Criticality { get; set; } = "Medium";
}

public sealed class MaintenanceSchedule : Entity
{
    public string AssetId { get; set; } = "";
    public string Task { get; set; } = "";
    public int FrequencyDays { get; set; }
    public string NextDue { get; set; } = "";
    public string Status { get; set; } = "Scheduled";
    public string AssignedTo { get; set; } = "";
}

public sealed class MaintenanceRequest : Entity
{
    public string Number { get; set; } = "";
    public string AssetId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "Normal";
    public string Status { get; set; } = "Open";
    public string RequestedBy { get; set; } = "";
    public string Date { get; set; } = "";
}

// ----- Engineering / CRM -----
public sealed class Ecr : Entity
{
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public string ItemId { get; set; } = "";
    public string Status { get; set; } = "Open";
    public string RequestedBy { get; set; } = "";
    public string Date { get; set; } = "";
    public string Reason { get; set; } = "";
}

public sealed class Eco : Entity
{
    public string Number { get; set; } = "";
    public string EcrId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Status { get; set; } = "Draft";
    public string EffectiveDate { get; set; } = "";
    public string ApprovedBy { get; set; } = "";
}

public sealed class Document : Entity
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Type { get; set; } = "Drawing";
    public string Revision { get; set; } = "A";
    public string Status { get; set; } = "Released";
    public string Owner { get; set; } = "";
    public string UpdatedDate { get; set; } = "";
}

public sealed class Lead : Entity
{
    public string Name { get; set; } = "";
    public string Company { get; set; } = "";
    public string Email { get; set; } = "";
    public string Source { get; set; } = "Website";
    public string Status { get; set; } = "New";
    public int Score { get; set; }
}

public sealed class Opportunity : Entity
{
    public string Name { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public string Stage { get; set; } = "Qualification";
    public decimal Value { get; set; }
    public int Probability { get; set; }
    public string CloseDate { get; set; } = "";
    public string Owner { get; set; } = "";
}

public sealed class Activity : Entity
{
    public string Type { get; set; } = "Call";
    public string Subject { get; set; } = "";
    public string RelatedTo { get; set; } = "";
    public string Owner { get; set; } = "";
    public string DueDate { get; set; } = "";
    public string Status { get; set; } = "Open";
}

// ----- Warehouse / admin / platform -----
public sealed class PickList : Entity
{
    public string Number { get; set; } = "";
    public string SalesOrderId { get; set; } = "";
    public string Status { get; set; } = "Open"; // Open|Picking|Picked|Packed
    public List<OrderLine> Lines { get; set; } = new();
}

public sealed class Carrier : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Service { get; set; } = "Ground";
    public int TransitDays { get; set; }
}

public sealed class Plant : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
    public string Status { get; set; } = "Active";
}

public sealed class User : Entity
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "Operator";
    public string Status { get; set; } = "Active";
    public string LastLogin { get; set; } = "";
}

public sealed class Role : Entity
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Permissions { get; set; } = new();
}

public sealed class AuditEntry : Entity
{
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Actor { get; set; } = "demo-operator";
    public string Action { get; set; } = "";
    public string EntityName { get; set; } = "";
    public string EntityId { get; set; } = "";
    public string Details { get; set; } = "";
}

public sealed class Notification : Entity
{
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public string Severity { get; set; } = "Info";
    public bool IsRead { get; set; }
    public string Link { get; set; } = "";
}

public sealed class Approval : Entity
{
    public string Type { get; set; } = "";
    public string Title { get; set; } = "";
    public string RequestedBy { get; set; } = "";
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending|Approved|Rejected
    public string RequiredRole { get; set; } = "Manager";
    public string DecidedBy { get; set; } = "";
    public string DecisionNote { get; set; } = "";
}

public sealed class Webhook : Entity
{
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public string Event { get; set; } = "";
    public string Status { get; set; } = "Active";
    // Only whether a secret is configured is exposed; secret values never leave the server.
    public bool SecretConfigured { get; set; }
}

public sealed class ReportDef : Entity
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Module { get; set; } = "";
    public string Description { get; set; } = "";
}

public sealed class Setting : Entity
{
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
    public string Description { get; set; } = "";
}
