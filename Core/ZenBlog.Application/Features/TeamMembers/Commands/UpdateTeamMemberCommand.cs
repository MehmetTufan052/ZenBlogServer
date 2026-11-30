using MediatR;
using ZenBlog.Application.Base;

namespace ZenBlog.Application.Features.TeamMembers.Commands;

public record UpdateTeamMemberCommand : IRequest<BaseResult<object>>
{
    public Guid Id { get; init; }
    public string FullName { get; init; }
    public string Position { get; init; }
    public string ImageUrl { get; init; }
    public string? Description { get; init; }
    public string? TwitterUrl { get; init; }
    public string? LinkedinUrl { get; init; }
    public string? InstagramUrl { get; init; }
    public string? GithubUrl { get; init; }
}
