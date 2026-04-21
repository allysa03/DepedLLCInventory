using DepEdLLC.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Colors = QuestPDF.Helpers.Colors;

namespace DepEdLLC.Models
{
    public class IarService
    {
        // ===== SEED DATA =====
        public List<IARRecord> GetSeedIARRecords() => new()
        {
            new IARRecord
            {
                IARNumber             = "IAR-2025-001",
                PONumber              = "PO-2025-050",
                PRNumber              = "PR-2025-010",
                ORNumber              = "OR-2025-001",
                ARNumber              = "AR-2025-001",
                SupplierName          = "TechWorld Supplies Inc.",
                DateIssued            = DateTime.Now.AddDays(-10),
                ItemsCount            = 2,
                TotalAmount           = 75000m,
                AcceptanceStatus      = "Complete",
                Inspectors            = new List<string> { "SHERWIN C. FERRERO", "JEJE M. PEPITO" },
                InspectorRoles        = new List<string> { "Administrative Assistant III", "Admin Assistant III" },
                Receiver              = "JEFFREY J. SEGURA",
                ReceiverRole          = "Administrative Officer IV-Supply",
                RequisitioningOfficer = "ICT Services Unit",
                InspectionDate        = DateTime.Now.AddDays(-10),
                Items = new List<IARItemData>
                {
                    new IARItemData
                    {
                        ItemName       = "Office Chair Executive",
                        Description    = "Ergonomic chair",
                        Quantity       = 1,
                        UnitCost       = 15000m,
                        Classification = "Semi-Expendable-LV",
                        SerialNumber   = "SN-2025-0001",
                        PropertyNumber = "DEPED-SE LV-2025-0001",
                        ICSNumber      = "ICS-LV-2025-01-0001"   // was PropertySticker
                    },
                    new IARItemData
                    {
                        ItemName        = "Printer Toner Cartridge",
                        Description     = "HP CF283A Black",
                        Quantity        = 10,
                        UnitCost        = 3000m,
                        Classification  = "Consumable",
                        SerialNumber    = "N/A",
                        PropertyNumber  = "N/A",
                        StockCardNumber = "SC-2025-001"
                    }
                }
            },
            new IARRecord
            {
                IARNumber             = "IAR-2025-002",
                PONumber              = "PO-2025-051",
                PRNumber              = "PR-2025-011",
                ORNumber              = "OR-2025-002",
                ARNumber              = "AR-2025-002",
                SupplierName          = "Office Depot Manila",
                DateIssued            = DateTime.Now.AddDays(-5),
                ItemsCount            = 1,
                TotalAmount           = 275000m,
                AcceptanceStatus      = "Complete",
                Inspectors            = new List<string> { "RICARDO T. CAYACAP JR." },
                InspectorRoles        = new List<string> { "Acting Administrative Officer V" },
                Receiver              = "JEFFREY J. SEGURA",
                ReceiverRole          = "Administrative Officer IV-Supply",
                RequisitioningOfficer = "Administrative Services",
                InspectionDate        = DateTime.Now.AddDays(-5),
                Items = new List<IARItemData>
                {
                    new IARItemData
                    {
                        ItemName       = "Desktop Computer",
                        Description    = "Intel i7, 16GB RAM",
                        Quantity       = 1,
                        UnitCost       = 55000m,
                        Classification = "PPE",
                        SerialNumber   = "SN-2025-0003",
                        PropertyNumber = "DEPED-DIV-2025-0003",
                        ICSNumber      = "PAR-2025-01-0003"       // was PropertySticker
                    }
                }
            }
        };

