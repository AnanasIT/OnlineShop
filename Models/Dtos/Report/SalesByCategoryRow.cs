namespace OnlineShop.Models.Dtos.Report;

public class SalesByCategoryRow
{
    public int CategoryId {get; set;}
    public string CategoryName {get; set;} = string.Empty;
    public int ItemsSold {get; set;}
    public decimal Revenue {get; set;}
}