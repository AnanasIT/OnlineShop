using OnlineShop.Models.Dtos.Products;
namespace OnlineShop.Implementations.IProduct;

public interface IProductService
{
    public Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default);
    public Task<ProductDto?> GetOnByIdAsync(int Id, CancellationToken ct = default);
    public Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default);
    public Task<ProductDto?> UpdateProductAsync(int Id, UpdateProductRequest request, CancellationToken ct = default);
    public Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}