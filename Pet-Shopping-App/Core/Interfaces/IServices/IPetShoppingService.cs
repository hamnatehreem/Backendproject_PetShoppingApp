using Pet_Shopping_App.Core.AppModel;
using Pet_Shopping_App.Models;

namespace Pet_Shopping_App.Core.Interfaces.IServices
{
    public interface IPetShoppingService
    {
        Task<List<PetInfo>>GetAllPetsAsync();
        Task<AddToCartPetResponseDto> AddtoCartAsync(addtocartItemDto request);
        Task<StatusCode_Message> Removefromcart(int userId, int petId);
        Task<List<CartItemResponse>> GetCartAsync(int userId);
        //Task UpdateQuantityAsync(int cartItemId, int userId, int quantity);
        Task<OrderResponse> CheckoutAsync(int userId, CheckoutRequest req);
        Task<List<OrderResponse>> GetOrdersAsync(int userId);
    }
}
