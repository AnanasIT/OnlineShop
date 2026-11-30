namespace OnlineShop.Infrastructure.Cache;

public static class CacheKeys
{
    public const string ProductsAll = "products:all"; // конст ключ
    public static string Product(int id) => $"products:{id}"; // ключ конкретного товара 
}