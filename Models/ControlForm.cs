using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RafineryQualityManamentSystemAPI.Models
{
    public class ControlForm
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string FormName { get; set; } = string.Empty; // Formun adı (məs: "Gündəlik yoxlama formu")

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //  Bir ControlForm-un bir çox sualı ola bilər
        public ICollection<Question>? Questions { get; set; }

        //  Bir ControlForm bir çox Equipment ilə əlaqədə ola bilər (many-to-many)
        public ICollection<Equipment>? Equipments { get; set; }
    }
}

