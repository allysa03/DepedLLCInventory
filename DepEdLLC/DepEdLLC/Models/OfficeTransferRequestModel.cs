using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DepEdLLC.Models
{
    [Table("transfer_requests")]
    public class OfficeTransferRequestModel
    {
        [Key]
        [Column("id")]
        public int TransferId { get; set; }

        [Column("personnelId")]
        public int PersonnelId { get; set; }

        [Column("prevOfficeId")]
        public int PrevOfficeId { get; set; }

        [Column("currentOfficeId")]
        public int CurrentOfficeId { get; set; }

        [Column("dateRequested")]
        public DateTime DateRequested { get; set; } = DateTime.UtcNow;

        [Column("status")]
        public bool Status { get; set; } = false;

        // Navigation properties
        [ForeignKey("PersonnelId")]
        public virtual Personnel? Personnel { get; set; }

        [ForeignKey("PrevOfficeId")]
        public virtual Office? OriginOffice { get; set; }

        [ForeignKey("CurrentOfficeId")]
        public virtual Office? TargetOffice { get; set; }

        // View model properties (not mapped)
        [NotMapped]
        public string PersonnelName { get; set; } = string.Empty;

        [NotMapped]
        public string PositionName { get; set; } = string.Empty;

        [NotMapped]
        public string OriginOfficeName { get; set; } = string.Empty;

        [NotMapped]
        public string TargetOfficeName { get; set; } = string.Empty;

        [NotMapped]
        public bool IsIncoming { get; set; }

        [NotMapped]
        public DateTime TransferDateRequested => DateRequested;

        [NotMapped]
        public string RequestStatus => Status ? "Approved" : "Pending";

        [NotMapped]
        public int TargetOfficeId => CurrentOfficeId;

        [NotMapped]
        public int OriginOfficeId => PrevOfficeId;
    }
}
