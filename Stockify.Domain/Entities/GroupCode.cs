namespace Stockify.Domain.Entities;

public class GroupCode
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    // Navigation Properties
    public virtual ICollection<SubGroupCode> SubGroupCodes { get; set; } = new List<SubGroupCode>();
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
