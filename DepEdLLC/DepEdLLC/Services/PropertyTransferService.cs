using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Colors = QuestPDF.Helpers.Colors;
using DepEdLLC.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DepEdLLC.Services;

public class PropertyTransferService
{

    //Returns all personnel records
    public Task<List<PersonnelLookupItem>> GetAllPersonnelAsync()
    {
        return Task.FromResult(new List<PersonnelLookupItem>
        {
            new() { Id=1, EmployeeId="4178473", FullName="OMAR PARADELA CUIZON",   Position="Administrative Officer III", Office="ICT Unit",           Status="Active"   },
            new() { Id=2, EmployeeId="6095580", FullName="ALBERT PARPAN ARELLANO", Position="Teacher III",               Office="Division Office",     Status="Active"   },
            new() { Id=3, EmployeeId="4715038", FullName="ADELA PARSOMALA BECHER", Position="Accountant II",             Office="Accounting Division", Status="Active"   },
            new() { Id=4, EmployeeId="1234567", FullName="JUAN DELA CRUZ SANTOS",  Position="Supply Officer",            Office="Supply Division",     Status="Resigned" },
            new() { Id=5, EmployeeId="7654321", FullName="MARIA REYES GARCIA",     Position="Records Officer",           Office="Records Division",    Status="Retired"  },
            new() { Id=6, EmployeeId="8901234", FullName="PEDRO LIM REYES",        Position="Admin Aide VI",             Office="Admin Division",      Status="Active"   },
        });
    }

