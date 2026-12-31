// ============================================================================
// Purpose: Request DTOs for create/action endpoints. The frontend's shared
//          TypeScript contracts mirror these shapes (packages/shared).
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System.Collections.Generic;
using CzernovaErp.Api.Domain;

// ===== Types / Interfaces =====
namespace CzernovaErp.Api.Dtos;

public sealed record ItemCreateRequest(
    string Sku, string Name, string? Description, string? Category, string? Type,
    string? Uom, decimal UnitCost, decimal Price, decimal OnHand,
    decimal SafetyStock, int LeadTimeDays, string? SupplierId, string? Plant);

public sealed record ItemUpdateRequest(
    string? Name, string? Description, decimal? UnitCost, decimal? Price,
    decimal? SafetyStock, int? LeadTimeDays, string? Status);

public sealed record AdjustmentRequest(string ItemId, decimal Delta, string? Reason, string? LocationId);
public sealed record CycleCountRequest(string ItemId, string? LocationId, decimal Counted);
public sealed record BomCreateRequest(string ItemId, string? Revision, List<BomLine> Lines);
public sealed record BomRevisionRequest(string Revision, List<BomLine>? Lines);
public sealed record MrpRunRequest(string? Plant, int HorizonDays);

public sealed record WorkOrderCreateRequest(
    string ItemId, decimal Quantity, string? Priority, string? DueDate,
    string? WorkCenterId, string? Plant);
public sealed record WorkOrderUpdateRequest(string? Status, decimal? CompletedQuantity, string? Priority, string? DueDate);

public sealed record ClockRequest(string EmployeeId, string? WorkOrderId, string Type);
public sealed record ConsumptionRequest(string WorkOrderId, string ItemId, decimal Quantity);
public sealed record ScrapRequest(string WorkOrderId, decimal Quantity, string? Reason);

public sealed record InspectionCreateRequest(
    string ItemId, string? Type, string? Inspector, int SampleSize, int Defects);
public sealed record NcrCreateRequest(string ItemId, string Title, string? Severity, decimal QuantityAffected, string? Owner);
public sealed record CapaCreateRequest(string NcrId, string Title, string? Owner, string? DueDate, string? Action);

public sealed record SupplierCreateRequest(
    string Name, string? Contact, string? Email, string? Phone, string? City, int LeadTimeDays);
public sealed record RfqCreateRequest(string SupplierId, string ItemId, decimal Quantity, string? DueDate);
public sealed record PurchaseOrderCreateRequest(string SupplierId, string? DueDate, List<OrderLine> Lines);
public sealed record ReceiveRequest(List<OrderLine>? Lines);

public sealed record CustomerCreateRequest(
    string Name, string? Contact, string? Email, string? Phone, string? City, decimal CreditLimit);
public sealed record QuoteCreateRequest(string CustomerId, string? ValidUntil, List<OrderLine> Lines);
public sealed record SalesOrderCreateRequest(string CustomerId, string? DueDate, List<OrderLine> Lines);
public sealed record ShipmentCreateRequest(string SalesOrderId, string? Carrier);

public sealed record PickRequest(string PickListId);
public sealed record PackRequest(string ShipmentId);

public sealed record JournalCreateRequest(string Description, List<JournalLine> Lines);
public sealed record InvoiceCreateRequest(
    string Type, string PartnerId, string? PartnerName, decimal Amount, string? DueDate);
public sealed record PaymentRequest(string InvoiceId, decimal Amount, string? Method);

public sealed record EmployeeCreateRequest(
    string FirstName, string LastName, string? DepartmentId, string? Title, string? Shift, string? Plant);
public sealed record AttendanceCreateRequest(string EmployeeId, string Date, string? ClockIn, string? ClockOut, decimal Hours);

public sealed record AssetCreateRequest(string Name, string? Plant, string? Location, decimal Value, string? Criticality);
public sealed record MaintenanceScheduleCreateRequest(string AssetId, string Task, int FrequencyDays, string? AssignedTo);
public sealed record MaintenanceRequestCreateRequest(string AssetId, string Title, string? Priority, string? RequestedBy);

public sealed record EcrCreateRequest(string Title, string? ItemId, string? Reason, string? RequestedBy);
public sealed record EcoCreateRequest(string EcrId, string Title, string? EffectiveDate);

public sealed record LeadCreateRequest(string Name, string? Company, string? Email, string? Source);
public sealed record OpportunityCreateRequest(string Name, string? CustomerId, decimal Value, int Probability, string? CloseDate);
public sealed record ActivityCreateRequest(string Type, string Subject, string? RelatedTo, string? DueDate);

public sealed record ReportRunRequest(string ReportCode, string? FromDate, string? ToDate);
public sealed record SettingsUpdateRequest(List<Setting> Settings);
public sealed record WebhookCreateRequest(string Name, string Url, string Event);
public sealed record ApprovalDecisionRequest(string Decision, string? Note);
public sealed record ImportRequest(List<Dictionary<string, string>> Rows);
