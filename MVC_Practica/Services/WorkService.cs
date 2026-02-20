using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MVC_Practica.Data;
using MVC_Practica.Services.Interfaces;
using MVC_Practica.ViewModels.Admin.Work;

namespace MVC_Practica.Services
{
    public class WorkService : IWorkService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public WorkService(AppDbContext context, 
                           IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<WorkVm>> GetAllAsync()
        {
            var works = await _context.Works.Include(m => m.Category)
                                            .Include(m => m.Images)
                                            .ToListAsync();

            return _mapper.Map<IEnumerable<WorkVm>>(works);  
        }

        public async Task<SingleWorkVm> GetByIdAsync(int id)
        {
            var work = await _context.Works.Include(m => m.Category)
                                       .Include(m => m.Images)
                                       .FirstOrDefaultAsync(m=> m.Id == id);

            return _mapper.Map<SingleWorkVm>(work);
        }
    }
}