    //Filters personnel by name, employee ID, or office
    public async Task<List<PersonnelLookupItem>> SearchPersonnelAsync(string keyword)
    {
        var all = await GetAllPersonnelAsync();
        if (string.IsNullOrWhiteSpace(keyword)) return all;
        return all.Where(p =>
            p.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            p.EmployeeId.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            p.Office.Contains(keyword, StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }

    //Returns the list of items assigned to a specific personnel
    public Task<List<PropertyPickerItem>> GetItemsByPersonnelAsync(int personnelId)
    {
        var sampleData = new Dictionary<int, List<PropertyPickerItem>>
        {
            [1] = new()
            {
                new() { ItemId=10, PropertyNumber="DEPED-SE-LV-2025-001", SerialNumber="SN-2025-0001", ItemName="Ergonomic Office Chair", Description="High-Back, Mesh, lumbar support",      Unit="Unit", UnitCost=15000,  Classification="ICS", Status="Active" },
                new() { ItemId=11, PropertyNumber="DEPED-SE-LV-2025-002", SerialNumber="SN-2025-0002", ItemName="Office Desk",            Description="Executive, 1.5m x 0.75m, wood finish", Unit="Unit", UnitCost=12000,  Classification="ICS", Status="Active" },
            },
            [4] = new()
            {
                new() { ItemId=20, PropertyNumber="DEPED-SE-HV-2025-003", SerialNumber="SN-2025-0003",  ItemName="Computer Monitor",     Description="24-inch LED, Full HD 1920x1080", Unit="Unit", UnitCost=8500,   Classification="ICS", Status="Active" },
                new() { ItemId=21, PropertyNumber="DEPED-PAR-2025-001",   SerialNumber="ACU2025INV001", ItemName="Air Conditioning Unit", Description="3.0HP Split Type, Inverter",     Unit="Unit", UnitCost=55000,  Classification="PAR", Status="Active" },
                new() { ItemId=22, PropertyNumber="DEPED-PAR-2025-002",   SerialNumber="SRC202442U001", ItemName="Server Rack Cabinet",  Description="42U Standard 19-inch",           Unit="Unit", UnitCost=75000,  Classification="PAR", Status="Active" },
            },
            [5] = new()
            {
                new() { ItemId=30, PropertyNumber="DEPED-PAR-2025-005",   SerialNumber="PC2025ADM005", ItemName="Photocopier Machine", Description="A3/A4, 35ppm, Network Ready",   Unit="Unit", UnitCost=120000, Classification="PAR", Status="Active" },
                new() { ItemId=31, PropertyNumber="DEPED-SE-LV-2025-010", SerialNumber="SN-2025-0010", ItemName="Office Cabinet",      Description="4-drawer steel filing cabinet", Unit="Unit", UnitCost=6500,   Classification="ICS", Status="Active" },
            },
        };
        return Task.FromResult(sampleData.TryGetValue(personnelId, out var items) ? items : new List<PropertyPickerItem>());
    }

    //Generates a transfer slip number based on the current date
    public Task<string> GenerateTransferNumberAsync()
    {
        var number = $"PT-{DateTime.Now.Year}-{DateTime.Now:MM}-001";
        return Task.FromResult(number);
    }

    //Returns all transfer records
    public Task<List<PropertyTransferRecord>> GetAllTransfersAsync()
    {
        return Task.FromResult(new List<PropertyTransferRecord>
        {
            new()
            {
                Id=1, TransferNumber="PT-2026-03-001",
                EmployeeName="Juan Dela Cruz Santos", Position="Supply Officer",
                FromOffice="Supply Division",         ToOffice="ICT Unit",
                Reason="Resignation",  EffectiveDate=new DateTime(2026,3,15),
                DateCreated=new DateTime(2026,3,10),  Status="Approved",
                ApprovedBy="MARILYN S. ANDALES EdD, CESO V",
                Remarks="Employee resigned effective March 15, 2026.",
                Items = new()
                {
                    new() { DocumentType="ICS", PropertyNumber="DEPED-SE-LV-2025-001", SerialNumber="SN-2025-0001", ItemName="Ergonomic Office Chair", Description="High-Back, Mesh, lumbar support",      Unit="Unit", Quantity=1, UnitCost=15000, Condition="Good" },
                    new() { DocumentType="ICS", PropertyNumber="DEPED-SE-LV-2025-002", SerialNumber="SN-2025-0002", ItemName="Office Desk",            Description="Executive, 1.5m x 0.75m, wood finish", Unit="Unit", Quantity=1, UnitCost=12000, Condition="Good" },
                    new() { DocumentType="PAR", PropertyNumber="DEPED-PAR-2025-001",   SerialNumber="ACU2025001",   ItemName="Air Conditioning Unit",  Description="3.0HP Split Type, Inverter",            Unit="Unit", Quantity=1, UnitCost=55000, Condition="Fair" },
                }
            },
            new()
            {
                Id=2, TransferNumber="PT-2026-03-002",
                EmployeeName="Maria Reyes Garcia",  Position="Records Officer",
                FromOffice="Records Division",      ToOffice="Planning and Research Division",
                Reason="Retirement",  EffectiveDate=new DateTime(2026,3,31),
                DateCreated=new DateTime(2026,3,12), Status="Submitted",
                ApprovedBy="", Remarks="Mandatory retirement age reached.",
                Items = new()
                {
                    new() { DocumentType="PAR", PropertyNumber="DEPED-PAR-2025-005",   SerialNumber="PC2025ADM005", ItemName="Photocopier Machine", Description="A3/A4, 35ppm, Network Ready",    Unit="Unit", Quantity=1, UnitCost=120000, Condition="Good" },
                    new() { DocumentType="ICS", PropertyNumber="DEPED-SE-LV-2025-010", SerialNumber="SN-2025-0010", ItemName="Office Cabinet",      Description="4-drawer steel filing cabinet", Unit="Unit", Quantity=1, UnitCost=6500,   Condition="Fair" },
                }
            },
            new()
            {
                Id=3, TransferNumber="PT-2026-03-003",
                EmployeeName="Adela Parsomala Becher", Position="Accountant II",
                FromOffice="Accounting Division",      ToOffice="Budget Division",
                Reason="Reassignment", EffectiveDate=new DateTime(2026,4,1),
                DateCreated=new DateTime(2026,3,14),   Status="Draft",
                ApprovedBy="", Remarks="",
                Items = new()
                {
                    new() { DocumentType="ICS", PropertyNumber="DEPED-SE-HV-2025-003", SerialNumber="SN-2025-0003", ItemName="Computer Monitor", Description="24-inch LED, Full HD 1920x1080",     Unit="Unit", Quantity=1, UnitCost=8500,  Condition="Good" },
                    new() { DocumentType="PAR", PropertyNumber="DEPED-PAR-2025-009",   SerialNumber="LT2025ACC009", ItemName="Laptop Computer",  Description="Intel Core i5, 8GB RAM, 256GB SSD", Unit="Unit", Quantity=1, UnitCost=55000, Condition="Good" },
                }
            },
            new()
            {
                Id=4, TransferNumber="PT-2026-02-004",
                EmployeeName="Albert Parpan Arellano", Position="Teacher III",
                FromOffice="Division Office",          ToOffice="Curriculum Implementation Division (CID)",
                Reason="Reassignment", EffectiveDate=new DateTime(2026,2,28),
                DateCreated=new DateTime(2026,2,20),   Status="Approved",
                ApprovedBy="MARILYN S. ANDALES EdD, CESO V", Remarks="",
                Items = new()
                {
                    new() { DocumentType="ICS", PropertyNumber="DEPED-SE-LV-2025-020", SerialNumber="SN-2025-0020", ItemName="Ergonomic Chair", Description="Mesh back, lumbar support", Unit="Unit", Quantity=1, UnitCost=14500, Condition="Good" },
                }
            },
        });
    }

    //Saves the transfer as a draft
    public Task<bool> SaveDraftAsync(PropertyTransferFormData data) => Task.FromResult(true);

    //Submits the transfer for approval
    public Task<bool> SubmitTransferAsync(PropertyTransferFormData data) => Task.FromResult(true);

    //Approves the transfer
    public Task<bool> ApproveTransferAsync(int transferId, string approvedBy) => Task.FromResult(true);

    //Rejects the transfer with a reason
    public Task<bool> RejectTransferAsync(int transferId, string reason) => Task.FromResult(true);

    //Deletes a transfer record by ID
    public Task<bool> DeleteTransferAsync(int id) => Task.FromResult(true);

    //Loads an existing transfer by transfer number; returns null if not found
    public Task<PropertyTransferFormData?> LoadTransferAsync(string transferNumber)
        => Task.FromResult<PropertyTransferFormData?>(null);


    // ── logo helper ──
    private static byte[] GetLogoBytes(string fileName)
    {
        try
        {
            using var stream = FileSystem.Current.OpenAppPackageFileAsync($"wwwroot/images/{fileName}").Result;
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }
        catch
        {
            return Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8/5+hHgAHggJ/PchI7wAAAABJRU5ErkJggg==");
        }
    }

    public Task<byte[]> GeneratePdfAsync(PropertyTransferPdfData data)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        const string NavyHex = "#052767";
        const string GoldHex = "#c8a951";

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.MarginTop(24);
                page.MarginBottom(18);
                page.MarginHorizontal(30);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Calibri"));

                // PAGE HEADER 
                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.ConstantItem(64).AlignMiddle()
                            .Image(GetLogoBytes("republic_logo.png")).FitArea();

                        row.RelativeItem().AlignMiddle().Column(c =>
                        {
                            c.Item().AlignCenter().Text("Republic of the Philippines")
                                .FontSize(8).FontColor(Colors.Grey.Darken2);
                            c.Item().AlignCenter().Text("DEPARTMENT OF EDUCATION")
                                .FontSize(13).Bold().FontColor(NavyHex);
                            c.Item().AlignCenter().Text("Region VII – Central Visayas")
                                .FontSize(8).FontColor(Colors.Grey.Darken2);
                            c.Item().AlignCenter().Text("SCHOOLS DIVISION OF LAPU-LAPU CITY")
                                .FontSize(10).Bold().FontColor(NavyHex);
                            c.Item().PaddingTop(6).AlignCenter()
                                .Text("PROPERTY TRANSFER SLIP")
                                .FontSize(14).Bold().FontColor(Colors.Black);
                        });

                        row.ConstantItem(64).AlignMiddle()
                            .Image(GetLogoBytes("logo.png")).FitArea();
                    });

