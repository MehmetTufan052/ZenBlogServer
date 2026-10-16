using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.Comments.Queries
{
    public class GetCommentByIdQueryResult
    {
        public string UserId { get; set; }

        public virtual AppUser User { get; set; }
        public string Body { get; set; }
        public DateTime CommentDate { get; set; }


        //public virtual IList<SubComment> SubComments { get; set; }

        public Guid BlogId { get; set; }
        public virtual Blog Blog { get; set; }
    }
}
