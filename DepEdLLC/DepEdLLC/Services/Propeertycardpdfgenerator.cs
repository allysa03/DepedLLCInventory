using DepEdLLC.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Colors = QuestPDF.Helpers.Colors;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace DepEdLLC.Services;

public class PropertyCardPdfGenerator
{
    private static readonly string NavyHex = "#052767";
    private static readonly string GoldHex = "#c8a951";
    private static readonly string SubHeaderBg = "#D2DCEb";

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

    public byte[] GeneratePdf(PropertyCardViewModel card)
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
                page.Content().Element(content => BuildContent(content, card));
                page.Footer().Element(content => BuildFooter(content, card));
            });
        });

        return doc.GeneratePdf();
    }

    // ── PAGE HEADER ──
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
                    c.Item().AlignCenter().Text("Republic of the Philippines")
                        .FontSize(8).FontColor(Colors.Grey.Darken2);
                    c.Item().AlignCenter().Text("DEPARTMENT OF EDUCATION")
                        .FontSize(13).Bold().FontColor(NavyHex);
                    c.Item().AlignCenter().Text("Region VII – Central Visayas")
                        .FontSize(8).FontColor(Colors.Grey.Darken2);
                    c.Item().AlignCenter().Text("SCHOOLS DIVISION OF LAPU-LAPU CITY")
                        .FontSize(10).Bold().FontColor(NavyHex);
                    c.Item().PaddingTop(6).AlignCenter()
                        .Text("PROPERTY CARD (PC)")
                        .FontSize(14).Bold().FontColor(Colors.Black);
                });

                row.ConstantItem(64).AlignMiddle()
                    .Image(GetLogoBytes("logo.png")).FitArea();
            });

            col.Item().PaddingTop(8).Height(2.5f).Background(NavyHex);
            col.Item().Height(1.5f).Background(GoldHex);
            col.Item().PaddingTop(6);
        });
    }

    // ── CONTENT ──
    private static void BuildContent(IContainer container, PropertyCardViewModel card)
    {
        container.Column(col =>
        {
            BuildHeaderMeta(col, card.Header);
            col.Item().PaddingTop(6);
            BuildItemsTable(col, card.Items);
            col.Item().PaddingTop(6);
            BuildLedgerTable(col, card);
        });
    }

    // ── ROW for Entity | PPE | Source of Fund | Fund Cluster | Property No. | Date Acquired ──
    private static void BuildHeaderMeta(ColumnDescriptor col, PropertyCardHeader header)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                c.RelativeColumn(3);
                c.RelativeColumn(3);
                c.RelativeColumn(2);
                c.RelativeColumn(2);
                c.RelativeColumn(3);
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

            MetaCell("ENTITY NAME", header.EntityName);
            MetaCell("PROPERTY, PLANT & EQUIPMENT", header.PropertyPlantEquip);
            MetaCell("SOURCE OF FUND", header.SourceOfFund);
            MetaCell("FUND CLUSTER", header.FundCluster);
            MetaCell("PROPERTY NO.", header.PropertyNo);
            MetaCell("DATE ACQUIRED / PURCHASE", header.DateAcquired);
        });
    }

    // ── ITEMS TABLE: Brand & Model | Serial No. | Description | Details ───
    private static void BuildItemsTable(ColumnDescriptor col, List<PropertyCardItem> items)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                c.RelativeColumn(2);
                c.RelativeColumn(2);
                c.RelativeColumn(3);
                c.RelativeColumn(3);
            });

            void TH(string text) =>
                t.Cell().Background(NavyHex).Border(0.5f).BorderColor("#03244f")
                    .Padding(4).AlignCenter().AlignMiddle()
                    .Text(text).FontSize(7.5f).Bold().FontColor(Colors.White);

            TH("BRAND & MODEL");
            TH("SERIAL NO.");
            TH("DESCRIPTION");
            TH("DETAILS");

            if (!items.Any())
            {
                t.Cell().ColumnSpan(4).Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Padding(6).AlignCenter()
                    .Text("No items recorded").FontSize(8).FontColor(Colors.Grey.Darken1).Italic();
                return;
            }

            foreach (var item in items)
            {
                void DC(string text) =>
                    t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                        .MinHeight(16).Padding(3).AlignMiddle()
                        .Text(text).FontSize(8).FontColor(Colors.Black);

                DC(item.BrandModel);
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .MinHeight(16).Padding(3).AlignMiddle()
                    .Text(item.SerialNo).FontSize(8).FontFamily("Courier New").FontColor(Colors.Black);
                DC(item.Description);
                DC(item.Details);
            }
        });
    }

    // ── LEDGER TABLE ──
    private static void BuildLedgerTable(ColumnDescriptor col, PropertyCardViewModel card)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                c.ConstantColumn(58);
                c.ConstantColumn(65);
                c.ConstantColumn(35);
                c.ConstantColumn(30);
                c.RelativeColumn();
                c.RelativeColumn();
                c.ConstantColumn(40);
                c.ConstantColumn(62);
                c.ConstantColumn(52);
            });

            void TH(string text, uint rowSpan = 1, uint colSpan = 1) =>
                t.Cell().RowSpan(rowSpan).ColumnSpan(colSpan)
                    .Background(NavyHex).Border(0.5f).BorderColor("#03244f")
                    .Padding(4).AlignCenter().AlignMiddle()
                    .Text(text).FontSize(7.5f).Bold().FontColor(Colors.White);

            void SubTH(string text) =>
                t.Cell().Background(SubHeaderBg).Border(0.5f).BorderColor("#03244f")
                    .Padding(4).AlignCenter().AlignMiddle()
                    .Text(text).FontSize(7.5f).Bold().FontColor(NavyHex);

            // grouped headers
            TH("DATE\nISSUED", rowSpan: 2);
            TH("REFERENCE\n(PAR/ICS)", rowSpan: 2);
            TH("RECEIPT", colSpan: 1);
            TH("ISSUE / TRANSFER / DISPOSAL", colSpan: 3);
            TH("BALANCE\nQTY", rowSpan: 2);
            TH("AMOUNT", rowSpan: 2);
            TH("REMARKS", rowSpan: 2);

            // sub-column labels
            SubTH("QTY");
            SubTH("QTY");
            SubTH("OFFICER");
            SubTH("OFFICE/SCHOOL");

            foreach (var entry in card.Entries)
            {
                bool isReceipt = entry.ReceiptQty > 0;
                string rowBg = isReceipt ? "#eef6ee" : Colors.White;

                void DC(string text, bool center = false) =>
                    t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                        .Background(rowBg).MinHeight(16).Padding(3)
                        .Element(e => center ? e.AlignCenter().AlignMiddle() : e.AlignMiddle())
                        .Text(text).FontSize(8).FontColor(Colors.Black);

                DC(entry.DateIssued);
                DC(string.IsNullOrEmpty(entry.Reference) ? "\"" : entry.Reference, center: true);

                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle()
                    .Text(entry.ReceiptQty > 0 ? entry.ReceiptQty.ToString() : "")
                    .FontSize(8).Bold().FontColor("#16a34a");

                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle()
                    .Text(entry.IssueQty > 0 ? entry.IssueQty.ToString() : "")
                    .FontSize(8).Bold().FontColor("#dc2626");

                DC(entry.Officer);
                DC(entry.OfficeSchool);

                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle()
                    .Text(entry.BalanceQty.ToString())
                    .FontSize(8).Bold().FontColor(NavyHex);

                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(16).Padding(3).AlignRight().AlignMiddle()
                    .Text(entry.Amount > 0 ? "₱" + entry.Amount.ToString("N2") : "")
                    .FontSize(8).FontColor(Colors.Black);

                DC(entry.Remarks);
            }

            // Totals footer
            t.Cell().ColumnSpan(2).Border(0.5f).BorderColor(NavyHex)
                .Background("#dce8f5").Padding(4).AlignRight().AlignMiddle()
                .Text("TOTALS").FontSize(8).Bold().FontColor(NavyHex);

            t.Cell().Border(0.5f).BorderColor(NavyHex)
                .Background("#dce8f5").Padding(4).AlignCenter().AlignMiddle()
                .Text(card.Entries.Sum(e => e.ReceiptQty).ToString())
                .FontSize(8).Bold().FontColor("#16a34a");

            t.Cell().Border(0.5f).BorderColor(NavyHex)
                .Background("#dce8f5").Padding(4).AlignCenter().AlignMiddle()
                .Text(card.Entries.Sum(e => e.IssueQty).ToString())
                .FontSize(8).Bold().FontColor("#dc2626");

            t.Cell().ColumnSpan(2).Border(0.5f).BorderColor(NavyHex).Background("#dce8f5");

            t.Cell().Border(0.5f).BorderColor(NavyHex)
                .Background("#dce8f5").Padding(4).AlignCenter().AlignMiddle()
                .Text((card.Entries.LastOrDefault()?.BalanceQty ?? 0).ToString())
                .FontSize(8).Bold().FontColor(NavyHex);

            t.Cell().Border(0.5f).BorderColor(NavyHex)
                .Background("#dce8f5").Padding(4).AlignRight().AlignMiddle()
                .Text("₱" + card.TotalAmount.ToString("N2"))
                .FontSize(8).Bold().FontColor(NavyHex);

            t.Cell().Border(0.5f).BorderColor(NavyHex).Background("#dce8f5");
        });
    }

    // ── FOOTER ──
    private static void BuildFooter(IContainer container, PropertyCardViewModel card)
    {
        container.Column(col =>
        {
            col.Item().Height(1.5f).Background(GoldHex);
            col.Item().Height(2f).Background(NavyHex);
            col.Item().PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text(x =>
                {
                    x.Span("Property No.: ").FontSize(7.5f).Bold().FontColor(Colors.Grey.Darken2);
                    x.Span(card.Header.PropertyNo).FontSize(7.5f).FontColor(Colors.Black);
                    x.Span("   |   ").FontSize(7.5f).FontColor(Colors.Grey.Lighten1);
                    x.Span(card.Header.PropertyPlantEquip).FontSize(7.5f).FontColor(Colors.Grey.Darken1);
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
    }
}