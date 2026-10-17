using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.ContactInfos.Commands;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.ContactInfos.Handlers
{
    public class UpdateContactInfoCommandHandler(IRepository<ContactInfo> _repository, IMapper _mapper, IUnitOfWork _unitOfWork) : IRequestHandler<UpdateContactInfoCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateContactInfoCommand request, CancellationToken cancellationToken)
        {
            var contactInfo = await _repository.GetByIdAsync(request.Id);
            if (contactInfo == null)
            {
                return BaseResult<object>.Fail("Contact info not found");
            }
            _mapper.Map(request, contactInfo);
            _repository.Update(contactInfo);
            await _unitOfWork.SaveChangesAsync();
            return BaseResult<object>.Success("Contact Info Updated");
        }
    }
}
