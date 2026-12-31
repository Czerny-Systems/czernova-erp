// ============================================================================
// Purpose: Deterministic fictional demo seed (Apex Fabrication Works, Derry +
//          Nashua plants, fixed 2026 dates). No real companies or people.
//          Counts: 40 items, 12 suppliers, 14 customers, 24 employees,
//          10 work centers, 18 work orders, 16 POs, 15 sales orders,
//          multi-level BOMs for 6 finished goods, 30 GL accounts, 14 assets.
// Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
// ============================================================================

// ===== Imports =====
using System;
using System.Collections.Generic;
using CzernovaErp.Api.Domain;

// ===== Core Logic =====
namespace CzernovaErp.Api.Data;

public static class SeedData
{
    private static readonly DateTime SeedTime = new(2026, 1, 5, 8, 0, 0, DateTimeKind.Utc);

    private static T Stamp<T>(T entity, string id) where T : Entity
    {
        entity.Id = id;
        entity.CreatedAt = SeedTime;
        entity.UpdatedAt = SeedTime;
        return entity;
    }

    public static void Populate(InMemoryErpStore s)
    {
        SeedPlantsLocationsWorkCenters(s);
        SeedPartners(s);
        SeedItems(s);
        SeedBomsAndRoutings(s);
        SeedOrders(s);
        SeedQuality(s);
        SeedFinance(s);
        SeedPeople(s);
        SeedMaintenanceEngineeringCrm(s);
        SeedPlatform(s);
    }

    private static void SeedPlantsLocationsWorkCenters(InMemoryErpStore s)
    {
        s.Plants.Add(Stamp(new Plant { Code = "DER", Name = "Derry Plant", City = "Derry, NH" }, "PLT-DER"));
        s.Plants.Add(Stamp(new Plant { Code = "NAS", Name = "Nashua Plant", City = "Nashua, NH" }, "PLT-NAS"));

        string[] zones = { "Receiving", "Raw Storage", "WIP", "Finished Goods", "Quarantine", "Shipping" };
        for (var i = 0; i < 12; i++)
        {
            var plant = i < 7 ? "Derry Plant" : "Nashua Plant";
            s.Locations.Add(Stamp(new StockLocation
            {
                Code = $"LOC-{i + 1:00}",
                Name = $"{zones[i % zones.Length]} {i / zones.Length + 1}",
                Plant = plant,
                Zone = zones[i % zones.Length],
                Capacity = 1000m + i * 250m,
                Used = 320m + i * 61m,
            }, $"LOC-{i + 1:00}"));
        }

        string[] centers =
        {
            "CNC Milling", "CNC Turning", "Laser Cutting", "Press Brake", "Welding",
            "Assembly", "Powder Coat", "Inspection", "Packaging", "Tool Room",
        };
        for (var i = 0; i < centers.Length; i++)
        {
            s.WorkCenters.Add(Stamp(new WorkCenter
            {
                Code = $"WC-{i + 1:00}",
                Name = centers[i],
                Plant = i < 7 ? "Derry Plant" : "Nashua Plant",
                CapacityHoursPerWeek = 80m + (i % 3) * 20m,
                Efficiency = 0.78m + (i % 5) * 0.04m,
                Status = i == 9 ? "Maintenance" : "Active",
            }, $"WC-{i + 1:00}"));
        }
    }

    private static void SeedPartners(InMemoryErpStore s)
    {
        string[] suppliers =
        {
            "Granite State Metals", "Merrimack Fastener Co", "Northeast Bearing Supply",
            "Pioneer Sheet Metal", "Atlantic Motor Works", "White Mountain Plastics",
            "Liberty Tooling", "Seacoast Hydraulics", "Granite Circuit Boards",
            "Northern Packaging", "Valley Steel Service", "Harbor Coatings",
        };
        string[] cities = { "Manchester, NH", "Nashua, NH", "Lowell, MA", "Concord, NH", "Portsmouth, NH", "Derry, NH" };
        for (var i = 0; i < suppliers.Length; i++)
        {
            s.Suppliers.Add(Stamp(new Supplier
            {
                Code = $"SUP-{i + 1:00}",
                Name = suppliers[i],
                Contact = $"Buyer Contact {i + 1}",
                Email = $"orders{i + 1}@example-supplier.test",
                Phone = $"555-01{i:00}",
                City = cities[i % cities.Length],
                LeadTimeDays = 5 + (i * 3) % 21,
                Rating = 3.6m + (i % 5) * 0.3m,
                Status = i == 10 ? "Conditional" : "Active",
                PaymentTerms = i % 3 == 0 ? "Net45" : "Net30",
            }, $"SUP-{i + 1:00}"));
        }

        string[] customers =
        {
            "Summit Equipment Group", "Harbor Marine Systems", "Northfield Ag Implements",
            "Beacon Medical Devices", "Granite Construction Supply", "Pinnacle Robotics",
            "Atlas Material Handling", "Cedar Point Energy", "Blue Ridge Rail Components",
            "Falcon Aerospace Fixtures", "Ironwood Mining Supply", "Clearwater Pumps",
            "Sterling Food Processing", "Vantage Building Systems",
        };
        for (var i = 0; i < customers.Length; i++)
        {
            s.Customers.Add(Stamp(new Customer
            {
                Code = $"CUS-{i + 1:00}",
                Name = customers[i],
                Contact = $"Purchasing Contact {i + 1}",
                Email = $"purchasing{i + 1}@example-customer.test",
                Phone = $"555-02{i:00}",
                City = cities[(i + 2) % cities.Length],
                CreditLimit = 25000m + i * 15000m,
                Balance = 4200m + i * 2375m,
                Status = i == 12 ? "CreditHold" : "Active",
                Terms = i % 4 == 0 ? "Net45" : "Net30",
            }, $"CUS-{i + 1:00}"));
        }
    }

