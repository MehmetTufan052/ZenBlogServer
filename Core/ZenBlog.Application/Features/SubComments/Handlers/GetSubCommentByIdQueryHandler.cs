using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.SubComments.Queries;
using ZenBlog.Application.Features.SubComments.Result;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.SubComments.Handlers
{
    public class GetSubCommentByIdQueryHandler(IRepository<SubComment> _repository, IMapper _mapper, IUnitOfWork _unitOfWork) : IRequestHandler<GetSubCommentByIdQuery, BaseResult<GetSubCommentByIdQueryResult>>
    {
        public async Task<BaseResult<GetSubCommentByIdQueryResult>> Handle(GetSubCommentByIdQuery request, CancellationToken cancellationToken)
        {
           var value= await _repository.GetByIdAsync(request.Id);
            if (value == null)
            {
                return BaseResult<GetSubCommentByIdQueryResult>.NotFound("Subcomment not found");
            }

            var subComment= _mapper.Map<GetSubCommentByIdQueryResult>(value);
            return BaseResult<GetSubCommentByIdQueryResult>.Success(subComment);
        }
    }
}
