# Czernova ERP Glossary

Manufacturing and ERP terms as used in Czernova ERP. Definitions are plain-language summaries for operators, not regulatory definitions.

| Term | Meaning |
|---|---|
| ABC classification | Ranking items by annual usage value so control effort focuses on the few items that carry most value. |
| Available stock | On-hand minus allocated and quarantined quantity; what can honestly be promised. |
| Available-to-promise (ATP) | Stock and scheduled receipts available to promise against new sales orders by date. |
| Backflush | Automatic component consumption recorded when a parent item is completed, instead of manual issue. |
| Bill of material (BOM) | The structured list of components and quantities required to make a parent item. |
| BOM revision | A controlled version of a BOM; changes create a revision rather than overwriting history. |
| CAPA | Corrective and preventive action: fixing a problem and preventing recurrence, with verification. |
| Capacity load | Scheduled work hours against available work-center hours in a period. |
| Cost rollup | Summing component costs through every BOM level to cost the finished item. |
| Cycle count | Counting a subset of locations on a rotating schedule to keep stock records accurate. |
| Downtime | Time a work center is not producing, recorded with a reason code. |
| Engineering change order (ECO) | The approved instruction that implements a change to a design, BOM, or process. |
| Engineering change request (ECR) | A proposal to change something, assessed before an ECO is issued. |
| Firm planned order | An MRP planned order a planner has locked against automatic rescheduling. |
| General ledger (GL) | The chart of accounts and journal entries that record financial transactions. |
| Gross requirements | Total demand for an item before netting against stock and scheduled receipts. |
| Idempotency key | A client-supplied key making a retried create return the original record instead of a duplicate. |
| Inspection | A recorded check of material or product against a specification, with pass or fail. |
| Journal entry | A balanced set of debit and credit lines posted to the general ledger. |
| Lead time | Elapsed time from ordering or starting to receipt or completion. |
| Lot | A traceable quantity of an item received or produced together, sharing identity and status. |
| Material requirements planning (MRP) | Netting demand against stock and supply, exploding BOMs, and proposing planned orders. |
| Net requirements | Demand remaining after stock and scheduled receipts are applied. |
| Nonconformance report (NCR) | A record that material, product, or process did not meet requirements, driving disposition. |
| On-hand stock | Physical quantity recorded at a location, before allocations are considered. |
| Overall equipment effectiveness (OEE) | Availability times performance times quality for a work center or asset. |
| Pick list | The warehouse instruction listing items, locations, lots, and quantities to pick for an order. |
| Planned order | An MRP-proposed order a planner reviews before converting to a purchase or work order. |
| Problem details | RFC 9457 standard JSON error format used by the API. |
| Purchase order (PO) | A committed order to a supplier for goods or services at agreed price and date. |
| Quarantine | Stock status blocking use pending quality disposition. |
| Quote | A priced offer to a customer with validity dates, convertible to a sales order. |
| Receiving | Recording goods arriving against a purchase order, into a location and lot. |
| Reorder point | Stock level that triggers replenishment review or a planned order. |
| Request for quotation (RFQ) | A request to suppliers to price specified goods or services. |
| Routing | The sequence of operations, work centers, and times used to make an item. |
| Safety stock | Buffer stock held against demand and lead-time variability. |
| Sales order | A confirmed customer order driving allocation, picking, shipment, and invoicing. |
| Scrap | Material or product recorded as unusable, with a reason code. |
| Shortage | A component whose net requirement cannot be covered by the need date. |
| SPC | Statistical process control: control charts distinguishing common-cause from special-cause variation. |
| Control limits | Statistically derived chart boundaries, not specification limits; confusing them causes tampering. |
| Supplier scorecard | Delivery, quality, and responsiveness measures per supplier over a period. |
| Unit of measure (UoM) | The counting unit for an item: EA, LB, FT, GAL, HR, BOX in the demo data. |
| Variance | Difference between standard or budgeted cost and actual cost. |
| Where-used | Every parent BOM that consumes a given component; essential impact analysis before change. |
| Work center | A machine, cell, or labour group where operations are performed and capacity is measured. |
| Work in progress (WIP) | Partially completed product between raw material and finished goods. |
| Work order | Authorised instruction to produce a quantity of an item by a date, via a routing. |
| Allocation | Reserving available stock for a specific order so it is not promised twice. |
| Aging (AP/AR) | Grouping payables or receivables by how long they have been outstanding. |
| Approval workflow | A recorded decision step with decider, decision, and reason before a document proceeds. |
| Audit log | Append-only record of who changed what, when, and why. |
| Backorder | Demand that cannot be fulfilled from available stock by the promised date. |
| Batch | See lot; a quantity produced or received together under one identity. |
| Bottleneck | The work center whose capacity constrains overall throughput. |
| Changeover | Time and work to switch a work center from one item or setup to another. |
| Dispatch list | Prioritised list of jobs for a work center for a shift or day. |
| Expedite | Actively chasing supply or production to protect a need date. |
| First article inspection | Full verification of the first piece from a setup before the run proceeds. |
| Goods issue | Recording stock leaving a location for production or shipment. |
| Goods receipt | Recording stock arriving into a location from purchasing or production. |
| Kanban | A pull signal authorising replenishment of a fixed quantity. |
| Master data | Slow-changing reference records: items, suppliers, customers, accounts, work centers. |
| Pegging | Linking supply (stock, PO, work order) to the demand it satisfies. |
| Plant | A physical site with its own locations, work centers, and stock; demo plants are Derry and Nashua. |
| Release (work order) | Authorising a planned work order to start, committing material and capacity. |
| Reservation | See allocation. |
| Run time | Processing time per unit at an operation, excluding setup. |
| Setup time | Time to prepare a work center for an operation, independent of quantity. |
| Standard cost | The planned unit cost used for valuation and variance analysis. |
| Tolerance | Allowed deviation in quantity, price, or measurement before a record is blocked or flagged. |
| Traceability | Following a lot forward to shipments and backward to receipts and components. |
| Yield | Good quantity produced divided by quantity started. |