    private static void SeedItems(InMemoryErpStore s)
    {
        // (Sku, Name, Category, Type, Uom, UnitCost, Price)
        var catalog = new (string, string, string, string, string, decimal, decimal)[]
        {
            ("RM-STEEL-1018", "1018 Cold Rolled Steel Bar", "Metals", "Raw", "LB", 0.92m, 0m),
            ("RM-SHEET-11GA", "11 Gauge Sheet Metal", "Metals", "Raw", "LB", 0.78m, 0m),
            ("RM-ALU-6061", "6061 Aluminum Plate", "Metals", "Raw", "LB", 2.35m, 0m),
            ("RM-SS-304", "304 Stainless Sheet", "Metals", "Raw", "LB", 2.90m, 0m),
            ("RM-TUBE-2IN", "2 Inch Square Tube", "Metals", "Raw", "FT", 3.40m, 0m),
            ("RM-BOLT-M8", "M8 Hex Bolt", "Fasteners", "Raw", "EA", 0.18m, 0m),
            ("RM-NUT-M8", "M8 Lock Nut", "Fasteners", "Raw", "EA", 0.11m, 0m),
            ("RM-WASHER-M8", "M8 Flat Washer", "Fasteners", "Raw", "EA", 0.05m, 0m),
            ("RM-BEARING-6205", "6205 Ball Bearing", "Bearings", "Raw", "EA", 6.75m, 0m),
            ("RM-MOTOR-1HP", "1 HP TEFC Motor", "Motors", "Raw", "EA", 184m, 0m),
            ("RM-MOTOR-3HP", "3 HP TEFC Motor", "Motors", "Raw", "EA", 342m, 0m),
            ("RM-GEARBOX-10", "10:1 Gearbox", "Drives", "Raw", "EA", 268m, 0m),
            ("RM-BELT-A68", "A68 V-Belt", "Drives", "Raw", "EA", 14.50m, 0m),
            ("RM-PAINT-GRY", "Industrial Gray Powder Coat", "Coatings", "Raw", "LB", 4.20m, 0m),
            ("RM-WIRE-14AWG", "14 AWG Hookup Wire", "Electrical", "Raw", "FT", 0.22m, 0m),
            ("RM-PCB-CTRL", "Motor Control PCB", "Electrical", "Raw", "EA", 47m, 0m),
            ("RM-SENSOR-PROX", "Proximity Sensor", "Electrical", "Raw", "EA", 23.80m, 0m),
            ("RM-HYD-HOSE", "Hydraulic Hose Assembly", "Hydraulics", "Raw", "EA", 38m, 0m),
            ("RM-BOX-LG", "Large Shipping Box", "Packaging", "Raw", "BOX", 3.10m, 0m),
            ("RM-PALLET", "Heat Treated Pallet", "Packaging", "Raw", "EA", 16m, 0m),
            ("WIP-BRACKET", "Formed Mounting Bracket", "Fabrication", "Wip", "EA", 9.60m, 0m),
            ("WIP-HOUSING", "Machined Bearing Housing", "Machining", "Wip", "EA", 41m, 0m),
            ("WIP-SHAFT", "Turned Drive Shaft", "Machining", "Wip", "EA", 33m, 0m),
            ("WIP-FRAME", "Welded Base Frame", "Fabrication", "Wip", "EA", 118m, 0m),
            ("WIP-PANEL", "Laser Cut Side Panel", "Fabrication", "Wip", "EA", 27m, 0m),
            ("WIP-HARNESS", "Wiring Harness Assembly", "Electrical", "Wip", "EA", 19m, 0m),
            ("WIP-GUARD", "Formed Safety Guard", "Fabrication", "Wip", "EA", 22m, 0m),
            ("WIP-MOUNT", "Motor Mount Plate", "Machining", "Wip", "EA", 15m, 0m),
            ("FG-CONVEYOR", "Belt Conveyor Unit", "Finished Goods", "Finished", "EA", 1240m, 1895m),
            ("FG-PUMP-SKID", "Pump Skid Assembly", "Finished Goods", "Finished", "EA", 2860m, 4250m),
            ("FG-MIXER", "Industrial Mixer 50 Gal", "Finished Goods", "Finished", "EA", 1975m, 2980m),
            ("FG-LIFT-TABLE", "Hydraulic Lift Table", "Finished Goods", "Finished", "EA", 1630m, 2450m),
            ("FG-FAN-ASSY", "Exhaust Fan Assembly", "Finished Goods", "Finished", "EA", 640m, 985m),
            ("FG-CONTROL-PANEL", "Motor Control Panel", "Finished Goods", "Finished", "EA", 520m, 815m),
            ("SP-SEAL-KIT", "Seal Kit", "Spares", "Raw", "EA", 12.40m, 24m),
            ("SP-FILTER", "Hydraulic Filter Element", "Spares", "Raw", "EA", 18.90m, 36m),
            ("SP-FUSE-10A", "10A Fuse Pack", "Spares", "Raw", "BOX", 4.60m, 9m),
            ("RM-GREASE", "Bearing Grease", "Consumables", "Raw", "GAL", 21m, 0m),
            ("RM-COOLANT", "CNC Coolant Concentrate", "Consumables", "Raw", "GAL", 28m, 0m),
            ("RM-ABRASIVE", "Abrasive Disc Pack", "Consumables", "Raw", "BOX", 11.25m, 0m),
        };
        for (var i = 0; i < catalog.Length; i++)
        {
            var (sku, name, category, type, uom, cost, price) = catalog[i];
            var onHand = type == "Finished" ? 14m + (i % 5) * 6m
                : type == "Wip" ? 60m + (i % 7) * 25m
                : 240m + (i * 137) % 1800m;
            // A few deliberate shortages so MRP/reorder views have real signal.
            if (sku is "RM-BEARING-6205" or "RM-PCB-CTRL" or "WIP-HOUSING") onHand = 18m;
            s.Items.Add(Stamp(new Item
            {
                Sku = sku,
                Name = name,
                Description = $"{name} (fictional demo item).",
                Category = category,
                Type = type,
                Uom = uom,
                UnitCost = cost,
                Price = price,
                OnHand = onHand,
                Allocated = Math.Round(onHand * 0.22m, 0),
                SafetyStock = type == "Finished" ? 8m : 50m,
                ReorderPoint = type == "Finished" ? 12m : 120m,
                LeadTimeDays = 4 + (i * 2) % 18,
                SupplierId = $"SUP-{i % 12 + 1:00}",
                LocationId = $"LOC-{i % 12 + 1:00}",
                Plant = i % 4 == 3 ? "Nashua Plant" : "Derry Plant",
                Status = "Active",
                AnnualUsage = 300m + (i * 211) % 5200m,
            }, $"ITM-{i + 1:000}"));
        }

        for (var i = 0; i < 18; i++)
        {
            s.Lots.Add(Stamp(new Lot
            {
                LotNumber = $"LOT-2026-{100 + i}",
                ItemId = $"ITM-{i % 20 + 1:000}",
                Quantity = 80m + i * 17m,
                ExpiryDate = i % 5 == 0 ? "2026-09-30" : "",
                Status = i == 7 ? "Quarantine" : "Available",
                LocationId = $"LOC-{i % 12 + 1:00}",
            }, $"LOT-{i + 1:00}"));
        }
        for (var i = 0; i < 6; i++)
        {
            var expected = 200m + i * 45m;
            s.CycleCounts.Add(Stamp(new CycleCount
            {
                Number = $"CC-{2001 + i}",
                LocationId = $"LOC-{i + 1:00}",
                ItemId = $"ITM-{i + 1:000}",
                Expected = expected,
                Counted = expected + (i % 3 - 1) * 6m,
                Status = i < 4 ? "Closed" : "Open",
                Date = $"2026-01-{6 + i:00}",
            }, $"CC-{i + 1:00}"));
        }
        s.PrimeCounter("CC", 6);
    }

