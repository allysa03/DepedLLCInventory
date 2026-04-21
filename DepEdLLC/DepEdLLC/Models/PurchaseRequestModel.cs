using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace DepEdLLC.Models
{
    [Table("item_pr")]
    public class PurchaseRequest
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("prNumber")]
        public string PRNumber { get; set; }
        [Column("mrfNumber")]
        public string? MRFNumber { get; set; }
        [Column("saiNumber")]
        public string SAINumber { get; set; }
        [Column("alobsNumber")]
        public string ALOBSNumber { get; set; }
        [Column("dept")]
        public string Department { get; set; }
        [Column("reqOffice")]
        public int Section { get; set; }
        [Column("createdAt")]
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        [Column("purpose")]
        public string Purpose { get; set; } = string.Empty;
        [Column("createdByname")]
        public int RequestedByName { get; set; }
        [Column("createdBy")]
        public int RequestedById { get; set; }
        [Column("createdByOffice")]
        public int RequestedByDesignation { get; set; }
        [Column("approveByname")]
        public int ApprovedByName { get; set; }
        [Column("approveBy")]
        public int ApprovedById { get; set; }
        [Column("approveByOffice")]
        public int ApprovedByDesignation { get; set; }
        [Column("signedOffBy")]
        public int FundsAvailable { get; set; }
        [Column("status")]
        public string Status { get; set; } = string.Empty;
        [Column("quantity")]
        public int Quantity { get; set; }
        [Column("unit")]
        public int Unit { get; set; }
        [Column("description")]
        public string Description { get; set; }
        [Column("cost")]
        public double Cost { get; set; }
    }

    [Keyless]
    public class PurchaseRequestListView
    {
        public int Id { get; set; }
        public string PRNumber { get; set; } = string.Empty;
        public string MRFNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ItemCount { get; set; }
        public double TotalAmount { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public string SAINumber { get; set; } = string.Empty;
        public string ALOBSNumber { get; set; } = string.Empty;
        public int Section { get; set; }
        public int RequestedByName { get; set; }
        public int RequestedById { get; set; }
        public int RequestedByDesignation { get; set; }
        public int ApprovedByName { get; set; }
        public int ApprovedById { get; set; }
        public int ApprovedByDesignation { get; set; }
        public int FundsAvailable { get; set; }
    }

    [Keyless]
    public class PurchaseRequestItem
    {
        public int Id { get; set; }
        public string PRNumber { get; set; } = "";
        public int Quantity { get; set; }
        public string Description { get; set; } = "";
        public int Unit { get; set; }
        public double Cost { get; set; }
        public string stocknumber { get; set; } = "";
        public string Purpose { get; set; } = string.Empty;
        public string SAINumber { get; set; } = string.Empty;
        public string ALOBSNumber { get; set; } = string.Empty;
        public int Section { get; set; }
        public int RequestedByName { get; set; }
        public int RequestedById { get; set; }
        public int RequestedByDesignation { get; set; }
        public int ApprovedByName { get; set; }
        public int ApprovedById { get; set; }
        public int ApprovedByDesignation { get; set; }
        public int FundsAvailable { get; set; }
    }

    // One row in the Create PR form — each row becomes one item_pr insert.
    public class NewPrItem
    {
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public int Unit { get; set; } = 1;
        public double Cost { get; set; } = 0;
        public string StockNumber { get; set; } = string.Empty;
    }

    // Header data shared across all items in the Create PR form.
    public class NewPrForm
    {
        public string? MRFNumber { get; set; }          // null = direct PR
        public string Department { get; set; } = "DepEd Division of Lapu-Lapu City";
        public int Section { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public string SAINumber { get; set; } = string.Empty;
        public string ALOBSNumber { get; set; } = string.Empty;
        public int ApprovedById { get; set; }
        public int SignedOffBy { get; set; }
        public List<NewPrItem> Items { get; set; } = new() { new NewPrItem() };
    }

    //[Table("purchase_request_items")]
    //public class PurchaseRequestItem
    //{
    //    [Column("id")]
    //    public int Id { get; set; }

    //    [Column("purchase_request_id")]
    //    public int PurchaseRequestId { get; set; }

    //    [Column("quantity")]
    //    public decimal Quantity { get; set; }

    //    [Column("unit_of_issue")]
    //    public string UnitOfIssue { get; set; } = string.Empty;

    //    [Column("item_description")]
    //    public string ItemDescription { get; set; } = string.Empty;

    //    [Column("stock_number")]
    //    public string StockNumber { get; set; } = string.Empty;



    // ViewModel for display
    //public class PurchaseRequestViewModel
    //{
    //    public int Id { get; set; }
    //    public string PRNumber { get; set; } = string.Empty;
    //    public string Department { get; set; } = string.Empty;
    //    public DateTime DateCreated { get; set; }
    //    public string Status { get; set; } = string.Empty;
    //    public decimal TotalAmount { get; set; }
    //    public int ItemCount { get; set; }
    //}

    //// ViewModel for display
    //public class PurchaseRequestViewModel
    //{
    //    public int Id { get; set; }
    //    public string PRNumber { get; set; } = string.Empty;
    //    public string Department { get; set; } = string.Empty;
    //    public DateTime DateCreated { get; set; }
    //    public string Status { get; set; } = string.Empty;
    //    public decimal TotalAmount { get; set; }
    //    public int ItemCount { get; set; }
    //}

    //[Table("item_pr")]
    //public class itemPr
    //{
    //    public int Id { get; set; }
    //    public int prNumber { get; set; }
    //    public int createdBy { get; set; }
    //    public int approvedBy { get; set; }
    //    public int signedBy { get; set; }
    //    public int reqOffice { get; set; }
    //    public int quantity { get; set; }
    //    public int unit { get; set; }
    //    public string description { get; set; }
    //    public double cost { get; set; }
    //    public string purpose { get; set; } = string.Empty;
    //    public string saiNumber { get; set; } = string.Empty;
    //    public string alobsNumber { get; set; } = string.Empty;
    //}

    //--------------------------------------
    //FOR RFQ SUPPLIER
    //--------------------------------------
    public class RfqSupplier
    {
        public string CompanyName { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
    //--------------------------------------
    //FOR RFQ PDF
    //--------------------------------------
    public class RfqPdfData
    {
        //public string RfqNumber { get; set; } = string.Empty;
        public string PRNumber { get; set; } = string.Empty;
        public DateTime RfqDate { get; set; } = DateTime.Today;
        public DateTime Deadline { get; set; } = DateTime.Today.AddDays(7);

        public List<RfqSupplier> Suppliers { get; set; } = new();
        public List<PurchaseRequestItem> Items { get; set; } = new();
    }

}