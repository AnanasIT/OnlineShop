using OnlineShop.Models.Entities;
namespace OnlineShop.Models;


public class Category : BaseEntity
{
    public string Name {get; set;} = string.Empty;
    public string Slug {get; set;} = string.Empty;
    
    public int? ParrentId {get; set;}
    public Category? Parrent {get; set;}
    public List<Category> Children {get; set;} = new();

    public List<Product> Products {get; set;} = new();
}