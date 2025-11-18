using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RafineryQualityManamentSystemAPI.Models
{
    public class EquipmentDetail
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string SerialNumber { get; set; } = string.Empty;

        [Required]
        public DateTime ManufactureDate { get; set; }

        [StringLength(100)]
        public string Manufacturer { get; set; } = string.Empty;

        // Foreign key (One-to-One)
        public int EquipmentId { get; set; }

        public Equipment? Equipment { get; set; }
    }
}
