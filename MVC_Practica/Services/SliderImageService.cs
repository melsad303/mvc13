using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MVC_Practica.Data;
using MVC_Practica.Services.Interfaces;
using MVC_Practica.ViewModels.Admin.Slider;

namespace MVC_Practica.Services
{
    public class SliderImageService : ISliderImageService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public SliderImageService(AppDbContext context,
                                  IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
         
        public async Task<SliderImageVm> GetAsync()
        {
            return _mapper.Map<SliderImageVm>(await _context.SliderImages.FirstOrDefaultAsync(m => m.IsMain));
        }
    }
}
