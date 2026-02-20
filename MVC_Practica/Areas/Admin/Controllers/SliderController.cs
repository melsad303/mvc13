using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Practica.Data;
using MVC_Practica.Services.Interfaces;

namespace MVC_Practica.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SuperAdmin, Admin")]
    public class SliderController : Controller
    {
        private readonly ISliderService _sliderService;
  
        public SliderController(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }
    
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _sliderService.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            var slider = await _sliderService.GetByIdAsync((int)id);
            if(slider is null) return NotFound();
            return View(slider);
        }
    }
}