    private static BomLine Line(string itemId, decimal qty, int seq, decimal scrap = 2m, string uom = "EA")
        => new() { ItemId = itemId, Quantity = qty, Sequence = seq, ScrapPercent = scrap, Uom = uom };

    private static void SeedBomsAndRoutings(InMemoryErpStore s)
    {
        // WIP subassembly BOMs (level 2) then finished-good BOMs (level 1):
        // together they give true multi-level explosion and cost rollup.
        var bomDefs = new (string Id, string ItemId, BomLine[] Lines)[]
        {
            ("BOM-021", "ITM-021", new[] { Line("ITM-002", 1.8m, 1, 3m, "LB"), Line("ITM-006", 4m, 2) }),
            ("BOM-022", "ITM-022", new[] { Line("ITM-001", 6.5m, 1, 2m, "LB"), Line("ITM-009", 1m, 2, 0m) }),
            ("BOM-023", "ITM-023", new[] { Line("ITM-001", 9m, 1, 4m, "LB") }),
            ("BOM-024", "ITM-024", new[] { Line("ITM-005", 24m, 1, 2m, "FT"), Line("ITM-002", 18m, 2, 3m, "LB") }),
            ("BOM-025", "ITM-025", new[] { Line("ITM-002", 7m, 1, 5m, "LB"), Line("ITM-014", 0.4m, 2, 2m, "LB") }),
            ("BOM-026", "ITM-026", new[] { Line("ITM-015", 18m, 1, 2m, "FT"), Line("ITM-017", 1m, 2, 0m) }),
            ("BOM-027", "ITM-027", new[] { Line("ITM-004", 5m, 1, 3m, "LB") }),
            ("BOM-028", "ITM-028", new[] { Line("ITM-003", 4.2m, 1, 3m, "LB"), Line("ITM-006", 6m, 2) }),
            ("BOM-029", "ITM-029", new[]
            {
                Line("ITM-024", 1m, 1, 0m), Line("ITM-023", 2m, 2, 0m), Line("ITM-022", 2m, 3, 0m),
                Line("ITM-010", 1m, 4, 0m), Line("ITM-013", 1m, 5, 1m), Line("ITM-027", 1m, 6, 0m),
                Line("ITM-006", 24m, 7), Line("ITM-019", 1m, 8, 0m, "BOX"),
            }),
            ("BOM-030", "ITM-030", new[]
            {
                Line("ITM-024", 1m, 1, 0m), Line("ITM-022", 2m, 2, 0m), Line("ITM-023", 1m, 3, 0m),
                Line("ITM-011", 1m, 4, 0m), Line("ITM-018", 3m, 5, 1m), Line("ITM-025", 2m, 6, 0m),
            }),
            ("BOM-031", "ITM-031", new[]
            {
                Line("ITM-024", 1m, 1, 0m), Line("ITM-023", 1m, 2, 0m), Line("ITM-012", 1m, 3, 0m),
                Line("ITM-011", 1m, 4, 0m), Line("ITM-027", 2m, 5, 0m), Line("ITM-021", 4m, 6, 0m),
            }),
            ("BOM-032", "ITM-032", new[]
            {
                Line("ITM-024", 1m, 1, 0m), Line("ITM-025", 2m, 2, 0m), Line("ITM-018", 2m, 3, 1m),
                Line("ITM-010", 1m, 4, 0m), Line("ITM-021", 4m, 5, 0m),
            }),
            ("BOM-033", "ITM-033", new[]
            {
                Line("ITM-022", 1m, 1, 0m), Line("ITM-010", 1m, 2, 0m),
                Line("ITM-027", 1m, 3, 0m), Line("ITM-021", 2m, 4, 0m),
            }),
            ("BOM-034", "ITM-034", new[]
            {
                Line("ITM-025", 1m, 1, 0m), Line("ITM-016", 1m, 2, 0m),
                Line("ITM-026", 1m, 3, 0m), Line("ITM-017", 2m, 4, 0m),
            }),
        };
        foreach (var (id, itemId, lines) in bomDefs)
        {
            s.Boms.Add(Stamp(new Bom
            {
                ItemId = itemId,
                Revision = "B",
                Status = "Active",
                Lines = new List<BomLine>(lines),
            }, id));
        }

        for (var i = 0; i < 10; i++)
        {
            var itemId = $"ITM-{21 + i:000}";
            s.Routings.Add(Stamp(new Routing
            {
                ItemId = itemId,
                Revision = "B",
                Operations = new List<RoutingOperation>
                {
                    new() { Sequence = 10, WorkCenterId = $"WC-{i % 10 + 1:00}", Description = "Cut / prepare", SetupMinutes = 20m + i * 3m, RunMinutesPerUnit = 4m + i },
                    new() { Sequence = 20, WorkCenterId = $"WC-{(i + 3) % 10 + 1:00}", Description = "Form / machine", SetupMinutes = 30m, RunMinutesPerUnit = 9m + i },
                    new() { Sequence = 30, WorkCenterId = "WC-08", Description = "Inspect", SetupMinutes = 10m, RunMinutesPerUnit = 2m },
                    new() { Sequence = 40, WorkCenterId = "WC-09", Description = "Pack", SetupMinutes = 5m, RunMinutesPerUnit = 3m },
                },
            }, $"RTG-{i + 1:00}"));
        }
    }

