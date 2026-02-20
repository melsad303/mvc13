using AutoMapper;
using MVC_Practica.Models;
using MVC_Practica.ViewModels.Admin.Slider;
using MVC_Practica.ViewModels.Admin.Work;

namespace MVC_Practica.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Slider, SliderVm>();
            CreateMap<SliderImage, SliderImageVm>();
            CreateMap<Work, WorkVm>()
                     .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                     .ForMember(dest => dest.MainImage, opt => opt.MapFrom(src => src.Images.FirstOrDefault(m => m.IsMain).Image));
            CreateMap<Work, SingleWorkVm>()
                     .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
        }
    }
}
