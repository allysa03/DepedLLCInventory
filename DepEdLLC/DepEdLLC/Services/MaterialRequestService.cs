using DepEdLLC.Models;
using DepEdLLC.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace DepEdLLC.Services
{
    public class MaterialRequestService
    {
        // Static in-memory data store
        private static readonly List<MaterialRequestForm> _staticMrfs = new();
        private static int _mrfIdCounter = 1;

        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public MaterialRequestService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        /// <summary>Generate next MRF number: MRF-YYYY-NNNN</summary>
        private async Task<string> GenerateNextMrfNumberAsync()
        {
            string prefix = $"MRF-{DateTime.UtcNow.Year}";
            var existing = _staticMrfs
                .Where(m => m.MRFNumber.StartsWith(prefix))
                .Select(m =>
                {
                    var parts = m.MRFNumber.Split('-');
                    return parts.Length >= 3 && int.TryParse(parts[2], out int n) ? n : 0;
                })
                .DefaultIfEmpty(0)
                .Max();

            return $"{prefix}-{existing + 1:D4}";
        }

        public async Task<List<MrfListView>> GetAllMrfsAsync()
        {
            return _staticMrfs
                .GroupBy(m => m.MRFNumber)
                .Select(g => new MrfListView
                {
                    Id = g.Min(x => x.Id),
                    MRFNumber = g.Key,
                    Department = g.First().Department,
                    Section = g.First().Section,
                    SAINumber = g.First().SAINumber,
                    ALOBSNumber = g.First().ALOBSNumber,
                    Purpose = g.First().Purpose,
                    Status = g.First().Status,
                    CreatedAt = g.Min(x => x.CreatedAt),
                    ItemCount = g.Count(),
                    TotalAmount = g.Sum(x => x.EstUnitCost * x.Quantity),
                    RequestedById = g.First().RequestedById,
                    RequestedByName = g.First().RequestedByName,
                    RequestedByDesignation = g.First().RequestedByDesignation,
                })
                .OrderByDescending(m => m.CreatedAt)
                .ToList();
        }

        public async Task<List<MrfListView>> GetMrfsByUserAsync(int userId)
        {
            return _staticMrfs
                .Where(m => m.RequestedById == userId)
                .GroupBy(m => m.MRFNumber)
                .Select(g => new MrfListView
                {
                    Id = g.Min(x => x.Id),
                    MRFNumber = g.Key,
                    Department = g.First().Department,
                    Section = g.First().Section,
                    SAINumber = g.First().SAINumber,
                    ALOBSNumber = g.First().ALOBSNumber,
                    Purpose = g.First().Purpose,
                    Status = g.First().Status,
                    CreatedAt = g.Min(x => x.CreatedAt),
                    ItemCount = g.Count(),
                    TotalAmount = g.Sum(x => x.EstUnitCost * x.Quantity),
                    RequestedById = g.First().RequestedById,
                    RequestedByName = g.First().RequestedByName,
                    RequestedByDesignation = g.First().RequestedByDesignation,
                })
                .OrderByDescending(m => m.CreatedAt)
                .ToList();
        }

        public async Task<List<MrfItem>> GetItemsByMrfIdAsync(int mrfId)
        {
            var mrfNumber = _staticMrfs.FirstOrDefault(m => m.Id == mrfId)?.MRFNumber;
            if (string.IsNullOrEmpty(mrfNumber)) return new();

            return _staticMrfs
                .Where(m => m.MRFNumber == mrfNumber)
                .Select(m => new MrfItem
                {
                    Id = m.Id,
                    MRFNumber = m.MRFNumber,
                    ItemTitle = m.ItemTitle,
                    Description = m.Description,
                    Quantity = m.Quantity,
                    Unit = m.Unit,
                    EstUnitCost = m.EstUnitCost,
                    StockNumber = m.StockNumber,
                    EstCost = m.EstCost,
                })
                .ToList();
        }

        public async Task<List<UnitDropdownDapper>> GetUnitsDropdownAsync()
        {
            return await _context.Set<UnitDropdownDapper>()
                .FromSqlRaw(@"
                    SELECT 
                        id AS ""Id"",
                        name AS ""Name""
                    FROM item_unit
                    ORDER BY name;
                ")
                .ToListAsync();
        }

        public async Task<List<PersonnelDropdownDapper>> GetPersonnelDropdownAsync()
        {
            return await _context.Set<PersonnelDropdownDapper>()
                .FromSqlRaw(@"
            SELECT 
                p.id AS ""Id"",
                INITCAP(
                    TRIM(
                        p.""lastName"" || ', ' ||
                        p.""firstName"" || ' ' ||
                        COALESCE(SUBSTRING(p.""middleName"" FROM 1 FOR 1) || '.', '')
                    )
                ) AS ""FullName"",
                COALESCE(pos.name, '') AS ""Position"",
                p.""accountID"" AS ""accountID""
            FROM personnel p
            LEFT JOIN positions pos ON pos.id = p.""position""
            ORDER BY p.""lastName"", p.""firstName"";
        ")
                .ToListAsync();
        }

        public async Task CreateMrfAsync(NewMrfForm form, int requestedById, int requestedByName, int requestedByDesignation)
        {
            string mrfNumber = await GenerateNextMrfNumberAsync();

            foreach (var item in form.Items)
            {
                _staticMrfs.Add(new MaterialRequestForm
                {
                    Id = _mrfIdCounter++,
                    MRFNumber = mrfNumber,
                    Department = form.Department,
                    Section = form.Section,
                    SAINumber = form.SAINumber,
                    ALOBSNumber = form.ALOBSNumber,
                    Purpose = form.Purpose,
                    ItemTitle = item.ItemTitle,
                    Description = item.Description,
                    Quantity = item.Quantity,
                    Unit = item.Unit,
                    EstUnitCost = item.EstUnitCost,
                    StockNumber = item.StockNumber,
                    EstCost = item.EstCost,
                    RequestedById = requestedById,
                    RequestedByName = requestedByName,
                    RequestedByDesignation = requestedByDesignation,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                });
            }
        }

        public async Task UpdateMrfStatusAsync(string mrfNumber, string newStatus)
        {
            var items = _staticMrfs.Where(m => m.MRFNumber == mrfNumber).ToList();
            foreach (var item in items)
            {
                item.Status = newStatus;
            }
        }

        public async Task DeleteMrfAsync(string mrfNumber)
        {
            var itemsToRemove = _staticMrfs.Where(m => m.MRFNumber == mrfNumber).ToList();
            foreach (var item in itemsToRemove)
            {
                _staticMrfs.Remove(item);
            }
        }
    }
}