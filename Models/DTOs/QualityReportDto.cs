namespace RafineryQualityManamentSystemAPI.Models.DTOs
{

    public class QualityReportDto
    {
        public int Id { get; set; }
        public string ReportTitle { get; set; } = string.Empty;
        public string? Status { get; set; }
        public int AreaId { get; set; }
        public string? AreaName { get; set; }
        public int EquipmentId { get; set; }
        public string? EquipmentName { get; set; }
    }
}


