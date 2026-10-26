using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ZenBlog.Application.Features.Users.Commands;
using ZenBlog.Application.Features.Users.Queries;
using HttpResults = Microsoft.AspNetCore.Http.Results;

namespace ZenBlog.Application.Features.Users.Endpoints
{
    public static class UserEndpoints
    {
        public static void RegisterUserEndpoints(this IEndpointRouteBuilder app)
        {
            var users= app.MapGroup("/users").WithTags("Users").AllowAnonymous();

            users.MapPost("register",
                async (IMediator mediator, CreateUserCommand command) =>
            {
                var response = await mediator.Send(command);
                return response.IsSuccess ? HttpResults.Ok(response) : HttpResults.BadRequest(response);
            });

            users.MapPost("login",
                async (IMediator mediator, GetLoginQuery query) =>
                {
                    var response = await mediator.Send(query);
                    return response.IsSuccess ? HttpResults.Ok(response) : HttpResults.BadRequest(response);
                });
        }

    }
}