    private static void SeedOrders(InMemoryErpStore s)
    {
        string[] woStatuses = { "Planned", "Released", "InProgress", "InProgress", "Completed", "OnHold" };
        for (var i = 0; i < 18; i++)
        {
            var qty = 10m + (i * 7) % 60m;
            var status = woStatuses[i % woStatuses.Length];
            s.WorkOrders.Add(Stamp(new WorkOrder
            {
                Number = $"WO-{1001 + i}",
                ItemId = $"ITM-{21 + i % 14:000}",
                Quantity = qty,
                CompletedQuantity = status == "Completed" ? qty : status == "InProgress" ? Math.Round(qty * 0.45m) : 0m,
                ScrapQuantity = i % 4,
                Status = status,
                Priority = i % 5 == 0 ? "High" : i % 3 == 0 ? "Low" : "Normal",
                StartDate = $"2026-01-{5 + i % 20:00}",
                DueDate = $"2026-02-{2 + i % 24:00}",
                WorkCenterId = $"WC-{i % 10 + 1:00}",
                Plant = i % 4 == 3 ? "Nashua Plant" : "Derry Plant",
            }, $"WO-{1001 + i}"));
        }
        s.PrimeCounter("WO", 18);

        string[] poStatuses = { "Open", "Open", "PartiallyReceived", "Received", "Closed" };
        for (var i = 0; i < 16; i++)
        {
            var item = s.Items[i % 20];
            var qty = 100m + i * 40m;
            var status = poStatuses[i % poStatuses.Length];
            s.PurchaseOrders.Add(Stamp(new PurchaseOrder
            {
                Number = $"PO-{2001 + i}",
                SupplierId = $"SUP-{i % 12 + 1:00}",
                Status = status,
                OrderDate = $"2026-01-{3 + i % 24:00}",
                DueDate = $"2026-02-{3 + i % 22:00}",
                Lines = new List<OrderLine>
                {
                    new()
                    {
                        ItemId = item.Id, Quantity = qty, UnitPrice = item.UnitCost,
                        ReceivedQuantity = status is "Received" or "Closed" ? qty : status == "PartiallyReceived" ? qty / 2m : 0m,
                    },
                    new() { ItemId = s.Items[(i + 5) % 20].Id, Quantity = qty / 2m, UnitPrice = s.Items[(i + 5) % 20].UnitCost },
                },
            }, $"PO-{2001 + i}"));
        }
        s.PrimeCounter("PO", 16);

        string[] soStatuses = { "Open", "Allocated", "PartiallyShipped", "Shipped", "Closed" };
        for (var i = 0; i < 15; i++)
        {
            var item = s.Items[28 + i % 6];
            var qty = 2m + i % 9m;
            var status = soStatuses[i % soStatuses.Length];
            s.SalesOrders.Add(Stamp(new SalesOrder
            {
                Number = $"SO-{3001 + i}",
                CustomerId = $"CUS-{i % 14 + 1:00}",
                Status = status,
                OrderDate = $"2026-01-{4 + i % 22:00}",
                DueDate = $"2026-02-{5 + i % 20:00}",
                Lines = new List<OrderLine>
                {
                    new()
                    {
                        ItemId = item.Id, Quantity = qty, UnitPrice = item.Price,
                        ShippedQuantity = status is "Shipped" or "Closed" ? qty : status == "PartiallyShipped" ? qty - 1m : 0m,
                    },
                },
            }, $"SO-{3001 + i}"));
        }
        s.PrimeCounter("SO", 15);

        for (var i = 0; i < 8; i++)
        {
            var item = s.Items[28 + i % 6];
            s.Quotes.Add(Stamp(new Quote
            {
                Number = $"QT-{4001 + i}",
                CustomerId = $"CUS-{i % 14 + 1:00}",
                Status = new[] { "Draft", "Sent", "Accepted", "Expired" }[i % 4],
                ValidUntil = $"2026-03-{1 + i:00}",
                Lines = new List<OrderLine> { new() { ItemId = item.Id, Quantity = 3m + i, UnitPrice = item.Price } },
            }, $"QT-{4001 + i}"));

            s.Rfqs.Add(Stamp(new Rfq
            {
                Number = $"RFQ-{5001 + i}",
                SupplierId = $"SUP-{i % 12 + 1:00}",
                ItemId = s.Items[i % 20].Id,
                Quantity = 250m + i * 100m,
                Status = new[] { "Open", "Quoted", "Awarded", "Closed" }[i % 4],
                DueDate = $"2026-02-{10 + i:00}",
                QuotedPrice = Math.Round(s.Items[i % 20].UnitCost * 0.96m, 2),
            }, $"RFQ-{5001 + i}"));

            var so = s.SalesOrders[i];
            s.Shipments.Add(Stamp(new Shipment
            {
                Number = $"SHP-{6001 + i}",
                SalesOrderId = so.Id,
                CustomerId = so.CustomerId,
                Carrier = new[] { "Granite Freight", "New England Parcel", "Atlantic LTL" }[i % 3],
                TrackingNumber = $"TRK2026{i:0000}",
                Status = new[] { "Pending", "Packed", "Shipped", "Delivered" }[i % 4],
                ShipDate = $"2026-01-{12 + i:00}",
                Lines = new List<OrderLine>(so.Lines),
            }, $"SHP-{6001 + i}"));
        }
        s.PrimeCounter("QT", 8);
        s.PrimeCounter("RFQ", 8);
        s.PrimeCounter("SHP", 8);

        for (var i = 0; i < 6; i++)
        {
            var so = s.SalesOrders[i];
            s.PickLists.Add(Stamp(new PickList
            {
                Number = $"PICK-{7001 + i}",
                SalesOrderId = so.Id,
                Status = new[] { "Open", "Picking", "Picked", "Packed" }[i % 4],
                Lines = new List<OrderLine>(so.Lines),
            }, $"PICK-{7001 + i}"));
        }
        string[] carriers = { "Granite Freight", "New England Parcel", "Atlantic LTL", "Summit Courier" };
        for (var i = 0; i < carriers.Length; i++)
        {
            s.Carriers.Add(Stamp(new Carrier
            {
                Code = $"CAR-{i + 1:00}", Name = carriers[i],
                Service = i % 2 == 0 ? "LTL Freight" : "Ground Parcel",
                TransitDays = 1 + i,
            }, $"CAR-{i + 1:00}"));
        }

        string[] reasons = { "Tool change", "Material wait", "Unplanned maintenance", "Setup overrun", "Quality hold" };
        for (var i = 0; i < 12; i++)
        {
            s.Downtime.Add(Stamp(new DowntimeEvent
            {
                WorkCenterId = $"WC-{i % 10 + 1:00}",
                Reason = reasons[i % reasons.Length],
                Category = i % 3 == 0 ? "Planned" : "Unplanned",
                Minutes = 25m + i * 13m,
                Date = $"2026-01-{6 + i:00}",
            }, $"DT-{i + 1:00}"));
        }
    }

