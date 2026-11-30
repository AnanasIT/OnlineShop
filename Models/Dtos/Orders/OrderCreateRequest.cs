namespace OnlineShop.Models.Dtos.Orders;

public class CreateOrderRequest
{
    public List<CreateOrderItemRequest> Items {get; set;} = new();
}
