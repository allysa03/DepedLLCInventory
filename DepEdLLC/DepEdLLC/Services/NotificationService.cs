using DepEdLLC.Data;
using DepEdLLC.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DepEdLLC.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _context;

        public NotificationService(AppDbContext context)
        {
            _context = context;
        }

        // Add notification
        public async Task AddNotificationAsync(int UserId, string title, string type, string icon)
        {
            var notification = new NotificationsModel
            {
                UserId = UserId,
                Title = title,
                Type = type,
                Icon = icon,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        public async Task<List<NotificationsModel>> GetNotificationsAsync(int userId)
        {
            return await _context.notifications
                .OrderByDescending(n => n.CreatedAt)
                .Where(n => n.UserId == userId)
                .Take(20)
                .AsNoTracking()
                .ToListAsync();
        }

        // Mark as read
        public async Task MarkAsReadAsync(int notificationId)
        {
            // Update directly in DB
            var rows = await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE tbl_notifications SET is_read = TRUE WHERE id = {notificationId}"
            );

            if (rows == 0)
            {
                throw new Exception($"Notification ID {notificationId} not found");
            }
        }
    }
}