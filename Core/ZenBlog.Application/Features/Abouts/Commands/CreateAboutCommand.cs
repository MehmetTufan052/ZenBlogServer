using MediatR;
using ZenBlog.Application.Base;

namespace ZenBlog.Application.Features.Abouts.Commands;

public record CreateAboutCommand :IRequest<BaseResult<object>>
{
    public string Title { get; init; }
    public string Description { get; init; }
    public string ImageUrl { get; init; }
    public string Mission { get; init; }
    public string Vision { get; init; }
}
