using AutoMapper;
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
    public class UpdateAboutCommandHandler(IRepository<About> _repository, IMapper _mapper, IUnitOfWork _unitOfWork) : IRequestHandler<UpdateAboutCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateAboutCommand request, CancellationToken cancellationToken)
        {
            var about = await _repository.GetByIdAsync(request.Id);
            if (about == null)
            {
                return BaseResult<object>.Fail("About not found");
            }
            _mapper.Map(request, about);
            _repository.Update(about);
            await _unitOfWork.SaveChangesAsync();
            return BaseResult<object>.Success("About Updated");
        }
    }
}
