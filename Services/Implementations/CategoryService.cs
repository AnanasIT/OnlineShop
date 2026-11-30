using OnlineShop.Implementations.ICategory;
using OnlineShop.Data;
using OnlineShop.Models.Dtos.Categories;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Models;

namespace OnlineShop.Implementations;


public class CategoryService : ICategoryService
{
    private ILogger<CategoryService> _logger;
    private AppDbContext _db;

    public CategoryService(ILogger<CategoryService> logger, AppDbContext db)
    {
        _logger = logger;
        _db = db;
    }



    public async Task<List<CategoryDto>> GetlAllAsync(CancellationToken ct = default)
    {
        var result = await _db.Categories.OrderBy(n => n.Name)
                .AsNoTracking()
                .Select(n => new CategoryDto {Id = n.Id, Name = n.Name, Slug = n.Slug, ParrentId = n.ParrentId})
                .ToListAsync(ct);
        
        return result;
    }



    public async Task<CategoryDto?> GetOnByIdAsync(int Id, CancellationToken ct = default)
    {
        var result = await _db.Categories.AsNoTracking()
                        .Where(n => n.Id == Id)
                        .OrderBy(n => n.Name)
                        .Select(n => new CategoryDto {Id = n.Id, Name = n.Name, Slug = n.Slug, ParrentId = n.ParrentId})
                        .FirstOrDefaultAsync(ct);
        return result;
    }



    public async Task<CategoryDto?> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        var findCategory = await _db.Categories.FirstOrDefaultAsync(n => n.Name == request.Name, ct);
        
        if (findCategory is not null) {
            _logger.LogWarning("Категория с таким названием уже существует");
            throw new InvalidOperationException("Категория с таким названием уже существует");
        }

        if (await _db.Categories.AnyAsync(n => n.Slug == request.Slug, ct)) {
            _logger.LogWarning("Категория с таким Slug уже существует");
            throw new InvalidOperationException("Категория с таким Slug уже существует");
        }

        if (request.ParrentId is not null && !await _db.Categories.AnyAsync(n => n.ParrentId == request.ParrentId, ct))
        {
            _logger.LogWarning("Родительская категория не найдена");
            throw new InvalidOperationException("Родительская категория не найдена");
        }

        var new_category = new Category
        {
            Name = request.Name,
            Slug = request.Slug,
            ParrentId = request.ParrentId 
        };

        await _db.Categories.AddAsync(new_category, ct);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation($"Категория {new_category.Name} создана", new_category.Id, new_category.Name);

        return new CategoryDto
        {
            Id = new_category.Id,
            Name = new_category.Name,
            Slug = new_category.Slug,
            ParrentId = new_category.ParrentId
        };
    }



    public async Task<CategoryDto?> UpdateCategoryAsync(int Id, UpdateCategoryRequest request, CancellationToken ct = default)
    {
        var findCategory = await _db.Categories.FirstOrDefaultAsync(t => t.Id == Id);
        
        if (findCategory is null) {
            _logger.LogWarning($"Категории {request.Name} не найдено");
            throw new InvalidOperationException($"Категории {request.Name} не найдено");
        }

        if (findCategory is not null) {
            _logger.LogWarning("Категория с таким названием уже существует");
            throw new InvalidOperationException("Категория с таким названием уже существует");
        }

        if (await _db.Categories.AnyAsync(n => n.Slug == request.Slug, ct)) {
            _logger.LogWarning("Категория с таким Slug уже существует");
            throw new InvalidOperationException("Категория с таким Slug уже существует");
        }

        switch (request.ParrentId == Id)
        {
            case true:
                _logger.LogWarning("Категория не может быть родителем самой себе");
                throw new InvalidOperationException("Категория не может быть родителем самой себе");
        }

        findCategory!.Name = request.Name;
        findCategory.Slug = request.Slug;
        findCategory.ParrentId = request.ParrentId;

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation($"Категория {findCategory.Id} обновлена", findCategory.Id);

        return new CategoryDto
        {
            Id = findCategory.Id,
            Name = findCategory.Name,
            Slug = findCategory.Slug,
            ParrentId = findCategory.ParrentId
        };
    }



    public async Task<bool> DeleteCategoryAsync(int Id, CancellationToken ct)
    {
        var findCategory = await _db.Categories.FirstOrDefaultAsync(t => t.Id == Id);
        
        switch (findCategory is null)
        {
            case true:
                _logger.LogWarning($"Категории {Id} не найдено");
                throw new InvalidOperationException($"Категории {Id} не найдено");
            
            case false:
                break;
        }

        if (await _db.Products.AnyAsync(t => t.CategoryId == Id))
        {
            _logger.LogWarning("Нельзя удалить категорию в которой есть товары");
            throw new InvalidOperationException("Нельзя удалить категорию в которой есть товары");
        }

        if (await _db.Categories.AnyAsync(t => t.ParrentId == Id))
        {
             _logger.LogWarning("Нельзя удалить категорию у которой есть дочерние категории");
            throw new InvalidOperationException("Нельзя удалить категорию у которой есть дочерние категории");
        }

        _db.Categories.Remove(findCategory);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation($"Категория {findCategory.Id} удалена");
        return true;
    }
}