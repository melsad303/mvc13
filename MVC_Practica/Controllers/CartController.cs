using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Practica.Data;
using MVC_Practica.Models;
using MVC_Practica.ViewModels;
using Newtonsoft.Json;

namespace MVC_Practica.Controllers
{
    public class CartController : Controller
    {
        private readonly IHttpContextAccessor _httpContext;
        private readonly AppDbContext _context;
        public CartController(IHttpContextAccessor httpContext, AppDbContext context)
        {
            _httpContext = httpContext;
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<BasketVm> basket;

            if (_httpContext.HttpContext.Request.Cookies["basket"] != null)
            {
                basket = JsonConvert.DeserializeObject<List<BasketVm>>(_httpContext.HttpContext.Request.Cookies["basket"]);
            }
            else
            {
                basket = new List<BasketVm>();
            }

            List<BasketDetailVm> basketDetails = new();

            foreach (var item in basket)
            {
                var work = await _context.Works.Include(m => m.Images).FirstOrDefaultAsync(m=>m.Id == item.WorkId);
                basketDetails.Add(new BasketDetailVm
                {
                    Id = work.Id,
                    WorkCount = item.WorkCount,
                    Title = work.Title,
                    Imagae = work.Images.FirstOrDefault(m => m.IsMain).Image,
                    Total = (decimal)(item.WorkCount * work.Price),
                    //GrandTotal = (decimal)(basket.Sum(m => m.WorkCount * work.Price))
                });
            }

            return View(basketDetails);
        }
    }
}

