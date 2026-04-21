using DepEdLLC.Models;

namespace DepEdLLC.Services
{
    public class PurchaseOrderService
    {
        // Static in-memory storage for demo purposes
        private static List<PurchaseOrder> _purchaseOrders = new();
        private static int _nextId = 1;
        private static int _nextItemId = 1;

        private readonly PurchaseRequestService _purchaseRequestService;

        public PurchaseOrderService(PurchaseRequestService purchaseRequestService)
        {
            _purchaseRequestService = purchaseRequestService;

            // Initialize with sample data if empty
            if (!_purchaseOrders.Any())
            {
                InitializeSampleData();
            }
        }

        private void InitializeSampleData()
        {
            var samplePO = new PurchaseOrder
            {
                Id = _nextId++,
                PONumber = 1,
                PurchaseRequestId = 1,
                PRNumber = 1,
                EndUser = "JAYZIEL SUMALINDO",
                DateCreated = new DateTime(2025, 11, 25),
                ModeOfProcurement = "Direct Acquisition",
                SupplierName = "CEBU EDUCATIONAL SUPPLY",
                SupplierAddress = "CEBU CITY",
                SupplierTIN = "",
                PlaceOfDelivery = "Division Office",
                DateOfDelivery = "10 days after receipt of P.O",
                DeliveryTerm = "",
                PaymentTerm = "",
                InvoiceNumber = "INV-2025-001",
                InvoiceDate = new DateTime(2025, 11, 20),
                DeliveryDate = new DateTime(2025, 12, 5),
                TotalAmount = 2065.00m,
                TotalAmountWords = "Two Thousand Sixty-five Pesos Only",
                ConformeName = "Francis Barrios",
                CorformeSignature = "CEBU EDUCATIONAL SUPPLY",
                ConformeDate = new DateTime(2025, 11, 25),
                FundsAvailableName = "MA. GLADYS CAFÃ‰",
                FundsAvailableDesignation = "Administrative III",
                ALOBSNumber = "",
                AmountALOBS = 0,
                Status = "Completed",
                CreatedAt = new DateTime(2025, 11, 25),
                Items = new List<PurchaseOrderItem>
                {
                    new PurchaseOrderItem
                    {
                        Id = _nextItemId++,
                        PurchaseOrderId = 1,
                        ItemNumber = 1,
                        Unit = "packs",
                        Description = "Supply and delivery of Training Materials for MID-Year Program Implementation Review of the School - Based Feeding Program on December 5, 2025\n\nVellum Paper\n- A4 size, white, 180 gsm, 10's/ pack",
                        Quantity = 70,
                        UnitCost = 29.50m,
                        Amount = 2065.00m
                    }
                }
            };

            _purchaseOrders.Add(samplePO);

            // Add another sample PO - For Processing (editable)
            var samplePO2 = new PurchaseOrder
            {
                Id = _nextId++,
                PONumber = 2,
                PurchaseRequestId = 2,
                PRNumber = 2,
                EndUser = "MARIA SANTOS",
                DateCreated = new DateTime(2025, 11, 28),
                ModeOfProcurement = "Shopping",
                SupplierName = "",
                SupplierAddress = "",
                SupplierTIN = "",
                PlaceOfDelivery = "Division Office",
                DateOfDelivery = "15 days after receipt of P.O",
                DeliveryTerm = "",
                PaymentTerm = "",
                InvoiceNumber = "",
                InvoiceDate = null,
                DeliveryDate = null,
                TotalAmount = 15750.00m,
                TotalAmountWords = "",
                ConformeName = "",
                CorformeSignature = "",
                ConformeDate = null,
                FundsAvailableName = "",
                FundsAvailableDesignation = "",
                ALOBSNumber = "",
                AmountALOBS = 0,
                Status = "For Processing",
                CreatedAt = new DateTime(2025, 11, 28),
                Items = new List<PurchaseOrderItem>
                {
                    new PurchaseOrderItem
                    {
                        Id = _nextItemId++,
                        PurchaseOrderId = 2,
                        ItemNumber = 1,
                        Unit = "reams",
                        Description = "Supply and delivery of Office Supplies for December 2025\n\nBond Paper\n- A4 size, white, 70 gsm, 500 sheets/ream",
                        Quantity = 50,
                        UnitCost = 185.00m,
                        Amount = 9250.00m
                    },
                    new PurchaseOrderItem
                    {
                        Id = _nextItemId++,
                        PurchaseOrderId = 2,
                        ItemNumber = 2,
                        Unit = "boxes",
                        Description = "Supply and delivery of Office Supplies for December 2025\n\nBallpen\n- Black ink, 0.5mm tip, 12pcs/box",
                        Quantity = 25,
                        UnitCost = 120.00m,
                        Amount = 3000.00m
                    },
                    new PurchaseOrderItem
                    {
                        Id = _nextItemId++,
                        PurchaseOrderId = 2,
                        ItemNumber = 3,
                        Unit = "packs",
                        Description = "Supply and delivery of Office Supplies for December 2025\n\nFolder\n- Long size, assorted colors, 10pcs/pack",
                        Quantity = 35,
                        UnitCost = 100.00m,
                        Amount = 3500.00m
                    }
                }
            };

            _purchaseOrders.Add(samplePO2);
        }

