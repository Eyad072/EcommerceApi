using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.Models;
using Ecommerce.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;


namespace Ecommerce.Infrastructure.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;
        public CartRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Cart?> GetByUserIdAsync(int userId)
        {
            return await _context.Carts
                .Include(c => c.items)
                .ThenInclude(i => i.product)
                .ThenInclude(p => p.productImages)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
        public async Task AddAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
        }
        public void Update(Cart cart)
        {
            _context.Carts.Update(cart);
        }
        public async Task<bool> SaveAsync()
        {
            return await _context.SaveChangesAsync()>0;
        }
    }
}
