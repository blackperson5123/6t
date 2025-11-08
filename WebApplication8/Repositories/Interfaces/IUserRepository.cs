using WebApplication8.Models;

namespace WebApplication8.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetDataAsync();
        Task<User?> GetDataAsync(int id);
        Task AddAsync(User user);
        Task DeleteAsync(int id);
        Task EditAsync(User user);
    }
}