        // Get all purchase orders
        public Task<List<PurchaseOrderViewModel>> GetAllPurchaseOrdersAsync()
        {
            var viewModels = _purchaseOrders.Select(po => new PurchaseOrderViewModel
            {
                Id = po.Id,
                PONumber = po.PONumber,
                PRNumber = po.PRNumber,
                EndUser = po.EndUser,
                SupplierName = po.SupplierName,
                DateCreated = po.DateCreated,
                Status = po.Status,
                TotalAmount = po.TotalAmount,
                ItemCount = po.Items.Count,
                InvoiceNumber = po.InvoiceNumber,
                DeliveryDate = po.DeliveryDate
            }).OrderByDescending(po => po.DateCreated).ToList();

            return Task.FromResult(viewModels);
        }

        // Get purchase order by ID
        public Task<PurchaseOrder?> GetPurchaseOrderByIdAsync(int id)
        {
            var po = _purchaseOrders.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(po);
        }

        // Create purchase order from approved PR
        //public Task<PurchaseOrder> CreatePurchaseOrderFromPRAsync(int purchaseRequestId)
        //{
        //    var pr = _purchaseRequestService.GetPurchaseRequestByIdAsync(purchaseRequestId).Result;

        //    if (pr == null || pr.Status != "Approved")
        //    {
        //        throw new Exception("Purchase Request must be approved before creating Purchase Order");
        //    }

        //    var poNumber = GeneratePONumber();

        //    var po = new PurchaseOrder
        //    {
        //        Id = _nextId++,
        //        PONumber = poNumber,
        //        PurchaseRequestId = purchaseRequestId,
        //        PRNumber = pr.PRNumber,
        //        EndUser = pr.RequestedByName,
        //        DateCreated = DateTime.Now,
        //        ModeOfProcurement = "Direct Acquisition",
        //        PlaceOfDelivery = "Division Office",
        //        DateOfDelivery = "10 days after receipt of P.O",
        //        TotalAmount = pr.Items.Sum(i => i.EstimatedCost),
        //        Status = "For Processing",
        //        CreatedAt = DateTime.Now,
        //        Items = pr.Items.Select((item, index) => new PurchaseOrderItem
        //        {
        //            Id = _nextItemId++,
        //            PurchaseOrderId = _nextId - 1,
        //            ItemNumber = index + 1,
        //            Unit = item.UnitOfIssue,
        //            Description = item.ItemDescription,
        //            Quantity = item.Quantity,
        //            UnitCost = item.EstimatedUnitCost,
        //            Amount = item.EstimatedCost
        //        }).ToList()
        //    };

        //    _purchaseOrders.Add(po);
        //    return Task.FromResult(po);
        //}