                    col.Item().PaddingTop(8).Height(2.5f).Background(NavyHex);
                    col.Item().Height(1.5f).Background(GoldHex);
                    col.Item().PaddingTop(6);
                });

                // CONTENT
                page.Content().Column(col =>
                {
                    // ── row: Transfer No. | Date | Effective Date | Reason ──
                    col.Item().PaddingBottom(6).Table(t =>
                    {
                        t.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(3);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                        });

                        void MetaCell(string label, string value) =>
                            t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                                .Background(Colors.Grey.Lighten4).Padding(5).Column(c =>
                                {
                                    c.Item().Text(label).FontSize(7).FontColor(Colors.Grey.Darken1).Bold();
                                    c.Item().Text(string.IsNullOrEmpty(value) ? "—" : value)
                                        .FontSize(9).Bold().FontColor(Colors.Black);
                                });

                        MetaCell("TRANSFER NO.", data.TransferNumber);
                        MetaCell("DATE", data.Date.ToString("MMMM dd, yyyy"));
                        MetaCell("EFFECTIVE DATE", data.EffectiveDate.ToString("MMMM dd, yyyy"));
                        MetaCell("REASON FOR TRANSFER", data.Reason);
                    });

                    // ── FROM / TO personnel block ──
                    col.Item().PaddingBottom(6).Table(t =>
                    {
                        t.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });

                        void PersonCell(string label, string name, string position, string office) =>
                            t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                                .Background(Colors.Grey.Lighten4).Padding(5).Column(c =>
                                {
                                    c.Item().Text(label).FontSize(7).FontColor(Colors.Grey.Darken1).Bold();
                                    c.Item().PaddingTop(2)
                                        .Text(string.IsNullOrEmpty(name) ? "—" : name)
                                        .FontSize(10).Bold().FontColor(NavyHex);
                                    c.Item().Text(string.IsNullOrEmpty(position) ? "" : position)
                                        .FontSize(8).FontColor(Colors.Grey.Darken2);
                                    c.Item().Text(string.IsNullOrEmpty(office) ? "" : office)
                                        .FontSize(8).FontColor(Colors.Grey.Darken2);
                                });

                        PersonCell("FROM — CURRENT CUSTODIAN / TRANSFERRING PERSONNEL",
                            data.FromName, data.FromPosition, data.FromOffice);
                        PersonCell("TO — NEW CUSTODIAN / RECEIVING PERSONNEL",
                            data.ToName, data.ToPosition, data.ToOffice);
                    });

                    // ── Remarks (only if present) ──
                    if (!string.IsNullOrWhiteSpace(data.Remarks))
                    {
                        col.Item().PaddingBottom(6)
                            .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                            .Background(Colors.Grey.Lighten4).Padding(5).Column(c =>
                            {
                                c.Item().Text("REMARKS").FontSize(7).FontColor(Colors.Grey.Darken1).Bold();
                                c.Item().Text(data.Remarks).FontSize(9).FontColor(Colors.Black);
                            });
                    }

                    // ── Items table ──
                    col.Item().PaddingBottom(8).Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(18);
                            cols.ConstantColumn(28);
                            cols.RelativeColumn(3);
                            cols.ConstantColumn(28);
                            cols.ConstantColumn(20);
                            cols.RelativeColumn(2);
                            cols.RelativeColumn(2);
                            cols.ConstantColumn(58);
                            cols.ConstantColumn(62);
                            cols.ConstantColumn(42);
                        });

                        table.Header(hdr =>
                        {
                            foreach (var h in new[] { "#", "Type", "Item / Description", "Unit", "Qty",
                                                       "Property No.", "Serial No.", "Unit Cost", "Total Cost", "Condition" })
                                hdr.Cell().Background(NavyHex).Border(0.5f).BorderColor("#03244f")
                                    .Padding(4).AlignCenter().AlignMiddle()
                                    .Text(h).FontColor(Colors.White).Bold().FontSize(7.5f);
                        });

                        int n = 1;
                        foreach (var item in data.Items)
                        {
                            string bg = n % 2 == 0 ? "#f0f4ff" : Colors.White;

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3)
                                .AlignCenter().AlignMiddle()
                                .Text(n.ToString()).FontSize(7.5f).FontColor(Colors.Grey.Darken1);

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3)
                                .AlignCenter().AlignMiddle()
                                .Text(item.DocumentType).Bold().FontSize(7.5f)
                                .FontColor(item.DocumentType == "ICS" ? "#1d4ed8" : "#6b21a8");

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3).AlignMiddle()
                                .Column(c =>
                                {
                                    c.Item().Text(item.ItemName).Bold().FontSize(8).FontColor(Colors.Black);
                                    if (!string.IsNullOrEmpty(item.Description))
                                        c.Item().Text(item.Description).FontSize(7).FontColor(Colors.Grey.Darken1);
                                });

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle()
                                .Text(item.Unit).FontSize(7.5f).FontColor(Colors.Black);

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle()
                                .Text(item.Quantity.ToString()).Bold().FontSize(7.5f).FontColor(Colors.Black);

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3).AlignMiddle()
                                .Text(item.PropertyNumber).FontSize(7.5f).FontFamily("Courier New").FontColor("#1d4ed8");

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3).AlignMiddle()
                                .Text(item.SerialNumber).FontSize(7.5f).FontFamily("Courier New").FontColor("#6b21a8");

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3).AlignRight().AlignMiddle()
                                .Text($"₱{item.UnitCost:N2}").FontSize(7.5f).FontColor(Colors.Black);

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3).AlignRight().AlignMiddle()
                                .Text($"₱{item.TotalCost:N2}").Bold().FontSize(7.5f).FontColor(NavyHex);

                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Background(bg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle()
                                .Text(item.Condition).FontSize(7.5f)
                                .FontColor(item.Condition switch
                                {
                                    "Good" => "#166534",
                                    "Fair" => "#92400e",
                                    "Poor" => "#991b1b",
                                    _ => Colors.Grey.Darken2
                                });
                            n++;
                        }

                        // Grand total row — same style as Property Card
                        for (int i = 0; i < 8; i++)
                            table.Cell().Border(0.5f).BorderColor(NavyHex)
                                .Background("#dce8f5").Padding(4).AlignRight().AlignMiddle()
                                .Text(i == 7 ? "GRAND TOTAL" : "").FontSize(8).Bold().FontColor(NavyHex);

                        table.Cell().Border(0.5f).BorderColor(NavyHex)
                            .Background("#dce8f5").Padding(4).AlignRight().AlignMiddle()
                            .Text($"₱{data.Items.Sum(i => i.TotalCost):N2}")
                            .FontSize(8).Bold().FontColor(NavyHex);

                        table.Cell().Border(0.5f).BorderColor(NavyHex).Background("#dce8f5");
                    });

                    // ── Signatories ──
                    col.Item().PaddingTop(8).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("TRANSFERRING PERSONNEL")
                                .Bold().FontSize(7).FontColor(NavyHex).LetterSpacing(0.5f).AlignCenter();
                            c.Item().PaddingTop(28).BorderTop(1f).BorderColor("#374151").PaddingTop(4)
                                .Text(data.FromName).Bold().FontSize(9).AlignCenter();
                            c.Item().Text(data.FromPosition).FontSize(7).FontColor(Colors.Grey.Darken1).AlignCenter();
                            c.Item().Text(data.FromOffice).FontSize(7).FontColor(Colors.Grey.Darken1).AlignCenter();
                            c.Item().Text("Date: _______________").FontSize(7).FontColor(Colors.Grey.Darken1).AlignCenter();
                        });

                        row.ConstantItem(30);

                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("RECEIVED BY")
                                .Bold().FontSize(7).FontColor(NavyHex).LetterSpacing(0.5f).AlignCenter();
                            c.Item().PaddingTop(28).BorderTop(1f).BorderColor("#374151").PaddingTop(4)
                                .Text(string.IsNullOrEmpty(data.ToName) ? "___________________________" : data.ToName)
                                .Bold().FontSize(9).AlignCenter();
                            c.Item().Text(data.ToPosition).FontSize(7).FontColor(Colors.Grey.Darken1).AlignCenter();
                            c.Item().Text(data.ToOffice).FontSize(7).FontColor(Colors.Grey.Darken1).AlignCenter();
                            c.Item().Text("Date: _______________").FontSize(7).FontColor(Colors.Grey.Darken1).AlignCenter();
                        });

                        row.ConstantItem(30);

                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("APPROVED BY")
                                .Bold().FontSize(7).FontColor(NavyHex).LetterSpacing(0.5f).AlignCenter();
                            c.Item().PaddingTop(28).BorderTop(1f).BorderColor("#374151").PaddingTop(4)
                                .Text(string.IsNullOrEmpty(data.ApprovedBy) ? "___________________________" : data.ApprovedBy)
                                .Bold().FontSize(9).AlignCenter();
                            c.Item().Text(string.IsNullOrEmpty(data.ApprovedByDesignation)
                                    ? "Schools Division Superintendent" : data.ApprovedByDesignation)
                                .FontSize(7).FontColor(Colors.Grey.Darken1).AlignCenter();
                            c.Item().Text(string.IsNullOrEmpty(data.ApprovedByOffice)
                                    ? "Division Office" : data.ApprovedByOffice)
                                .FontSize(7).FontColor(Colors.Grey.Darken1).AlignCenter();
                            c.Item().Text("Date: _______________").FontSize(7).FontColor(Colors.Grey.Darken1).AlignCenter();
                        });
                    });
                });

                // PAGE FOOTER
                page.Footer().Column(col =>
                {
                    col.Item().Height(1.5f).Background(GoldHex);
                    col.Item().Height(2f).Background(NavyHex);
                    col.Item().PaddingTop(4).Row(row =>
                    {
                        row.RelativeItem().Text(x =>
                        {
                            x.Span("Transfer No.: ").FontSize(7.5f).Bold().FontColor(Colors.Grey.Darken2);
                            x.Span(data.TransferNumber).FontSize(7.5f).FontColor(Colors.Black);
                            x.Span("   |   ").FontSize(7.5f).FontColor(Colors.Grey.Lighten1);
                            x.Span(data.FromName).FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                            x.Span("   |   DepEd Division of Lapu-Lapu City").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                        });
                        row.ConstantItem(200).AlignRight().Text(x =>
                        {
                            x.Span("Generated: ").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                            x.Span(DateTime.Now.ToString("MMMM dd, yyyy 'at' hh:mm tt")).FontSize(7.5f).FontColor(Colors.Black);
                            x.Span("  |  Page ").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                            x.CurrentPageNumber().FontSize(7.5f).Bold();
                            x.Span(" of ").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                            x.TotalPages().FontSize(7.5f).Bold();
                        });
                    });
                });
            });
        });

        return Task.FromResult(document.GeneratePdf());
    }
}