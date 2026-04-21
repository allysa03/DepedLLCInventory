using DepEdLLC.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Colors = QuestPDF.Helpers.Colors;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace DepEdLLC.Services;

public class RisPdfGenerator
{
    private static readonly string Navy = "#052767";
    private static readonly string Gold = "#c8a951";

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
            return Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8/5+hHgAHggJ/PchI7wAAAABJRU5ErkJggg==");
        }
    }

    public byte[] GeneratePdf(RisData data, string webRootPath)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var doc = Document.Create(c =>
        {
            c.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.MarginTop(20);
                page.MarginBottom(16);
                page.MarginHorizontal(28);
                page.DefaultTextStyle(x => x.FontSize(8.5f).FontFamily("Calibri"));

                page.Header().Element(BuildPageHeader);
                page.Content().Element(content => BuildContent(content, data));
                page.Footer().Element(content => BuildFooter(content, data));
            });
        });

        return doc.GeneratePdf();
    }

    // PAGE HEADER
    private void BuildPageHeader(IContainer container)
    {
        container.Column(col =>
        {
            // Logos + title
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
                        .FontSize(13).Bold().FontColor(Navy);
                    c.Item().AlignCenter()
                        .Text("Region VII – Central Visayas")
                        .FontSize(8).FontColor(Colors.Grey.Darken2);
                    c.Item().AlignCenter()
                        .Text("SCHOOLS DIVISION OF LAPU-LAPU CITY")
                        .FontSize(10).Bold().FontColor(Navy);
                    c.Item().PaddingTop(6).AlignCenter()
                        .Text("REQUISITION AND ISSUE SLIP")
                        .FontSize(14).Bold().FontColor(Colors.Black);
                });

                row.ConstantItem(64).AlignMiddle()
                    .Image(GetLogoBytes("logo.png")).FitArea();
            });

            // Navy + gold divider lines
            col.Item().PaddingTop(8).Height(3f).Background(Navy);
            col.Item().Height(2f).Background(Gold);
            col.Item().PaddingTop(6);
        });
    }

    // CONTENT
    private static void BuildContent(IContainer container, RisData data)
    {
        container.Column(col =>
        {
            BuildMetaRow(col, data);
            col.Item().PaddingTop(4);
            BuildItemsTable(col, data);
            col.Item().PaddingTop(4);
            BuildPurposeRow(col, data);
            col.Item().PaddingTop(10);
            BuildSignatureBlock(col, data);
        });
    }

    // DIVISION | REQUESTING OFFICE | RESPONSIBILITY CENTER CODE | RIS NO.
    private static void BuildMetaRow(ColumnDescriptor col, RisData data)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                c.RelativeColumn(2.8f);  // Division
                c.RelativeColumn(2.2f);  // Requesting Office
                c.RelativeColumn(2f);    // Responsibility Center Code
                c.RelativeColumn(1.5f);  // RIS No.
            });

            void MetaCell(string label, string value) =>
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Padding(5).Column(c =>
                    {
                        c.Item().Text(label)
                            .FontSize(7).Bold().FontColor(Colors.Grey.Darken2);
                        c.Item().PaddingTop(2).Text(value)
                            .FontSize(9).Bold().FontColor(Colors.Black);
                    });

            MetaCell("DIVISION", data.Division);
            MetaCell("REQUESTING OFFICE", data.Office);
            MetaCell("RESPONSIBILITY CENTER CODE",
                string.IsNullOrEmpty(data.ResponsibilityCenterCode) ? "" : data.ResponsibilityCenterCode);
            MetaCell("RIS NO.", data.RisNo);
        });
    }

    // ITEMS TABLE
    private static void BuildItemsTable(ColumnDescriptor col, RisData data)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                c.ConstantColumn(52);   // Stock No.
                c.ConstantColumn(46);   // Unit
                c.RelativeColumn();     // Description / Item Name
                c.ConstantColumn(50);   // Quantity
                c.ConstantColumn(32);   // Yes
                c.ConstantColumn(32);   // No
                c.ConstantColumn(72);   // Remarks
            });

            // ── Navy header row 1 ──
            void NavyTH(string text, uint rowSpan = 1, uint colSpan = 1) =>
                t.Cell().RowSpan(rowSpan).ColumnSpan(colSpan)
                    .Background(Navy).Border(0.5f).BorderColor("#03244f")
                    .Padding(5).AlignCenter().AlignMiddle()
                    .Text(text).FontSize(8).Bold().FontColor(Colors.White);

            NavyTH("Stock No.", rowSpan: 2);
            NavyTH("Unit", rowSpan: 2);
            NavyTH("Description / Item Name", rowSpan: 2);

            // "Requisition" spans Quantity 
            t.Cell().ColumnSpan(1).Background(Navy).Border(0.5f).BorderColor("#03244f")
                .Padding(5).AlignCenter().AlignMiddle()
                .Text("Requisition").FontSize(8).Bold().FontColor(Colors.White);

            // "Stock Available?" spans Yes + No 
            t.Cell().ColumnSpan(2).Background(Navy).Border(0.5f).BorderColor("#03244f")
                .Padding(5).AlignCenter().AlignMiddle()
                .Text("Stock\nAvailable?").FontSize(8).Bold().FontColor(Colors.White);

            NavyTH("Remarks", rowSpan: 2);

            // ── Header row 2 sub-labels ──
            NavyTH("Quantity");
            NavyTH("Yes");
            NavyTH("No");

            // ── PURPOSE row ──

            // ── 15 item rows ──
            for (int i = 0; i < 15; i++)
            {
                var item = i < data.Items.Count ? data.Items[i] : null;
                string rowBg = i % 2 == 0 ? Colors.White : Colors.Grey.Lighten5;

                void DC(string text, bool center = false) =>
                    t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                        .Background(rowBg).MinHeight(17).Padding(3)
                        .Element(e => center ? e.AlignCenter().AlignMiddle() : e.AlignMiddle())
                        .Text(text).FontSize(8.5f).FontColor(Colors.Black);

                DC(item?.StockNo ?? "", center: true);
                DC(item?.Unit ?? "", center: true);
                DC(item?.Description ?? "");
                DC(item?.RequisitionQty > 0 ? item.RequisitionQty.ToString() : "", center: true);

                // Yes ✓
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(17).Padding(3).AlignCenter().AlignMiddle()
                    .Text(item?.StockAvailableYes == true && !string.IsNullOrEmpty(item?.StockNo) ? "✓" : "")
                    .FontSize(11).Bold().FontColor("#16a34a");

                // No ✗
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                    .Background(rowBg).MinHeight(17).Padding(3).AlignCenter().AlignMiddle()
                    .Text(item?.StockAvailableNo == true ? "✗" : "")
                    .FontSize(11).Bold().FontColor("#dc2626");

                DC(item?.Remarks ?? "");
            }

            // ── Nothing Follows ──
            t.Cell().ColumnSpan(7)
                .Background("#f0f4fb").Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                .Padding(4).AlignCenter()
                .Text("*** Nothing Follows ***")
                .FontSize(8.5f).Italic().FontColor(Colors.Grey.Darken2);
        });

        // ── Supplier line ──
        if (!string.IsNullOrWhiteSpace(data.Supplier))
        {
            col.Item().PaddingTop(5).PaddingLeft(2).Text(x =>
            {
                x.Span("Supplier: ").FontSize(9).Bold().FontColor(Navy);
                x.Span(data.Supplier).FontSize(9).Bold().Italic().FontColor("#c2410c");
            });
        }
    }

    // PURPOSE ROW 
    private static void BuildPurposeRow(ColumnDescriptor col, RisData data)
    {
        col.Item().Border(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(5).Row(r =>
        {
            r.ConstantItem(55).Text("Purpose:").FontSize(8.5f).Bold();
            r.RelativeItem().Text(data.Purpose).FontSize(8.5f);
        });
    }

    // SIGNATURE BLOCK
    private static void BuildSignatureBlock(ColumnDescriptor col, RisData data)
    {
        col.Item().Table(t =>
        {
            t.ColumnsDefinition(c =>
            {
                c.RelativeColumn();  // Requested By
                c.RelativeColumn();  // Approved By
                c.RelativeColumn();  // Issued By
                c.RelativeColumn();  // Received By
            });

            string[] roles = { "Requested By", "Approved By", "Issued By", "Received By" };
            string[] names = { data.RequestingOfficer, data.ApprovedBy, data.IssuedBy, data.ReceivedBy };
            string[] desigs = { data.RequestingOfficerDesignation, data.ApprovedByDesignation, data.IssuedByDesignation, data.ReceivedByDesignation };
            string[] offices = { data.RequestingOfficerOffice, data.ApprovedByOffice, data.IssuedByOffice, data.ReceivedByOffice };
            string[] dates = { data.DateRequested.ToString("MMMM dd, yyyy"), "", "", "" };
            string[] dateLbl = { $"Date: {data.DateRequested:MMMM dd, yyyy}", "Date: ___________________", "Date: ___________________", "Date: ___________________" };

            // ── Navy role header row ──
            foreach (var role in roles)
                t.Cell().Background(Navy).Border(0.5f).BorderColor("#03244f")
                    .Padding(6).AlignCenter()
                    .Text(role).FontSize(9).Bold().FontColor(Colors.White);

            // ── Signature space ──
            foreach (var _ in roles)
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .MinHeight(48).Padding(5).AlignCenter().AlignBottom()
                    .Text("Signature over Printed Name")
                    .FontSize(7).Italic().FontColor(Colors.Grey.Lighten1);

            // ── Printed Name ──
            foreach (var name in names)
                t.Cell().Background(Colors.Grey.Lighten5)
                    .Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Padding(5).AlignCenter()
                    .Text(name).FontSize(9).Bold().FontColor(Colors.Black);

            // ── Designation ──
            foreach (var desig in desigs)
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Padding(4).AlignCenter()
                    .Text(desig).FontSize(8).FontColor(Colors.Grey.Darken2);

            // ── School / Office ──
            foreach (var office in offices)
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Padding(4).AlignCenter()
                    .Text(office).FontSize(8).FontColor(Colors.Grey.Darken2);

            // ── Date row ──
            foreach (var d in dateLbl)
                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten1)
                    .Padding(5).Text(d).FontSize(8).FontColor(Colors.Black);
        });
    }

    // FOOTER
    private static void BuildFooter(IContainer container, RisData data)
    {
        container.Column(col =>
        {
            col.Item().Height(2f).Background(Gold);
            col.Item().Height(2.5f).Background(Navy);
            col.Item().PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text(x =>
                {
                    x.Span("RIS No.: ").FontSize(7).Bold().FontColor(Colors.Grey.Darken2);
                    x.Span(data.RisNo).FontSize(7).FontColor(Colors.Black);
                    x.Span("   |   DepEd Schools Division of Lapu-Lapu City")
                        .FontSize(7).FontColor(Colors.Grey.Darken1);
                });
                row.ConstantItem(210).AlignRight().Text(x =>
                {
                    x.Span("Generated: ").FontSize(7).FontColor(Colors.Grey.Darken1);
                    x.Span(DateTime.Now.ToString("MMMM dd, yyyy 'at' hh:mm tt"))
                        .FontSize(7).FontColor(Colors.Black);
                    x.Span("  |  Page ").FontSize(7).FontColor(Colors.Grey.Darken1);
                    x.CurrentPageNumber().FontSize(7).Bold();
                    x.Span(" of ").FontSize(7).FontColor(Colors.Grey.Darken1);
                    x.TotalPages().FontSize(7).Bold();
                });
            });
        });
    }
}