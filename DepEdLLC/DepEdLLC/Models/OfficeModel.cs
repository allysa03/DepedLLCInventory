using System.ComponentModel.DataAnnotations.Schema;

namespace DepEdLLC.Models
{
    [Table("offices")] // maps to PostgreSQL table
    public class Office
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("office_head")]
        public int? OfficeHead { get; set; }

        [Column("contact_number")]
        public string Contact { get; set; } = string.Empty;

        [Column("location")]
        public string Location { get; set; } = string.Empty;
    }

    public class OfficeWithHeadDapper
    {
        public int OfficeId { get; set; }
        public string OfficeName { get; set; }
        public string HeadName { get; set; }

        public string OfficeContact { get; set; }

        public string OfficeLocation { get; set; }
        public bool IsSelected { get; set; }

        public int? AccountID { get; set; }
    }

    public class OfficePersonnelListDapper
    {
        public int PersonnelID { get; set; }
        public string PersonnelName { get; set; }
        public string PositionName { get; set; }

        public string ContactNumber { get; set; }

        public string EmailAddress { get; set; }

        public DateTime? HiredDate { get; set; }

        public bool IsSelected { get; set; }
    }

    public class PersonnelDropdownDapper
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;
        public int? accountID { get; set; }
    }

    public class OfficeEquipmentListDapper
    {
        public string ItemName { get; set; }
        public int Serviceable { get; set; }
        public int ForRepair { get; set; }
        public int Unserviceable { get; set; }
        public int TotalCount { get; set; }
    }

}