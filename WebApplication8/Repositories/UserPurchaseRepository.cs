using Microsoft.EntityFrameworkCore;
using WebApplication8.Data;
using WebApplication8.Models;
using WebApplication8.Repositories.Interfaces;

namespace WebApplication8.Repositories
{
    public class UserPurchaseRepository : IUserPurchaseRepository
    {
        private readonly ApplicationDbContext _context;

        public UserPurchaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddPurchaseAsync(UserPurchase purchase)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == purchase.UserId);
            if (user == null)
            {
                throw new ArgumentException($"User with id {purchase.UserId} not found");
            }

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == purchase.ProductId && !p.IsDeleted);
            if (product == null)
            {
                throw new ArgumentException($"Product with id {purchase.ProductId} not found or deleted");
            }

            purchase.PurchaseDate = DateTime.UtcNow;

            await _context.UserPurchases.AddAsync(purchase);
            await _context.SaveChangesAsync();
        }

        public async Task<List<UserPurchase>> GetUserPurchasesAsync(int userId)
        {
            return await _context.UserPurchases
                .Include(up => up.User)
                .Include(up => up.Product)
                .Where(up => up.UserId == userId)
                .OrderByDescending(up => up.PurchaseDate)
                .ToListAsync();
        }

        public async Task<UserPurchase?> GetPurchaseByIdAsync(int id)
        {
            return await _context.UserPurchases
                .Include(up => up.User)
                .Include(up => up.Product)
                .FirstOrDefaultAsync(up => up.Id == id);
        }
    }
}