using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DepEdLLC.Services
{
    public class UACSServices
    {
        private readonly AppDbContext _context;

        public UACSServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UACSDropDownDapper>> UACSDropDownDapper()
        {
            try
            {
                return await _context.Set<UACSDropDownDapper>()
                    .FromSqlRaw(@"
                        SELECT 
                            ""id"" AS ""Id"",
                            ""code"" AS ""UacsCode"",
                            ""createdAt"" AS ""DateCreated""
                        FROM acct_uacs_code
                        ORDER BY ""code"";
                    ")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching records: {ex.Message}");
                return new List<UACSDropDownDapper>();
            }
        }
    }

}
