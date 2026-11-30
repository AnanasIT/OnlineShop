using Microsoft.EntityFrameworkCore;
using OnlineShop.Data;
using OnlineShop.Models.Dtos;
using OnlineShop.Models;
using OnlineShop.Implementations.IProduct;
using OnlineShop.Models.Dtos.Products;
using OnlineShop.Implementations.ICache;
using OnlineShop.Infrastructure.Cache;

namespace OnlineShop.Implementations;

public class ProductService : IProductService
{
    protected ILogger<ProductService> _logger;
    protected AppDbContext _db;
    ICacheService _cache;

    public ProductService(ILogger<ProductService> logger, AppDbContext db, ICacheService cache) {
        _logger = logger;    
        _db= db;
        _cache = cache;
    }



    public async Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default) {

        var cached = await _cache.GetAsync<List<ProductDto>>(CacheKeys.ProductsAll, ct);
        if (cached is not null) return cached;


        var result = await _db.Products
                    .AsTracking()
                    .Where(g => g.IsActive == true)
                    .OrderBy(g => g.Name)
                    .Select(g => new ProductDto
                    {
                        Id = g.Id,
                        Name = g.Name,
                        Description = g.Description,
                        Price = g.Price,
                        Stock = g.Stock,
                        CategoryId = g.CategoryId,
                        CategoryName = g.Category.Name,
                        ImageUrl = g.ImageUrl,
                        IsActive = g.IsActive,
                        CreatedAt = g.CreatedAt

                    })
                    .ToListAsync(ct);

        await _cache.SetAsync(CacheKeys.ProductsAll, result, TimeSpan.FromMinutes(5), ct);
        return result;
    }



    public async Task<ProductDto?> GetOnByIdAsync(int Id, CancellationToken ct = default)
    {
        var key = CacheKeys.Product(Id);
        var cached = await _cache.GetAsync<ProductDto>(key, ct);
        if (cached is not null) return cached;


        var findProduct = await _db.Products.AsNoTracking()
                    .Select(g => new ProductDto
                    {
                        Id = g.Id,
                        Name = g.Name,
                        Description = g.Description,
                        Price = g.Price,
                        Stock = g.Stock,
                        CategoryId = g.CategoryId,
                        CategoryName = g.Category.Name,
                        ImageUrl = g.ImageUrl,
                        IsActive = g.IsActive,
                        CreatedAt = g.CreatedAt
                    })
                    .FirstOrDefaultAsync(t => t.Id == Id, ct);
        
        if (findProduct is not null) {
            await _cache.SetAsync(key, findProduct, TimeSpan.FromMinutes(5), ct);
        }
        return findProduct;
    }



    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var findProduct = await _db.Categories.FirstOrDefaultAsync(t => t.Id == request.CategoryId, ct);
        if (findProduct is null) {
            _logger.LogWarning("Категория не существует");
            throw new InvalidOperationException("Категория не существует");
        }

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId,
            ImageUrl = request.ImageUrl!,
            IsActive = true
        };

        await _db.Products.AddAsync(product, ct);
        await _db.SaveChangesAsync(ct);
        await _cache.RemoveAsync(CacheKeys.ProductsAll, ct);

        _logger.LogInformation($"Товар {product.Id} создан: {product.Name}");
        return await GetOnByIdAsync(product.Id, ct) ??
            throw new InvalidOperationException("Не удалось загрузить созданный товар");
    }



    public async Task<ProductDto?> UpdateProductAsync (int Id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var findProduct = await _db.Products.FirstOrDefaultAsync(t => t.Id == Id);
        if (findProduct is null) {
            _logger.LogWarning("Товара с таким Id не найдено");
        }

        var findCategory = await _db.Categories.FirstOrDefaultAsync(t => t.Id == request.CategoryId);
        if (findCategory is null) {
            _logger.LogWarning("Категория не существует");
            throw new InvalidOperationException("Категория не существует");
        }

        findProduct!.Name = request.Name;
        findProduct!.Description = request.Description;
        findProduct!.Price = request.Price;
        findProduct.Stock = request.Stock;
        findProduct.CategoryId = request.CategoryId;
        findProduct.ImageUrl = request.ImageUrl;
        findProduct.IsActive = request.IsActive;

        await _db.SaveChangesAsync(ct);
        await _cache.RemoveAsync(CacheKeys.Product(Id), ct);
        await _cache.RemoveAsync(CacheKeys.ProductsAll, ct);

        _logger.LogInformation($"Товар {findProduct.Id} обновлен");
        return await GetOnByIdAsync(findProduct.Id, ct);

    }



    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var findProduct = await _db.Products.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (findProduct is null) {
            _logger.LogWarning("Товара с таким Id не найдено");
            throw new InvalidOperationException("Товара с таким Id не найдено");
        }

        var inOrders = await _db.OrderItems.FirstOrDefaultAsync(t => t.ProductId == id, ct);
        if (inOrders is not null) {
            findProduct.IsActive = false;
            await _db.SaveChangesAsync(ct);
            await _cache.RemoveAsync(CacheKeys.Product(id), ct);
            await _cache.RemoveAsync(CacheKeys.ProductsAll, ct);
            
            _logger.LogInformation($"Товар {id} деактивирован");
            return true;
        }

        _db.Products.Remove(findProduct);
        await _db.SaveChangesAsync(ct);
        await _cache.RemoveAsync(CacheKeys.Product(id), ct);
        await _cache.RemoveAsync(CacheKeys.ProductsAll, ct);

        _logger.LogInformation($"Товар {id} удален");
        return true;
    }
}