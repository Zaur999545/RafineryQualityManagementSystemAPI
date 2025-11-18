using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RafineryQualityManamentSystemAPI.Models
{
    public class Equipment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        //  Foreign key — hər avadanlıq bir sahəyə (Area) aiddir
        [ForeignKey("Area")]
        public int AreaId { get; set; }
        public Area? Area { get; set; }

        //  Bir avadanlığın bir çox keyfiyyət hesabatı (QualityReport) ola bilər
        public ICollection<QualityReport>? QualityReports { get; set; }

        //  Bir avadanlıq bir çox ControlForm ilə əlaqədə ola bilər (many-to-many)
        public ICollection<ControlForm>? ControlForms { get; set; }

        //  Bir avadanlığın detalları (one-to-one əlaqə)
        public EquipmentDetail? EquipmentDetail { get; set; }
    }
}
