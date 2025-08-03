namespace ArticlesAPI.Core.Entities;

public class SectionTag
{
    public int SectionId { get; set; }
    public int TagId { get; set; }
    
    // Navigation properties
    public virtual Section Section { get; set; } = null!;
    public virtual Tag Tag { get; set; } = null!;
}
