namespace RafineryQualityManamentSystemAPI.Models
{
    public class Area
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

         public string? Description { get; set; }


        // Navigation property — əlaqə (One-to-Many)
        public ICollection<Equipment>? Equipments { get; set; }

        public ICollection<QualityReport>? QualityReports { get; set; }
    }

}
