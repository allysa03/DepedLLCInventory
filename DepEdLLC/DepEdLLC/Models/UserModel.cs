using DepEdLLC.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DepEdLLC.Models
{
    [Table("users")]
    public class User
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("emailAddress")]
        [StringLength(100)]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        [Column("password")]
        [StringLength(100)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Column("role_id")]
        public int RoleId { get; set; }

        // Navigation Property
        public UsersRole? Role { get; set; }

        [Required]
        [Column("termAndCon")]
        public bool TermAndCon { get; set; }

        [Column("status")]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Active, Inactive, Declined

        [Column("createdAt")]
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

        // Optional: remove these if you don't want to include them in registration
        [Column("logAttempt")]
        public int LogAttempt { get; set; }

        [Column("lastLog")]
        public DateTime? LastLog { get; set; }

        [Column("IsApproved")]
        public bool IsApproved { get; set; } = false;

        [Column("isLocked")]
        public bool IsLocked { get; set; } = false;

        [Column("IsDeleted")]
        public bool IsDeleted { get; set; } = false;

        [Column("createdBy")]
        public int? CreatedBy { get; set; }

    }

    public class UserListDapper
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public string EmailAddress { get; set; }

        public string? OfficeLocation { get; set; }
        public string Status { get; set; }

        public string Role { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? LastLog { get; set; }
        public int? LogAttempt { get; set; }

        public bool IsDeleted { get; set; }

        public bool IsApproved { get; set; }

        public bool TermAndCon { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public string? Approver { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public string? ModifiedBy { get; set; }
    }

    public class UserProfileDapper
    {
        public int UserId { get; set; }
        public string? EmailAddress { get; set; }
        public string? RoleName { get; set; }
        public string? Status { get; set; }

        public int? EmployeeID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? MiddleName { get; set; }
        public string? OfficeName { get; set; }
        public string? ContactNumber { get; set; }
        public string? Position { get; set; }

        public DateTime? DateHired { get; set; }
    }
}