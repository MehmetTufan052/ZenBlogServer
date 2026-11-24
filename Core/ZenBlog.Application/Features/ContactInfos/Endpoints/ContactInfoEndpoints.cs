using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZenBlog.Application.Features.ContactInfos.Commands;
using ZenBlog.Application.Features.ContactInfos.Queries;

namespace ZenBlog.Application.Features.ContactInfos.Endpoints
{
    public static class ContactInfoEndpoints
    {
        public static void RegisterContactInfoEndpoints(this IEndpointRouteBuilder app)
        {
            var contactInfos = app.MapGroup("/contactInfos").WithTags("ContactInfos");

            contactInfos.MapGet("",
                async (IMediator _mediator) =>
                {
                    var result = await _mediator.Send(new GetContactInfosQuery());
                    return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
                }).AllowAnonymous();

            contactInfos.MapGet("{id}",
                async (Guid id, IMediator _mediator) =>
                {
                    var results = await _mediator.Send(new GetContactInfoByIdQuery(id));
                    return results.IsSuccess ? Results.Ok(results) : Results.BadRequest(results);
                });
            contactInfos.MapPost("",
                async (IMediator _mediator, CreateContactInfoCommand command) =>
                {
                    var results = await _mediator.Send(command);
                    return results.IsSuccess ? Results.Ok(results) : Results.BadRequest(results);
                });
            contactInfos.MapPut(""
                , async (IMediator _mediator,UpdateContactInfoCommand command) =>
                {
                    var results = await _mediator.Send(command);
                    return results.IsSuccess ? Results.Ok(results) : Results.BadRequest(results);
                });

            contactInfos.MapDelete("{id}"
                , async (Guid id, IMediator _mediator) =>
                {
                    var results = await _mediator.Send(new RemoveContactInfoCommand(id));
                    return results.IsSuccess ? Results.Ok(results) : Results.BadRequest(results);
                });

        }
    }
}
