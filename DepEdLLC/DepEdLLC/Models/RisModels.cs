using System;
using System.Collections.Generic;

namespace DepEdLLC.Models;

public class RisFormData
{
    public string RisNumber { get; set; } = $"RIS-{DateTime.Now.Year}-{DateTime.Now:MMdd}-001";
    public DateTime Date { get; set; } = DateTime.Now;

    // Requesting office info
    public string Office { get; set; } = "";
    public string RequestingOfficer { get; set; } = "";
    public string Position { get; set; } = "";
    public string Purpose { get; set; } = "";

    // Dates
    public DateTime DateRequested { get; set; } = DateTime.Now;
    public DateTime DateRequired { get; set; } = DateTime.Now.AddDays(7);

    public string ResponsibilityCenterCode { get; set; } = "";

    // Acquisition details
    public string SourceOfFund { get; set; } = "";
    public string Supplier { get; set; } = "";

    // Line items
    public List<RisItem> Items { get; set; } = new();

    // Signature: Issued By — Supply Officer
    public string AccountableOfficer { get; set; } = "";
    public DateTime DateAssigned { get; set; } = DateTime.Now;
    public string IssuedByDesignation { get; set; } = "";
    public string IssuedByOffice { get; set; } = "";

    // Signature: Received By — End-user / Focal Person
    public string Custodian { get; set; } = "";
    public string CustodianDesignation { get; set; } = "";
    public DateTime CustodianDate { get; set; } = DateTime.Now;
    public string Location { get; set; } = "";

    // Signature: Approved By
    public string ApprovedBy { get; set; } = "";
    public string ApprovedByDesignation { get; set; } = "";
    public string ApprovedByOffice { get; set; } = "";
}

// ── Single RIS line item ──
public class RisItem
{
    public string ItemName { get; set; } = "";
    public string Description { get; set; } = "";
    public string Unit { get; set; } = "Piece";
    public int QuantityRequired { get; set; } = 1;
    public int QuantityIssued { get; set; } = 0;
    public string StockNo { get; set; } = "";
    public decimal UnitCost { get; set; } = 0;

    public decimal TotalCost => QuantityIssued * UnitCost;
}

// ── Inventory picker item (used in Add from Inventory modal) ──
public class InventoryPickerItem
{
    public int Id { get; set; }
    public string StockNo { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string Description { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public string Unit { get; set; } = "Piece";
    public decimal UnitCost { get; set; }
    public int AvailableCount { get; set; } = 0;
    public string Status { get; set; } = "Available";
    public bool IsSelected { get; set; } = false;
}

// ── RIS PDF generation models ──
public class RisData
{
    public string Division { get; set; } = "DIVISION OF LAPU-LAPU CITY";
    public string Office { get; set; } = "";
    public string RisNo { get; set; } = "";
    public string ResponsibilityCenterCode { get; set; } = "";
    public string FundCluster { get; set; } = "";

    public string Purpose { get; set; } = "";
    public string Supplier { get; set; } = "";

    // Signature: Requested By
    public string RequestingOfficer { get; set; } = "";
    public string RequestingOfficerDesignation { get; set; } = "";
    public string RequestingOfficerOffice { get; set; } = "";
    public DateTime DateRequested { get; set; } = DateTime.Now;

    // Signature: Approved By
    public string ApprovedBy { get; set; } = "";
    public string ApprovedByDesignation { get; set; } = "";
    public string ApprovedByOffice { get; set; } = "";

    // Signature: Issued By
    public string IssuedBy { get; set; } = "";
    public string IssuedByDesignation { get; set; } = "";
    public string IssuedByOffice { get; set; } = "";

    // Signature: Received By
    public string ReceivedBy { get; set; } = "";
    public string ReceivedByDesignation { get; set; } = "";
    public string ReceivedByOffice { get; set; } = "";

    public List<RisPdfItem> Items { get; set; } = new();
}

public class RisPdfItem
{
    public string StockNo { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Description { get; set; } = "";
    public int RequisitionQty { get; set; }
    public bool StockAvailableYes { get; set; } = true;
    public bool StockAvailableNo { get; set; } = false;
    public int IssueQty { get; set; }
    public string Remarks { get; set; } = "";
    public decimal UnitCost { get; set; }

    public decimal TotalCost => IssueQty > 0 ? IssueQty * UnitCost : RequisitionQty * UnitCost;
}