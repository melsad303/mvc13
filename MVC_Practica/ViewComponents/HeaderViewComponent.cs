using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Practica.Models;
using MVC_Practica.Services.Interfaces;
using MVC_Practica.ViewModels;
using Newtonsoft.Json;

namespace MVC_Practica.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly IlayoutService _layoutService;
        private readonly IHttpContextAccessor _httpContext;
        private readonly UserManager<AppUser> _userManager;
        public HeaderViewComponent(IlayoutService layoutService,
                                   IHttpContextAccessor httpContext,
                                   UserManager<AppUser> userManager)
        {
            _layoutService = layoutService;
            _httpContext = httpContext;
            _userManager = userManager;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {

            string fullName = string.Empty;
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                fullName = user.FullName;
            }
      
            

            return await Task.FromResult(View(new HeaderVm
            {
                Settings = await _layoutService.GetAllSettingAsync(),
                BasketCount = GetBasketCount(),
                UserFullName = fullName
            }));
        }

        private int GetBasketCount()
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
            return basket.Sum(m=>m.WorkCount);
        }
    } 
}