    private static void SeedQuality(InMemoryErpStore s)
    {
        for (var i = 0; i < 16; i++)
        {
            var defects = i % 5 == 4 ? 4 : i % 3;
            s.Inspections.Add(Stamp(new Inspection
            {
                Number = $"INS-{8001 + i}",
                ItemId = s.Items[i % 34].Id,
                Type = new[] { "Incoming", "InProcess", "Final" }[i % 3],
                Inspector = $"Inspector {i % 4 + 1}",
                Result = defects >= 4 ? "Fail" : "Pass",
                SampleSize = 32,
                Defects = defects,
                Date = $"2026-01-{5 + i:00}",
                Status = i < 13 ? "Closed" : "Open",
            }, $"INS-{8001 + i}"));
        }
        s.PrimeCounter("INS", 16);

        for (var i = 0; i < 8; i++)
        {
            s.Ncrs.Add(Stamp(new Ncr
            {
                Number = $"NCR-{9001 + i}",
                ItemId = s.Items[(i * 3) % 34].Id,
                Title = new[] { "Dimension out of tolerance", "Surface finish defect", "Missing hardware", "Label mismatch" }[i % 4],
                Severity = new[] { "Minor", "Major", "Critical" }[i % 3],
                Status = new[] { "Open", "InReview", "Closed" }[i % 3],
                QuantityAffected = 5m + i * 7m,
                Date = $"2026-01-{7 + i:00}",
                Owner = $"Quality Engineer {i % 3 + 1}",
            }, $"NCR-{9001 + i}"));
            s.Capas.Add(Stamp(new Capa
            {
                Number = $"CAPA-{9101 + i}",
                NcrId = $"NCR-{9001 + i}",
                Title = $"Corrective action for NCR-{9001 + i}",
                Status = new[] { "Open", "InProgress", "Verified", "Closed" }[i % 4],
                Owner = $"Quality Engineer {i % 3 + 1}",
                DueDate = $"2026-02-{12 + i:00}",
                Action = "Root-cause analysis, containment, and process update (demo).",
            }, $"CAPA-{9101 + i}"));
            s.Certificates.Add(Stamp(new Certificate
            {
                Number = $"CERT-{9201 + i}",
                ItemId = s.Items[28 + i % 6].Id,
                Type = i % 2 == 0 ? "Certificate of Conformance" : "Material Certification",
                IssuedDate = $"2026-01-{10 + i:00}",
                Status = "Issued",
            }, $"CERT-{9201 + i}"));
        }
        s.PrimeCounter("NCR", 8);
        s.PrimeCounter("CAPA", 8);
    }

