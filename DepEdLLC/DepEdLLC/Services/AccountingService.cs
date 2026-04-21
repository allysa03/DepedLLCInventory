using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;

namespace DepEdLLC.Services
{
    public class AccountingService
    {
        private readonly AppDbContext _context;

        public AccountingService(AppDbContext context)
        {
            _context = context;
        }

        // Get all accounting records
        public async Task<List<AccountingRecord>> GetAllAccountingRecordsAsync()
        {
            try
            {
                // Return sample data for demonstration
                // This should be updated once the database schema is updated
                //return await Task.FromResult(GetSampleAccountingRecords());

                return await _context.Set<AccountingRecord>()
                .FromSqlRaw(@"
                    SELECT 
                        rca.""id"" AS ""Id"",
                        uacs.""code"" AS ""UacsCode"",
                        rca.""acctTitle"" AS ""Title"",
                        rca.""rcaCode"" AS ""RcaCode"",
                        COALESCE(rca.""rcaCode"",'') || COALESCE(uacs.""code"",'') AS ""AccountCode"",
                        rca.""description"" AS ""Description"",
                        rca.""createdAt"" AS ""DateCreated"",
                        CASE 
                                WHEN rca.""isIUS"" = TRUE THEN 'Implementing Unit'
                                ELSE 'Non-Implementing Unit'
                            END AS ""UnitType""
                    FROM ""acct_rca_code"" rca
                    LEFT JOIN ""acct_uacs_code"" uacs
                        ON uacs.""id"" = rca.""uacsCodeID"";
                ")
                .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching accounting records: {ex.Message}");
                return new List<AccountingRecord>();
            }
}

        // Get accounting record by ID
        public async Task<AccountingRecord?> GetAccountingRecordByIdAsync(int id)
        {
            try
            {
                return await _context.Set<AccountingRecord>()
                    .FromSqlRaw(@"
                        SELECT 
                            rca.""id"" AS ""Id"",
                            uacs.""code"" AS ""UacsCode"",
                            rca.""acctTitle"" AS ""Title"",
                            rca.""rcaCode"" AS ""RcaCode"",
                            COALESCE(rca.""rcaCode"", '') || COALESCE(uacs.""code"", '') AS ""AccountCode"",
                            rca.""description"" AS ""Description"",
                            rca.""createdAt"" AS ""DateCreated"",
                            CASE 
                                WHEN rca.""isIUS"" = TRUE THEN 'Implementing Unit'
                                ELSE 'Non-Implementing Unit'
                            END AS ""UnitType""
                        FROM ""acct_rca_code"" rca
                        LEFT JOIN ""acct_uacs_code"" uacs
                            ON uacs.""id"" = rca.""uacsCodeID""
                        WHERE rca.""id"" = {0}
                    ", id)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching accounting record: {ex.Message}");
                return null;
            }
        }

       public async Task AddAccountingRecordAsync(AccoutingRecordCreate newRecord)
        {
            _context.newRecordCreates.Add(newRecord);
            await _context.SaveChangesAsync();

        }

        // Sample data for demonstration
        //private List<AccountingRecord> GetSampleAccountingRecords()
        //{
        //    return new List<AccountingRecord>
        //    {
        //        new AccountingRecord
        //        {
        //            Id = 1,
        //            Title = "Office Supplies Purchase",
        //            //DateCreated = new DateTime(2024, 1, 15),
        //            //Cost = 15500.00m,
        //            //Description = "Procurement of office supplies for administrative staff",
        //            //Category = "Office Supplies",
        //            //Status = "Completed",
        //            //CreatedBy = "admin@deped.gov.ph"
        //        },
        //        new AccountingRecord
        //        {
        //            Id = 2,
        //            Title = "Computer Equipment Acquisition",
        //            //DateCreated = new DateTime(2024, 1, 20),
        //            //Cost = 285000.00m,
        //            //Description = "Purchase of desktop computers and monitors for ICT unit",
        //            //Category = "Equipment",
        //            //Status = "Completed",
        //            //CreatedBy = "admin@deped.gov.ph"
        //        },
        //        new AccountingRecord
        //        {
        //            Id = 3,
        //            Title = "Facility Maintenance",
        //            //DateCreated = new DateTime(2024, 2, 1),
        //            //Cost = 42000.00m,
        //            //Description = "Quarterly maintenance of office building facilities",
        //            //Category = "Maintenance",
        //            //Status = "In Progress",
        //            //CreatedBy = "admin@deped.gov.ph"
        //        },
        //        new AccountingRecord
        //        {
        //            Id = 4,
        //            Title = "Training and Seminar Expenses",
        //            //DateCreated = new DateTime(2024, 2, 5),
        //            //Cost = 25000.00m,
        //            //Description = "Professional development training for personnel",
        //            //Category = "Training",
        //            //Status = "Completed",
        //            //CreatedBy = "admin@deped.gov.ph"
        //        },
        //        new AccountingRecord
        //        {
        //            Id = 5,
        //            Title = "Internet and Communication Services",
        //            DateCreated = new DateTime(2024, 2, 10),
        //            Cost = 8500.00m,
        //            Description = "Monthly internet and telephone services",
        //            Category = "Utilities",
        //            Status = "Recurring",
        //            CreatedBy = "admin@deped.gov.ph"
        //        },
        //        new AccountingRecord
        //        {
        //            Id = 6,
        //            Title = "Furniture and Fixtures",
        //            DateCreated = new DateTime(2024, 2, 12),
        //            Cost = 68000.00m,
        //            Description = "Office furniture for new conference room",
        //            Category = "Furniture",
        //            Status = "Completed",
        //            CreatedBy = "admin@deped.gov.ph"
        //        },
        //        new AccountingRecord
        //        {
        //            Id = 7,
        //            Title = "Printing and Publication Materials",
        //            DateCreated = new DateTime(2024, 2, 15),
        //            Cost = 12300.00m,
        //            Description = "Printing of official documents and forms",
        //            Category = "Office Supplies",
        //            Status = "Completed",
        //            CreatedBy = "admin@deped.gov.ph"
        //        },
        //        new AccountingRecord
        //        {
        //            Id = 8,
        //            Title = "Vehicle Fuel and Maintenance",
        //            DateCreated = new DateTime(2024, 2, 18),
        //            Cost = 18500.00m,
        //            Description = "Monthly fuel and maintenance for office vehicles",
        //            Category = "Transportation",
        //            Status = "Recurring",
        //            CreatedBy = "admin@deped.gov.ph"
        //        },
        //        new AccountingRecord
        //        {
        //            Id = 9,
        //            Title = "Software Licenses",
        //            DateCreated = new DateTime(2024, 2, 20),
        //            Cost = 95000.00m,
        //            Description = "Annual software license renewal",
        //            Category = "IT Services",
        //            Status = "Completed",
        //            CreatedBy = "admin@deped.gov.ph"
        //        },
        //        new AccountingRecord
        //        {
        //            Id = 10,
        //            Title = "Janitorial Services",
        //            DateCreated = new DateTime(2024, 2, 25),
        //            Cost = 15000.00m,
        //            Description = "Monthly janitorial and cleaning services",
        //            Category = "Services",
        //            Status = "Recurring",
        //            CreatedBy = "admin@deped.gov.ph"
        //        }
        //    };
        //}
    }
}
