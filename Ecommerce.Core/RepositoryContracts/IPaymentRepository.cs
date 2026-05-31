using Ecommerce.Core.Models;
namespace Ecommerce.Core.RepositoryContracts
{
    public interface IPaymentRepository
    {
        public Task<Payment?> GetByOrderIdAsync(int  orderId);
        public Task AddAsync(Payment payment);
        public void Update(Payment payment);

        public Task<bool> SaveAsync();


    }
}
