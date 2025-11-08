using Microsoft.AspNetCore.Mvc;
using WebApplication8.Models;
using WebApplication8.Repositories.Interfaces;

namespace WebApplication8.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchasesController : ControllerBase
    {
        private readonly IUserPurchaseRepository _purchaseRepository;

        public PurchasesController(IUserPurchaseRepository purchaseRepository)
        {
            _purchaseRepository = purchaseRepository;
        }

        [HttpPost]
        public async Task<IActionResult> AddPurchase(UserPurchase purchase)
        {
            if (purchase.UserId <= 0 || purchase.ProductId <= 0 || purchase.Price <= 0)
            {
                return BadRequest("UserId, ProductId and valid Price are required");
            }

            try
            {
                await _purchaseRepository.AddPurchaseAsync(purchase);
                return CreatedAtAction(nameof(GetUserPurchases), new { userId = purchase.UserId }, purchase);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error adding purchase: {ex.Message}");
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserPurchases(int userId)
        {
            try
            {
                var purchases = await _purchaseRepository.GetUserPurchasesAsync(userId);
                return Ok(purchases);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error getting user purchases: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPurchase(int id)
        {
            var purchase = await _purchaseRepository.GetPurchaseByIdAsync(id);
            if (purchase == null)
            {
                return NotFound();
            }
            return Ok(purchase);
        }
    }
}