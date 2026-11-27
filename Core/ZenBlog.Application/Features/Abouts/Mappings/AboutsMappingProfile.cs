using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZenBlog.Application.Features.Abouts.Commands;
using ZenBlog.Application.Features.Abouts.Result;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.Abouts.Mappings
{
    public class AboutsMappingProfile :Profile
    {
        public AboutsMappingProfile()
        {
            CreateMap<About, GetAboutsQueryResult>().ReverseMap();    
            CreateMap<About, CreateAboutCommand>().ReverseMap();    
            CreateMap<About, UpdateAboutCommand>().ReverseMap();    
        }
    }
}
