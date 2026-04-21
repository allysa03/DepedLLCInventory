using DepEdLLC.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Colors = QuestPDF.Helpers.Colors;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace DepEdLLC.Services;

public class IcsPdfGenerator
{
    private static readonly string NavyHex = "#052767";
    private static readonly string GoldHex = "#c8a951";
    private static readonly string NavyDark = "#03244f";

    private byte[] GetLogoBytes(string fileName)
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

    public byte[] GeneratePdf(IcsData data, string webRootPath)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var doc = Document.Create(c =>
        {
            c.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.MarginTop(24);
                page.MarginBottom(18);
                page.MarginHorizontal(30);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Calibri"));

                page.Header().Element(BuildPageHeader);
                page.Content().Element(content => BuildContent(content, data));
                page.Footer().Element(content => BuildFooter(content, data));
            });
        });

        return doc.GeneratePdf();
    }

    private void BuildPageHeader(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.ConstantItem(64).AlignMiddle()
                    .Image(GetLogoBytes("republic_logo.png")).FitArea();

                row.RelativeItem().AlignMiddle().Column(c =>
                {
                    c.Item().AlignCenter()
                        .Text("Republic of the Philippines")
                        .FontSize(8).FontColor(Colors.Grey.Darken2);
                    c.Item().AlignCenter()
                        .Text("DEPARTMENT OF EDUCATION")
                        .FontSize(13).Bold().FontColor(NavyHex);
                    c.Item().AlignCenter()
                        .Text("Region VII – Central Visayas")
                        .FontSize(8).FontColor(Colors.Grey.Darken2);
                    c.Item().AlignCenter()
                        .Text("SCHOOLS DIVISION OF LAPU-LAPU CITY")
                        .FontSize(10).Bold().FontColor(NavyHex);
                    c.Item().PaddingTop(6).AlignCenter()
                        .Text("INVENTORY CUSTODIAN SLIP (ICS)")
                        .FontSize(14).Bold().FontColor(Colors.Black);
                    c.Item().AlignCenter()
                        .Text("(Semi-Expendable Property)")
                        .FontSize(8).Italic().FontColor(Colors.Grey.Darken2);
                });

                row.ConstantItem(64).AlignMiddle()
                    .Image(GetLogoBytes("logo.png")).FitArea();
            });

            col.Item().PaddingTop(8).Height(2.5f).Background(NavyHex);
            col.Item().Height(1.5f).Background(GoldHex);
            col.Item().PaddingTop(6);
        });
    }

    private static void BuildContent(IContainer container, IcsData data)
    {
        container.Column(col =>
        {
            BuildMetaRow(col, data);
            col.Item().PaddingTop(6);
            BuildItemsTable(col, data);
            col.Item().PaddingTop(4);
            // Only Received By and Approved By — no Issued By column
            BuildSignatureBlock(col, data);
        });
    }

    private static void BuildMetaRow(ColumnDescriptor col, IcsData data)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                c.RelativeColumn(3);
                c.RelativeColumn(3);
                c.RelativeColumn(2);
                c.RelativeColumn(2);
            });

            void MetaCell(string label, string value) =>
                t.Cell()
                    .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Background(Colors.Grey.Lighten4).Padding(5)
                    .Column(c =>
                    {
                        c.Item().Text(label)
                            .FontSize(7).FontColor(Colors.Grey.Darken1).Bold();
                        c.Item().Text(string.IsNullOrEmpty(value) ? "—" : value)
                            .FontSize(9).Bold().FontColor(Colors.Black);
                    });

            MetaCell("ENTITY NAME", data.Division);
            MetaCell("OFFICE / LOCATION",
                string.IsNullOrEmpty(data.Location)
                    ? data.Office
                    : $"{data.Office}  —  {data.Location}");
            MetaCell("ICS NO.", data.IcsNo);
            MetaCell("FUND CLUSTER", data.FundCluster);
        });

        if (!string.IsNullOrWhiteSpace(data.FundSource))
        {
            col.Item()
                .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                .Background(Colors.Grey.Lighten4).Padding(5)
                .Text(x =>
                {
                    x.Span("SOURCE OF FUND: ")
                        .FontSize(7).Bold().FontColor(Colors.Grey.Darken1);
                    x.Span(data.FundSource)
                        .FontSize(9).Bold().FontColor(Colors.Black);
                    x.Span("     DATE ISSUED: ")
                        .FontSize(7).Bold().FontColor(Colors.Grey.Darken1);
                    x.Span(data.DateIssued.ToString("MMMM dd, yyyy"))
                        .FontSize(9).Bold().FontColor(Colors.Black);
                });
        }
    }

    private static void BuildItemsTable(ColumnDescriptor col, IcsData data)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                c.ConstantColumn(30);
                c.ConstantColumn(28);
                c.ConstantColumn(32);
                c.ConstantColumn(52);
                c.ConstantColumn(58);
                c.ConstantColumn(45);
                c.RelativeColumn();
                c.ConstantColumn(60);
                c.ConstantColumn(52);
                c.ConstantColumn(48);
            });

            void TH(string text, uint rowSpan = 1, uint colSpan = 1) =>
                t.Cell().RowSpan(rowSpan).ColumnSpan(colSpan)
                    .Background(NavyHex).Border(0.5f).BorderColor(NavyDark)
                    .Padding(4).AlignCenter().AlignMiddle()
                    .Text(text).FontSize(7.5f).Bold().FontColor(Colors.White);

            TH("#", rowSpan: 2);
            TH("Qty", rowSpan: 2);
            TH("Unit", rowSpan: 2);
            TH("Costs", colSpan: 2);
            TH("Model", rowSpan: 2);
            TH("Item / Description", rowSpan: 2);
            TH("Serial No. /\nProduct No.", rowSpan: 2);
            TH("Inventory\nItem No.", rowSpan: 2);
            TH("Est. Useful\nLife", rowSpan: 2);
            TH("Unit Cost");
            TH("Total Cost");

            int fixedRows = 15;
            for (int i = 0; i < fixedRows; i++)
            {
                var item = i < data.Items.Count ? data.Items[i] : null;
                string bg = i % 2 == 0 ? Colors.White : Colors.Grey.Lighten5;

                void DC(string text, bool center = false, bool bold = false)
                {
                    var cell = t.Cell()
                        .Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                        .Background(bg).MinHeight(16).Padding(3)
                        .Element(e => center ? e.AlignCenter().AlignMiddle() : e.AlignMiddle())
                        .Text(text).FontSize(8).FontColor(Colors.Black);
                    if (bold) cell.Bold();
                }

                DC((i + 1).ToString(), center: true);
                DC(item?.Quantity > 0 ? item.Quantity.ToString() : "", center: true);
                DC(item?.Unit ?? "");

                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(bg).MinHeight(16).Padding(3).AlignRight().AlignMiddle()
                    .Text(item?.UnitCost > 0 ? $"₱{item.UnitCost:N2}" : "")
                    .FontSize(8).FontColor(Colors.Black);

                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(bg).MinHeight(16).Padding(3).AlignRight().AlignMiddle()
                    .Text(item?.TotalCost > 0 ? $"₱{item.TotalCost:N2}" : "")
                    .FontSize(8).Bold().FontColor(NavyHex);

                DC(item?.Model ?? "", center: false);

                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(bg).MinHeight(16).Padding(3).AlignMiddle()
                    .Column(c =>
                    {
                        if (item != null)
                        {
                            c.Item().Text(item.ItemName)
                                .FontSize(8).Bold().FontColor(Colors.Black);
                            if (!string.IsNullOrWhiteSpace(item.Description))
                                c.Item().Text(item.Description)
                                    .FontSize(7).FontColor(Colors.Grey.Darken2);
                        }
                    });

                DC(item?.SerialNo ?? "", center: true);
                DC(item?.IcsNo ?? "", center: true);
                DC(item?.EstimatedUsefulLife ?? "", center: true);
            }

            var grandTotal = data.Items.Sum(x => x.TotalCost);

            t.Cell().ColumnSpan(3)
                .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                .Background("#eef2f9").Padding(4).AlignRight().AlignMiddle()
                .Text("GRAND TOTAL").FontSize(8).Bold().FontColor(NavyHex);

            t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                .Background("#eef2f9").Padding(4).Text("").FontSize(8);

            t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                .Background("#eef2f9").Padding(4).AlignRight()
                .Text($"₱{grandTotal:N2}").FontSize(8.5f).Bold().FontColor(NavyHex);

            t.Cell().ColumnSpan(4)
                .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                .Background("#eef2f9").Padding(4).AlignCenter()
                .Text("*** Nothing Follows ***")
                .FontSize(8).Italic().FontColor(Colors.Grey.Darken2);
        });

        if (!string.IsNullOrWhiteSpace(data.Supplier))
        {
            col.Item().PaddingTop(4).PaddingLeft(4).Text(x =>
            {
                x.Span("Supplier: ").FontSize(8.5f).Bold().FontColor(NavyHex);
                x.Span(data.Supplier ?? "").FontSize(8.5f).FontColor(Colors.Black);
            });
        }
    }

    // ── 2-column signature block: Received By | Approved By ──
    private static void BuildSignatureBlock(ColumnDescriptor col, IcsData data)
    {
        col.Item().Table(t =>
        {
            // Two equal columns — Received By on the left, Approved By on the right
            t.ColumnsDefinition(c =>
            {
                c.RelativeColumn();
                c.RelativeColumn();
            });

            string[] roles = { "Received By", "Approved By" };
            string[] names = { data.ReceivedBy, data.ApprovedBy };
            string[] titles = { data.ReceivedByDesignation, data.ApprovedByDesignation };
            string[] offices = { data.ReceivedByOffice, data.ApprovedByOffice };

            // Row for navy role header
            foreach (var role in roles)
                t.Cell()
                    .Background(NavyHex).Border(0.5f).BorderColor(NavyDark)
                    .Padding(4).AlignCenter()
                    .Text(role).FontSize(8).Bold().FontColor(Colors.White);

            // Row 2: signature space
            foreach (var _ in roles)
                t.Cell()
                    .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .MinHeight(42).Padding(4).AlignCenter().AlignBottom()
                    .Text("Signature over Printed Name")
                    .FontSize(7).Italic().FontColor(Colors.Grey.Lighten1);

            // Row for printed name in bold
            for (int i = 0; i < 2; i++)
                t.Cell()
                    .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Background(Colors.Grey.Lighten5).Padding(4).AlignCenter()
                    .Text(names[i]).FontSize(8.5f).Bold().FontColor(Colors.Black);

            // Row for designation
            for (int i = 0; i < 2; i++)
                t.Cell()
                    .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Padding(3).AlignCenter()
                    .Text(titles[i]).FontSize(7.5f).FontColor(Colors.Grey.Darken2);

            // Row for office
            for (int i = 0; i < 2; i++)
                t.Cell()
                    .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Padding(3).AlignCenter()
                    .Text(offices[i]).FontSize(7.5f).FontColor(Colors.Grey.Darken2);

            // Row for date — first cell pre-filled, second left blank
            t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(4)
                .Text(x =>
                {
                    x.Span("Date: ").FontSize(7.5f).Bold().FontColor(Colors.Grey.Darken2);
                    x.Span(data.DateIssued.ToString("MMMM dd, yyyy")).FontSize(7.5f);
                });

            t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(4)
                .Text("Date: ___________________")
                .FontSize(7.5f).FontColor(Colors.Grey.Lighten1);
        });
    }

    private static void BuildFooter(IContainer container, IcsData data)
    {
        container.Column(col =>
        {
            col.Item().Height(1.5f).Background(GoldHex);
            col.Item().Height(2f).Background(NavyHex);
            col.Item().PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text(x =>
                {
                    x.Span("ICS No.: ").FontSize(7.5f).Bold().FontColor(Colors.Grey.Darken2);
                    x.Span(data.IcsNo).FontSize(7.5f).FontColor(Colors.Black);
                    x.Span("   |   DepEd Division of Lapu-Lapu City")
                        .FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                });
                row.ConstantItem(220).AlignRight().Text(x =>
                {
                    x.Span("Generated: ").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                    x.Span(DateTime.Now.ToString("MMMM dd, yyyy 'at' hh:mm tt"))
                        .FontSize(7.5f).FontColor(Colors.Black);
                    x.Span("  |  Page ").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                    x.CurrentPageNumber().FontSize(7.5f).Bold();
                    x.Span(" of ").FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                    x.TotalPages().FontSize(7.5f).Bold();
                });
            });
        });
    }
}