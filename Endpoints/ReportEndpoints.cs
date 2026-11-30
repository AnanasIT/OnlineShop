using OnlineShop.Models.Dtos.Report;
using OnlineShop.Implementations.IReportService;

namespace OnlineShop.Endpoints;

public static class ReportEndpoints
{
    public static void MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports")
                        .WithTags("Reports")
                        .RequireAuthorization("AdminOnly");
        

        group.MapGet("/sales", async (DateTime? from, DateTime? to, 
                                    IReportService service, CancellationToken ct = default) =>
        {
            var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
            var toDate = to ?? DateTime.UtcNow;

            switch (fromDate >= toDate)
            {
                case true:
                    return Results.BadRequest(new {error = "from должен быть меньше to"});
                case false:
                    break;
            }

            var rows = await service.GetSaleCategoryAsync(fromDate, toDate, ct);
            return Results.Ok(rows);

            
        }).WithName("GetSalesByCategory")
          .WithSummary("Продажи по категориям за период")
          .WithDescription("from/to — ISO 8601 (2026-11-01T00:00:00Z). По умолчанию — последние 30 дней.");
    }
}