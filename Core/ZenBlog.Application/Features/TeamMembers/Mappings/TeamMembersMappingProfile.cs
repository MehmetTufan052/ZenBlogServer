using AutoMapper;
using ZenBlog.Application.Features.TeamMembers.Commands;
using ZenBlog.Application.Features.TeamMembers.Result;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.TeamMembers.Mappings;

public class TeamMembersMappingProfile : Profile
{
    public TeamMembersMappingProfile()
    {
        CreateMap<TeamMember, GetTeamMembersQueryResult>().ReverseMap();
        CreateMap<TeamMember, CreateTeamMemberCommand>().ReverseMap();
        CreateMap<TeamMember, UpdateTeamMemberCommand>().ReverseMap();
    }
}
