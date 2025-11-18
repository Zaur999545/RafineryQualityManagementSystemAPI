using System.ComponentModel.DataAnnotations;

namespace RafineryQualityManamentSystemAPI.Models
{
    public class Answer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty; // Cavab mətni

        public bool IsCorrect { get; set; } // Cavab düzgünlük yoxlaması

        // Hər Answer bir Question-a aiddir
        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        // Cavabın dəyəri (Text, Number, Yes/No və s.)
        public string? Value { get; set; }
    }
}
