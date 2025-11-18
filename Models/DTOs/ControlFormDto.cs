using System.ComponentModel.DataAnnotations;

public class ControlFormDto
{
    public int Id { get; set; }

    // Title → FormName
    public string FormName { get; set; } = string.Empty;

    // Many-to-many üçün equipment-lərin ID-ləri və adları
    public List<int> EquipmentIds { get; set; } = new List<int>();
    public List<string> EquipmentNames { get; set; } = new List<string>();
}

public class ControlFormCreateDto
{
    [Required]
    public string FormName { get; set; } = string.Empty;

    [Required]
    public List<int> EquipmentIds { get; set; } = new List<int>();
    public object? EquipmentId { get; internal set; }
}

public class ControlFormUpdateDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    public string FormName { get; set; } = string.Empty;

    [Required]
    public List<int> EquipmentIds { get; set; } = new List<int>();
}
