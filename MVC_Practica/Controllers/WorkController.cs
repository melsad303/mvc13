using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Practica.Data;
using MVC_Practica.Models;

namespace MVC_Practica.Controllers
{
    public class WorkController : Controller
    {
        private readonly AppDbContext _context;
        public WorkController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Work> works =await _context.Works.Include(m=>m.Images).ToListAsync();
            return View(works);
        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            
            Work work = await _context.Works.Include(m=> m.Category).Include(m => m.Images).FirstOrDefaultAsync(m => m.Id == id);

            if(work == null) return NotFound();
            return View(work);

        }
    }
}
