using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DepEdLLC.Models
{
    [Table("positions")]
    public class PositionsModel
    {
        [Key]
        public int id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;
    }
}
