using Microsoft.EntityFrameworkCore;
using MVC_Practica.Data;
using MVC_Practica.Services.Interfaces;

namespace MVC_Practica.Services
{
    public class LayoutService : IlayoutService
    {
        private readonly AppDbContext _context;
        public LayoutService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Dictionary<string, string>> GetAllSettingAsync()
        {
            return await _context.Settings.ToDictionaryAsync(m => m.Key, m => m.Value);
        }
    }
}
