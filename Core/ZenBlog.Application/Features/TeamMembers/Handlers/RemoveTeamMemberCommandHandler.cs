using MediatR;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.TeamMembers.Commands;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.TeamMembers.Handlers;

public class RemoveTeamMemberCommandHandler(IRepository<TeamMember> _repository, IUnitOfWork _unitOfWork) : IRequestHandler<RemoveTeamMemberCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(RemoveTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var teamMember = await _repository.GetByIdAsync(request.Id);
        if (teamMember == null)
        {
            return BaseResult<object>.Fail("Team member not found");
        }
        _repository.Delete(teamMember);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Team member deleted");
    }
}