    private static void SeedFinance(InMemoryErpStore s)
    {
        // 30 GL accounts; retained earnings is the balancing figure so the
        // trial balance ties exactly (computed, not hardcoded).
        var defs = new (string Code, string Name, string Type, string Normal, decimal Balance)[]
        {
            ("1000", "Cash - Operating", "Asset", "Debit", 412500m),
            ("1010", "Cash - Payroll", "Asset", "Debit", 68400m),
            ("1100", "Accounts Receivable", "Asset", "Debit", 286900m),
            ("1200", "Raw Material Inventory", "Asset", "Debit", 194300m),
            ("1210", "Work in Process", "Asset", "Debit", 87600m),
            ("1220", "Finished Goods Inventory", "Asset", "Debit", 142800m),
            ("1300", "Prepaid Expenses", "Asset", "Debit", 18900m),
            ("1500", "Machinery and Equipment", "Asset", "Debit", 1240000m),
            ("1510", "Accumulated Depreciation", "Asset", "Credit", 486000m),
            ("1600", "Building Improvements", "Asset", "Debit", 355000m),
            ("2000", "Accounts Payable", "Liability", "Credit", 173400m),
            ("2100", "Accrued Payroll", "Liability", "Credit", 42100m),
            ("2110", "Accrued Expenses", "Liability", "Credit", 26800m),
            ("2200", "Sales Tax Payable", "Liability", "Credit", 9400m),
            ("2300", "Equipment Loan", "Liability", "Credit", 318000m),
            ("2400", "Line of Credit", "Liability", "Credit", 75000m),
            ("3000", "Owner Capital", "Equity", "Credit", 500000m),
            ("3100", "Retained Earnings", "Equity", "Credit", 0m), // balancing figure below
            ("4000", "Product Sales", "Revenue", "Credit", 918000m),
            ("4100", "Service Revenue", "Revenue", "Credit", 64200m),
            ("4200", "Freight Revenue", "Revenue", "Credit", 21800m),
            ("5000", "Cost of Goods Sold", "Expense", "Debit", 548000m),
            ("5100", "Direct Labor", "Expense", "Debit", 196000m),
            ("5200", "Manufacturing Overhead", "Expense", "Debit", 88400m),
            ("5300", "Scrap and Rework", "Expense", "Debit", 12700m),
            ("6000", "Salaries - Admin", "Expense", "Debit", 134000m),
            ("6100", "Rent and Utilities", "Expense", "Debit", 57600m),
            ("6200", "Insurance", "Expense", "Debit", 23100m),
            ("6300", "Depreciation Expense", "Expense", "Debit", 41000m),
            ("6400", "Interest Expense", "Expense", "Debit", 9800m),
        };
        var debitTotal = defs.Where(d => d.Normal == "Debit").Sum(d => d.Balance);
        var creditTotal = defs.Where(d => d.Normal == "Credit").Sum(d => d.Balance);
        foreach (var (code, name, type, normal, balance) in defs)
        {
            s.Accounts.Add(Stamp(new GlAccount
            {
                Code = code, Name = name, Type = type, NormalBalance = normal,
                Balance = code == "3100" ? debitTotal - creditTotal : balance,
            }, $"GL-{code}"));
        }

        for (var i = 0; i < 10; i++)
        {
            var amount = 4200m + i * 1350m;
            s.Journal.Add(Stamp(new JournalEntry
            {
                Number = $"JE-{10001 + i}",
                Date = $"2026-01-{6 + i * 2:00}",
                Description = new[]
                {
                    "Raw material receipt", "Production labor posting", "Finished goods completion",
                    "Customer invoice posting", "Supplier payment", "Overhead allocation",
                }[i % 6],
                Status = "Posted",
                Lines = new List<JournalLine>
                {
                    new() { AccountCode = new[] { "1200", "5100", "1220", "1100", "2000", "5200" }[i % 6], Debit = amount, Memo = "Demo posting" },
                    new() { AccountCode = new[] { "2000", "2100", "1210", "4000", "1000", "2110" }[i % 6], Credit = amount, Memo = "Demo posting" },
                },
            }, $"JE-{10001 + i}"));
        }
        s.PrimeCounter("JE", 10);

        for (var i = 0; i < 18; i++)
        {
            var isAr = i % 2 == 0;
            var amount = 3600m + i * 1175m;
            var paid = i % 4 == 0 ? amount : i % 4 == 1 ? amount / 2m : 0m;
            s.Invoices.Add(Stamp(new Invoice
            {
                Number = isAr ? $"INV-AR-{11001 + i}" : $"INV-AP-{12001 + i}",
                Type = isAr ? "AR" : "AP",
                PartnerId = isAr ? $"CUS-{i % 14 + 1:00}" : $"SUP-{i % 12 + 1:00}",
                PartnerName = isAr ? s.Customers[i % 14].Name : s.Suppliers[i % 12].Name,
                Amount = amount,
                PaidAmount = paid,
                Status = paid >= amount ? "Paid" : paid > 0 ? "PartiallyPaid" : i % 5 == 3 ? "Overdue" : "Open",
                IssueDate = $"2026-01-{4 + i:00}",
                DueDate = $"2026-02-{3 + i:00}",
            }, $"INV-{i + 1:00}"));
            if (paid > 0)
            {
                s.Payments.Add(Stamp(new Payment
                {
                    Number = $"PAY-{13001 + i}",
                    InvoiceId = $"INV-{i + 1:00}",
                    Amount = paid,
                    Method = i % 3 == 0 ? "Check" : "ACH",
                    Date = $"2026-01-{14 + i:00}",
                    Status = "Recorded",
                }, $"PAY-{13001 + i}"));
            }
        }
        s.PrimeCounter("INV", 18);
        s.PrimeCounter("PAY", 18);
    }

    private static void SeedPeople(InMemoryErpStore s)
    {
        string[] departments = { "Production", "Quality", "Engineering", "Purchasing", "Sales", "Finance", "Maintenance", "Warehouse" };
        for (var i = 0; i < departments.Length; i++)
        {
            s.Departments.Add(Stamp(new Department
            {
                Code = $"DEPT-{i + 1:00}", Name = departments[i], Manager = $"Manager {i + 1}",
            }, $"DEPT-{i + 1:00}"));
        }

        string[] first = { "Alex", "Jordan", "Taylor", "Morgan", "Casey", "Riley", "Jamie", "Robin", "Sam", "Dana", "Chris", "Pat" };
        string[] last = { "Harper", "Quinn", "Ellis", "Rowan", "Mercer", "Dalton", "Finch", "Marlow", "Stanton", "Vance", "Hollis", "Brennan" };
        string[] titles = { "CNC Operator", "Welder", "Assembler", "Inspector", "Engineer", "Buyer", "Planner", "Supervisor" };
        for (var i = 0; i < 24; i++)
        {
            var firstName = first[i % first.Length];
            var lastName = last[(i * 5) % last.Length];
            s.Employees.Add(Stamp(new Employee
            {
                Code = $"EMP-{i + 1:00}",
                FirstName = firstName,
                LastName = lastName,
                DepartmentId = $"DEPT-{i % departments.Length + 1:00}",
                Title = titles[i % titles.Length],
                Shift = i % 3 == 0 ? "Second" : "First",
                Status = i == 22 ? "OnLeave" : "Active",
                HireDate = $"20{19 + i % 7:00}-{(i % 12) + 1:00}-15",
                Email = $"{firstName.ToLowerInvariant()}.{lastName.ToLowerInvariant()}{i}@example-apex.test",
                Plant = i % 4 == 3 ? "Nashua Plant" : "Derry Plant",
            }, $"EMP-{i + 1:00}"));
            s.Attendance.Add(Stamp(new Attendance
            {
                EmployeeId = $"EMP-{i + 1:00}",
                Date = "2026-01-30",
                ClockIn = i % 3 == 0 ? "14:00" : "06:00",
                ClockOut = i % 3 == 0 ? "22:30" : "14:30",
                Hours = 8m,
                Status = i == 22 ? "Absent" : "Present",
            }, $"ATT-{i + 1:00}"));
            s.Skills.Add(Stamp(new Skill
            {
                EmployeeId = $"EMP-{i + 1:00}",
                SkillName = new[] { "CNC Setup", "MIG Welding", "Blueprint Reading", "Forklift", "CMM Inspection", "PLC Basics" }[i % 6],
                Level = 1 + i % 5,
                CertifiedDate = "2025-06-15",
                ExpiryDate = i % 6 == 0 ? "2026-03-01" : "2027-06-15",
            }, $"SKL-{i + 1:00}"));
        }

        s.Shifts.Add(Stamp(new Shift { Code = "S1", Name = "First Shift", StartTime = "06:00", EndTime = "14:30" }, "SHF-01"));
        s.Shifts.Add(Stamp(new Shift { Code = "S2", Name = "Second Shift", StartTime = "14:00", EndTime = "22:30" }, "SHF-02"));
        s.Shifts.Add(Stamp(new Shift { Code = "S3", Name = "Third Shift", StartTime = "22:00", EndTime = "06:30", Plant = "Nashua Plant" }, "SHF-03"));
    }

