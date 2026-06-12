using System.Threading.Tasks;

namespace Personal_Assistance_App.Services.Local
{
    public interface ILocalStorageService
    {
        Task SaveAsync<T>(string filename, T obj);
        Task<T?> LoadAsync<T>(string filename) where T : class;
        Task<bool> ExistsAsync(string filename);
        Task DeleteAsync(string filename);
    }
}