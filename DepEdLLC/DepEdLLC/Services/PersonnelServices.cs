using DepEdLLC.Components.Pages;
using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;

namespace DepEdLLC.Services
{
    public class PersonnelServices
    {
        private readonly AppDbContext _context;

        public PersonnelServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PersonnelListDapper>> GetPersonnelListAsync(int? officeId = null, DateTime? hiredDate = null)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (hiredDate.HasValue)
            {
                var baseUtc = DateTime.SpecifyKind(hiredDate.Value, DateTimeKind.Utc);
                start = new DateTime(baseUtc.Year, baseUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                end = start.Value.AddMonths(1);
            }

            // Start with base query
            IQueryable<PersonnelListDapper> query = _context.Set<PersonnelListDapper>()
                .FromSqlRaw(@"
            SELECT 
                p.id AS ""PersonnelId"",
                p.""employeeID"" AS ""EmployeeId"",
                INITCAP(
                    TRIM(
                        p.""lastName""|| ', ' ||
                        p.""firstName""|| ' ' ||
                        COALESCE(p.""middleName"" || ' ', '')                    
                    )
                ) AS ""FullName"",
                p.""firstName"" AS ""FirstName"",
                p.""middleName"" AS ""MiddleName"",
                p.""lastName"" AS ""LastName"",
                COALESCE(pos.name, '') AS ""PositionName"",
                COALESCE(o.name, '') AS ""DepartmentName"",
                COALESCE(p.""contactNumber"", '') AS ""ContactNumber"",
                COALESCE(p.""emailAddress"", '') AS ""EmailAddress"",
                p.""hiredDate"" AS ""HiredDate"",
                false AS ""IsSelected""
            FROM personnel p
            LEFT JOIN positions pos ON p.position = pos.id
            LEFT JOIN offices o ON p.department = o.id
        ");

            // Filter in C# for officeId
            if (officeId.HasValue)
            {
                query = query.Where(p => p.DepartmentName != null && p.DepartmentName ==
                         _context.Set<Office>()
                                 .Where(o => o.Id == officeId.Value)
                                 .Select(o => o.Name)
                                 .FirstOrDefault());
            }

            // Filter by hiredDate
            if (start.HasValue && end.HasValue)
            {
                query = query.Where(p => p.HiredDate >= start.Value && p.HiredDate < end.Value);
            }

            return await query
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();
        }

        public async Task<List<PositionDropdownDapper>> GetPositionsDropdownAsync()
        {
            return await _context.Set<PositionDropdownDapper>()
                .FromSqlRaw(@"
                    SELECT 
                        id AS ""Id"",
                        name AS ""Name""
                    FROM positions
                    ORDER BY name;
                ")
                .ToListAsync();
        }

        public async Task<List<OfficeDropdownDapper>> GetOfficesDropdownAsync()
        {
            return await _context.Set<OfficeDropdownDapper>()
                .FromSqlRaw(@"
                    SELECT 
                        id AS ""Id"",
                        name AS ""Name"",
                        office_head AS ""OfficeHeadId""
                    FROM offices
                    ORDER BY name;
                ")
                .ToListAsync();
        }

        public async Task<Personnel?> GetPersonnelByIdAsync(int personnelId)
        {
            return await _context.Personnel
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == personnelId);
        }

        public async Task<bool> EmployeeIdExistsAsync(int employeeId, int? excludePersonnelId = null)
        {
            if (excludePersonnelId.HasValue)
            {
                return await _context.Personnel
                    .AnyAsync(p => p.EmployeeID == employeeId && p.Id != excludePersonnelId.Value);
            }
            return await _context.Personnel.AnyAsync(p => p.EmployeeID == employeeId);
        }

        public async Task AddPersonnelAsync(Personnel personnel)
        {
            _context.Personnel.Add(personnel);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePersonnelAsync(Personnel personnel)
        {
            var existing = await _context.Personnel.FindAsync(personnel.Id);

            if (existing != null)
            {
                existing.EmployeeID = personnel.EmployeeID;
                existing.FirstName = personnel.FirstName;
                existing.MiddleName = personnel.MiddleName;
                existing.LastName = personnel.LastName;
                existing.HiredDate = personnel.HiredDate;
                existing.ContactNumber = personnel.ContactNumber;
                existing.EmailAddress = personnel.EmailAddress;
                existing.Position = personnel.Position;
                existing.Department = personnel.Department;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeletePersonnelAsync(int personnelId)
        {
            var personnel = await _context.Personnel.FindAsync(personnelId);
            if (personnel != null)
            {
                _context.Personnel.Remove(personnel);
                await _context.SaveChangesAsync();
            }
        }

        
    }
}
