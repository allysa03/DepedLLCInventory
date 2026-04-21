//using Android.Bluetooth;
//using Android.Content.PM;
using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DepEdLLC.Services
{
    public class UserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<UserListDapper>> GetUserListAsync(int currentUserId)
        {
            return await _db.UserListDapper
                .FromSqlRaw(@"
                SELECT 
                    u.id AS Id,
                    p.""firstName"" AS ""FirstName"",
                    p.""lastName"" AS ""LastName"",
                    u.""emailAddress"" AS ""EmailAddress"",
                    r.""role_name"" AS ""Role"",
                    u.""status"" AS ""Status"",
                    u.""createdAt"" AS ""CreatedAt"",
                    u.""lastLog"" AS ""LastLog"",
                    u.""logAttempt"" AS ""LogAttempt"",
                    u.""termAndCon"" AS ""TermAndCon"",
                    u.""IsDeleted"" AS ""IsDeleted"",
                    u.""IsApproved"" AS ""IsApproved"",
                    COALESCE(
                     INITCAP(
                        TRIM(
                            ap.""lastName""|| ', ' ||
                            ap.""firstName""|| ' ' ||
                            COALESCE(SUBSTRING(ap.""middleName"" FROM 1 FOR 1) || '.', '')                    
                        )
                    ),
                        'No Approver'
                    ) AS ""Approver"",
                    u.""approvedAt"" AS ""ApprovedAt"",
                    COALESCE(                    
                     INITCAP(
                        TRIM(
                            mp.""lastName""|| ', ' ||
                            mp.""firstName""|| ' ' ||
                            COALESCE(SUBSTRING(mp.""middleName"" FROM 1 FOR 1) || '.', '')                    
                        )
                    ),
                        'No Modifier'
                    ) AS ""ModifiedBy"",
                    u.""modifiedAt"" AS ""ModifiedAt"",
                    o.""name"" AS ""OfficeLocation""
                    FROM users u
                    JOIN roles r ON u.role_id = r.id
                    LEFT JOIN personnel p ON u.id = p.""accountID""
                    LEFT JOIN personnel ap ON u.""approvedBy"" = ap.id
                    LEFT JOIN personnel mp ON u.""modifiedBy"" = mp.id
                    LEFT JOIN offices o ON p.department = o.id
                    WHERE u.""IsDeleted"" = false
                      AND u.id <> @currentUserId
                    ORDER BY u.""createdAt"" DESC;
                ",
                new Npgsql.NpgsqlParameter("@currentUserId", currentUserId))
                .ToListAsync();
        }

        public async Task<bool> RegisterUserAsync(User user)
        {
            var normalizedEmail = user.EmailAddress.Trim().ToLower();

            // 1️⃣ Check if email already exists in Users
            var existingUser = await _db.Users
                .AnyAsync(u => u.EmailAddress.ToLower() == normalizedEmail);

            if (existingUser)
                return false;

            // 2️⃣ Get Personnel record by email
            var personnel = await _db.Personnel
                .FirstOrDefaultAsync(p => p.EmailAddress.ToLower() == normalizedEmail);

            if (personnel == null)
                return false; // Email not found in personnel

            // 3️⃣ Add User
            user.EmailAddress = normalizedEmail;
            _db.Users.Add(user);
            await _db.SaveChangesAsync(); // Save first to generate User.Id

            // 4️⃣ Update Personnel.AccountID
            personnel.AccountID = user.Id;

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.EmailAddress == email);
        }
        public async Task<User?> LoginAsync(string email, string passwordHash)
        {
            return await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u =>
                    u.EmailAddress == email &&
                    u.Password == passwordHash &&
                    u.IsApproved == true &&
                    u.IsLocked == false && 
                    u.Status == "Active" &&
                    u.IsDeleted == false);
        }

        // count the logAttempt
        public async Task<bool> IncrementLogAttemptAsync(string email)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.EmailAddress == email);

            if (user == null)
                return false;

            // If already locked, no need to increment
            if (user.IsLocked)
                return true;

            user.LogAttempt += 1;

            // Lock account if attempts reach 3
            if (user.LogAttempt >= 3)
            {
                user.IsLocked = true;
            }

            await _db.SaveChangesAsync();

            return user.IsLocked;
        }

        // if logAttempt reset if successfully login
        public async Task ResetLogAttemptAsync(string email)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.EmailAddress == email);

            if (user == null)
                return;

            user.LogAttempt = 0;

            await _db.SaveChangesAsync();
        }

        /// timeLog for user last log in
        public async Task UpdateLastLogAsync(string email)
        {
            try
            {
                var user = await _db.Users
                    .FirstOrDefaultAsync(u => u.EmailAddress == email);

                if (user == null)
                    return;

                user.LastLog = DateTime.UtcNow;

                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("FULL ERROR:");
                Console.WriteLine(ex.ToString());   // VERY IMPORTANT
                throw;
            }
        }

        // Get only approved user for login
        public async Task<User?> GetApprovedUserAsync(string email)
        {
            return await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u =>
                    u.EmailAddress == email &&
                    u.IsApproved == true);
        }
        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _db.Users
                .Include(u => u.Role)
                .OrderByDescending(u => u.Id)
                .ToListAsync();
        }

        public async Task<bool> UpdateUserStatusAsync(int userId, string status)
        {
            var result = await _db.Database.ExecuteSqlRawAsync(
                @"UPDATE ""users"" u 
                SET ""status"" = @status,
                ""IsApproved"" = CASE 
                                    WHEN @status IN ('Active') THEN true
                                    ELSE false
                                 END,
                ""isLocked"" = CASE 
                                    WHEN @status IN ('Active','Deactivate','Removed','Declined') THEN false
                                    ELSE true
                               END,
                ""logAttempt"" = CASE 
                                    WHEN @status IN ('Active','Deactivate','Removed','Declined') THEN 0
                                    ELSE 3
                                END,
                ""IsDeleted"" = CASE 
                                    WHEN @status = 'Removed' THEN true
                                    ELSE false
                               END,
                ""approvedBy"" = CASE 
                                WHEN u.""approvedBy"" IS NULL THEN p.""id""
                                ELSE u.""approvedBy""
                             END,
                ""approvedAt"" = CASE
                                WHEN u.""approvedBy"" IS NULL THEN NOW()
                                ELSE u.""approvedAt""
                             END,
                ""modifiedBy"" = p.""id"",
                ""modifiedAt"" = NOW()
                FROM ""personnel"" p 
                WHERE u.""id"" = @userId AND p.""accountID"" = @modifier",
                new Npgsql.NpgsqlParameter("@status", status),
                new Npgsql.NpgsqlParameter("@modifier", SessionData.UserID),
                new Npgsql.NpgsqlParameter("@userId", userId)
            );

            return result > 0;
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            return await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            var existing = await _db.Users.FindAsync(user.Id);
            if (existing == null) return false;
            existing.EmailAddress = user.EmailAddress;
            existing.RoleId = user.RoleId;
            // Update other fields as needed

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return false;

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<UserProfileDapper?> GetUserWithDetailsAsync(int userId)
        {
            var sql = @"
            SELECT 
                u.id AS ""UserId"",
                u.""emailAddress"" AS ""EmailAddress"",
                r.""role_name"" AS ""RoleName"",
                u.""status"" AS ""Status"",
                p.""employeeID"" AS ""EmployeeID"",
                p.""firstName"" AS ""FirstName"",
                p.""lastName"" AS ""LastName"",
                p.""middleName"" AS ""MiddleName"",
                COALESCE(o.""name"", 'No Office Assigned') AS ""OfficeName"",
                pos.""name"" AS ""Position"",
                p.""contactNumber"" AS ""ContactNumber"",
                p.""hiredDate"" AS ""DateHired""
            FROM ""users"" u
            LEFT JOIN ""personnel"" p ON p.""accountID"" = u.id
            LEFT JOIN ""roles"" r ON r.id = u.""id""
            LEFT JOIN ""positions"" pos ON pos.id = p.""id""                                        
            LEFT JOIN ""offices"" o ON o.id = p.""department""
            WHERE u.id = {0}";

            return await _db.userProfileDappers
                .FromSqlRaw(sql, userId)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserEntityByIdAsync(int userId)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task UpdateUserPasswordAsync(User user)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
        }
    }
}