        public List<POData> GetSeedPOs() => new()
        {
            new POData
            {
                Id = 1, PONumber = "PO-2025-052", PRNumber = "PR-2025-012",
                SupplierName = "TechWorld Supplies Inc.", Office = "ICT Services",
                TotalAmount = 150000m, PODate = DateTime.Now.AddDays(-3), Status = "Paid",
                Items = new List<POItemData>
                {
                    new POItemData { ItemName = "Laptop Dell Latitude 5420", Description = "Intel i5, 8GB RAM, 256GB SSD", Quantity = 3, UnitCost = 45000m, Classification = "PPE", Category = "Computer Equipment" },
                    new POItemData { ItemName = "External Hard Drive 2TB", Description = "Seagate Backup Plus", Quantity = 5, UnitCost = 3000m, Classification = "Semi-Expendable-LV", Category = "Storage Device" }
                }
            },
            new POData
            {
                Id = 2, PONumber = "PO-2025-053", PRNumber = "PR-2025-013",
                SupplierName = "Office Depot Manila", Office = "Administrative Services",
                TotalAmount = 25000m, PODate = DateTime.Now.AddDays(-2), Status = "Paid",
                Items = new List<POItemData>
                {
                    new POItemData { ItemName = "Printer Toner Cartridge", Description = "HP CF283A Black Toner", Quantity = 10, UnitCost = 2500m, Classification = "Consumable", Category = "Office Supplies" }
                }
            },
            new POData
            {
                Id = 3, PONumber = "PO-2025-054", PRNumber = "PR-2025-014",
                SupplierName = "Furniture Plus Corporation", Office = "Office of the Schools Division Superintendent",
                TotalAmount = 180000m, PODate = DateTime.Now.AddDays(-1), Status = "Paid",
                Items = new List<POItemData>
                {
                    new POItemData { ItemName = "Executive Office Table", Description = "Wooden office table with drawers", Quantity = 2, UnitCost = 55000m, Classification = "PPE", Category = "Furniture" },
                    new POItemData { ItemName = "Ergonomic Office Chair", Description = "Mesh back, adjustable height", Quantity = 5, UnitCost = 14000m, Classification = "Semi-Expendable-LV", Category = "Furniture" }
                }
            }
        };

        // ===== CLASSIFICATION =====
        public string GetAutoClassification(decimal unitCost)
        {
            if (unitCost < 1000) return "Consumable";
            if (unitCost < 50000) return "Semi-Expendable-LV";
            return "Semi-Expendable-HV";
        }

        public string GetClassificationSelectClass(string classification) => classification switch
        {
            "Consumable" => "select-consumable",
            "Semi-Expendable-LV" => "select-semi-lv",
            "Semi-Expendable-HV" => "select-semi-hv",
            "PPE" => "select-ppe",
            _ => ""
        };

        public void OnClassificationChanged(IARItemData item)
        {
            if (item.Classification == "Consumable")
            {
                item.SerialNumber = "N/A";
                item.PropertyNumber = "N/A";
                item.StockCardNumber = string.Empty;
                item.ICSNumber = string.Empty;
            }
            else
            {
                item.StockCardNumber = string.Empty;
                item.ICSNumber = string.Empty;
                if (item.SerialNumber == "N/A") item.SerialNumber = string.Empty;
            }
        }

        // ===== ITEM EXPANSION =====
        public List<IARItemData> ExpandItemsForIndividualSerials(List<IARItemData> sourceItems)
        {
            var expanded = new List<IARItemData>();
            foreach (var item in sourceItems)
            {
                for (int i = 1; i <= item.Quantity; i++)
                {
                    expanded.Add(new IARItemData
                    {
                        ItemName = $"{item.ItemName} (#{i})",
                        OriginalItemName = item.ItemName,
                        Description = item.Description,
                        Quantity = 1,
                        Unit = item.Unit,
                        UnitCost = item.UnitCost,
                        Classification = string.Empty,
                        SerialNumber = string.Empty,
                        PropertyNumber = string.Empty,
                        StockCardNumber = string.Empty,
                        ICSNumber = string.Empty
                    });
                }
            }
            return expanded;
        }

        // ===== BULK GROUPING =====
        public List<BulkItemData> GetBulkItems(List<IARItemData> items)
        {
            return items
                .GroupBy(i => new {
                    ItemName = !string.IsNullOrEmpty(i.OriginalItemName) ? i.OriginalItemName : i.ItemName,
                    i.Description,
                    i.Unit,
                    i.UnitCost,
                    i.Classification
                })
                .Select(g => new BulkItemData
                {
                    ItemName = g.Key.ItemName,
                    Description = g.Key.Description,
                    Unit = g.Key.Unit,
                    UnitCost = g.Key.UnitCost,
                    TotalQty = g.Sum(i => i.Quantity),
                    Classification = g.Key.Classification,
                    ICSNumber = g.FirstOrDefault()?.ICSNumber ?? string.Empty
                })
                .ToList();
        }

