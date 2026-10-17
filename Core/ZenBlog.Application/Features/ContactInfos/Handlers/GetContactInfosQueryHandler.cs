using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.ContactInfos.Queries;
using ZenBlog.Application.Features.ContactInfos.Result;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.ContactInfos.Handlers
{
    public class GetContactInfosQueryHandler(IRepository<ContactInfo> _repository, IMapper _mapper, IUnitOfWork _unitOfWork) : IRequestHandler<GetContactInfosQuery, BaseResult<List<GetContactInfosQueryResult>>>
    {
        public async Task<BaseResult<List<GetContactInfosQueryResult>>> Handle(GetContactInfosQuery request, CancellationToken cancellationToken)
        {
            var contactInfo = await _repository.GetAllAsync();
            var values= _mapper.Map<List<GetContactInfosQueryResult>>(contactInfo);
            return BaseResult<List<GetContactInfosQueryResult>>.Success(values);
        }
    }
}
