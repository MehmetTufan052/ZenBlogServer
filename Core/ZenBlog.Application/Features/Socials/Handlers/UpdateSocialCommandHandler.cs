using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.Socials.Commands;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.Socials.Handlers
{
    public class UpdateSocialCommandHandler(IRepository<Social> _repository, IMapper _mapper, IUnitOfWork _unitOfWork) : IRequestHandler<UpdateSocialCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateSocialCommand request, CancellationToken cancellationToken)
        {
            var social = await _repository.GetByIdAsync(request.Id);
            if (social == null)
            {
                return BaseResult<object>.Fail("Social not found");
            }
            _mapper.Map(request,social);
            _repository.Update(social);
            await _unitOfWork.SaveChangesAsync();
            return BaseResult<object>.Success("Social Updated");
        }
    }
}
