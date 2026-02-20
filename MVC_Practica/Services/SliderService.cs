using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MVC_Practica.Data;
using MVC_Practica.Models;
using MVC_Practica.Services.Interfaces;
using MVC_Practica.ViewModels.Admin.Slider;

namespace MVC_Practica.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public SliderService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task CreateAsync(Slider slider)
        {
            await _context.Sliders.AddAsync(slider);
            await _context.SaveChangesAsync();
        }

       

        public async Task<List<SliderVm>> GetAllAsync()
        {
           return _mapper.Map<List<SliderVm>> (await _context.Sliders.ToListAsync());
        }

        public async Task<SliderVm> GetByIdAsync(int id)
        {
            return _mapper.Map<SliderVm> (await _context.Sliders.FindAsync(id));
        }
    }
}
  