    private static void SeedMaintenanceEngineeringCrm(InMemoryErpStore s)
    {
        string[] assets =
        {
            "Haas VF-2 Mill", "Mazak Lathe", "Fiber Laser Cutter", "Press Brake 100T",
            "MIG Welding Cell", "Powder Coat Booth", "CMM Machine", "Air Compressor",
            "Forklift 5000lb", "Overhead Crane", "Band Saw", "Drill Press",
            "Deburr Tumbler", "Stretch Wrapper",
        };
        for (var i = 0; i < assets.Length; i++)
        {
            s.Assets.Add(Stamp(new Asset
            {
                Code = $"AST-{i + 1:00}",
                Name = assets[i],
                Plant = i % 4 == 3 ? "Nashua Plant" : "Derry Plant",
                Location = $"Bay {i % 6 + 1}",
                Status = i == 9 ? "Down" : i % 5 == 4 ? "Maintenance" : "Running",
                PurchaseDate = $"20{18 + i % 7:00}-04-01",
                Value = 18000m + i * 14500m,
                Criticality = i % 4 == 0 ? "High" : i % 3 == 0 ? "Low" : "Medium",
            }, $"AST-{i + 1:00}"));
            s.MaintenanceSchedules.Add(Stamp(new MaintenanceSchedule
            {
                AssetId = $"AST-{i + 1:00}",
                Task = new[] { "Lubrication and inspection", "Filter replacement", "Calibration check", "Belt and tension check" }[i % 4],
                FrequencyDays = 30 * (1 + i % 4),
                NextDue = $"2026-02-{4 + i:00}",
                Status = i % 5 == 0 ? "Overdue" : "Scheduled",
                AssignedTo = $"Technician {i % 3 + 1}",
            }, $"MS-{i + 1:00}"));
            if (i < 10)
            {
                s.MaintenanceRequests.Add(Stamp(new MaintenanceRequest
                {
                    Number = $"MR-{14001 + i}",
                    AssetId = $"AST-{i + 1:00}",
                    Title = new[] { "Unusual vibration", "Hydraulic leak", "Sensor fault", "Guard repair" }[i % 4],
                    Priority = i % 4 == 0 ? "High" : "Normal",
                    Status = new[] { "Open", "InProgress", "Closed" }[i % 3],
                    RequestedBy = $"Operator {i % 5 + 1}",
                    Date = $"2026-01-{15 + i:00}",
                }, $"MR-{14001 + i}"));
            }
        }
        s.PrimeCounter("MR", 10);

        for (var i = 0; i < 7; i++)
        {
            s.Ecrs.Add(Stamp(new Ecr
            {
                Number = $"ECR-{15001 + i}",
                Title = new[] { "Bracket hole pattern update", "Motor supplier change", "Guard material upgrade", "Label revision" }[i % 4],
                ItemId = s.Items[20 + i].Id,
                Status = new[] { "Open", "InReview", "Approved", "Rejected" }[i % 4],
                RequestedBy = $"Engineer {i % 3 + 1}",
                Date = $"2026-01-{9 + i:00}",
                Reason = "Cost, quality, or manufacturability improvement (demo).",
            }, $"ECR-{15001 + i}"));
            s.Ecos.Add(Stamp(new Eco
            {
                Number = $"ECO-{15101 + i}",
                EcrId = $"ECR-{15001 + i}",
                Title = $"Implement ECR-{15001 + i}",
                Status = new[] { "Draft", "Approved", "Implemented" }[i % 3],
                EffectiveDate = $"2026-03-{1 + i:00}",
                ApprovedBy = i % 3 == 0 ? "" : "Engineering Manager",
            }, $"ECO-{15101 + i}"));
            s.Documents.Add(Stamp(new Document
            {
                Code = $"DOC-{16001 + i}",
                Title = new[] { "Bracket drawing", "Conveyor assembly drawing", "Wiring schematic", "Work instruction: powder coat" }[i % 4],
                Type = new[] { "Drawing", "Schematic", "WorkInstruction", "Specification" }[i % 4],
                Revision = "B",
                Status = "Released",
                Owner = "Engineering",
                UpdatedDate = $"2026-01-{8 + i:00}",
            }, $"DOC-{16001 + i}"));
        }
        s.PrimeCounter("ECR", 7);
        s.PrimeCounter("ECO", 7);

        for (var i = 0; i < 10; i++)
        {
            s.Leads.Add(Stamp(new Lead
            {
                Name = $"Lead Contact {i + 1}",
                Company = $"Prospect Manufacturing {i + 1} (fictional)",
                Email = $"lead{i + 1}@example-prospect.test",
                Source = new[] { "Website", "Trade Show", "Referral", "Cold Outreach" }[i % 4],
                Status = new[] { "New", "Qualified", "Working", "Converted" }[i % 4],
                Score = 35 + (i * 7) % 60,
            }, $"LEAD-{i + 1:00}"));
            s.Opportunities.Add(Stamp(new Opportunity
            {
                Name = $"Equipment package {i + 1}",
                CustomerId = $"CUS-{i % 14 + 1:00}",
                Stage = new[] { "Qualification", "Proposal", "Negotiation", "Won", "Lost" }[i % 5],
                Value = 18000m + i * 9500m,
                Probability = 15 + (i * 9) % 80,
                CloseDate = $"2026-0{3 + i % 3}-15",
                Owner = $"Sales Rep {i % 3 + 1}",
            }, $"OPP-{i + 1:00}"));
            s.Activities.Add(Stamp(new Activity
            {
                Type = new[] { "Call", "Email", "Meeting", "Site Visit" }[i % 4],
                Subject = $"Follow up on opportunity {i + 1}",
                RelatedTo = $"OPP-{i + 1:00}",
                Owner = $"Sales Rep {i % 3 + 1}",
                DueDate = $"2026-02-{6 + i:00}",
                Status = i % 3 == 0 ? "Completed" : "Open",
            }, $"ACT-{i + 1:00}"));
        }
    }

