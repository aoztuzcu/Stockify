namespace Stockify.Domain.Entities;

public class SubGroupCode
{
    public int Id { get; set; }
    public int GroupCodeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    // Navigation Properties
    public virtual GroupCode GroupCode { get; set; } = null!;
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
