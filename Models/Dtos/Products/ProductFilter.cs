namespace OnlineShop.Models.Dtos.Products;

public class ProductFilter
{
    public string? Search {get; set;}
    public int? CategoryId {get; set;}
    public decimal? MinPrice {get; set;}
    public decimal? MaxPrice {get; set;}
    public bool? IsActive {get; set;} = true;
    public int Page {get; set;}
    public int PageSize {get; set;} = 20;
    public string? SortBy {get; set;}
    public string? SortDirection {get; set;}
}