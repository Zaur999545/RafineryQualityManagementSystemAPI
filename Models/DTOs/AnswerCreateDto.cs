using System.ComponentModel.DataAnnotations;

namespace RafineryQualityManamentSystemAPI.Models.Dtos
{
    public class AnswerCreateDto
    {
        [Required]
        public string Text { get; set; } = string.Empty;  // Cavab mətni

        [Required]
        public int QuestionId { get; set; }              // Hansı suala aiddir

        public bool IsCorrect { get; set; } = false;     // Cavabın düzgün olub-olmaması
    }
}
