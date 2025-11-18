using AutoMapper;
using RafineryQualityManamentSystemAPI.Models;
using RafineryQualityManamentSystemAPI.Models.Dtos;

namespace RafineryQualityManamentSystemAPI.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Answer → AnswerDto mapping
            CreateMap<Answer, AnswerDto>()
                .ForMember(dest => dest.QuestionText,
                    opt => opt.MapFrom(src => src.Question != null ? src.Question.Text : ""))
                .ForMember(dest => dest.ControlFormId,
                    opt => opt.MapFrom(src => src.Question != null ? src.Question.ControlFormId : 0))
                .ForMember(dest => dest.ControlFormTitle,
                    opt => opt.MapFrom(src => (src.Question != null && src.Question.ControlForm != null)
                        ? src.Question.ControlForm.FormName
                        : ""));
        }
    }
}
