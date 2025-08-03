namespace ArticlesAPI.Core.Entities;

public class Section
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TagsetHash { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual ICollection<SectionTag> SectionTags { get; set; } = new List<SectionTag>();
}
