using System;
using System.Collections.Generic;

namespace DepEdLLC.Models;


public class ParFormData
{
    // Document info
    public string ParNumber { get; set; } = $"PAR-{DateTime.Now.Year}-0001";
    public DateTime Date { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Draft";   // Draft | Submitted | Approved | Rejected

    // Accountable person
    public string AccountablePerson { get; set; } = "";
    public string Position { get; set; } = "";
    public string Office { get; set; } = "";
    public string Location { get; set; } = "";

    // Dates
    public DateTime DateIssued { get; set; } = DateTime.Now;
    public DateTime DateReceived { get; set; } = DateTime.Now;
    public DateTime DateAcquired { get; set; } = DateTime.Now;

    // Acquisition details
    public string FundSource { get; set; } = "";
    public string FundCluster { get; set; } = "";
    public string? Supplier { get; set; }
    public string Purpose { get; set; } = "";

    // Items list
    public List<ParItem> Items { get; set; } = new();

    // Signatories
    public string? ApprovedBy { get; set; }
    public string ApprovedByDesignation { get; set; } = "";
    public string ApprovedByOffice { get; set; } = "";
    public DateTime? ApprovedDate { get; set; }
    public string? RejectionReason { get; set; }
}


// ── PAR ITEM ───
public class ParItem
{
    public string Description { get; set; } = "";
    public string Specs { get; set; } = "";   // Specifications / brand / model details
    public string Model { get; set; } = "";
    public string Unit { get; set; } = "Unit";
    public int Quantity { get; set; } = 1;
    public string ParNumber { get; set; } = "";   // PAR / Property No. (auto-generated if blank)
    public string SerialNumber { get; set; } = "";
    public decimal UnitCost { get; set; } = 0;

    // Computed — not stored, just for display
    public decimal TotalCost => Quantity * UnitCost;
}


// ──  INVENTORY PICKER ITEM ──
public class ParInventoryPickerItem
{
    public int Id { get; set; }
    public string PropertyNumber { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string Description { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public decimal UnitCost { get; set; }
    public string Status { get; set; } = "Available";   // Available | Out of Stock
    public bool IsSelected { get; set; } = false;          // Checkbox state in picker
}


// ── PDF DATA ───
public class ParData
{
    // Header meta
    public string Division { get; set; } = "DIVISION OF LAPU-LAPU CITY";
    public string ParNo { get; set; } = "";
    public string Office { get; set; } = "";
    public string Location { get; set; } = "";
    public string FundCluster { get; set; } = "";
    public string FundSource { get; set; } = "";
    public string? Supplier { get; set; }
    public DateTime DateIssued { get; set; } = DateTime.Now;

    // Received By 
    public string ReceivedBy { get; set; } = "";
    public string ReceivedByDesignation { get; set; } = "";
    public string ReceivedByOffice { get; set; } = "";

    // Approved By — typed in the Signatories card
    public string ApprovedBy { get; set; } = "";
    public string ApprovedByDesignation { get; set; } = "Schools Division Superintendent";
    public string ApprovedByOffice { get; set; } = "Division Office";

    public List<ParPdfItem> Items { get; set; } = new();
}


// ── PDF ITEM ──
public class ParPdfItem
{
    public string ParNo { get; set; } = "";
    public int Quantity { get; set; }
    public string Unit { get; set; } = "";
    public decimal UnitCost { get; set; }
    public string ItemName { get; set; } = "";
    public string Description { get; set; } = "";
    public string Model { get; set; } = "";
    public string SerialNo { get; set; } = "";
    public string DateAcquired { get; set; } = "";

    // Computed — used in PDF grand total calculation
    public decimal TotalCost => Quantity * UnitCost;
}