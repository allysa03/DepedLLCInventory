using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DepEdLLC.Models
{
    [Table("series_format_settings")]
    public class DBSeriesFormatSetting
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("document_type")]
        public string DocumentType { get; set; } = string.Empty;

        [Column("format")]
        public string Format { get; set; } = string.Empty;

        [Column("is_enabled")]
        public bool IsEnabled { get; set; } = true;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}