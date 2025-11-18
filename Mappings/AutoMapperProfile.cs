using AutoMapper;
using RafineryQualityManamentSystemAPI.Models;
using RafineryQualityManamentSystemAPI.Models.DTOs;

namespace RafineryQualityManamentSystemAPI.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Area, AreaDto>().ReverseMap();
            CreateMap<Equipment, EquipmentDto>().ReverseMap();
            CreateMap<QualityReport, QualityReportDto>().ReverseMap();
        }
    }
}
