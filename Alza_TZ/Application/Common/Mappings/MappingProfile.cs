using Alza_TZ.Application.Common.DTOs;
using Alza_TZ.Domain.Entities;
using AutoMapper;

namespace Alza_TZ.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductResponse>();
    }
}
