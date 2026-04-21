using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
//using static Android.Graphics.Paint;
//using static Android.Icu.Text.CaseMap;
//using static Android.Util.EventLogTags;
//using static Java.Text.Normalizer;

namespace DepEdLLC.Models
{
    public class AccountingRecord
    {
        public int Id { get; set; }
        public string UacsCode { get; set; } = string.Empty;
        public string RcaCode { get; set; } = string.Empty;
        public string UnitType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string AccountCode { get; set; } = string.Empty;
        public DateTime? DateCreated { get; set; }
        //public decimal Cost { get; set; }
        public string? Description { get; set; } = string.Empty;

        //public string Category { get; set; } = string.Empty;
        //public string Status { get; set; } = "Active";
        //public string CreatedBy { get; set; } = string.Empty;

    }


    [Table("acct_rca_code")]
    public class AccoutingRecordCreate
    {
        [Key]
        public int id { get; set; }

        [Column("uacsCodeID")]
        public int? uacsCodeID { get; set; }

        [Column("acctTitle")]
        public string acctTitle { get; set; } = string.Empty;

        [Column("rcaCode")]
        public string rcaCode { get; set; } = string.Empty;

        [Column("description")]
        public string description { get; set; } = string.Empty;

        [Column("isIUS")]
        public bool isIUs { get; set; }
    }
}
