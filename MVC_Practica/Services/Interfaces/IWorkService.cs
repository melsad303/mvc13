using MVC_Practica.ViewModels.Admin.Work;

namespace MVC_Practica.Services.Interfaces
{
    public interface IWorkService
    {
        Task<IEnumerable<WorkVm>> GetAllAsync();
        Task<SingleWorkVm> GetByIdAsync(int id);
    }
}
