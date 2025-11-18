using System.ComponentModel.DataAnnotations;
namespace RafineryQualityManamentSystemAPI.Models.Dtos
{
    public class QuestionUpdateDto
    {

        [Required]
        public int Id { get; set; }

        [Required]

        public string Text { get; set; } = string.Empty;

        [Required]

        public string Type { get; set; } = "Text";

        [Required]
        public int ControlFormId { get; set; }
    }
}