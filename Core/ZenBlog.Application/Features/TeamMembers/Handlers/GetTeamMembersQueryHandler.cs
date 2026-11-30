using AutoMapper;
using MediatR;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.TeamMembers.Queries;
using ZenBlog.Application.Features.TeamMembers.Result;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.TeamMembers.Handlers;

public class GetTeamMembersQueryHandler(IRepository<TeamMember> _repository, IMapper _mapper) : IRequestHandler<GetTeamMembersQuery, BaseResult<List<GetTeamMembersQueryResult>>>
{
    public async Task<BaseResult<List<GetTeamMembersQueryResult>>> Handle(GetTeamMembersQuery request, CancellationToken cancellationToken)
    {
        var teamMembers = await _repository.GetAllAsync();
        var values = _mapper.Map<List<GetTeamMembersQueryResult>>(teamMembers);
        return BaseResult<List<GetTeamMembersQueryResult>>.Success(values);
    }
}
