using KASHOP.DAL.DATA;
using KASHOP.DAL.Models;
using Microsoft.EntityFrameworkCore; // Add this using directive to reference the correct Cart model


namespace KASHOP.DAL.repository
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _context;

        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Cart> AddAsync(Cart Request)
        {
            await _context.Carts.AddAsync(Request);
            await _context.SaveChangesAsync();
            return Request;
        }

        public Task ClearCartAsync(string userId)
        {
            var carts =  _context.Carts.Where(c => c.UserId == userId);
            _context.Carts.RemoveRange(carts);
            return _context.SaveChangesAsync();

        }

        public async Task<List<Cart>> GetCartByUserIdAsync(string userId)
        {
            var carts = await _context.Carts.Where(c => c.UserId == userId).Include(c=> c.Product).ThenInclude(p=>p.ProductTrnslations).ToListAsync();
            return carts;
        }
        public async Task<Cart?> GetCartItemAsync(string userId, int productId) 
        {
            return await _context.Carts.Include(c => c.Product).FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == userId);
        
        }
        public async Task<Cart> updateCartAsync(Cart cart)
        {

            _context.Carts.Update(cart);
            await _context.SaveChangesAsync();
            return cart;

        }
    }

}
