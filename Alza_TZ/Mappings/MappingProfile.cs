using Alza_TZ.DTOs;
using Alza_TZ.Models;
using AutoMapper;

namespace Alza_TZ.Mappings;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
            CreateMap<Product, ProductResponse>();
            CreateMap<DescriptionUpdateRequest, Product>();
    }
}