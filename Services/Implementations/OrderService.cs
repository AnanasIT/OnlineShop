using OnlineShop.Data;
using OnlineShop.Models.Dtos;
using OnlineShop.Models.Dtos.Orders;
using OnlineShop.Implementations.IOrder;
using OnlineShop.Models;
using Azure.Core;
using Microsoft.EntityFrameworkCore;

namespace OnlineShop.Implementations;
using OnlineShop.Implementations.Cache;
using OnlineShop.Implementations.ICache;
using OnlineShop.Infrastructure.Cache;

public class OrderService : IOrderService
{
    AppDbContext _db;
    ILogger<OrderService> _logger;
    ICacheService _service;

    public OrderService(AppDbContext db, ILogger<OrderService> logger, ICacheService service) {
        _db = db;
        _logger = logger;
        _service = service;
    }


    public async Task<OrderDto> CreateAsync(int userId, CreateOrderRequest request, CancellationToken ct = default)
    {
        if (request.Items.Count == 0)
            throw new InvalidOperationException("Заказ не может быть пустым");

        var itemsByProduct = request.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        if (itemsByProduct.Any(i => i.Quantity <= 0))
            throw new InvalidOperationException("Количество должно быть больше нуля");


        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        try
        {
            var productIds = itemsByProduct.Select(i => i.ProductId).ToList();

            var products = await _db.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync(ct);

            if (products.Count != productIds.Count)
                throw new InvalidOperationException("Один или несколько товаров не найдены");

            var order = new Order
            {
                UserId = userId,
                Status = OrderStatuses.Pending,
                Items = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var item in itemsByProduct)
            {
                var product = products.First(p => p.Id == item.ProductId);

                if (!product.IsActive)
                    throw new InvalidOperationException($"Товар '{product.Name}' недоступен");

                if (product.Stock < item.Quantity)
                    throw new InvalidOperationException(
                        $"Недостаточно товара '{product.Name}': запрошено {item.Quantity}, доступно {product.Stock}");


                product.Stock -= item.Quantity;

                var unitPrice = product.Price;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice
                });

                total += unitPrice * item.Quantity;
            }

            order.Total = total;
            _db.Orders.Add(order);

            await _db.SaveChangesAsync(ct);

            await _service.RemoveAsync(CacheKeys.ProductsAll, ct);
            foreach (var item in order.Items) {
                await _service.RemoveAsync(CacheKeys.Product(item.ProductId), ct);
            }


            await tx.CommitAsync(ct);

            _logger.LogInformation(
                $"Заказ {order.Id} создан: user={userId}, total={order.Total}, items={order.Items.Count}");

            return await GetByIdAsync(order.Id, userId, ct)
                   ?? throw new InvalidOperationException("Не удалось загрузить созданный заказ");
        }

        catch (DbUpdateConcurrencyException ex)
        {
            await tx.RollbackAsync(ct);
            _logger.LogWarning(ex, $"Конкурентное изменение стока при создании заказа user={userId}");
            throw new InvalidOperationException("Товар только что купили. Попробуйте ещё раз.");
        }

        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }



    public async Task<OrderDto?> GetByIdAsync(int id, int userId, CancellationToken ct = default)
    {
        return await _db.Orders.AsNoTracking().Where(i => i.Id == id && i.UserId == userId)
        .Select(i => new OrderDto
        {
            Id = i.Id,
                Status = i.Status,
                Total = i.Total,
                CreatedAt = i.CreatedAt,
                Items = i.Items.Select(g => new OrderItemDto
                {
                    ProductId = g.ProductId,
                    ProductName = g.Product.Name,
                    Quantity = g.Quantity,
                    UnitPrice = g.UnitPrice,
                    LineTotal = g.UnitPrice * g.Quantity
                }).ToList()

        }).FirstOrDefaultAsync(ct);
    }



    public async Task<List<OrderDto>> GetMyAsync(int userId, CancellationToken ct = default)
    {
        return await _db.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                Status = o.Status,
                Total = o.Total,
                CreatedAt = o.CreatedAt,
                Items = o.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.UnitPrice * i.Quantity
                }).ToList()
            })
            .ToListAsync(ct);
    }



    public async Task<bool> CancelAsync(int id, int userId, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        try
        {
            var order = await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId, ct);

            if (order is null) return false;

            if (order.Status == OrderStatuses.Cancelled)
                throw new InvalidOperationException("Заказ уже отменён");

            if (order.Status == OrderStatuses.Shipped)
                throw new InvalidOperationException("Нельзя отменить отправленный заказ");


            var productIds = order.Items.Select(i => i.ProductId).ToList();
            var products = await _db.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync(ct);

            foreach (var item in order.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product is not null)
                    product.Stock += item.Quantity;
            }

            order.Status = OrderStatuses.Cancelled;
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            await _service.RemoveAsync(CacheKeys.ProductsAll, ct);
            foreach (var item in order.Items) {
                await _service.RemoveAsync(CacheKeys.Product(item.ProductId), ct);
            }

            _logger.LogInformation($"Заказ {id} отменён, сток возвращён");
            return true;
        }


        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }
}