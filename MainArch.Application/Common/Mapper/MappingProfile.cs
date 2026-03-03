using AutoMapper;
using MainArch.Application.Common.Dtos.ProductDtos;
using MainArch.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Common.Mapper
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductReadDto>().ReverseMap();
        }
    }
}
