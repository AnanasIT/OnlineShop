using OnlineShop.Data;
using OnlineShop.Models.Dtos.Report;
using OnlineShop.Implementations.IReportService;

using Dapper;
using System.Data;
using System.Runtime.CompilerServices;

public class ReportService : IReportService
{
    private IDbConnection _db;
    private ILogger<ReportService> _logger;

    public ReportService(IDbConnection db, ILogger<ReportService> logger) {
        _db = db;
        _logger = logger;
    }

    public async Task<List<SalesByCategoryRow>> GetSaleCategoryAsync(DateTime from, DateTime to,
                                                CancellationToken ct = default)
    {
        const string sql = """
            SELECT
                c.Id            AS CategoryId,
                c.Name          AS CategoryName,
                SUM(oi.Quantity)                     AS ItemsSold,
                SUM(oi.Quantity * oi.UnitPrice)      AS Revenue
            FROM OrderItems oi
            INNER JOIN Orders     o  ON o.Id  = oi.OrderId
            INNER JOIN Products   p  ON p.Id  = oi.ProductId
            INNER JOIN Categories c  ON c.Id  = p.CategoryId
            WHERE o.CreatedAt >= @From
              AND o.CreatedAt <  @To
              AND o.Status <> 'Cancelled',
            GROUP BY c.Id, c.Name
            ORDER BY Revenue DESC
            """;
        
        var rows = await _db.QueryAsync<SalesByCategoryRow>( // маппинг колонок SQl
            new CommandDefinition(sql, new {From = from, To = to}, cancellationToken: ct)
        );
        _logger.LogInformation($"Отчет продаж по категориям: {from} - {to}, {rows.Count()} категорий");
        
        return rows.ToList();
    }
}