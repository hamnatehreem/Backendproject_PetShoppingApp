using Microsoft.AspNetCore.Mvc;
using Pet_Shopping_App.Core.AppModel;
using Pet_Shopping_App.Core.Interfaces.IServices;
using Pet_Shopping_App.Models;
using System.Collections.Generic;

namespace Pet_Shopping_App.Controllers
{
    [Route("api/petshopping")]
    [ApiController]
    public class PetShoppingController : ControllerBase
    {
        private readonly IPetShoppingService _petshoppingService;
        private readonly int _currentUserId = 1;
        public PetShoppingController(IPetShoppingService petShoppingService)
        {
            _petshoppingService = petShoppingService;
        }

        [HttpGet("AllPets")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllPetsAsync()
        {
            var tickets = await _petshoppingService.GetAllPetsAsync();

            return Ok(new GenericResponse<List<PetInfo>>
            {
                IsSucceeded = true,
                StatusCode = 200,
                Data = tickets,
                Message = "Pets list retrieved successfully"
            });
        }

        [HttpPost("addtocart/create")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GenericResponse<AddToCartPetResponseDto>))]
        public async Task<IActionResult> AddtoCartAsync([FromBody] addtocartItemDto request)
        {
            var result = await _petshoppingService.AddtoCartAsync(request);
            return Ok(new GenericResponse<AddToCartPetResponseDto>(result)
            {
                IsSucceeded = true,
                StatusCode = 200,
                Message = "Items added to cart successfully."
            });
        }

        [HttpDelete("removefromcart")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GenericResponse<int>))]
        public async Task<IActionResult> Removefromcart(int userId, int petId)
        {
            var remove = await _petshoppingService.Removefromcart(userId, petId);
            return Ok(new GenericResponse<string>("Success")
            {
                IsSucceeded = true,
                StatusCode = remove.StatusCode,
                Message = remove.Message
            });
        }

        //[HttpPost("cart/update/{cartItemId}")]
        //public async Task<IActionResult> UpdateQuantity(int cartItemId, [FromBody] int newQuantity)
        //{
        //    await _petshoppingService.UpdateQuantityAsync(cartItemId, _currentUserId, newQuantity);
        //    return Ok(new { message = "Quantity updated" });
        //}
        [HttpGet("getcartitems/userid")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GenericResponse<List<CartItemResponse>>))]
        public async Task<ActionResult<List<CartItemResponse>>> GetCart(int userId)
        {
            var cart = await _petshoppingService.GetCartAsync(userId);
            return Ok(new GenericResponse<List<CartItemResponse>>(cart)
            {
                IsSucceeded = true,
                StatusCode = 200,
                Message = "Cart items retrieved successfully."
            });
        }

        [HttpPost("cartitems/checkout")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GenericResponse<OrderResponse>))]
        public async Task<ActionResult<OrderResponse>> Checkout([FromBody] CheckoutRequest request)
        {
            var order = await _petshoppingService.CheckoutAsync(_currentUserId, request);
            return Ok(new GenericResponse<OrderResponse>(order)
            {
                IsSucceeded = true,
                StatusCode = 200,
                Message = "Order placed successfully."
            });
        }

        [HttpGet("getallorders/userId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GenericResponse<List<OrderResponse>>))]
        public async Task<ActionResult<List<OrderResponse>>> GetOrders(int userId)
        {
            var orders = await _petshoppingService.GetOrdersAsync(userId);
            return Ok(new GenericResponse<List<OrderResponse>>(orders)
            {
                IsSucceeded = true,
                StatusCode = 200,
                Message = "Order Items list retrieved successfully."
            });
        }
    }
}
