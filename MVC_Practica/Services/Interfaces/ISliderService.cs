using MVC_Practica.Models;
using MVC_Practica.ViewModels.Admin.Slider;

namespace MVC_Practica.Services.Interfaces
{
    public interface ISliderService
    {
        Task CreateAsync(Slider slider);
        Task<List<SliderVm>> GetAllAsync();
        Task<SliderVm> GetByIdAsync(int id);
    }
}
