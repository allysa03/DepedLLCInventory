using System;
using System.Collections.Generic;

namespace DepEdLLC.Models;

public class IcsFormData
{
    public string IcsNumber { get; set; } = $"ICS-{DateTime.Now.Year}-{DateTime.Now:MMdd}-001";

    public DateTime Date { get; set; } = DateTime.Now;

    public string Status { get; set; } = "Draft";


    public int? CustodianId { get; set; }

    public string CustodianName { get; set; } = "";

    public string Position { get; set; } = "";

    public int? OfficeId { get; set; }

    public string Office { get; set; } = "";

    public string Location { get; set; } = "";


    public DateTime DateIssued { get; set; } = DateTime.Now;

    public DateTime DateReceived { get; set; } = DateTime.Now;


    public string FundSource { get; set; } = "";

    public string FundCluster { get; set; } = "";

    public string Classification { get; set; } = "Semi-Expendable";

    public int EstimatedUsefulLife { get; set; } = 5;


    public string? Supplier { get; set; }

    // The list of semi-expendable property items on this slip
    public List<IcsItem> Items { get; set; } = new();

    // Workflow
    public string? ApprovedBy { get; set; }
    public string ApprovedByDesignation { get; set; } = "";
    public string ApprovedByOffice { get; set; } = "";
    public DateTime? ApprovedDate { get; set; }
    public string? RejectionReason { get; set; }

    // Sum of all item TotalCost values; no setter — always derived
    public decimal GrandTotal => Items.Sum(i => i.TotalCost);
}

// ── One property row on the ICS form ──
public class IcsItem
{
    public int? ItemId { get; set; }
    public string IcsNumber { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public string Description { get; set; } = "";
    public string Model { get; set; } = "";
    public string Specs { get; set; } = "";
    public string Unit { get; set; } = "Unit";
    public int Quantity { get; set; } = 1;
    public decimal UnitCost { get; set; } = 0;
    public decimal TotalCost => Quantity * UnitCost;
    public string PropertyNumber { get; set; } = "";
}

public class IcsData
{
    // Division name printed in the header meta row
    public string Division { get; set; } = "DIVISION OF LAPU-LAPU CITY";

    public string IcsNo { get; set; } = "";

    public string Office { get; set; } = "";

    public string Location { get; set; } = "";

    public string FundCluster { get; set; } = "";

    public string FundSource { get; set; } = "";

    public string? Supplier { get; set; }

    public int EstimatedUsefulLife { get; set; } = 5;

    public DateTime DateIssued { get; set; } = DateTime.Now;


    public string ReceivedBy { get; set; } = "";

    public string ReceivedByDesignation { get; set; } = "";

    public string ReceivedByOffice { get; set; } = "";


    //public string IssuedBy { get; set; } = "";

    //public string IssuedByDesignation { get; set; } = "AO IV - SUPPLY";

    //public string IssuedByOffice { get; set; } = "Division Office";


    public string ApprovedBy { get; set; } = "";

    public string ApprovedByDesignation { get; set; } = "Schools Division Superintendent";

    public string ApprovedByOffice { get; set; } = "Division Office";


    public List<IcsPdfItem> Items { get; set; } = new();
}

// ── row for rendered inside the PDF items table ──
public class IcsPdfItem
{
    public string IcsNo { get; set; } = "";
    public int Quantity { get; set; }
    public string Unit { get; set; } = "";
    public decimal UnitCost { get; set; }
    public string ItemName { get; set; } = "";
    public string Model { get; set; } = "";
    public string SerialNo { get; set; } = "";
    public string Description { get; set; } = "";
    public string InventoryItemNo { get; set; } = "";
    public string EstimatedUsefulLife { get; set; } = "";
    public decimal TotalCost => Quantity * UnitCost;
}

// ── Row for "Add from Inventory" picker modal ──
public class IcsInventoryPickerItem
{
    public int Id { get; set; }
    public string PropertyNumber { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string Model { get; set; } = "";
    public string Description { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public decimal UnitCost { get; set; }
    public string Status { get; set; } = "Available";
    public bool IsSelected { get; set; } = false;
}