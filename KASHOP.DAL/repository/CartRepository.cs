using KASHOP.DAL.DATA;
using KASHOP.DAL.Models; // Add this using directive to reference the correct Cart model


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

     
    }
}
