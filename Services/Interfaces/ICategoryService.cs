using OnlineShop.Models.Dtos.Categories;
namespace OnlineShop.Implementations.ICategory;


public interface ICategoryService
{
    public Task<List<CategoryDto>> GetlAllAsync(CancellationToken ct = default);
    public Task<CategoryDto?> GetOnByIdAsync (int Id, CancellationToken ct = default);
    public Task<CategoryDto?> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default);
    public Task<CategoryDto?> UpdateCategoryAsync(int Id, UpdateCategoryRequest request, CancellationToken ct = default);
    public Task<bool> DeleteCategoryAsync(int Id, CancellationToken ct = default);
}