using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DepEdLLC.Models
{
    [Table("personnel")] // map to PostgreSQL table
    public class Personnel
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("employeeID")]
        public int EmployeeID { get; set; }

        [Column("firstName")]
        public string FirstName { get; set; } = string.Empty;

        [Column("middleName")]
        public string MiddleName { get; set; } = string.Empty;

        [Column("lastName")]
        public string LastName { get; set; } = string.Empty;

        [Column("hiredDate")]
        public DateTime? HiredDate { get; set; }

        [Column("contactNumber")]
        public string ContactNumber { get; set; } = string.Empty;

        [Column("emailAddress")]
        public string EmailAddress { get; set; } = string.Empty;

        [Column("position")]
        public int Position { get; set; }

        [Column("department")]
        public int Department { get; set; }

        [Column("accountID")]
        public int? AccountID { get; set; }
    }

    public class PersonnelListDapper
    {
        public int PersonnelId { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? PositionName { get; set; }
        public string? DepartmentName { get; set; }
        public string? ContactNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public DateTime? HiredDate { get; set; }

        public bool IsSelected { get; set; }
    }

    public class PositionDropdownDapper
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class OfficeDropdownDapper
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int? OfficeHeadId { get; set; }
    }
}
