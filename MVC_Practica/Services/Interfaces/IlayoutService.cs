namespace MVC_Practica.Services.Interfaces
{
    public interface IlayoutService 
    {
        Task<Dictionary<string, string>> GetAllSettingAsync();
    }
}
