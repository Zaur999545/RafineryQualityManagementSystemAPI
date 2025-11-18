using System.ComponentModel.DataAnnotations;

namespace RafineryQualityManamentSystemApi.Models.Dtos
{
    public class AnswerUpdateDto
    {
        [Required]
        public int Id { get; set; }        // Cavabın ID-si
       
        [Required]

        public string? Value { get; set; }  // Yeni cavab mətni

        [Required]

        public int QuestionId { get; set; }  // Aid olduğu sualın ID-si

    }
}