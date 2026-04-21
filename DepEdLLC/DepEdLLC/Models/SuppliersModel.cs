using System.ComponentModel.DataAnnotations.Schema;

namespace DepEdLLC.Models
{
    [Table("suppliers")]
    public class Supplier
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string name { get; set; } = string.Empty;
        [Column("address")]
        public string address { get; set; } = string.Empty;
        [Column("emailAddress")]
        public string emailAddress { get; set; } = string.Empty;
        [Column("contactNumber")]
        public string contactNumber { get; set; } = string.Empty;
        [Column("tinNumber")]
        public string tinNumber { get; set; } = string.Empty;
    }
}