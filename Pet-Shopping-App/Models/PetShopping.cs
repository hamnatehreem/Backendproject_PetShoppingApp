namespace Pet_Shopping_App.Models
{
    public class PetInfo
    {
        public int Id { get; set; }
        public string Name {  get; set; }
        public string ImageUrl { get; set; }
        public int Price { get; set; }
        public int CreatedById { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? DeletedById { get; set; }
        public string? DeletedByName { get; set; }
        public DateTime? DeletedOn { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? DeletedById { get; set; }
        public string? DeletedByName { get; set; }
        public DateTime? DeletedOn { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }

    }
    public class addtocartItemDto
    {
        public int UserId { get; set; }
        public int PetId { get; set; }
        public int Quantity { get; set; }

    }
    public class AddToCartPetResponseDto
    {
        public int CartItemId { get; set; }
        public int PetId { get; set; }
        public string PetName { get; set; }
        public string ImageUrl { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; }
    }
    public class CheckoutRequest
    {
        public string ShippingAddress { get; set; } = string.Empty;
    }
    public class CartItemResponse
    {
        public int CartItemId { get; set; }
        public int PetId { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }
    public class OrderResponse
    {
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime OrderDate { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public string Message { get; set; } = "Order created successfully";
    }
}
