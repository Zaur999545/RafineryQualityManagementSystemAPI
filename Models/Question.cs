using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RafineryQualityManamentSystemAPI.Models
{
    public class Question
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty; // Sualın mətni

        [Required]
        public string Type { get; set; } = "Text"; // Məs: "Text", "YesNo", "Number"

        // Xarici açar (Foreign Key) – Hər sual bir ControlForm-a məxsusdur
        [ForeignKey("ControlForm")]
        public int ControlFormId { get; set; }

        public ControlForm? ControlForm { get; set; }

        // Hər sualın cavabları ola bilər
        public ICollection<Answer>? Answers { get; set; }
    }
}
