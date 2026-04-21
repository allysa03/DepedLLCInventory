using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;

public class StockCardServices
{
    private readonly AppDbContext _context;
    public StockCardServices(AppDbContext context)
    {
        _context = context;
    }
    //public async Task<List<StackCardDisplayDapper>> getAllSCasync()
    //{
    //    return await _context.Set<StackCardDisplayDapper>()
    //        .FromSqlRaw(@"
    //            SELECT sc.id,
    //                   sc.""stockNumber"",
    //                   sc.""poNumber"",
    //                   po.""description"" AS ""poDescription"",
    //                   iu.""name"" AS ""unitName"",
    //                   sc.""reOrderPoint"",
    //                   pr.""quantity"" AS ""balance"",
    //                   (pr.""quantity"" <= sc.""reOrderPoint"") AS ""status""
    //            FROM item_stock_card sc
    //            LEFT JOIN item_po po ON sc.""poNumber"" = po.id
    //            LEFT JOIN item_unit iu ON sc.unit = iu.id
    //            LEFT JOIN item_pr pr ON po.""prID"" = pr.id
    //            WHERE sc.id = @id
    //        ")
    //        .ToListAsync();
    //}
}