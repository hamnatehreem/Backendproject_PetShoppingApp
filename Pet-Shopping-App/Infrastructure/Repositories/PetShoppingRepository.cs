using Dapper;
using Microsoft.Data.SqlClient;
using Pet_Shopping_App.Core.AppModel;
using Pet_Shopping_App.Core.Interfaces.IRepositories;
using Pet_Shopping_App.Models;
using System.Data;
using System.Reflection.Metadata;

namespace Pet_Shopping_App.Infrastructure.Repositories
{
    public class PetShoppingRepository : IPetShoppingRepository
    {
        private readonly IDbConnection context;

        public PetShoppingRepository(IDbConnection context)
        {
            this.context = context;
        }
        public async Task<List<PetInfo>> GetAllPetsAsync()
        {
            var parameters = new DynamicParameters();
            var r = await context.QueryAsync<PetInfo>("USP_Pets_GetAll", parameters, commandType: CommandType.StoredProcedure);
            return r.ToList();
        }
        public async Task<AddToCartPetResponseDto> AddtoCartAsync(addtocartItemDto request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_UserId", request.UserId);
            parameters.Add("@p_PetId", request.PetId);
            parameters.Add("@p_Quantity", request.Quantity);
            var result = await context.QueryFirstOrDefaultAsync<AddToCartPetResponseDto>(
                "USP_AddPetToCart",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result!;
        }
        public async Task<StatusCode_Message> Removefromcart(int userId, int petId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_UserId", userId);
            parameters.Add("@p_PetId", petId);
            return await context.QueryFirstAsync<StatusCode_Message>(
              "USP_RemovePetFromCart",
              parameters,
              commandType: CommandType.StoredProcedure
             );
        }
        public async Task<List<CartItemResponse>> GetCartAsync(int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_UserId", userId);
            var result = await context.QueryAsync<CartItemResponse>(
                "USP_GetCartByUserId",
                 parameters,
                 commandType: CommandType.StoredProcedure);           
            return result.ToList();
        }
        //public async Task UpdateQuantityAsync(int cartItemId, int userId, int newQuantity)
        //{
        //    var parameters = new DynamicParameters();
        //    await context.ExecuteAsync("USP_UpdateCartQuantity",
        //        new { CartItemId = cartItemId, UserId = userId, NewQuantity = newQuantity },
        //        commandType: CommandType.StoredProcedure);
        //}

        public async Task<OrderResponse> CheckoutAsync(int userId, string shippingAddress)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_UserId", userId);
            parameters.Add("@p_ShippingAddress", shippingAddress);
            parameters.Add("@p_NewOrderId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            var order = await context.QueryFirstOrDefaultAsync<OrderResponse>(
                "USP_CreateOrderFromCart",
                parameters,
                commandType: CommandType.StoredProcedure);
            int newOrderId = parameters.Get<int>("@p_NewOrderId");
            return order ?? new OrderResponse { Message = "Order creation failed" };
        }

        public async Task<List<OrderResponse>> GetUserOrdersAsync(int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_UserId", userId);
            var result = await context.QueryAsync<OrderResponse>(
                "USP_GetOrdersByUserId",
                parameters,
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }
    }
}
