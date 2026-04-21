using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;

namespace DepEdLLC.Services
{
    public class RoleServices
    {
        private readonly AppDbContext _db;

        public RoleServices(AppDbContext db)
        {
            _db = db;
        }

        // Fetch all roles
        public async Task<List<UsersRole>> GetAllRolesAsync()
        {
            return await _db.UsersRoles.ToListAsync();
        }

        // Add a new role
        public async Task<UsersRole> AddRoleAsync(string roleType)
        {
            var role = new UsersRole { RoleType = roleType };
            _db.UsersRoles.Add(role);
            await _db.SaveChangesAsync();
            return role;
        }

        // Update a role
        public async Task<bool> UpdateRoleAsync(int id, string newRoleType)
        {
            var role = await _db.UsersRoles.FindAsync(id);
            if (role == null) return false;

            role.RoleType = newRoleType;
            await _db.SaveChangesAsync();
            return true;
        }

        // Optional: Delete role
        public async Task<bool> DeleteRoleAsync(int id)
        {
            var role = await _db.UsersRoles.FindAsync(id);
            if (role == null) return false;

            _db.UsersRoles.Remove(role);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}