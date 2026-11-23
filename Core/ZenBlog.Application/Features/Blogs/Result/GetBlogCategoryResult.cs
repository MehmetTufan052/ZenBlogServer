using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZenBlog.Application.Features.Blogs.Result
{
    public class GetBlogCategoryResult
    {
        public Guid Id { get; set; }
        public string CategoryName { get; set; }
    }
}
