using AutoMapper;
using MediatR;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.TeamMembers.Commands;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.TeamMembers.Handlers;

public class CreateTeamMemberCommandHandler(IRepository<TeamMember> _repository, IMapper _mapper, IUnitOfWork _unitOfWork) : IRequestHandler<CreateTeamMemberCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(CreateTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var teamMember = _mapper.Map<TeamMember>(request);
        await _repository.CreateAsync(teamMember);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success(teamMember);
    }
}
