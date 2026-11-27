using ZenBlog.Application.Base;

namespace ZenBlog.Application.Features.Abouts.Result
{
    public class GetAboutsQueryResult :BaseDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Mission { get; set; }
        public string Vision { get; set; }
    }
}
