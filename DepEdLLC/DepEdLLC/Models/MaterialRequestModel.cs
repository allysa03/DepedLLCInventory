using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace DepEdLLC.Models
{
    // ── DB table that stores each MRF item row ──────────────────
    [Table("item_mrf")]
    public class MaterialRequestForm
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("mrfNumber")]
        public string MRFNumber { get; set; } = string.Empty;

        [Column("dept")]
        public string Department { get; set; } = "DepEd Division of Lapu-Lapu City";

        [Column("reqOffice")]
        public int Section { get; set; }

        [Column("saiNumber")]
        public string SAINumber { get; set; } = string.Empty;

        [Column("alobsNumber")]
        public string ALOBSNumber { get; set; } = string.Empty;

        [Column("purpose")]
        public string Purpose { get; set; } = string.Empty;

        [Column("itemTitle")]
        public string ItemTitle { get; set; } = string.Empty;

        [Column("description")]
        public string Description { get; set; } = string.Empty;

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("unit")]
        public int Unit { get; set; }

        [Column("estUnitCost")]
        public double EstUnitCost { get; set; }

        [Column("stockNumber")]
        public string StockNumber { get; set; } = string.Empty;

        // EstCost = Quantity * EstUnitCost (stored or computed)
        [Column("estCost")]
        public double EstCost { get; set; }

        [Column("requestedById")]
        public int RequestedById { get; set; }

        [Column("requestedByName")]
        public int RequestedByName { get; set; }

        [Column("requestedByDesignation")]
        public int RequestedByDesignation { get; set; }

        [Column("status")]
        public string Status { get; set; } = "Pending";

        [Column("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // ── Flat list-view row (one row per MRF group) ──────────────
    [Keyless]
    public class MrfListView
    {
        public int Id { get; set; }                  // MIN(id) of the group
        public string MRFNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Section { get; set; }
        public string SAINumber { get; set; } = string.Empty;
        public string ALOBSNumber { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int ItemCount { get; set; }
        public double TotalAmount { get; set; }
        public int RequestedById { get; set; }
        public int RequestedByName { get; set; }
        public int RequestedByDesignation { get; set; }
    }

    // ── Single item row (used when loading items for a given MRF) ─
    [Keyless]
    public class MrfItem
    {
        public int Id { get; set; }
        public string MRFNumber { get; set; } = string.Empty;
        public string ItemTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int Unit { get; set; }
        public double EstUnitCost { get; set; }
        public string StockNumber { get; set; } = string.Empty;
        public double EstCost { get; set; }  // auto = Qty * EstUnitCost
        public double EstimatedCost => EstUnitCost; // alias used by PurchaseRequest auto-fill
    }

    // ── One editable row inside the Create-MRF form ─────────────
    public class NewMrfItem
    {
        public string ItemTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public int Unit { get; set; } = 1;
        public double EstUnitCost { get; set; } = 0;
        public string StockNumber { get; set; } = string.Empty;
        public double EstCost => Quantity * EstUnitCost;   // auto-calculated, read-only
    }

    // ── Header shared across all items in the Create-MRF form ───
    public class NewMrfForm
    {
        public string Department { get; set; } = "DepEd Division of Lapu-Lapu City";
        public int Section { get; set; }
        public string SAINumber { get; set; } = string.Empty;
        public string ALOBSNumber { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public List<NewMrfItem> Items { get; set; } = new() { new NewMrfItem() };
    }

    public class UnitDropdownDapper
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
