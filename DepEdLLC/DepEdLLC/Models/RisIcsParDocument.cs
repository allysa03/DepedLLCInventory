using System;
using System.Collections.Generic;

namespace DepEdLLC.Models;

// ── Document record shown in the RIS/ICS/PAR list page ──
public class RisIcsParDocument
{
    // Document identification
    public string DocumentId { get; set; } = "";
    public string DocumentType { get; set; } = "";  // "RIS", "ICS", or "PAR"
    public string Office { get; set; } = "";
    public int ItemCount { get; set; }
    public DateTime DateCreated { get; set; }
    public string Status { get; set; } = "Draft";  // Draft, Issued

    // Header fields
    public string Purpose { get; set; } = "";
    public string Supplier { get; set; } = "";

    // Signature: Requested By
    public string RequestingOfficer { get; set; } = "";

    // Line items — reuses RisItem from RisModels.cs
    public List<RisItem> Items { get; set; } = new();
}