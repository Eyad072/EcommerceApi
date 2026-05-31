using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace Ecommerce.Core.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly IConfiguration _config;

        public PaymentService(
            IPaymentRepository paymentRepo,
            IOrderRepository orderRepo,
            IConfiguration config)
        {
            _paymentRepo = paymentRepo;
            _orderRepo = orderRepo;
            _config = config;
        }

        public async Task<string> CreatePaymentIntentAsync(int orderId, int userId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null)
                throw new Exception("not found");

            if (order.UserId != userId)
                throw new Exception("forbidden");

            if (order.Status != "Pending")
                throw new Exception("invalid order is not pending");

            // Create PaymentIntent with Stripe
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(order.TotalAmount * 100), // Stripe uses cents
                Currency = "usd",
                PaymentMethodTypes = new List<string> { "card" },
                Metadata = new Dictionary<string, string>
                {
                    { "OrderId", orderId.ToString() },
                    { "UserId", userId.ToString() }
                }
            };

            var service = new PaymentIntentService();
            var intent = await service.CreateAsync(options);

            return intent.ClientSecret;
        }

        public async Task<PaymentRespose> ConfirmPaymentAsync(
            int orderId, int userId, string paymentMethodId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null)
                throw new Exception("not found");

            if (order.UserId != userId)
                throw new Exception("forbidden");

            // Confirm with Stripe
            var options = new PaymentIntentConfirmOptions
            {
                PaymentMethod = paymentMethodId
            };

            var service = new PaymentIntentService();
            var intent = await service.ConfirmAsync(paymentMethodId, options);

            // Save payment
            var payment = new Payment
            {
                OrderId = orderId,
                Amount = order.TotalAmount,
                Method = "Card",
                Status = intent.Status == "succeeded" ? "Paid" : "Failed",
                TransactionId = intent.Id,
                PaidAt = intent.Status == "succeeded" ? DateTime.UtcNow : null
            };

            await _paymentRepo.AddAsync(payment);

            // Update order status
            order.Status = intent.Status == "succeeded" ? "Processing" : "Pending";
            order.UpdatedAt = DateTime.UtcNow;
            _orderRepo.Update(order);

            await _paymentRepo.SaveAsync();

            return MapToResponse(payment);
        }

        public async Task<PaymentRespose> GetByOrderIdAsync(int orderId, int userId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null)
                throw new Exception("not found");

            if (order.UserId != userId)
                throw new Exception("forbidden");

            var payment = await _paymentRepo.GetByOrderIdAsync(orderId);
            if (payment == null)
                throw new Exception("not found");

            return MapToResponse(payment);
        }

        private static PaymentRespose MapToResponse(Payment payment) => new()
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            Amount = payment.Amount,
            Method = payment.Method,
            Status = payment.Status,
            TransactionId = payment.TransactionId,
            PaidAt = payment.PaidAt
        };
    }
}