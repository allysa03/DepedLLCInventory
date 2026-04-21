using System;
using System.Collections.Generic;
using System.Linq;

namespace DepEdLLC.Models;

public class PropertyTransferFormData
{
    // Auto-generated transfer slip number
    public string TransferNumber { get; set; } = "";

    // Date the transfer slip was created
    public DateTime Date { get; set; } = DateTime.Now;

    // Workflow status: Draft, Submitted, Approved, Rejected
    public string Status { get; set; } = "Draft";

    // ID of the personnel surrendering the property
    public int? FromPersonnelId { get; set; }

    // Full name of the surrendering personnel
    public string FromPersonnelName { get; set; } = "";

    // Position/designation of the surrendering personnel
    public string FromPosition { get; set; } = "";

    // Office of the surrendering personnel
    public string FromOffice { get; set; } = "";

    // ID of the personnel receiving the property
    public int? ToPersonnelId { get; set; }

    // Full name of the receiving personnel
    public string ToPersonnelName { get; set; } = "";

    // Position/designation of the receiving personnel
    public string ToPosition { get; set; } = "";

    // Office of the receiving personnel
    public string ToOffice { get; set; } = "";

    // Physical location of the receiving office
    public string ToLocation { get; set; } = "";

    // Reason for the transfer (e.g., Resignation, Retirement, Reassignment)
    public string Reason { get; set; } = "";

    // Additional notes or remarks about the transfer
    public string Remarks { get; set; } = "";

    // Date the transfer takes effect
    public DateTime EffectiveDate { get; set; } = DateTime.Now;

    // Date the receiving personnel acknowledged receipt
    public DateTime DateReceived { get; set; } = DateTime.Now;

    // Full name of the approving authority
    public string ApprovedBy { get; set; } = "";

    // Designation of the approving authority
    public string ApprovedByDesignation { get; set; } = "";

    // Office of the approving authority
    public string ApprovedByOffice { get; set; } = "";

    // Date the transfer was approved
    public DateTime? ApprovedDate { get; set; }

    // Reason provided when a transfer is rejected
    public string RejectionReason { get; set; } = "";

    // List of property items included in this transfer
    public List<PropertyTransferItem> Items { get; set; } = new();

    // Computed sum of all item total costs in the transfer
    public decimal GrandTotal => Items.Sum(i => i.TotalCost);
}

public class PropertyTransferItem
{
    // Unique identifier for the inventory item
    public int ItemId { get; set; }

    // Document classification type: ICS or PAR
    public string DocumentType { get; set; } = "";

    // Official property number assigned to the item
    public string PropertyNumber { get; set; } = "";

    // Manufacturer serial number of the item
    public string SerialNumber { get; set; } = "";

    // Common name of the property item
    public string ItemName { get; set; } = "";

    // Detailed description or specifications of the item
    public string Description { get; set; } = "";

    // Unit of measurement (e.g., Unit, Set, Piece)
    public string Unit { get; set; } = "Unit";

    // Number of units being transferred
    public int Quantity { get; set; } = 1;

    // Acquisition cost per unit
    public decimal UnitCost { get; set; } = 0;

    // Physical condition of the item: Good, Fair, Poor, For Disposal
    public string Condition { get; set; } = "Good";

    // Computed total cost for this line item (Quantity × UnitCost)
    public decimal TotalCost => Quantity * UnitCost;
}

public class PersonnelLookupItem
{
    // Database primary key for the personnel record
    public int Id { get; set; }

    // Government-assigned employee ID number
    public string EmployeeId { get; set; } = "";

    // Complete name of the employee
    public string FullName { get; set; } = "";

    // Job title or position of the employee
    public string Position { get; set; } = "";

    // Office or unit assignment of the employee
    public string Office { get; set; } = "";

    // Employment status: Active, Resigned, Retired
    public string Status { get; set; } = "Active";

    // Tracks whether this personnel is checked in the picker UI
    public bool IsSelected { get; set; } = false;
}

public class PropertyPickerItem
{
    // Unique identifier of the inventory item
    public int ItemId { get; set; }

    // Official property number of the item
    public string PropertyNumber { get; set; } = "";

    // Manufacturer serial number of the item
    public string SerialNumber { get; set; } = "";

    // Display name of the property item
    public string ItemName { get; set; } = "";

    // Additional specifications or description
    public string Description { get; set; } = "";

    // Unit of measurement for the item
    public string Unit { get; set; } = "Unit";

    // Acquisition or book value of the item
    public decimal UnitCost { get; set; } = 0;

    // Document classification: ICS (low-value) or PAR (high-value)
    public string Classification { get; set; } = "";

    // Availability status of the item
    public string Status { get; set; } = "Active";

    // Tracks whether this item is checked in the picker UI
    public bool IsSelected { get; set; } = false;
}

public class PropertyTransferRecord
{
    // Database primary key for the transfer record
    public int Id { get; set; }

    // Unique reference number for the transfer slip
    public string TransferNumber { get; set; } = "";

    // Name of the employee surrendering the property
    public string EmployeeName { get; set; } = "";

    // Job title of the surrendering employee
    public string Position { get; set; } = "";

    // Office where the property was previously assigned
    public string FromOffice { get; set; } = "";

    // Office where the property is being transferred to
    public string ToOffice { get; set; } = "";

    // Reason for initiating the transfer
    public string Reason { get; set; } = "";

    // Date the transfer officially takes effect
    public DateTime EffectiveDate { get; set; } = DateTime.Now;

    // Date the transfer record was created in the system
    public DateTime DateCreated { get; set; } = DateTime.Now;

    // Current workflow status of the transfer record
    public string Status { get; set; } = "Draft";

    // Name of the official who approved the transfer
    public string ApprovedBy { get; set; } = "";

    // Additional notes attached to the transfer record
    public string Remarks { get; set; } = "";

    // Collection of property items included in this transfer
    public List<PropertyTransferItem> Items { get; set; } = new();
}

public class PropertyTransferPdfData
{
    // Division name printed in the PDF header
    public string Division { get; set; } = "DIVISION OF LAPU-LAPU CITY";

    // Transfer slip number printed on the PDF
    public string TransferNumber { get; set; } = "";

    // Reason for transfer printed on the PDF
    public string Reason { get; set; } = "";

    // Remarks or notes printed on the PDF
    public string Remarks { get; set; } = "";

    // Date the transfer slip was issued
    public DateTime Date { get; set; } = DateTime.Now;

    // Effective date of the transfer printed on the PDF
    public DateTime EffectiveDate { get; set; } = DateTime.Now;

    // Full name of the surrendering personnel in the PDF
    public string FromName { get; set; } = "";

    // Position of the surrendering personnel in the PDF
    public string FromPosition { get; set; } = "";

    // Office of the surrendering personnel in the PDF
    public string FromOffice { get; set; } = "";

    // Full name of the receiving personnel in the PDF
    public string ToName { get; set; } = "";

    // Position of the receiving personnel in the PDF
    public string ToPosition { get; set; } = "";

    // Office of the receiving personnel in the PDF
    public string ToOffice { get; set; } = "";

    // Name of the approving official printed in the signature block
    public string ApprovedBy { get; set; } = "";

    // Designation of the approving official in the signature block
    public string ApprovedByDesignation { get; set; } = "Schools Division Superintendent";

    // Office of the approving official in the signature block
    public string ApprovedByOffice { get; set; } = "Division Office";

    // List of property items to be printed in the PDF table
    public List<PropertyTransferItem> Items { get; set; } = new();
}