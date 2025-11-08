using WebApplication8.Models;

namespace WebApplication8.Repositories.Interfaces
{
    public interface IUserPurchaseRepository
    {
        Task AddPurchaseAsync(UserPurchase purchase);
        Task<List<UserPurchase>> GetUserPurchasesAsync(int userId);
        Task<UserPurchase?> GetPurchaseByIdAsync(int id);
    }
}