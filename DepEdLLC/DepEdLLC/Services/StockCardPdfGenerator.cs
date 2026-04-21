using DepEdLLC.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Colors = QuestPDF.Helpers.Colors;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace DepEdLLC.Services;

public class StockCardPdfGenerator
{
    // ── Brand colors ──
    private static readonly string NavyHex = "#052767";
    private static readonly string GoldHex = "#c8a951";
    private static readonly string SubHeaderBg = "#D2DCEb"; // light gray-blue matching UI

    // ── Logo loader (same pattern as RisPdfGenerator) ──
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
            // 1×1 transparent PNG fallback
            return Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8/5+hHgAHggJ/PchI7wAAAABJRU5ErkJggg==");
        }
    }

    // ── Main entry point ──
    public byte[] GeneratePdf(StockCardViewModel card)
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
                        .Text("STOCK CARD")
                        .FontSize(14).Bold().FontColor(Colors.Black);
                });

                row.ConstantItem(64).AlignMiddle()
                    .Image(GetLogoBytes("logo.png")).FitArea();
            });

            // Thick navy divider + thin gold accent
            col.Item().PaddingTop(8).Height(2.5f).Background(NavyHex);
            col.Item().Height(1.5f).Background(GoldHex);
            col.Item().PaddingTop(6);
        });
    }

    // ── CONTENT ──
    private static void BuildContent(IContainer container, StockCardViewModel card)
    {
        container.Column(col =>
        {
            BuildMetaRow(col, card.Header);
            col.Item().PaddingTop(6);
            BuildLedgerTable(col, card);
        });
    }

    // ── ROW: Item | P.O # | Unit | Stock No. | Re-Order Point ──
    private static void BuildMetaRow(ColumnDescriptor col, StockCardHeader header)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                c.RelativeColumn(3);  // Item
                c.RelativeColumn(3);  // P.O #
                c.RelativeColumn(2);  // Unit of Measurement
                c.RelativeColumn(2);  // Stock No.
                c.RelativeColumn(2);  // Re-Order Point
            });

            void MetaCell(string label, string value) =>
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Background(Colors.Grey.Lighten4).Padding(5).Column(c =>
                    {
                        c.Item().Text(label).FontSize(7).FontColor(Colors.Grey.Darken1).Bold();
                        c.Item().Text(string.IsNullOrEmpty(value) ? "—" : value)
                            .FontSize(9).Bold().FontColor(Colors.Black);
                    });

            MetaCell("ITEM", header.ItemName);
            MetaCell("P.O #", header.PoNumber);
            MetaCell("UNIT OF MEASUREMENT", header.UnitOfMeasurement.ToUpper());
            MetaCell("STOCK NO.", header.StockNo);
            MetaCell("RE-ORDER POINT", header.ReOrderPoint.ToString());
        });
    }

    // ── LEDGER TABLE ──
    private static void BuildLedgerTable(ColumnDescriptor col, StockCardViewModel card)
    {
        col.Item().Table(t =>
        {
            // Column widths matching the physical form layout
            t.ColumnsDefinition(c =>
            {
                c.ConstantColumn(65);   // Date
                c.ConstantColumn(70);   // Reference
                c.ConstantColumn(45);   // Receipt Qty
                c.ConstantColumn(45);   // Issue Qty
                c.RelativeColumn();     // Office / Person
                c.ConstantColumn(45);   // Balance Qty
                c.ConstantColumn(60);   // Price
            });

            // ── Helper: dark navy header cell ──
            void TH(string text, uint rowSpan = 1, uint colSpan = 1) =>
                t.Cell().RowSpan(rowSpan).ColumnSpan(colSpan)
                    .Background(NavyHex).Border(0.5f).BorderColor("#03244f")
                    .Padding(4).AlignCenter().AlignMiddle()
                    .Text(text).FontSize(7.5f).Bold().FontColor(Colors.White);

            // ── Helper: light gray-blue sub-header cell ──
            void SubTH(string text, bool alignLeft = false) =>
                t.Cell()
                    .Background(SubHeaderBg).Border(0.5f).BorderColor("#03244f")
                    .Padding(4).AlignCenter().AlignMiddle()
                    .Text(text).FontSize(7.5f).Bold().FontColor(NavyHex);

            // ── Row 1: grouped column headers ──
            TH("DATE", rowSpan: 2);
            TH("REFERENCE", rowSpan: 2);
            TH("RECEIPT", colSpan: 1);
            TH("ISSUE", colSpan: 2);
            TH("BALANCE", colSpan: 2);

            // ── Row 2: sub-column labels  ──
            SubTH("QTY");               // Receipt Qty
            SubTH("QTY");               // Issue Qty
            SubTH("OFFICE / PERSON");   // Issued To
            SubTH("QTY");               // Balance Qty
            SubTH("PRICE");             // Price

            // ── Entry rows ──
            string prevRef = "";
            foreach (var entry in card.Entries)
            {
                bool isReceipt = entry.ReceiptQty > 0;
                string rowBg = isReceipt ? "#eef6ee" : Colors.White; // subtle green tint for receipts

                void DC(string text, bool center = false, bool bold = false, string? color = null) =>
                    t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                        .Background(rowBg).MinHeight(16).Padding(3)
                        .Element(e => center ? e.AlignCenter().AlignMiddle() : e.AlignMiddle())
                        .Text(text)
                        .FontSize(8)
                        .Bold()
                        .FontColor(color ?? Colors.Black);

                // Date
                DC(entry.Date.HasValue ? entry.Date.Value.ToString("M/d/yyyy") : "\"");

                // Reference — show ditto mark if same as previous
                string displayRef = entry.Reference;
                if (string.IsNullOrEmpty(displayRef))
                    displayRef = "\"";
                else if (displayRef == prevRef)
                    displayRef = "\"";
                else
                    prevRef = displayRef;
                DC(displayRef, center: true);

                // Receipt Qty (green)
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle()
                    .Text(entry.ReceiptQty > 0 ? entry.ReceiptQty.ToString() : "")
                    .FontSize(8).Bold().FontColor("#16a34a");

                // Issue Qty (red)
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle()
                    .Text(entry.IssueQty > 0 ? entry.IssueQty.ToString() : "")
                    .FontSize(8).Bold().FontColor("#dc2626");

                // Office / Person
                DC(entry.IssuedTo);

                // Balance Qty 
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle()
                    .Text(entry.BalanceQty.ToString())
                    .FontSize(8).Bold().FontColor(NavyHex);

                // Price (only shown on receipt rows)
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(16).Padding(3).AlignRight().AlignMiddle()
                    .Text(entry.Price > 0 ? "₱" + entry.Price.ToString("N2") : "")
                    .FontSize(8).FontColor(Colors.Black);
            }

            // ── Totals footer row ──
            t.Cell().ColumnSpan(2)
                .Border(0.5f).BorderColor(NavyHex)
                .Background("#dce8f5").Padding(4).AlignRight().AlignMiddle()
                .Text("TOTALS").FontSize(8).Bold().FontColor(NavyHex);

            // Total Receipt Qty
            t.Cell().Border(0.5f).BorderColor(NavyHex)
                .Background("#dce8f5").Padding(4).AlignCenter().AlignMiddle()
                .Text(card.Entries.Sum(e => e.ReceiptQty).ToString())
                .FontSize(8).Bold().FontColor("#16a34a");

            // Total Issue Qty
            t.Cell().Border(0.5f).BorderColor(NavyHex)
                .Background("#dce8f5").Padding(4).AlignCenter().AlignMiddle()
                .Text(card.Entries.Sum(e => e.IssueQty).ToString())
                .FontSize(8).Bold().FontColor("#dc2626");

            // Empty Office cell
            t.Cell().Border(0.5f).BorderColor(NavyHex).Background("#dce8f5");

            // Final Balance Qty
            t.Cell().Border(0.5f).BorderColor(NavyHex)
                .Background("#dce8f5").Padding(4).AlignCenter().AlignMiddle()
                .Text((card.Entries.LastOrDefault()?.BalanceQty ?? 0).ToString())
                .FontSize(8).Bold().FontColor(NavyHex);

            // Empty Price cell
            t.Cell().Border(0.5f).BorderColor(NavyHex).Background("#dce8f5");
        });
    }

    // ── FOOTER ──
    private static void BuildFooter(IContainer container, StockCardViewModel card)
    {
        container.Column(col =>
        {
            col.Item().Height(1.5f).Background(GoldHex);
            col.Item().Height(2f).Background(NavyHex);
            col.Item().PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text(x =>
                {
                    x.Span("Stock No.: ").FontSize(7.5f).Bold().FontColor(Colors.Grey.Darken2);
                    x.Span(card.Header.StockNo).FontSize(7.5f).FontColor(Colors.Black);
                    x.Span("   |   ").FontSize(7.5f).FontColor(Colors.Grey.Lighten1);
                    x.Span(card.Header.ItemName).FontSize(7.5f).FontColor(Colors.Grey.Darken1);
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
