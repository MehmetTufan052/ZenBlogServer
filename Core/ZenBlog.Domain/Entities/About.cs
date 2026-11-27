using ZenBlog.Domain.Entities.Common;
namespace ZenBlog.Domain.Entities;

public class About:BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public string Mission { get; set; }
    public string Vision { get; set; }
}
