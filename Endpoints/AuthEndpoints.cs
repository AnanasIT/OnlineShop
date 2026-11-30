using FluentValidation;
using OnlineShop.Validators.AuthValidator;
using Microsoft.AspNetCore.Identity.Data;
using OnlineShop.Implementations;
using OnlineShop.Implementations.IAuth;
using System.Formats.Asn1;
using System.Text.RegularExpressions;
using OnlineShop.Validators.RefreshValidator;

namespace OnlineShop.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", async (Models.Dtos.Auth.RegisterRequest request, 
                                            IValidator<Models.Dtos.Auth.RegisterRequest> validator,
                                            IAuthService service, CancellationToken ct) =>
        {
           var validation = await validator.ValidateAsync(request);
           if (!validation.IsValid) {
            return Results.BadRequest(validation.Errors.Select(e => e.ErrorMessage));
           } 

           try
            {
                var response = await service.RegisterAsync(request, ct);
                return Results.Ok(response);
            }
           
           catch (InvalidOperationException ex) {
            return Results.Conflict(new {error = ex.Message});
           }
        })
        .AllowAnonymous()
        .WithName("Register");



        group.MapPost("/login", async (Models.Dtos.Auth.LoginRequest request,
                                        IValidator<Models.Dtos.Auth.LoginRequest> validator, 
                                        IAuthService service, CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid) {
                return Results.BadRequest(validation.Errors.Select(e => e.ErrorMessage));
            }

            try
            {
                var response = await service.LoginAsync(request, ct);
                return Results.Ok(response);
            }

            catch (UnauthorizedAccessException ex)
            {
                return Results.Json(new {errpr = ex.Message}, statusCode: 401);
            }
        })
        .AllowAnonymous() // дает доступ без jwt токена
        .RequireRateLimiting("login") // лимит для запросов
        .WithName("Login");; // имя эндпоинту
    


        group.MapPost("/refresh", async (RefreshRequest request, IValidator<RefreshRequest> validator,
                                        IAuthService service, CancellationToken ct = default) =>
        {
           var valid = await validator.ValidateAsync(request, ct);
           if (!valid.IsValid) {
                return Results.BadRequest(valid.Errors.Select(e => e.ErrorMessage));
           }

           try
            {
                var response = await service.RefreshAsync(request.RefreshToken, ct);
                return Results.Ok(response);    
            } 

           catch (UnauthorizedAccessException ex)
            {
                return Results.Json(new {error = ex.Message}, statusCode: 401);
            }
        }).AllowAnonymous().WithName("Refresh");



        group.MapPost("/logout", async (RefreshRequest request, IValidator<RefreshRequest> validator,
                                        IAuthService auth,
                                        CancellationToken ct) =>
        {
            var valid = await validator.ValidateAsync(request, ct);
            if (!valid.IsValid)
                return Results.BadRequest(valid.Errors.Select(e => e.ErrorMessage));

            await auth.LogoutAsync(request.RefreshToken, ct);
            return Results.NoContent();

        }).AllowAnonymous()
          .WithName("Logout");    
    }
} 