        // ===== AUTO-GENERATE PROPERTY NUMBERS =====
        public void AutoGeneratePropertyNumbers(List<IARItemData> items)
        {
            int year = DateTime.Now.Year;
            int month = DateTime.Now.Month;
            int counter = 1;

            foreach (var item in items)
            {
                if (string.IsNullOrWhiteSpace(item.SerialNumber) && item.Classification != "Consumable")
                    item.SerialNumber = $"SN-{year}-{counter:D4}";

                if (item.Classification == "PPE")
                {
                    item.PropertyNumber = $"DEPED-DIV-{year}-{counter:D4}";
                    item.ICSNumber = $"PAR-{year}-{month:D2}-{counter:D4}";   // tbl_property_cards
                }
                else if (item.Classification == "Semi-Expendable-HV")
                {
                    item.PropertyNumber = $"DEPED-SE-HV-{year}-{counter:D4}";
                    item.ICSNumber = $"ICS-HV-{year}-{month:D2}-{counter:D4}"; // tbl_property_cards
                }
                else if (item.Classification == "Semi-Expendable-LV")
                {
                    item.PropertyNumber = $"DEPED-SE-LV-{year}-{counter:D4}";
                    item.ICSNumber = $"ICS-LV-{year}-{month:D2}-{counter:D4}"; // tbl_property_cards
                }
                else // Consumable
                {
                    item.PropertyNumber = "N/A";
                    item.SerialNumber = "N/A";
                    item.ICSNumber = string.Empty;
                }
                counter++;
            }
        }

        // ===== VALIDATION =====
        public bool CanProceedStep2(
            List<IARItemData> expandedItems,
            List<string> selectedInspectors,
            string selectedReceiver,
            string orNumber,
            string arNumber)
        {
            if (expandedItems.Count == 0) return false;
            if (!selectedInspectors.Any(i => !string.IsNullOrWhiteSpace(i))) return false;
            if (selectedInspectors.Any(i => string.IsNullOrWhiteSpace(i))) return false;
            if (string.IsNullOrWhiteSpace(selectedReceiver)) return false;

            // All items must have a classification selected
            if (expandedItems.Any(i => string.IsNullOrWhiteSpace(i.Classification))) return false;

            var nonConsumable = expandedItems.Where(i => i.Classification != "Consumable");

            return nonConsumable.All(i => !string.IsNullOrWhiteSpace(i.SerialNumber))
                && expandedItems.All(i => !string.IsNullOrWhiteSpace(i.PropertyNumber))
                && expandedItems
                    .Where(i => i.Classification == "Consumable")
                    .All(i => !string.IsNullOrWhiteSpace(i.StockCardNumber));
        }

