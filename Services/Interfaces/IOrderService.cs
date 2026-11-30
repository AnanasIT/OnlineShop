using OnlineShop.Models.Dtos;
using OnlineShop.Models.Dtos.Orders;
namespace OnlineShop.Implementations.IOrder;

public interface IOrderService
{
    public Task<OrderDto> CreateAsync(int userId, CreateOrderRequest request, CancellationToken ct = default);
    public Task<List<OrderDto>> GetMyAsync(int userId, CancellationToken ct = default);
    public Task<OrderDto?> GetByIdAsync(int id, int userId, CancellationToken ct = default);
    public Task<bool> CancelAsync(int id, int userId, CancellationToken ct = default); 
}