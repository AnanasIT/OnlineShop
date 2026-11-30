namespace OnlineShop.Models.Dtos.Products;

public class UpdateProductRequest
{
    public string Name {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
    public decimal Price {get; set;}
    public int Stock {get; set;}
    public int CategoryId {get; set;}
    public string? ImageUrl {get; set;} = string.Empty;
    public bool IsActive {get; set;}
}