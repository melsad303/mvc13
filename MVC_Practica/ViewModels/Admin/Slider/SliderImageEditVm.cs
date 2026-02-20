using System.Drawing;

namespace MVC_Practica.ViewModels.Admin.Slider
{
    public class SliderImageEditVm
    {
        public int Id { get; set; }
        public IFormFile Photo { get; set; }
        public string Image { get; set; }
    }
}
