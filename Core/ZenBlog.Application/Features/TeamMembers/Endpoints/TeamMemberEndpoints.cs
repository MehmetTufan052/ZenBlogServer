using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ZenBlog.Application.Features.TeamMembers.Commands;
using ZenBlog.Application.Features.TeamMembers.Queries;

namespace ZenBlog.Application.Features.TeamMembers.Endpoints;

public static class TeamMemberEndpoints
{
    public static void RegisterTeamMemberEndpoints(this IEndpointRouteBuilder app)
    {
        var teamMembers = app.MapGroup("/teamMembers").WithTags("TeamMembers");

        teamMembers.MapGet("",
            async (IMediator _mediator) =>
            {
                var result = await _mediator.Send(new GetTeamMembersQuery());
                return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
            }).AllowAnonymous();

        teamMembers.MapPost("",
            async (IMediator _mediator, CreateTeamMemberCommand command) =>
            {
                var result = await _mediator.Send(command);
                return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
            }).AllowAnonymous();

        teamMembers.MapPut("",
            async (IMediator _mediator, UpdateTeamMemberCommand command) =>
            {
                var result = await _mediator.Send(command);
                return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
            });

        teamMembers.MapDelete("{id}",
            async (Guid id, IMediator _mediator) =>
            {
                var result = await _mediator.Send(new RemoveTeamMemberCommand(id));
                return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
            }).AllowAnonymous();
    }
}