        // Update purchase order (for invoice processing)
        public Task<PurchaseOrder> UpdatePurchaseOrderAsync(PurchaseOrder po)
        {
            var existingPO = _purchaseOrders.FirstOrDefault(p => p.Id == po.Id);
            if (existingPO == null)
            {
                throw new Exception("Purchase Order not found");
            }

            // Update fields
            existingPO.SupplierName = po.SupplierName;
            existingPO.SupplierAddress = po.SupplierAddress;
            existingPO.SupplierTIN = po.SupplierTIN;
            existingPO.InvoiceNumber = po.InvoiceNumber;
            existingPO.InvoiceDate = po.InvoiceDate;
            existingPO.DeliveryDate = po.DeliveryDate;
            existingPO.PlaceOfDelivery = po.PlaceOfDelivery;
            existingPO.DateOfDelivery = po.DateOfDelivery;
            existingPO.DeliveryTerm = po.DeliveryTerm;
            existingPO.PaymentTerm = po.PaymentTerm;
            existingPO.ModeOfProcurement = po.ModeOfProcurement;
            existingPO.ConformeName = po.ConformeName;
            existingPO.FundsAvailableName = po.FundsAvailableName;
            existingPO.FundsAvailableDesignation = po.FundsAvailableDesignation;
            existingPO.ALOBSNumber = po.ALOBSNumber;
            existingPO.AmountALOBS = po.AmountALOBS;
            existingPO.Status = po.Status;
            existingPO.UpdatedAt = DateTime.Now;

            return Task.FromResult(existingPO);
        }

        // Delete purchase order
        public Task DeletePurchaseOrderAsync(int id)
        {
            var po = _purchaseOrders.FirstOrDefault(p => p.Id == id);
            if (po == null)
            {
                throw new Exception("Purchase Order not found");
            }

            if (po.Status == "Completed")
            {
                throw new Exception("Cannot delete completed Purchase Order");
            }

            _purchaseOrders.Remove(po);
            return Task.CompletedTask;
        }

        // Get approved PRs that don't have POs yet
        //public async Task<List<PurchaseRequestViewModel>> GetApprovedPRsWithoutPOAsync()
        //{
        //    var allPRs = await _purchaseRequestService.GetAllPurchaseRequestsAsync();
        //    var approvedPRs = allPRs.Where(pr => pr.Status == "Approved").ToList();

            // Filter out PRs that already have POs
        //    var prsWithoutPO = approvedPRs.Where(pr =>
        //        !_purchaseOrders.Any(po => po.PurchaseRequestId == pr.Id)
        //    ).ToList();

        //    return prsWithoutPO;
        //}

        private int GeneratePONumber()
        {
            // Generate sequential PO number (1, 2, 3, etc.)
            return _purchaseOrders.Count + 1;
        }

        // Convert number to words for amount
        public string NumberToWords(decimal amount)
        {
            if (amount == 0)
                return "Zero Pesos Only";

            string[] ones = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
            string[] teens = { "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
            string[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

            int pesos = (int)amount;
            int centavos = (int)((amount - pesos) * 100);

            string result = "";

            if (pesos >= 1000000)
            {
                result += ones[pesos / 1000000] + " Million ";
                pesos %= 1000000;
            }

            if (pesos >= 1000)
            {
                int thousands = pesos / 1000;
                if (thousands >= 100)
                {
                    result += ones[thousands / 100] + " Hundred ";
                    thousands %= 100;
                }
                if (thousands >= 20)
                {
                    result += tens[thousands / 10] + " ";
                    thousands %= 10;
                }
                if (thousands >= 10)
                {
                    result += teens[thousands - 10] + " ";
                    thousands = 0;
                }
                if (thousands > 0)
                {
                    result += ones[thousands] + " ";
                }
                result += "Thousand ";
                pesos %= 1000;
            }

            if (pesos >= 100)
            {
                result += ones[pesos / 100] + " Hundred ";
                pesos %= 100;
            }

            if (pesos >= 20)
            {
                result += tens[pesos / 10] + " ";
                pesos %= 10;
            }

            if (pesos >= 10)
            {
                result += teens[pesos - 10] + " ";
                pesos = 0;
            }

            if (pesos > 0)
            {
                result += ones[pesos] + " ";
            }

            result += "Pesos";

            if (centavos > 0)
            {
                result += " and " + centavos.ToString("00") + "/100";
            }
            else
            {
                result += " Only";
            }

            return result.Trim();
        }
    }
}