using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;

namespace DepEdLLC.Services
{
    public class SupplierService
    {
        private readonly AppDbContext _context;

        public SupplierService(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL SUPPLIERS
        public async Task<List<Supplier>> GetAllSuppliersAsync()
        {
            return await _context.Suppliers
                .OrderBy(s => s.name)
                .ToListAsync();
        }

        // GET SUPPLIER BY ID
        public async Task<Supplier?> GetSupplierByIdAsync(int id)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // ADD SUPPLIER
        public async Task AddSupplierAsync(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
        }

        // UPDATE SUPPLIER
        public async Task UpdateSupplierAsync(Supplier updatedSupplier)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == updatedSupplier.Id);

            if (supplier != null)
            {
                supplier.name = updatedSupplier.name;
                supplier.address = updatedSupplier.address;
                supplier.emailAddress = updatedSupplier.emailAddress;
                supplier.contactNumber = updatedSupplier.contactNumber;
                supplier.tinNumber = updatedSupplier.tinNumber;

                await _context.SaveChangesAsync();
            }
        }

        // DELETE SUPPLIER
        public async Task DeleteSupplierAsync(int id)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.Id == id);

            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
                await _context.SaveChangesAsync();
            }
        }
    }
}