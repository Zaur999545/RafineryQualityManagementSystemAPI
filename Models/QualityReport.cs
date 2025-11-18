using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RafineryQualityManamentSystemAPI.Models
{
    public class QualityReport
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Report adi bos ola bilmez.")]
        [StringLength(150)]
        public string? ReportName { get; set; } = string.Empty;
        public string? Status { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }

        [Required(ErrorMessage = "Area secilmelidir.")]

        public int AreaId { get; set; }
        [JsonIgnore]
        public Area? Area { get; set; }
        [Required(ErrorMessage = "Equipment secilmelidir.")]
     
        public int EquipmentId { get; set; }
        [JsonIgnore]
        public Equipment? Equipment { get; set; }
    }
}