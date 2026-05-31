using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;

namespace Ecommerce.Core.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;

        public OrderService(
            IOrderRepository orderRepo,
            ICartRepository cartRepo,
            IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _cartRepo = cartRepo;
            _productRepo = productRepo;
        }

        public async Task<PaginatedResponse<OrderResponse>> GetMyOrdersAsync(
            int userId, int page, int pageSize)
        {
            var result = await _orderRepo.GetByUserIdAsync(userId, page, pageSize);

            return new PaginatedResponse<OrderResponse>
            {
                Items = result.Items.Select(MapToResponse).ToList(),
                TotalCount = result.TotalCount,
                CurrentPage = result.CurrentPage,
                TotalPages = result.TotalPages,
                HasNext = result.HasNext,
                HasPrevious = result.HasPrevious
            };
        }

        public async Task<OrderResponse> GetByIdAsync(int id, int userId)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null)
                throw new Exception("not found");

            if (order.UserId != userId)
                throw new Exception("forbidden");

            return MapToResponse(order);
        }

        public async Task<OrderResponse> PlaceOrderAsync(int userId, OrderRequest request)
        {
            // Get cart
            var cart = await _cartRepo.GetByUserIdAsync(userId);
            if (cart == null || !cart.items.Any())
                throw new Exception("invalid cart is empty");

            // Check stock for all items
            foreach (var item in cart.items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product == null || product.Stock < item.Quantity)
                    throw new Exception($"invalid not enough stock for {item.product?.Name}");
            }

            // Calculate total
            decimal total = cart.items.Sum(i => i.Price * i.Quantity);
            decimal shippingCost = total > 500 ? 0 : 50; // Free shipping over 500

            // Create order
            var order = new Order
            {
                UserId = userId,
                AddressId = request.AddressId,
                Notes = request.Notes,
                Status = "Pending",
                TotalAmount = total + shippingCost,
                ShippingCost = shippingCost,
                Discount = 0,
                Items = cart.items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            await _orderRepo.AddAsync(order);

            // Update stock
            foreach (var item in cart.items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                product!.Stock -= item.Quantity;
                _productRepo.Update(product);
            }

            // Clear cart
            cart.items.Clear();
            _cartRepo.Update(cart);

            await _orderRepo.SaveAsync();

            return MapToResponse(order);
        }

        public async Task CancelOrderAsync(int id, int userId)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null)
                throw new Exception("not found");

            if (order.UserId != userId)
                throw new Exception("forbidden");

            if (order.Status != "Pending")
                throw new Exception("invalid cannot cancel order that is not pending");

            order.Status = "Cancelled";
            order.UpdatedAt = DateTime.UtcNow;

            // Restore stock
            foreach (var item in order.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.Stock += item.Quantity;
                    _productRepo.Update(product);
                }
            }

            _orderRepo.Update(order);
            await _orderRepo.SaveAsync();
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null)
                throw new Exception("not found");

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            _orderRepo.Update(order);
            await _orderRepo.SaveAsync();
        }

        private static OrderResponse MapToResponse(Order order) => new()
        {
            Id = order.Id,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            ShippingCost = order.ShippingCost,
            Discount = order.Discount,
            Notes = order.Notes,
            CreatedAt = order.CreatedAt,
            AddressId = order.AddressId,
            Items = order.Items.Select(i => new OrderItemResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? string.Empty,
                ProductImage = i.Product?.productImages
                    .FirstOrDefault(img => img.IsMain)?.ImageUrl,
                Price = i.Price,
                Quantity = i.Quantity,
                TotalPrice = i.Price * i.Quantity
            }).ToList()
        };
    }
}
