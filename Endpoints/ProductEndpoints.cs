using FluentValidation;
using OnlineShop.Models;
using OnlineShop.Validators;
using OnlineShop.Implementations;
using OnlineShop.Implementations.IProduct;
using OnlineShop.Models.Dtos.Products;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Endpoints;


public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (IProductService service, CancellationToken ct = default) =>
        {
            return Results.Ok(await service.GetAllAsync(ct));
        }).AllowAnonymous().WithTags("GetProducts");


        group.MapGet("/{id:int}", async (int id, IProductService service, CancellationToken ct = default) =>
        {
            var product = await service.GetOnByIdAsync(id, ct);

        }).AllowAnonymous().WithTags("GetProduct");


        group.MapPost("/", async (CreateProductRequest request, IValidator<CreateProductRequest> validator,
                                    IProductService service, CancellationToken ct = default) =>
        {
            var valid = await validator.ValidateAsync(request, ct);
            switch (valid.IsValid)
            {
                case false:
                    return Results.BadRequest(valid.Errors.Select(e => e.ErrorMessage));
                case true:
                    break;
            }

            try
            {
                var created = await service.CreateProductAsync(request, ct);
                return Results.Ok(created);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(ex.Message);
            }

        }).RequireAuthorization("AdminOnly").WithTags("CreateProduct");


        group.MapPut("/{id:int}", async (int id, UpdateProductRequest request, IValidator<UpdateProductRequest> Validator,
                                        IProductService service, CancellationToken ct = default) =>
        {
            var valid = await Validator.ValidateAsync(request);
            switch (valid.IsValid)
            {
                case false:
                    return Results.BadRequest(valid.Errors.Select(e => e.ErrorMessage));
                case true:
                    break;
            }

            try
            {
                var updated = await service.UpdateProductAsync(id, request, ct);
                return updated is null ? Results.NotFound() : Results.Ok(updated);
            }

            catch (InvalidOperationException ex)
            {
                return Results.Conflict(ex.Message);
            }

        }).RequireAuthorization("AdminOnly").WithName("UpdateProduct");


        group.MapDelete("/{id:int}", async (int id, IProductService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound();

        }).RequireAuthorization("AdminOnly").WithName("DeleteProduct");

    }
}