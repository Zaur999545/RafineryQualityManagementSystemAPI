namespace RafineryQualityManamentSystemAPI.Models.DTOs
{
    public class AreaUpdateDto
    {
        public required int Id { get; set; }   // PUT üçün lazımdır
    
    
        public required string Name { get; set; } = string.Empty;
        public required string? Description { get; set; }
    }
}
