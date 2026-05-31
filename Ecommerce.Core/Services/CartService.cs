using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;

namespace Ecommerce.Core.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;

        public CartService(ICartRepository cartRepo, IProductRepository productRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
        }

        public async Task<CartResponse> GetMyCartAsync(int userId)
        {
            var cart = await _cartRepo.GetByUserIdAsync(userId);
            if (cart == null)
                return new CartResponse();

            return MapToResponse(cart);
        }

        public async Task<CartResponse> AddItemAsync(int userId, CartItemRequest request)
        {
            // Check product exists
            var product = await _productRepo.GetByIdAsync(request.ProductId);
            if (product == null)
                throw new Exception("product not found");

            // Check stock
            if (product.Stock < request.Quantity)
                throw new Exception("invalid quantity, not enough stock");

            // Get or create cart
            var cart = await _cartRepo.GetByUserIdAsync(userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await _cartRepo.AddAsync(cart);
                await _cartRepo.SaveAsync();
            }

            // Check if item already exists
            var existingItem = cart.items.FirstOrDefault(i => i.ProductId == request.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += request.Quantity;
                existingItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                cart.items.Add(new CartItem
                {
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    Price = product.DiscountPrice ?? product.Price
                });
            }

            _cartRepo.Update(cart);
            await _cartRepo.SaveAsync();

            return MapToResponse(cart);
        }

        public async Task<CartResponse> UpdateItemAsync(int userId, int itemId, CartItemRequest request)
        {
            var cart = await _cartRepo.GetByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("not found");

            var item = cart.items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                throw new Exception("item not found");

            var product = await _productRepo.GetByIdAsync(item.ProductId);
            if (product!.Stock < request.Quantity)
                throw new Exception("invalid quantity, not enough stock");

            item.Quantity = request.Quantity;
            item.UpdatedAt = DateTime.UtcNow;

            _cartRepo.Update(cart);
            await _cartRepo.SaveAsync();

            return MapToResponse(cart);
        }

        public async Task RemoveItemAsync(int userId, int itemId)
        {
            var cart = await _cartRepo.GetByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("not found");

            var item = cart.items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                throw new Exception("item not found");

            cart.items.Remove(item);

            _cartRepo.Update(cart);
            await _cartRepo.SaveAsync();
        }

        public async Task ClearCartAsync(int userId)
        {
            var cart = await _cartRepo.GetByUserIdAsync(userId);
            if (cart == null)
                throw new Exception("not found");

            cart.items.Clear();

            _cartRepo.Update(cart);
            await _cartRepo.SaveAsync();
        }

        private static CartResponse MapToResponse(Cart cart) => new()
        {
            Id = cart.Id,
            Items = cart.items.Select(i => new CartItemResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.product?.Name ?? string.Empty,
                ProductImage = i.product?.productImages.FirstOrDefault(img => img.IsMain)?.ImageUrl,
                Price = i.Price,
                Quantity = i.Quantity,
                TotalPrice = i.Price * i.Quantity
            }).ToList(),
            TotalAmount = cart.items.Sum(i => i.Price * i.Quantity),
            TotalItems = cart.items.Sum(i => i.Quantity)
        };
    }
}