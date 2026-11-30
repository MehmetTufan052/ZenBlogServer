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
using ZenBlog.Application.Features.Abouts.Commands;
using ZenBlog.Application.Features.Abouts.Queries;

namespace ZenBlog.Application.Features.Abouts.Endpoints
{
    public static class AboutEndpoints
    {
        public static void RegisterAboutEndpoints(this IEndpointRouteBuilder app)
        {
            var abouts = app.MapGroup("/abouts").WithTags("Abouts");

            abouts.MapGet("",
                async (IMediator _mediator) =>
                {
                    var result = await _mediator.Send(new GetAboutsQuery());
                    return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
                }).AllowAnonymous();

            abouts.MapPost("",
                async (IMediator _mediator, CreateAboutCommand command) =>
                {
                    var results = await _mediator.Send(command);
                    return results.IsSuccess ? Results.Ok(results) : Results.BadRequest(results);
                }).AllowAnonymous();
            abouts.MapPut(""
                , async (IMediator _mediator,UpdateAboutCommand command) =>
                {
                    var results = await _mediator.Send(command);
                    return results.IsSuccess ? Results.Ok(results) : Results.BadRequest(results);
                });

            abouts.MapDelete("{id}"
                , async (Guid id, IMediator _mediator) =>
                {
                    var results = await _mediator.Send(new RemoveAboutCommand(id));
                    return results.IsSuccess ? Results.Ok(results) : Results.BadRequest(results);
                }).AllowAnonymous();

        }
    }
}
