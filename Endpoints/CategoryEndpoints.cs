using Microsoft.EntityFrameworkCore;
using OnlineShop.Models;
using OnlineShop.Implementations;
using OnlineShop.Implementations.ICategory;
using OnlineShop.Models.Dtos.Categories;
using OnlineShop.Validators.CategoryValidator;
using FluentValidation;

namespace OnlineShop.Endpoints.Category;


public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/categories").WithTags("Categories");

        group.MapGet("/", async (ICategoryService service, CancellationToken ct = default) =>
        {
            return Results.Ok(await service.GetlAllAsync(ct));
        })
        .AllowAnonymous()
        .WithName("GetCategories");


        group.MapGet("/{id:int}", async (int id, ICategoryService service, CancellationToken ct = default) =>
        {
            var category = await service.GetOnByIdAsync(id, ct);
            return category is null ? Results.NotFound() : Results.Ok(category);
        })
        .AllowAnonymous()
        .WithName("GetCategory");


        group.MapPost("/", async (CreateCategoryRequest request, IValidator<CreateCategoryRequest> validator,
                                ICategoryService service, 
                                CancellationToken ct = default) =>
        {
            var valid = await validator.ValidateAsync(request, ct);
            switch (valid.IsValid)
            {
                case true:
                    break;
                case false:
                    return Results.BadRequest(valid.Errors.Select(e => e.ErrorMessage));
            }

            try
            {
                var created = await service.CreateCategoryAsync(request, ct);
                return Results.Ok(created);
            }

            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new {error = ex.Message});
            }
        }).RequireAuthorization("AdminOnly")
        .WithName("CreateCategory");


        group.MapPut("/{id:int}", async (int id, UpdateCategoryRequest request, IValidator<UpdateCategoryRequest> validator,
                                        ICategoryService service, CancellationToken ct = default) =>
        {
           var valid = await validator.ValidateAsync(request, ct);
           switch (valid.IsValid)
           {
              case true:
                break;
              case false:
                return Results.BadRequest(valid.Errors.Select(e => e.ErrorMessage));
           }
           
           try
           {
               var updated = await service.UpdateCategoryAsync(id, request, ct);
               return updated is null ? Results.NotFound() : Results.Ok(updated);
           }

           catch (InvalidOperationException ex)
           {
             return Results.Conflict(new {error = ex.Message});
           }
        })
         .RequireAuthorization("AdminOnly")
         .WithName("UpdateCategory");


        group.MapDelete("{id:int}", async (int id, ICategoryService service, CancellationToken ct = default) =>
        {
            try
            {
                var deleted = await service.DeleteCategoryAsync(id, ct);
                return deleted ? Results.NoContent() : Results.NotFound();
            }

            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new {error = ex.Message});
            }

        }).RequireAuthorization("AdminOnly").WithName("DeleteCategory");

    }
}