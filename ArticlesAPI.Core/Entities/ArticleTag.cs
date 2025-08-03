namespace ArticlesAPI.Core.Entities;

public class ArticleTag
{
    public int ArticleId { get; set; }
    public int TagId { get; set; }
    public int TagOrder { get; set; }
    
    // Navigation properties
    public virtual Article Article { get; set; } = null!;
    public virtual Tag Tag { get; set; } = null!;
}