        // ===== SEARCH / FILTER =====
        public List<IARRecord> FilterIARRecords(List<IARRecord> records, string searchTerm)
        {
            var filtered = records.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                filtered = filtered.Where(i =>
                    i.IARNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    i.PONumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    i.PRNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (i.ORNumber?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (i.ARNumber?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    i.AcceptanceStatus.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (i.RequisitioningOfficer?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
            }
            return filtered.OrderByDescending(i => i.DateIssued).ToList();
        }

        public List<POData> FilterPOsByOffice(List<POData> allPOs, string office)
        {
            return office == "All"
                ? allPOs.ToList()
                : allPOs.Where(p => p.Office == office).ToList();
        }

        public List<POData> SortPOs(List<POData> pos, string field, bool ascending)
        {
            return field switch
            {
                "SupplierName" => ascending ? pos.OrderBy(p => p.SupplierName).ToList() : pos.OrderByDescending(p => p.SupplierName).ToList(),
                "Office" => ascending ? pos.OrderBy(p => p.Office).ToList() : pos.OrderByDescending(p => p.Office).ToList(),
                "TotalAmount" => ascending ? pos.OrderBy(p => p.TotalAmount).ToList() : pos.OrderByDescending(p => p.TotalAmount).ToList(),
                _ => ascending ? pos.OrderBy(p => p.PONumber).ToList() : pos.OrderByDescending(p => p.PONumber).ToList()
            };
        }

        // ===== IAR NUMBER GENERATION =====
        public string GenerateIARNumber(int existingCount)
        {
            int year = DateTime.Now.Year;
            int seq = existingCount + 1;
            return $"IAR-{year}-{seq:D3}";
        }

        // ===== PDF =====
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

        // ===== PDF GENERATION =====
        public byte[] GenerateIARPdf(IARRecord iar, List<IARItemData> items)
        {
            var bulkItems = GetBulkItems(items);
            var labelColor = Colors.Grey.Darken2;
            var borderColor = Colors.Grey.Lighten1;
            var dividerColor = Colors.Grey.Lighten2;

            var inspectorList = iar.Inspectors?.Count > 0 ? iar.Inspectors : new List<string> { iar.Inspector ?? "—" };
            var inspectorRoles = iar.InspectorRoles?.Count > 0 ? iar.InspectorRoles : new List<string>();
            var receiverRole = !string.IsNullOrWhiteSpace(iar.ReceiverRole) ? iar.ReceiverRole : "Acceptance Officer";

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Calibri"));

                    // ---- HEADER ----
                    page.Header().Column(column =>
                    {
                        column.Item().PaddingBottom(8).Row(row =>
                        {
                            row.ConstantItem(80).AlignLeft()
                                .Image(GetLogoBytes("republic_logo.png")).FitArea();

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().AlignCenter().Text("Republic of the Philippines").FontSize(10);
                                c.Item().AlignCenter().Text("DEPARTMENT OF EDUCATION").FontSize(14).Bold();
                                c.Item().AlignCenter().Text("Region VII - Central Visayas").FontSize(10);
                                c.Item().AlignCenter().Text("SCHOOLS DIVISION OF LAPU-LAPU CITY").FontSize(12).Bold();
                                c.Item().PaddingTop(15).AlignCenter()
                                    .Text("INSPECTION AND ACCEPTANCE REPORT")
                                    .FontSize(16).Bold().FontColor(Colors.Black);
                            });

                            row.ConstantItem(80).AlignRight()
                                .Image(GetLogoBytes("logo.png")).FitArea();
                        });

                        column.Item().PaddingTop(12).LineHorizontal(2f).LineColor(Colors.Black);
                    });

                    // ---- CONTENT ----
                    page.Content().Column(column =>
                    {
                        // IAR DETAILS BOX
                        column.Item().PaddingTop(18).Border(1).BorderColor(borderColor).Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(1.4f);
                                cols.RelativeColumn(2f);
                                cols.ConstantColumn(1);
                                cols.RelativeColumn(1.4f);
                                cols.RelativeColumn(2f);
                            });

                            table.Cell().ColumnSpan(5)
                                .Background(Colors.Grey.Lighten4)
                                .BorderBottom(1).BorderColor(borderColor)
                                .Padding(8)
                                .Text("IAR DETAILS")
                                .FontSize(8).Bold().FontColor(Colors.Grey.Darken3)
                                .LetterSpacing(1).FontFamily("Arial");

                            void DetailRow(string la, string va, string lb, string vb)
                            {
                                table.Cell().BorderBottom(1).BorderColor(dividerColor)
                                    .PaddingLeft(10).PaddingVertical(7)
                                    .Text(la).FontSize(8).FontColor(labelColor);
                                table.Cell().BorderBottom(1).BorderColor(dividerColor)
                                    .PaddingVertical(7)
                                    .Text(va).FontSize(9).Bold();
                                table.Cell().BorderBottom(1).BorderColor(dividerColor)
                                    .Background(borderColor).Text("");
                                table.Cell().BorderBottom(1).BorderColor(dividerColor)
                                    .PaddingLeft(10).PaddingVertical(7)
                                    .Text(lb).FontSize(8).FontColor(labelColor);
                                table.Cell().BorderBottom(1).BorderColor(dividerColor)
                                    .PaddingVertical(7)
                                    .Text(vb).FontSize(9).Bold();
                            }

                            DetailRow("IAR Number:", iar.IARNumber,
                                      "Date Issued:", iar.DateIssued.ToString("MMMM dd, yyyy"));
                            DetailRow("PO Number:", iar.PONumber,
                                      "OR Number:", string.IsNullOrWhiteSpace(iar.ORNumber) ? "—" : iar.ORNumber);
                            DetailRow("AR Number:", string.IsNullOrWhiteSpace(iar.ARNumber) ? "—" : iar.ARNumber,
                                      "Acceptance:", iar.AcceptanceStatus == "Complete" ? "Complete" : "Partial");
                            DetailRow("Req. Officer / Dept.:", iar.RequisitioningOfficer ?? "—",
                                      "Supplier:", string.IsNullOrWhiteSpace(iar.SupplierName) ? "—" : iar.SupplierName);
                        });

