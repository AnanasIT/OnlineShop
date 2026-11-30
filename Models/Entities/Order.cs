using OnlineShop.Models.Entities;
namespace OnlineShop.Models;

public class Order : BaseEntity
{
    public int UserId {get; set;}
    public User User {get; set;} = default!;
    public string Status {get; set;} = OrderStatuses.Pending;
    public decimal Total {get; set;}

    public List<OrderItem> Items {get; set;} = new();
}


public static class OrderStatuses
{
    public const string Pending = "Pending";
    public const string Paid = "Paid";
    public const string Shipped = "Shipped";
    public const string Cancelled = "Cancelled";
}