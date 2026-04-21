namespace DepEdLLC.Models;

// ── Header ───
// Sources: items + offices + item_unit + item_brand
public class PropertyCardHeader
{
    public int Id { get; set; }   // items.id
    public string EntityName { get; set; } = string.Empty;  // offices.name  (via items.assignUser → personnel.department → offices.id)
    public string PropertyPlantEquip { get; set; } = string.Empty;  // items.itemName
    public string SourceOfFund { get; set; } = string.Empty;  // no DB column yet — hardcode "National"
    public string FundCluster { get; set; } = string.Empty;  // no DB column yet — hardcode "NATIONAL"
    public string PropertyNo { get; set; } = string.Empty;  // items.propertyNumber
    public string DateAcquired { get; set; } = string.Empty;  // item_iar.receivedDate (first IAR for this item)
}

// ── Serial numbers / brand rows ──
// Source: items (one row per item under the same property group)
public class PropertyCardItem
{
    public string BrandModel { get; set; } = string.Empty;  // items.model  (brand name resolved from item_brand.name)
    public string SerialNo { get; set; } = string.Empty;  // items.serialNumber
    public string Description { get; set; } = string.Empty;  // items.itemName
    public string Details { get; set; } = string.Empty;  // item_unit.name (unit of measure)
}

// ── Ledger rows ──
// Sources: item_iar + item_invoice + item_po + item_pr + offices + personnel
public class PropertyCardEntry
{
    public string DateIssued { get; set; } = string.Empty;  // item_iar.receivedDate
    public string Reference { get; set; } = string.Empty;  // item_iar.iarNumber  (PAR/ICS — no PAR table yet, use IAR number)
    public int ReceiptQty { get; set; }                  // item_pr.quantity
    public int IssueQty { get; set; }                  // 0 for now — no issue/transfer table yet
    public string Officer { get; set; } = string.Empty;  // personnel.firstName + " " + lastName  (item_iar.receivedBy)
    public string OfficeSchool { get; set; } = string.Empty;  // offices.name  (item_pr.reqOffice → offices.id)
    public int BalanceQty { get; set; }                  // running balance — computed in service
    public decimal Amount { get; set; }                  // item_pr.cost
    public string Remarks { get; set; } = string.Empty;  // empty for now
}

// ── View model ──
public class PropertyCardViewModel
{
    public PropertyCardHeader Header { get; set; } = new();
    public List<PropertyCardItem> Items { get; set; } = new();
    public List<PropertyCardEntry> Entries { get; set; } = new();

    public int CurrentBalance => Entries.LastOrDefault()?.BalanceQty ?? 0;
    public decimal TotalAmount => Entries.Sum(e => e.Amount);
}