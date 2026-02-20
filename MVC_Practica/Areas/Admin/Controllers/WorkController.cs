using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Practica.Data;
using MVC_Practica.Services.Interfaces;

namespace MVC_Practica.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SuperAdmin, Admin")]

    public class WorkController : Controller
    {
        private readonly IWorkService _workService;
        public WorkController(IWorkService workService)
        {
            _workService = workService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _workService.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if(id is null) return BadRequest();
            var work = await _workService.GetByIdAsync((int)id);
            if(work is null) return NotFound();
            return View(work);
        }
    }
}
