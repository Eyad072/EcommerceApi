using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;
namespace Ecommerce.Core.ServiceContracts
{
    public interface IPaymentService
    {
        public Task<string> CreatePaymentIntentAsync(int OrderId, int UserId);
        public Task<PaymentRespose> ConfirmPaymentAsync(int  OrderId, int UserId,string PaymentMethodId);

        public Task<PaymentRespose> GetByOrderIdAsync(int OrderId,int UserId);
    }
}