    private static void SeedPlatform(InMemoryErpStore s)
    {
        var roleDefs = new (string Name, string Description, string[] Permissions)[]
        {
            ("Admin", "Full access", new[] { "*" }),
            ("Manager", "Approve and manage operations", new[] { "inventory.*", "production.*", "purchasing.*", "sales.*", "approvals.decide", "reports.run" }),
            ("Operator", "Shop-floor execution", new[] { "production.read", "shopfloor.write", "inventory.read" }),
            ("Quality", "Inspections, NCR and CAPA", new[] { "quality.*", "inventory.read" }),
            ("Finance", "GL, AP and AR", new[] { "finance.*", "reports.run" }),
            ("Viewer", "Read-only", new[] { "*.read" }),
        };
        for (var i = 0; i < roleDefs.Length; i++)
        {
            s.Roles.Add(Stamp(new Role
            {
                Name = roleDefs[i].Name,
                Description = roleDefs[i].Description,
                Permissions = new List<string>(roleDefs[i].Permissions),
            }, $"ROLE-{i + 1:00}"));
        }
        string[] userRoles = { "Admin", "Manager", "Operator", "Quality", "Finance", "Viewer" };
        for (var i = 0; i < 8; i++)
        {
            s.Users.Add(Stamp(new User
            {
                Name = $"Demo User {i + 1}",
                Email = $"user{i + 1}@example-apex.test",
                Role = userRoles[i % userRoles.Length],
                Status = "Active",
                LastLogin = $"2026-01-{28 + i % 3:00}T08:1{i}:00Z",
            }, $"USR-{i + 1:00}"));
        }

        var reportDefs = new (string Code, string Name, string Module)[]
        {
            ("INV-VAL", "Inventory Valuation", "Inventory"),
            ("INV-ABC", "ABC Analysis", "Inventory"),
            ("MRP-SHORT", "MRP Shortages", "Planning"),
            ("PROD-OEE", "OEE by Work Center", "Production"),
            ("QUAL-NCR", "Open NCR Aging", "Quality"),
            ("PUR-SPEND", "Spend by Supplier", "Purchasing"),
            ("SALES-BACKLOG", "Sales Order Backlog", "Sales"),
            ("FIN-TRIAL", "Trial Balance", "Finance"),
            ("FIN-APAR", "AP / AR Aging", "Finance"),
            ("HR-HEADCOUNT", "Headcount by Department", "HR"),
            ("MAINT-DUE", "Maintenance Due", "Maintenance"),
            ("CRM-PIPELINE", "CRM Pipeline", "CRM"),
        };
        for (var i = 0; i < reportDefs.Length; i++)
        {
            s.Reports.Add(Stamp(new ReportDef
            {
                Code = reportDefs[i].Code, Name = reportDefs[i].Name, Module = reportDefs[i].Module,
                Description = $"{reportDefs[i].Name} computed from live demo data.",
            }, $"RPT-{i + 1:00}"));
        }

        s.Webhooks.Add(Stamp(new Webhook { Name = "Order events (demo)", Url = "https://example.test/hooks/orders", Event = "sales-order.created", SecretConfigured = true }, "WH-01"));
        s.Webhooks.Add(Stamp(new Webhook { Name = "Inventory alerts (demo)", Url = "https://example.test/hooks/inventory", Event = "inventory.low-stock", SecretConfigured = false }, "WH-02"));

        var settings = new (string Key, string Value, string Description)[]
        {
            ("company.name", "Apex Fabrication Works", "Demo company name (fictional)"),
            ("company.currency", "USD", "Base currency"),
            ("planning.horizonDays", "90", "MRP horizon"),
            ("inventory.abc.aThresholdPercent", "70", "ABC A-class cumulative threshold"),
            ("inventory.abc.bThresholdPercent", "90", "ABC B-class cumulative threshold"),
            ("approvals.managerLimit", "10000", "Manager approval limit (USD)"),
            ("quality.spc.sigmaMultiplier", "3", "SPC control-limit sigma multiplier"),
        };
        for (var i = 0; i < settings.Length; i++)
        {
            s.Settings.Add(Stamp(new Setting { Key = settings[i].Key, Value = settings[i].Value, Description = settings[i].Description }, $"SET-{i + 1:00}"));
        }

        s.Notifications.Add(Stamp(new Notification { Title = "Low stock", Message = "6205 Ball Bearing is below reorder point.", Severity = "Warning", Link = "/inventory" }, "NTF-01"));
        s.Notifications.Add(Stamp(new Notification { Title = "Approval pending", Message = "Purchase order approval is waiting.", Severity = "Info", Link = "/approvals" }, "NTF-02"));
        s.Notifications.Add(Stamp(new Notification { Title = "Maintenance overdue", Message = "Haas VF-2 Mill preventive maintenance is overdue.", Severity = "Critical", Link = "/maintenance" }, "NTF-03"));
        s.Notifications.Add(Stamp(new Notification { Title = "Demo data", Message = "You are viewing fictional demo data for Apex Fabrication Works.", Severity = "Info", Link = "/help" }, "NTF-04"));

        for (var i = 0; i < 6; i++)
        {
            var amount = 6500m + i * 14000m;
            s.Approvals.Add(Stamp(new Approval
            {
                Type = new[] { "PurchaseOrder", "SalesDiscount", "EngineeringChange", "CapitalRequest" }[i % 4],
                Title = $"Approval request {i + 1} (demo)",
                RequestedBy = $"Demo User {i % 4 + 2}",
                Amount = amount,
                Status = i < 4 ? "Pending" : i == 4 ? "Approved" : "Rejected",
                RequiredRole = amount <= 10000m ? "Manager" : amount <= 50000m ? "Director" : "Executive",
                DecidedBy = i < 4 ? "" : "Demo User 1",
            }, $"APR-{i + 1:00}"));
        }

        s.AddAudit("system", "seed", "Database", "demo", "Seeded fictional demo data for Apex Fabrication Works.");
    }
}
