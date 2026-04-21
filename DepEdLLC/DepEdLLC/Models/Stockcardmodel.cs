namespace DepEdLLC.Models;

// Maps sa items + item_unit + po_items
public class StockCardHeader
{
    public int Id { get; set; }
    public string ItemName { get; set; } = string.Empty;  // items.itemName
    public string PoNumber { get; set; } = string.Empty;  // po_items.poNumber
    public string UnitOfMeasurement { get; set; } = string.Empty;  // item_unit.name
    public string StockNo { get; set; } = string.Empty;  // items.propertyNumber
    public decimal ReOrderPoint { get; set; }                  // configurable threshold
}

// Maps sa pr_items (receipts) + issue transactions
public class StockCardEntry
{
    public DateTime? Date { get; set; }
    public string Reference { get; set; } = string.Empty;  // po_items.poNumber or pr_items.prNumber
    public int ReceiptQty { get; set; }                  // incoming quantity
    public int IssueQty { get; set; }                  // outgoing quantity
    public string IssuedTo { get; set; } = string.Empty;  // offices.name or personnel name
    public int BalanceQty { get; set; }                  // running balance
    public decimal Price { get; set; }                  // pr_items.estimatedCost
}

// Combined view model — passed to the Razor page
public class StockCardViewModel
{
    public StockCardHeader Header { get; set; } = new();
    public List<StockCardEntry> Entries { get; set; } = new();

    // Computed: current balance is the last entry's balance
    public int CurrentBalance => Entries.LastOrDefault()?.BalanceQty ?? 0;
}

//public class StackCardDisplayDapper
//{
//    public int Id { get; set; }
//    public string StockNumber { get; set; } = string.Empty;
//    public int PoNumber { get; set; }
//    public string? PoDescription { get; set; }
//    public string? UnitName { get; set; }
//    public decimal ReOrderPoint { get; set; }
//    public decimal Balance { get; set; }
//    public bool Status { get; set; }
//}