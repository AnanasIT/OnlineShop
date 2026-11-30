using OnlineShop.Data;
using OnlineShop.Models;
using OnlineShop.Implementations.IOrder;
using OnlineShop.Models.Dtos.Orders;
using OnlineShop.Validators.OrderValidator;
using FluentValidation;
using System.Security.Claims;

namespace OnlineShop.Endpoints;


public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders").WithTags("Orders").RequireAuthorization();



        group.MapPost("/", async (CreateOrderRequest request, IValidator<CreateOrderRequest> validator,
                                    IOrderService service, ClaimsPrincipal user, CancellationToken ct) =>
        {
           var validation = await validator.ValidateAsync(request);
           if (!validation.IsValid) {
                return Results.BadRequest(validation.Errors.Select(e => e.ErrorMessage));
           } 

           var userId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

           try
           {
              var created = await service.CreateAsync(userId, request, ct);
              return Results.Ok(new {created});
           }

           catch (InvalidOperationException ex)
           {
             return Results.Conflict(new {error = ex.Message});
           }
        }).WithName("CreateOrder");



        group.MapGet("/my", async (IOrderService service, ClaimsPrincipal user, CancellationToken ct = default) =>
        {
            var userId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var orders = await service.GetMyAsync(userId, ct);
            return Results.Ok(orders);

        }).WithName("GetMyOrders");



        group.MapGet("/{id:int}", async (int id, int userId, IOrderService service, 
                                        ClaimsPrincipal user, CancellationToken ct = default) =>
        {
            var userid = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await service.GetByIdAsync(id, userId, ct);
            return result is null ? Results.NotFound() : Results.Ok(result);

        }).WithName("GetOrder");



        group.MapPatch("/{id:int}/cancel", async (int id, IOrderService service, ClaimsPrincipal user,
                                                CancellationToken ct = default) =>
        {
            var userId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            try
            {
                var cancelled = await service.CancelAsync(id, userId, ct);
                return cancelled ? Results.NoContent() : Results.NotFound();
            }

            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new {error = ex.Message});
            }

        }).WithName("CancelOrder");
    }
}