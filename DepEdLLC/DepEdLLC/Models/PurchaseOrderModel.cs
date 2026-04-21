using System.ComponentModel.DataAnnotations.Schema;

namespace DepEdLLC.Models
{
    [Table("purchase_orders")]
    public class PurchaseOrder
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("po_number")]
        public int PONumber { get; set; }

        [Column("purchase_request_id")]
        public int PurchaseRequestId { get; set; }

        [Column("pr_number")]
        public int PRNumber { get; set; }

        [Column("end_user")]
        public string EndUser { get; set; } = string.Empty;

        [Column("date_created")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [Column("mode_of_procurement")]
        public string ModeOfProcurement { get; set; } = "Direct Acquisition";

        [Column("supplier_name")]
        public string SupplierName { get; set; } = string.Empty;

        [Column("supplier_address")]
        public string SupplierAddress { get; set; } = string.Empty;

        [Column("supplier_tin")]
        public string SupplierTIN { get; set; } = string.Empty;

        [Column("place_of_delivery")]
        public string PlaceOfDelivery { get; set; } = "Division Office";

        [Column("date_of_delivery")]
        public string DateOfDelivery { get; set; } = string.Empty;

        [Column("delivery_term")]
        public string DeliveryTerm { get; set; } = string.Empty;

        [Column("payment_term")]
        public string PaymentTerm { get; set; } = string.Empty;

        [Column("invoice_number")]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Column("invoice_date")]
        public DateTime? InvoiceDate { get; set; }

        [Column("delivery_date")]
        public DateTime? DeliveryDate { get; set; }

        [Column("total_amount")]
        public decimal TotalAmount { get; set; }

        [Column("total_amount_words")]
        public string TotalAmountWords { get; set; } = string.Empty;

        [Column("conforme_name")]
        public string ConformeName { get; set; } = string.Empty;

        [Column("conforme_signature")]
        public string CorformeSignature { get; set; } = string.Empty;

        [Column("conforme_date")]
        public DateTime? ConformeDate { get; set; }

        [Column("funds_available_name")]
        public string FundsAvailableName { get; set; } = string.Empty;

        [Column("funds_available_designation")]
        public string FundsAvailableDesignation { get; set; } = string.Empty;

        [Column("alobs_number")]
        public string ALOBSNumber { get; set; } = string.Empty;

        [Column("amount_alobs")]
        public decimal AmountALOBS { get; set; }

        [Column("status")]
        public string Status { get; set; } = "For Processing";

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public PurchaseRequest? PurchaseRequest { get; set; }
        public List<PurchaseOrderItem> Items { get; set; } = new();
    }

    [Table("purchase_order_items")]
    public class PurchaseOrderItem
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("purchase_order_id")]
        public int PurchaseOrderId { get; set; }

        [Column("item_number")]
        public int ItemNumber { get; set; }

        [Column("unit")]
        public string Unit { get; set; } = string.Empty;

        [Column("description")]
        public string Description { get; set; } = string.Empty;

        [Column("quantity")]
        public decimal Quantity { get; set; }

        [Column("unit_cost")]
        public decimal UnitCost { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        // Navigation property
        public PurchaseOrder? PurchaseOrder { get; set; }
    }

    // ViewModel for display
    public class PurchaseOrderViewModel
    {
        public int Id { get; set; }
        public int PONumber { get; set; }
        public int PRNumber { get; set; }
        public string EndUser { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public int ItemCount { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime? DeliveryDate { get; set; }
    }
}