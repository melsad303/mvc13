using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MVC_Practica.Services.Interfaces;
using MVC_Practica.ViewModels;

namespace MVC_Practica.ViewComponents
{
    public class SliderViewComponent : ViewComponent
    {
        private readonly ISliderService _sliderService;
        private readonly ISliderImageService _sliderImageService;     
        public SliderViewComponent(ISliderService sliderService, 
                                   ISliderImageService sliderImageService)
        {
            _sliderService = sliderService;
            _sliderImageService = sliderImageService;     
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return await Task.FromResult(View(new SliderHomeVm
            {
                Sliders = await _sliderService.GetAllAsync(),
                SliderImage = await _sliderImageService.GetAsync()
            }));
        }
    }
}
