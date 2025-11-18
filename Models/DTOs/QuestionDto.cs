namespace RafineryQualityManamentSystemAPI.DTOs
{
    public class QuestionDTO
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int ControlFormId { get; set; }
        public string? ControlFormName { get; set; }
    }
}
