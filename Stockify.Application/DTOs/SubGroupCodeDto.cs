namespace Stockify.Application.DTOs;

public class SubGroupCodeDto
{
    public int Id { get; set; }
    public int GroupCodeId { get; set; }
    public string GroupCodeName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
}
