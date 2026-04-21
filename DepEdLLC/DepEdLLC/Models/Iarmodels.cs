namespace DepEdLLC.Models
{
    // Maps to: tbl_iar (iar_items jsonb contains List<IARItemData>)
    public class IARRecord
    {
        public int Id { get; set; }                                         // tbl_iar.iar_id
        public string IARNumber { get; set; } = string.Empty;              // generated (not in DB yet)
        public string PONumber { get; set; } = string.Empty;               // via tbl_po → tbl_iar.iar_po
        public string PRNumber { get; set; } = string.Empty;               // via tbl_po.po_prID → tbl_pr.pr_number
        public string? ORNumber { get; set; }                              // not in DB — stored in jsonb/generated
        public string? ARNumber { get; set; }                              // not in DB — stored in jsonb/generated
        public string SupplierName { get; set; } = string.Empty;           // via tbl_po.po_supplier → tbl_suppliers.supplier_name
        public DateTime DateIssued { get; set; }                           // tbl_iar.iar_signOffDate
        public int ItemsCount { get; set; }                                // count from tbl_iar.iar_items jsonb
        public decimal TotalAmount { get; set; }                           // computed from iar_items jsonb
        public string AcceptanceStatus { get; set; } = "Complete";         // drives Status — "Complete" or "Partial"
        public string Status => AcceptanceStatus;                           // Status mirrors AcceptanceStatus
        public string? Inspector { get; set; }                             // legacy single inspector fallback
        public List<string> Inspectors { get; set; } = new();             // tbl_iar.iar_inspector1/2/3 → tbl_personnels
        public List<string> InspectorRoles { get; set; } = new();         // roles for each inspector
        public string? Receiver { get; set; }                              // tbl_iar.iar_signOffOfficer → tbl_personnels
        public string ReceiverRole { get; set; } = string.Empty;          // role of the sign-off officer
        public string? RequisitioningOfficer { get; set; }                 // via tbl_po → tbl_personnels → tbl_offices
        public DateTime? InspectionDate { get; set; }                      // tbl_iar.iar_inspectionDate
        public List<IARItemData> Items { get; set; } = new();             // deserialized from tbl_iar.iar_items (jsonb)
    }

    // Maps to: tbl_po (po_items jsonb contains List<POItemData>)
    public class POData
    {
        public int Id { get; set; }                                        // tbl_po.po_id
        public string PONumber { get; set; } = string.Empty;              // generated/stored in jsonb
        public string PRNumber { get; set; } = string.Empty;              // tbl_pr.pr_number via tbl_po.po_prID
        public string SupplierName { get; set; } = string.Empty;          // tbl_suppliers.supplier_name via tbl_po.po_supplier
        public string Office { get; set; } = string.Empty;                // tbl_offices.office_name via tbl_personnels
        public decimal TotalAmount { get; set; }                           // computed from tbl_po.po_items jsonb
        public DateTime PODate { get; set; }                               // tbl_po.po_requestor_date
        public string Status { get; set; } = string.Empty;                // derived: po_isApproved / po_isRejected
        public List<POItemData> Items { get; set; } = new();              // deserialized from tbl_po.po_items (jsonb)
    }

    // Stored inside tbl_po.po_items (jsonb)
    public class POItemData
    {
        public string ItemName { get; set; } = string.Empty;              // tbl_items.item_name
        public string Description { get; set; } = string.Empty;           // tbl_items.item_description
        public int Quantity { get; set; }                                  // jsonb field
        public string Unit { get; set; } = string.Empty;                  // tbl_units.unit_name
        public decimal UnitCost { get; set; }                              // jsonb field
        public string Classification { get; set; } = string.Empty;        // tbl_types.type_name via tbl_items.item_type
        public string Category { get; set; } = string.Empty;              // jsonb field
    }

    // Stored inside tbl_iar.iar_items (jsonb) and tbl_items.item_data (jsonb)
    public class IARItemData
    {
        public string ItemName { get; set; } = string.Empty;              // tbl_items.item_name
        public string OriginalItemName { get; set; } = string.Empty;      // tracks pre-expansion name
        public string Description { get; set; } = string.Empty;           // tbl_items.item_description
        public int Quantity { get; set; }                                  // jsonb field
        public string Unit { get; set; } = string.Empty;                  // tbl_units.unit_name
        public decimal UnitCost { get; set; }                              // jsonb field
        public string Classification { get; set; } = string.Empty;        // tbl_types.type_name via item_type FK
        public string Category { get; set; } = string.Empty;              // jsonb field
        public string SerialNumber { get; set; } = string.Empty;          // tbl_transactions.transaction_itemSerial
        public string PropertyNumber { get; set; } = string.Empty;        // tbl_items.item_data jsonb
        public string StockCardNumber { get; set; } = string.Empty;       // tbl_stock_cards.stock_number
        public string ICSNumber { get; set; } = string.Empty;             // tbl_property_cards.propCard_number
    }

    // Used for PDF bulk grouping — not a DB table, computed in-memory
    public class BulkItemData
    {
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal UnitCost { get; set; }
        public int TotalQty { get; set; }
        public string Classification { get; set; } = string.Empty;
        public string PropertyNumbers { get; set; } = string.Empty;
        public string ICSNumber { get; set; } = string.Empty;
    }
}