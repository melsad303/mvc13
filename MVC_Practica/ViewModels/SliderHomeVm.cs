using MVC_Practica.Models;
using MVC_Practica.ViewModels.Admin.Slider;

namespace MVC_Practica.ViewModels
{
    public class SliderHomeVm
    {
        public List<SliderVm> Sliders { get; set; }
        public SliderImageVm SliderImage { get; set; }
    }
}
