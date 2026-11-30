using AutoMapper;
using MediatR;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.TeamMembers.Commands;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.TeamMembers.Handlers;

public class UpdateTeamMemberCommandHandler(IRepository<TeamMember> _repository, IMapper _mapper, IUnitOfWork _unitOfWork) : IRequestHandler<UpdateTeamMemberCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(UpdateTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var teamMember = await _repository.GetByIdAsync(request.Id);
        if (teamMember == null)
        {
            return BaseResult<object>.Fail("Team member not found");
        }
        _mapper.Map(request, teamMember);
        _repository.Update(teamMember);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Team member updated");
    }
}
