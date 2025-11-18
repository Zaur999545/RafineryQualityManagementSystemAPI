namespace RafineryQualityManamentSystemAPI.Models.Dtos
{
    public class AnswerDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }

        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;

        public int ControlFormId { get; set; }
        public string ControlFormTitle { get; set; } = string.Empty;
    }

    public class AnswerCreateDtos
    {
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int QuestionId { get; set; }
    }
}
