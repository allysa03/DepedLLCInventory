//using Android.Content;
using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;

public class OfficeServices
{
    private readonly AppDbContext _context;

    public OfficeServices(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<OfficeWithHeadDapper>> GetOfficesWithHeadsAsync(int? userID = null, string? userRole = null)
    {
        return await _context.OfficeWithHeadDapper
            .FromSqlInterpolated($@"
        SELECT 
            o.id AS ""OfficeId"",
            o.name AS ""OfficeName"",
            COALESCE(
                INITCAP(
                    TRIM(
                        p.""lastName"" || ', ' ||
                        p.""firstName"" || ' ' ||
                        COALESCE(SUBSTRING(p.""middleName"" FROM 1 FOR 1) || '.', '')
                    )
                ),
                'No Head Assigned'
            ) AS ""HeadName"",
            o.""contact_number"" AS ""OfficeContact"",
            o.location AS ""OfficeLocation"",
            p.""accountID"" AS ""AccountID"",
            COALESCE(p.""accountID"" = {userID}, FALSE) AS ""IsSelected""
        FROM ""offices"" o
        LEFT JOIN ""personnel"" p 
            ON o.""office_head"" = p.""id""
        WHERE
            (
                {userRole} = 'Administrator'
                AND NOT EXISTS (
                    SELECT 1
                    FROM ""personnel"" ph
                    JOIN ""offices"" oh ON oh.""office_head"" = ph.""id""
                    WHERE ph.""accountID"" = {userID}
                )
            )
            OR
            p.""accountID"" = {userID}
        ORDER BY o.name
        ")
            .ToListAsync();
    }

    public async Task<List<PersonnelDropdownDapper>> GetPersonnelDropdownAsync()
    {
        return await _context.Set<PersonnelDropdownDapper>()
            .FromSqlRaw(@"
                SELECT 
                    p.id,
                    p.""lastName"" || ', ' || p.""firstName"" || ' ' ||
                    COALESCE(SUBSTRING(p.""middleName"" FROM 1 FOR 1) || '.', '') AS ""FullName"",
                    pos.""name"" AS ""Position"",
                    p.""accountID"" AS ""accountID""
                FROM personnel p
                LEFT JOIN positions pos ON pos.id = p.""position""
                LEFT JOIN users u ON u.id = p.""accountID""
                ORDER BY p.""lastName"", p.""firstName"";
            ")
            .ToListAsync();
    }

    public async Task<List<OfficePersonnelListDapper>> GetPersonnelOfficeListAsync(int officeId)
    {
        return await _context.Set<OfficePersonnelListDapper>()
            .FromSqlInterpolated($@"
           SELECT 
                p.id AS ""PersonnelID"",
                INITCAP(
                    TRIM(
                        p.""lastName""|| ', ' ||
                        p.""firstName""|| ' ' ||
                        COALESCE(SUBSTRING(p.""middleName"" FROM 1 FOR 1) || '.', '')                    
                    )
                ) AS ""PersonnelName"",
                COALESCE(pos.name,'') AS ""PositionName"",
                COALESCE(p.""contactNumber"",'') AS ""ContactNumber"",
                COALESCE(p.""emailAddress"",'') AS ""EmailAddress"",
                p.""hiredDate"" AS ""HiredDate"",
                FALSE AS ""IsSelected""
            FROM personnel p
            JOIN offices o ON p.department = o.id
            JOIN positions pos ON pos.id = p.position
            WHERE o.id = {officeId}
            AND p.id <> o.""office_head""
            AND NOT EXISTS (
                SELECT 1 FROM transfer_requests tr
                WHERE tr.""personnelId"" = p.id
                AND tr.""status"" = FALSE
            )
            ORDER BY p.""lastName"", p.""firstName"";
        ")
            .ToListAsync();
    }

    public async Task<List<OfficeEquipmentListDapper>> GetOfficeEquipmentListAsync(int officeId)
    {
        return await _context.Set<OfficeEquipmentListDapper>()
            .FromSqlInterpolated($@"
           SELECT 
                it.name AS ""ItemName"",

                COUNT(i.id) FILTER (WHERE i.status = 'Serviceable') 
                    AS ""Serviceable"",

	            COUNT(i.id) FILTER (WHERE i.status = 'For Repair') 
                    AS ""ForRepair"",

                COUNT(i.id) FILTER (WHERE i.status = 'Unserviceable') 
                    AS ""Unserviceable"",

                COUNT(i.id) AS ""TotalCount""

            FROM items i
            JOIN personnel p ON i.""assignUser"" = p.id
            JOIN offices o ON p.department = o.id
            JOIN item_type it ON i.""type"" = it.id
            WHERE o.id = {officeId}
            GROUP BY it.name
            ORDER BY it.name;
        ")
            .ToListAsync();
    }

    public async Task<Office?> GetOfficeByHeadIdAsync(int headId)
    {
        return await _context.Offices
            .FirstOrDefaultAsync(o => o.OfficeHead == headId);
    }

    public async Task<Office?> GetOfficeByIdAsync(int officeId)
    {
        return await _context.Offices
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == officeId);
    }

    public async Task AddOfficeAsync(Office office)
    {
        _context.Offices.Add(office);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateOfficeAsync(Office office)
    {
        var existing = await _context.Offices.FindAsync(office.Id);

        if (existing != null)
        {
            existing.Name = office.Name;
            existing.OfficeHead = office.OfficeHead;
            existing.Contact = office.Contact;
            existing.Location = office.Location;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteOfficeAsync(int officeId)
    {
        var office = await _context.Offices.FindAsync(officeId);
        if (office != null)
        {
            _context.Offices.Remove(office);
            await _context.SaveChangesAsync();
        }
    }

    /// Transfers personnel to a new office by creating pending transfer requests in the database.
    public async Task TransferPersonnelAsync(List<int> personnelIds, int targetOfficeId)
    {
        if (personnelIds is null || !personnelIds.Any()) return;

        var targetOffice = await GetOfficeByIdAsync(targetOfficeId);
        if (targetOffice is null) return;

        foreach (var personnelId in personnelIds)
        {
            var personnel = await _context.Personnel
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == personnelId);

            if (personnel is null) continue;

            // Create transfer request in database
            var transferRequest = new OfficeTransferRequestModel
            {
                PersonnelId = personnelId,
                PrevOfficeId = personnel.Department,
                CurrentOfficeId = targetOfficeId,
                DateRequested = DateTime.UtcNow,
                Status = false // Pending approval
            };

            _context.TransferRequests.Add(transferRequest);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<UserListDapper>> GetAdminsAsync()
    {
        return await _context.Users
            .Where(u => u.Role != null && u.Role.RoleType == "Administrator")
            .OrderBy(u => u.EmailAddress)
            .Select(u => new UserListDapper
            {
                Id = u.Id,
                EmailAddress = u.EmailAddress,
                Role = u.Role.RoleType
            })
            .ToListAsync();
    }

    public async Task SetUserOfficeSession(int userId, string role)
    {
        var offices = await GetOfficesWithHeadsAsync(userId, role);

        var selected = offices.FirstOrDefault(o => o.IsSelected);

        if (selected != null)
        {
            SessionData.OfficeID = selected.OfficeId;
            SessionData.OfficeName = selected.OfficeName;
        }
        else
        {
            SessionData.OfficeID = null;
            SessionData.OfficeName = null;
        }
    }

    /// Gets all pending transfer requests for a specific target office (office head).
    /// Fetches from database with all required information including position data.
    public async Task<List<OfficeTransferRequestModel>> GetPendingTransfersAsync(int targetOfficeId)
    {
        // Fetch transfers with all related data
        var transfers = await _context.TransferRequests
            .Where(t => (t.CurrentOfficeId == targetOfficeId || t.PrevOfficeId == targetOfficeId) && !t.Status)
            .Include(t => t.Personnel)
            .Include(t => t.OriginOffice)
            .Include(t => t.TargetOffice)
            .OrderByDescending(t => t.DateRequested)
            .ToListAsync();

        // Map positions in memory after fetching (client-side evaluation)
        var positions = await _context.PositionsModel.ToListAsync();

        var result = transfers.Select(t => new OfficeTransferRequestModel
        {
            TransferId = t.TransferId,
            PersonnelId = t.PersonnelId,
            PrevOfficeId = t.PrevOfficeId,
            CurrentOfficeId = t.CurrentOfficeId,
            DateRequested = t.DateRequested,
            Status = t.Status,
            Personnel = t.Personnel,
            OriginOffice = t.OriginOffice,
            TargetOffice = t.TargetOffice,
            PersonnelName = t.Personnel != null 
                ? $"{t.Personnel.LastName}, {t.Personnel.FirstName} {(string.IsNullOrEmpty(t.Personnel.MiddleName) ? "" : t.Personnel.MiddleName[0] + ".")}".Trim()
                : "Unknown",
            PositionName = t.Personnel != null
                ? positions.FirstOrDefault(p => p.id == t.Personnel.Position)?.Name ?? string.Empty
                : string.Empty,
            OriginOfficeName = t.OriginOffice?.Name ?? "Unknown Office",
            TargetOfficeName = t.TargetOffice?.Name ?? "Unknown Office",
            IsIncoming = t.CurrentOfficeId == targetOfficeId
        }).ToList();

        return result;
    }

    /// Approves a transfer request and updates the personnel's department in the database.
    public async Task ApproveTransferAsync(int transferId, int personnelId, int targetOfficeId)
    {
        var transfer = await _context.TransferRequests.FindAsync(transferId);
        if (transfer is null) return;

        // Update transfer status
        transfer.Status = true;

        // Update personnel's department
        var personnel = await _context.Personnel.FindAsync(personnelId);
        if (personnel is not null)
        {
            personnel.Department = targetOfficeId;
        }

        await _context.SaveChangesAsync();
    }

    /// Rejects a transfer request by removing it from the database.
    public async Task RejectTransferAsync(int transferId)
    {
        var transfer = await _context.TransferRequests.FindAsync(transferId);
        if (transfer is not null)
        {
            _context.TransferRequests.Remove(transfer);
            await _context.SaveChangesAsync();
        }
    }

    /// Cancels an outgoing transfer request by removing it from the database.
    public async Task CancelTransferAsync(int transferId)
    {
        var transfer = await _context.TransferRequests.FindAsync(transferId);
        if (transfer is not null)
        {
            _context.TransferRequests.Remove(transfer);
            await _context.SaveChangesAsync();
        }
    }
}