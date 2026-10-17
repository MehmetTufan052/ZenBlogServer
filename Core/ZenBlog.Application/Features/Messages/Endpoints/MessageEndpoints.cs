using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZenBlog.Application.Features.Messages.Commands;

namespace ZenBlog.Application.Features.Messages.Endpoints
{
    public static class MessageEndpoints
    {
        public static void RegisterMessageEndpoints(this IEndpointRouteBuilder app)
        {
            var messages = app.MapGroup("/messages").WithTags("Messages");

            messages.MapPost("",
                async (CreateMessageCommand command, IMediator _mediator) =>
                {
                    var result = await _mediator.Send(command);
                    return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
                });
        }
    }
}
