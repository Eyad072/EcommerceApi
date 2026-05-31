using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;
using Stripe.Climate;

namespace Ecommerce.Infrastructure.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
           _context = context;
        }

        public async Task<Payment?> GetByOrderIdAsync(int orderId)
        {
            return await _context.Payments
               .FirstOrDefaultAsync(P => P.OrderId == orderId);
        }
        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
        }
        public void Update(Payment payment)
        {
            _context.Payments.Update(payment);
        }

        public async Task<bool> SaveAsync()
        {
            return await _context.SaveChangesAsync() >0;
        }

        
    }
}
