using MVC_Practica.Models;

namespace MVC_Practica.ViewModels.Admin.Work
{
    public class SingleWorkVm
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public ICollection<WorkImage> images { get; set; }
        public string CategoryName { get; set; }
    }
}