                        column.Item().PaddingTop(24).PaddingBottom(6)
                            .Text("ITEMS RECEIVED AND ACCEPTED")
                            .FontSize(9).Bold().FontColor(Colors.Grey.Darken3)
                            .LetterSpacing(1).FontFamily("Arial");

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(24);   // #
                                cols.RelativeColumn(3.5f); // Item Name
                                cols.RelativeColumn(3f);   // Description
                                cols.ConstantColumn(40);   // Unit
                                cols.ConstantColumn(36);   // Qty
                            });

                            table.Header(header =>
                            {
                                void H(string text, bool right = false) =>
                                    header.Cell()
                                        .BorderBottom(1.5f).BorderColor(Colors.Black)
                                        .PaddingVertical(7).PaddingHorizontal(4)
                                        .Element(e => right ? e.AlignRight() : e.AlignLeft())
                                        .Text(text).FontSize(8).Bold().FontColor(Colors.Black);

                                H("#"); H("ITEM NAME"); H("DESCRIPTION");
                                H("UNIT"); H("QTY");
                            });

                            int n = 1;
                            foreach (var bulk in bulkItems)
                            {
                                var rowBg = n % 2 == 0 ? Colors.Grey.Lighten5 : Colors.White;

                                table.Cell().Background(rowBg).BorderBottom(1).BorderColor(dividerColor)
                                    .PaddingVertical(8).PaddingHorizontal(4).AlignCenter()
                                    .Text(n.ToString()).FontSize(9).FontColor(labelColor);
                                table.Cell().Background(rowBg).BorderBottom(1).BorderColor(dividerColor)
                                    .PaddingVertical(8).PaddingHorizontal(4)
                                    .Text(bulk.ItemName).FontSize(9).Bold();
                                table.Cell().Background(rowBg).BorderBottom(1).BorderColor(dividerColor)
                                    .PaddingVertical(8).PaddingHorizontal(4)
                                    .Text(bulk.Description).FontSize(8).FontColor(labelColor);
                                table.Cell().Background(rowBg).BorderBottom(1).BorderColor(dividerColor)
                                    .PaddingVertical(8).PaddingHorizontal(4).AlignCenter()
                                    .Text(string.IsNullOrWhiteSpace(bulk.Unit) ? "pc" : bulk.Unit).FontSize(9);
                                table.Cell().Background(rowBg).BorderBottom(1).BorderColor(dividerColor)
                                    .PaddingVertical(8).PaddingHorizontal(4).AlignCenter()
                                    .Text(bulk.TotalQty.ToString()).FontSize(9);
                                n++;
                            }
                        });

                        // SIGNATURE BLOCK
                        column.Item().PaddingTop(30).Border(1).BorderColor(Colors.Black).Row(row =>
                        {
                            row.RelativeItem().BorderRight(1).BorderColor(Colors.Black).Padding(10).Column(col =>
                            {
                                col.Item().Text("INSPECTION").FontSize(9).Bold().FontFamily("Arial");
                                col.Item().PaddingTop(4)
                                    .Text($"Date Inspected: {(iar.InspectionDate.HasValue ? iar.InspectionDate.Value.ToString("MMMM dd, yyyy") : "")}")
                                    .FontSize(8).FontColor(labelColor);

                                for (int idx = 0; idx < inspectorList.Count; idx++)
                                {
                                    var inspectorName = inspectorList[idx];
                                    var inspectorRole = idx < inspectorRoles.Count
                                        ? inspectorRoles[idx]
                                        : "Inspection Officer";

                                    col.Item().PaddingTop(18)
                                        .BorderBottom(1).BorderColor(Colors.Black).Text("");
                                    col.Item().PaddingTop(3).AlignCenter()
                                        .Text(inspectorName).FontSize(8).Bold();
                                    col.Item().AlignCenter()
                                        .Text(inspectorRole).FontSize(7).FontColor(labelColor);
                                }
                            });

                            row.RelativeItem().Padding(10).Column(col =>
                            {
                                col.Item().Text("ACCEPTANCE").FontSize(9).Bold().FontFamily("Arial");
                                col.Item().PaddingTop(4)
                                    .Text("Date Received: ________________________")
                                    .FontSize(8).FontColor(labelColor);

                                col.Item().PaddingTop(28)
                                    .BorderBottom(1).BorderColor(Colors.Black).Text("");
                                col.Item().PaddingTop(3).AlignCenter()
                                    .Text(iar.Receiver ?? "________________________").FontSize(8).Bold();
                                col.Item().AlignCenter()
                                    .Text(receiverRole).FontSize(7).FontColor(labelColor);
                                col.Item().PaddingTop(8)
                                    .Text("Date: _________________").FontSize(8).FontColor(labelColor);
                            });
                        });
                    });

                    // ---- FOOTER ----
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Generated on ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.Span($"{DateTime.Now:MMMM dd, yyyy 'at' hh:mm tt}").FontSize(8);
                        text.Span(" | System-generated document.")
                            .FontSize(8).Italic().FontColor(Colors.Grey.Medium);
                    });
                });
            }).GeneratePdf();
        }
    }
}