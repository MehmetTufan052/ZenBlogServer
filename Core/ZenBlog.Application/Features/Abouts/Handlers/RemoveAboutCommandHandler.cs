using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.Abouts.Commands;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.Abouts.Handlers
{
    public class RemoveAboutCommandHandler(IRepository<About> _repository, IUnitOfWork _unitOfWork) : IRequestHandler<RemoveAboutCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(RemoveAboutCommand request, CancellationToken cancellationToken)
        {
           var about= await _repository.GetByIdAsync(request.Id);
            if (about == null)
            {
                return BaseResult<object>.Fail("About not found");
            }
            _repository.Delete(about);
            await _unitOfWork.SaveChangesAsync();
            return BaseResult<object>.Success("About deleted.");
        }
    }
}
