using MediatR;
using ZenBlog.Application.Base;

namespace ZenBlog.Application.Features.TeamMembers.Commands;

public record RemoveTeamMemberCommand(Guid Id) : IRequest<BaseResult<object>>;
