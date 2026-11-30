using OnlineShop.Models.Dtos.Report;
namespace OnlineShop.Implementations.IReportService;

public interface IReportService
{
    Task<List<SalesByCategoryRow>> GetSaleCategoryAsync(DateTime from, DateTime to, 
                                    CancellationToken ct = default);
}