using ZenBlog.Application.Base;

namespace ZenBlog.Application.Features.TeamMembers.Result;

public class GetTeamMembersQueryResult : BaseDto
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public string ImageUrl { get; set; }
    public string? Description { get; set; }
    public string? TwitterUrl { get; set; }
    public string? LinkedinUrl { get; set; }
    public string? InstagramUrl { get; set; }
    public string? GithubUrl { get; set; }
}
