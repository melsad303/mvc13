using MVC_Practica.Models;
using MVC_Practica.ViewModels.Admin.Slider;

namespace MVC_Practica.Services.Interfaces
{
    public interface ISliderImageService
    {
        Task<SliderImageVm> GetAsync();
    }
}
