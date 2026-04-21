using Npgsql;
using DepEdLLC.Data;
using DepEdLLC.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace DepEdLLC.Services
{
    public class PurchaseRequestService
    {
        private readonly string _connectionString;

        public PurchaseRequestService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // ── connection helper ────────────────────────────────────────────
        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        // ── GET ALL — list view ──────────────────────────────────────────
        // Columns: Id, PRNumber, MRFNumber, Department, DateCreated,
        //          Status, ItemCount, TotalAmount, Purpose
        public async Task<List<PurchaseRequestListView>> GetAllPurchaseRequestsAsync()
        {
            const string sql = @"
                SELECT
                    MIN(id)                      AS ""Id"",
                    ""prNumber""                 AS ""PRNumber"",
                    MIN(""mrfNumber"")            AS ""MRFNumber"",
                    MIN(""dept"")                AS ""Department"",
                    MIN(""createdAt"")           AS ""DateCreated"",
                    MIN(""status"")              AS ""Status"",
                    COUNT(*)                     AS ""ItemCount"",
                    SUM(""cost"" * ""quantity"") AS ""TotalAmount"",
                    MIN(""purpose"")             AS ""Purpose""
                FROM ""item_pr""
                GROUP BY ""prNumber""
                ORDER BY MIN(""createdAt"") DESC";

            var list = new List<PurchaseRequestListView>();

            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new PurchaseRequestListView
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    PRNumber = reader.GetString(reader.GetOrdinal("PRNumber")),
                    MRFNumber = reader.IsDBNull(reader.GetOrdinal("MRFNumber")) ? "" : reader.GetString(reader.GetOrdinal("MRFNumber")),
                    Department = reader.GetString(reader.GetOrdinal("Department")),
                    DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    ItemCount = Convert.ToInt32(reader["ItemCount"]),
                    TotalAmount = reader.IsDBNull(reader.GetOrdinal("TotalAmount")) ? 0 : reader.GetDouble(reader.GetOrdinal("TotalAmount")),
                    Purpose = reader.IsDBNull(reader.GetOrdinal("Purpose")) ? "" : reader.GetString(reader.GetOrdinal("Purpose"))
                });
            }

            return list;
        }

        // ── GET BY ID — detail modal, all sig-block fields ───────────────
        public async Task<PurchaseRequestListView?> GetPurchaseRequestByIdAsync(int id)
        {
            const string sql = @"
                SELECT
                    MIN(id)                      AS ""Id"",
                    ""prNumber""                 AS ""PRNumber"",
                    MIN(""mrfNumber"")            AS ""MRFNumber"",
                    MIN(""dept"")                AS ""Department"",
                    MIN(""createdAt"")           AS ""DateCreated"",
                    MIN(""status"")              AS ""Status"",
                    MIN(""purpose"")             AS ""Purpose"",
                    MIN(""saiNumber"")           AS ""SAINumber"",
                    MIN(""alobsNumber"")         AS ""ALOBSNumber"",
                    MIN(""reqOffice"")           AS ""Section"",
                    MIN(""createdByname"")       AS ""RequestedByName"",
                    MIN(""createdBy"")           AS ""RequestedById"",
                    MIN(""createdByOffice"")     AS ""RequestedByDesignation"",
                    MIN(""approveByname"")       AS ""ApprovedByName"",
                    MIN(""approveBy"")           AS ""ApprovedById"",
                    MIN(""approveByOffice"")     AS ""ApprovedByDesignation"",
                    MIN(""signedOffBy"")         AS ""FundsAvailable"",
                    COUNT(*)                     AS ""ItemCount"",
                    SUM(""cost"" * ""quantity"") AS ""TotalAmount""
                FROM ""item_pr""
                WHERE ""prNumber"" = (
                    SELECT ""prNumber"" FROM ""item_pr"" WHERE id = @Id LIMIT 1
                )
                GROUP BY ""prNumber""";

            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            await using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync()) return null;

            return new PurchaseRequestListView
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                PRNumber = reader.GetString(reader.GetOrdinal("PRNumber")),
                MRFNumber = reader.IsDBNull(reader.GetOrdinal("MRFNumber")) ? "" : reader.GetString(reader.GetOrdinal("MRFNumber")),
                Department = reader.GetString(reader.GetOrdinal("Department")),
                DateCreated = reader.GetDateTime(reader.GetOrdinal("DateCreated")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                Purpose = reader.IsDBNull(reader.GetOrdinal("Purpose")) ? "" : reader.GetString(reader.GetOrdinal("Purpose")),
                SAINumber = reader.IsDBNull(reader.GetOrdinal("SAINumber")) ? "" : reader.GetString(reader.GetOrdinal("SAINumber")),
                ALOBSNumber = reader.IsDBNull(reader.GetOrdinal("ALOBSNumber")) ? "" : reader.GetString(reader.GetOrdinal("ALOBSNumber")),
                Section = reader.IsDBNull(reader.GetOrdinal("Section")) ? 0 : reader.GetInt32(reader.GetOrdinal("Section")),
                RequestedByName = reader.IsDBNull(reader.GetOrdinal("RequestedByName")) ? 0 : reader.GetInt32(reader.GetOrdinal("RequestedByName")),
                RequestedById = reader.IsDBNull(reader.GetOrdinal("RequestedById")) ? 0 : reader.GetInt32(reader.GetOrdinal("RequestedById")),
                RequestedByDesignation = reader.IsDBNull(reader.GetOrdinal("RequestedByDesignation")) ? 0 : reader.GetInt32(reader.GetOrdinal("RequestedByDesignation")),
                ApprovedByName = reader.IsDBNull(reader.GetOrdinal("ApprovedByName")) ? 0 : reader.GetInt32(reader.GetOrdinal("ApprovedByName")),
                ApprovedById = reader.IsDBNull(reader.GetOrdinal("ApprovedById")) ? 0 : reader.GetInt32(reader.GetOrdinal("ApprovedById")),
                ApprovedByDesignation = reader.IsDBNull(reader.GetOrdinal("ApprovedByDesignation")) ? 0 : reader.GetInt32(reader.GetOrdinal("ApprovedByDesignation")),
                FundsAvailable = reader.IsDBNull(reader.GetOrdinal("FundsAvailable")) ? 0 : reader.GetInt32(reader.GetOrdinal("FundsAvailable")),
                ItemCount = Convert.ToInt32(reader["ItemCount"]),
                TotalAmount = reader.IsDBNull(reader.GetOrdinal("TotalAmount")) ? 0 : reader.GetDouble(reader.GetOrdinal("TotalAmount"))
            };
        }

        // ── GET ITEMS — items table + RFQ PDF ────────────────────────────
        public async Task<List<PurchaseRequestItem>> GetItemsByPRNumber(string prNumber)
        {
            const string sql = @"
                SELECT
                    id              AS ""Id"",
                    ""prNumber""    AS ""PRNumber"",
                    quantity        AS ""Quantity"",
                    unit            AS ""Unit"",
                    description     AS ""Description"",
                    cost            AS ""Cost"",
                    stocknumber     AS ""stocknumber""
                FROM ""item_pr""
                WHERE ""prNumber"" = @PRNumber
                ORDER BY id";

            var list = new List<PurchaseRequestItem>();

            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PRNumber", prNumber);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new PurchaseRequestItem
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    PRNumber = reader.GetString(reader.GetOrdinal("PRNumber")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    Unit = reader.GetInt32(reader.GetOrdinal("Unit")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    Cost = reader.GetDouble(reader.GetOrdinal("Cost")),
                    stocknumber = reader.IsDBNull(reader.GetOrdinal("stocknumber")) ? "" : reader.GetString(reader.GetOrdinal("stocknumber"))
                });
            }

            return list;
        }

        // ── CREATE PR ────────────────────────────────────────────────────
        public async Task CreatePurchaseRequestAsync(NewPrForm form, int createdById, int createdByName, int createdByOffice)
        {
            const string countSql = @"SELECT COUNT(DISTINCT ""prNumber"") FROM ""item_pr""";

            await using var conn = GetConnection();
            await conn.OpenAsync();

            await using var countCmd = new NpgsqlCommand(countSql, conn);
            var count = Convert.ToInt32(await countCmd.ExecuteScalarAsync());
            var prNumber = $"PR-{DateTime.Now.Year}-{(count + 1):D3}";

            await InsertPrRowsAsync(conn, form, prNumber, createdById, createdByName, createdByOffice);
        }

        // ── CREATE PR WITH EXPLICIT NUMBER (edit flow) ───────────────────
        public async Task CreatePurchaseRequestWithNumberAsync(NewPrForm form, string prNumber, int createdById, int createdByName, int createdByOffice)
        {
            await using var conn = GetConnection();
            await conn.OpenAsync();
            await InsertPrRowsAsync(conn, form, prNumber, createdById, createdByName, createdByOffice);
        }

        private async Task InsertPrRowsAsync(NpgsqlConnection conn, NewPrForm form, string prNumber, int createdById, int createdByName, int createdByOffice)
        {
            const string insertSql = @"
                INSERT INTO ""item_pr""
                    (""prNumber"", ""mrfNumber"", ""createdBy"", ""createdAt"",
                     ""approveBy"", ""approvedAt"", ""signedOffBy"", ""signedOffDate"",
                     ""reqOffice"", quantity, unit, description, cost, purpose,
                     ""saiNumber"", ""alobsNumber"", dept, stocknumber,
                     ""createdByOffice"", ""approveByOffice"", status,
                     ""createdByname"", ""approveByname"")
                VALUES
                    (@PRNumber, @MRFNumber, @CreatedById, NOW(),
                     @ApprovedById, NOW(), @SignedOffBy, NOW(),
                     @Section, @Quantity, @Unit, @Description, @Cost, @Purpose,
                     @SAINumber, @ALOBSNumber, @Department, @StockNumber,
                     @CreatedByOffice, @Section, 'Pending',
                     @CreatedByName, @ApprovedById)";

            await using var tx = await conn.BeginTransactionAsync();

            foreach (var item in form.Items)
            {
                await using var cmd = new NpgsqlCommand(insertSql, conn, tx);
                cmd.Parameters.AddWithValue("@PRNumber", prNumber);
                cmd.Parameters.AddWithValue("@MRFNumber", (object?)form.MRFNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedById", createdById);
                cmd.Parameters.AddWithValue("@ApprovedById", form.ApprovedById == 0 ? (object)DBNull.Value : form.ApprovedById);
                cmd.Parameters.AddWithValue("@SignedOffBy", form.SignedOffBy == 0 ? (object)DBNull.Value : form.SignedOffBy);
                cmd.Parameters.AddWithValue("@Section", form.Section == 0 ? (object)DBNull.Value : form.Section);
                cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                cmd.Parameters.AddWithValue("@Unit", item.Unit);
                cmd.Parameters.AddWithValue("@Description", item.Description);
                cmd.Parameters.AddWithValue("@Cost", item.Cost);
                cmd.Parameters.AddWithValue("@Purpose", form.Purpose);
                cmd.Parameters.AddWithValue("@SAINumber", string.IsNullOrEmpty(form.SAINumber) ? "" : form.SAINumber);
                cmd.Parameters.AddWithValue("@ALOBSNumber", string.IsNullOrEmpty(form.ALOBSNumber) ? "" : form.ALOBSNumber);
                cmd.Parameters.AddWithValue("@Department", form.Department);
                cmd.Parameters.AddWithValue("@StockNumber", string.IsNullOrEmpty(item.StockNumber) ? "" : item.StockNumber);
                cmd.Parameters.AddWithValue("@CreatedByOffice", createdByOffice);
                cmd.Parameters.AddWithValue("@CreatedByName", createdByName);
                await cmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
        }

        // ── UPDATE STATUS ────────────────────────────────────────────────
        public async Task UpdatePrStatusAsync(string prNumber, string status)
        {
            const string sql = @"
                UPDATE ""item_pr""
                SET status = @Status
                WHERE ""prNumber"" = @PRNumber";

            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@PRNumber", prNumber);
            await cmd.ExecuteNonQueryAsync();
        }

        // ── DELETE PR ────────────────────────────────────────────────────
        public async Task DeletePurchaseRequestAsync(string prNumber)
        {
            const string sql = @"
                DELETE FROM ""item_pr""
                WHERE ""prNumber"" = @PRNumber AND status = 'Pending'";

            await using var conn = GetConnection();
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PRNumber", prNumber);
            await cmd.ExecuteNonQueryAsync();
        }

        // ── PDF helper ───────────────────────────────────────────────────
        private byte[] GetLogoBytes(string fileName)
        {
            using var stream = FileSystem.OpenAppPackageFileAsync($"wwwroot/images/{fileName}").Result;
            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }

        // ── RFQ PDF generation ───────────────────────────────────────────
        public Task<byte[]> GenerateRfqPdfAsync(RfqPdfData data)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            const string NavyHex = "#052767";
            const string GoldHex = "#c8a951";
            const string White = "#ffffff";
            const string Black = "#000000";
            const string GreyDark1 = "#374151";
            const string GreyDark2 = "#6b7280";
            const string GreyLight1 = "#d1d5db";
            const string GreyLight2 = "#e5e7eb";
            const string GreyLight4 = "#f3f4f6";
            const string RowAlt = "#f0f4ff";

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.MarginTop(24);
                    page.MarginBottom(18);
                    page.MarginHorizontal(30);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Calibri"));

                    // ── HEADER ───
                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.ConstantItem(64).AlignMiddle()
                                .Image(GetLogoBytes("republic_logo.png")).FitArea();

                            row.RelativeItem().AlignMiddle().Column(c =>
                            {
                                c.Item().AlignCenter().Text("Republic of the Philippines")
                                    .FontSize(8).FontColor(GreyDark2);
                                c.Item().AlignCenter().Text("DEPARTMENT OF EDUCATION")
                                    .FontSize(13).Bold().FontColor(NavyHex);
                                c.Item().AlignCenter().Text("Region VII – Central Visayas")
                                    .FontSize(8).FontColor(GreyDark2);
                                c.Item().AlignCenter().Text("SCHOOLS DIVISION OF LAPU-LAPU CITY")
                                    .FontSize(10).Bold().FontColor(NavyHex);
                                c.Item().PaddingTop(6).AlignCenter()
                                    .Text("REQUEST FOR QUOTATION")
                                    .FontSize(14).Bold().FontColor(Black);
                            });

                            row.ConstantItem(64).AlignMiddle()
                                .Image(GetLogoBytes("logo.png")).FitArea();
                        });

                        col.Item().PaddingTop(8).Height(2.5f).Background(NavyHex);
                        col.Item().Height(1.5f).Background(GoldHex);
                        col.Item().PaddingTop(6);
                    });

                    // ── CONTENT ───
                    page.Content().Column(col =>
                    {
                        col.Item().PaddingBottom(6).Table(t =>
                        {
                            t.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(3);
                                c.RelativeColumn(3);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                            });

                            void MetaCell(string label, string value) =>
                                t.Cell().Border(0.5f).BorderColor(GreyLight1)
                                    .Background(GreyLight4).Padding(5).Column(c =>
                                    {
                                        c.Item().Text(label).FontSize(7).FontColor(GreyDark1).Bold();
                                        c.Item().Text(string.IsNullOrEmpty(value) ? "—" : value)
                                            .FontSize(9).Bold().FontColor(Black);
                                    });

                            //MetaCell("RFQ NUMBER", data.RfqNumber);
                            MetaCell("BASED ON PR", data.PRNumber);
                            MetaCell("DATE OF RFQ", data.RfqDate.ToString("MMMM dd, yyyy"));
                            MetaCell("DEADLINE FOR SUBMISSION", data.Deadline.ToString("MMMM dd, yyyy"));
                        });

                        col.Item().PaddingBottom(6).Column(c =>
                        {
                            c.Item().Background(NavyHex).Padding(5)
                                .Text("INVITED SUPPLIERS")
                                .Bold().FontSize(8).FontColor(White).LetterSpacing(0.5f);

                            c.Item().Table(t =>
                            {
                                t.ColumnsDefinition(cd =>
                                {
                                    cd.ConstantColumn(20);
                                    cd.RelativeColumn(3);
                                    cd.RelativeColumn(3);
                                    cd.RelativeColumn(4);
                                });

                                foreach (var h in new[] { "#", "Company Name", "Contact Person", "Email Address" })
                                    t.Cell().Background("#dce8f5").Border(0.5f).BorderColor(GreyLight1)
                                        .Padding(4).AlignCenter().AlignMiddle()
                                        .Text(h).Bold().FontSize(7.5f).FontColor(NavyHex);

                                int sn = 1;
                                foreach (var sup in data.Suppliers)
                                {
                                    string bg = sn % 2 == 0 ? RowAlt : White;
                                    t.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).Padding(4).AlignCenter().AlignMiddle().Text(sn.ToString()).FontSize(8).FontColor(GreyDark2);
                                    t.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).Padding(4).AlignMiddle().Text(sup.CompanyName).Bold().FontSize(8).FontColor(Black);
                                    t.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).Padding(4).AlignMiddle().Text(sup.ContactPerson).FontSize(8).FontColor(Black);
                                    t.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).Padding(4).AlignMiddle().Text(sup.Email).FontSize(8).FontColor("#1d4ed8");
                                    sn++;
                                }
                            });
                        });

                        col.Item().PaddingBottom(8).Column(c =>
                        {
                            c.Item().Background(NavyHex).Padding(5)
                                .Text("ITEMS / SPECIFICATIONS")
                                .Bold().FontSize(8).FontColor(White).LetterSpacing(0.5f);

                            c.Item().Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.ConstantColumn(20);
                                    cols.ConstantColumn(28);
                                    cols.ConstantColumn(35);
                                    cols.RelativeColumn(5);
                                    cols.ConstantColumn(65);
                                    cols.ConstantColumn(70);
                                });

                                foreach (var h in new[] { "#", "Qty", "Unit", "Description / Specifications", "Unit Cost", "Total Amount" })
                                    table.Cell().Background(NavyHex).Border(0.5f).BorderColor("#03244f")
                                        .Padding(4).AlignCenter().AlignMiddle()
                                        .Text(h).FontColor(White).Bold().FontSize(7.5f);

                                int n = 1;
                                foreach (var item in data.Items)
                                {
                                    string bg = n % 2 == 0 ? RowAlt : White;
                                    table.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle().Text(n.ToString()).FontSize(7.5f).FontColor(GreyDark2);
                                    table.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle().Text(item.Quantity.ToString()).Bold().FontSize(8).FontColor(Black);
                                    table.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).MinHeight(16).Padding(3).AlignCenter().AlignMiddle().Text(item.Unit.ToString()).FontSize(7.5f).FontColor(Black);
                                    table.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).MinHeight(16).Padding(3).AlignMiddle().Text(item.Description).FontSize(8).FontColor(Black);
                                    table.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).MinHeight(16).Padding(3).AlignRight().AlignMiddle().Text($"₱{item.Cost:N2}").FontSize(7.5f).FontColor(Black);
                                    table.Cell().Border(0.5f).BorderColor(GreyLight2).Background(bg).MinHeight(16).Padding(3).AlignRight().AlignMiddle().Text($"₱{item.Cost * item.Quantity:N2}").Bold().FontSize(7.5f).FontColor(NavyHex);
                                    n++;
                                }

                                for (int i = 0; i < 5; i++)
                                    table.Cell().Border(0.5f).BorderColor(NavyHex)
                                        .Background("#dce8f5").Padding(4).AlignRight().AlignMiddle()
                                        .Text(i == 4 ? "GRAND TOTAL" : "").FontSize(8).Bold().FontColor(NavyHex);

                                table.Cell().Border(0.5f).BorderColor(NavyHex)
                                    .Background("#dce8f5").Padding(4).AlignRight().AlignMiddle()
                                    .Text($"₱{data.Items.Sum(i => i.Cost * i.Quantity):N2}")
                                    .FontSize(8).Bold().FontColor(NavyHex);
                            });
                        });
                    });

                    // ── FOOTER ────
                    page.Footer().Column(col =>
                    {
                        col.Item().Height(1.5f).Background(GoldHex);
                        col.Item().Height(2f).Background(NavyHex);
                        col.Item().PaddingTop(4).Row(row =>
                        {
                            row.RelativeItem().Text(x =>
                            {
                                x.Span("RFQ No.: ").FontSize(7.5f).Bold().FontColor(GreyDark2);
                                //x.Span(data.RfqNumber).FontSize(7.5f).FontColor(Black);
                                x.Span("   |   ").FontSize(7.5f).FontColor(GreyLight1);
                                x.Span("PR No.: ").FontSize(7.5f).FontColor(GreyDark1);
                                x.Span(data.PRNumber).FontSize(7.5f).FontColor(Black);
                                x.Span("   |   DepEd Division of Lapu-Lapu City").FontSize(7.5f).FontColor(GreyDark1);
                            });
                            row.ConstantItem(200).AlignRight().Text(x =>
                            {
                                x.Span("Generated: ").FontSize(7.5f).FontColor(GreyDark1);
                                x.Span(DateTime.Now.ToString("MMMM dd, yyyy 'at' hh:mm tt")).FontSize(7.5f).FontColor(Black);
                                x.Span("  |  Page ").FontSize(7.5f).FontColor(GreyDark1);
                                x.CurrentPageNumber().FontSize(7.5f).Bold();
                                x.Span(" of ").FontSize(7.5f).FontColor(GreyDark1);
                                x.TotalPages().FontSize(7.5f).Bold();
                            });
                        });
                    });
                });
            });

            return Task.FromResult(document.GeneratePdf());
        }
    }
}