using Pet_Shopping_App.Core.AppModel;
using Pet_Shopping_App.Core.Interfaces.IRepositories;
using Pet_Shopping_App.Core.Interfaces.IServices;
using Pet_Shopping_App.Models;

namespace Pet_Shopping_App.Infrastructure.Services
{
    public class PetShoppingService : IPetShoppingService
    {
        private readonly IPetShoppingRepository _petRepository;

        public PetShoppingService(IPetShoppingRepository petRepository)
        {
            _petRepository = petRepository;
        }
        public async Task<List<PetInfo>> GetAllPetsAsync()
        {
           return await _petRepository.GetAllPetsAsync();
        }
        public async Task<AddToCartPetResponseDto> AddtoCartAsync(addtocartItemDto request)
        {
            return await _petRepository.AddtoCartAsync(request);
        }
        public async Task<StatusCode_Message> Removefromcart(int userId, int petId)
        {
            return await _petRepository.Removefromcart(userId, petId);
        }

        public async Task<List<CartItemResponse>> GetCartAsync(int userId)
        {
            return await _petRepository.GetCartAsync(userId);
        }

        //public async Task UpdateQuantityAsync(int cartItemId, int userId, int quantity)
        //{
        //    //return await _petRepository.UpdateQuantityAsync(cartItemId, userId, quantity);
        //}

        public async Task<OrderResponse> CheckoutAsync(int userId, CheckoutRequest req)
        {
            return await _petRepository.CheckoutAsync(userId, req.ShippingAddress);
        }

        public async Task<List<OrderResponse>> GetOrdersAsync(int userId)
        {
            return await _petRepository.GetUserOrdersAsync(userId);
        }

        //public Task UpdateQuantityAsync(int cartItemId, int userId, int quantity)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
