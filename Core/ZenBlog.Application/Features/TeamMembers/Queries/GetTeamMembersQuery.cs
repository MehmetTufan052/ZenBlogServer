using MediatR;
using ZenBlog.Application.Base;
using ZenBlog.Application.Features.TeamMembers.Result;

namespace ZenBlog.Application.Features.TeamMembers.Queries;

public record GetTeamMembersQuery : IRequest<BaseResult<List<GetTeamMembersQueryResult>>>;
