namespace RafineryQualityManamentSystemAPI.Models.DTOs
{
    public class EquipmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Type { get; set; } 
          public string? Description { get; set; }
        public int AreaId { get; set; }
        public string? AreaName { get; set; }
        
    }

}