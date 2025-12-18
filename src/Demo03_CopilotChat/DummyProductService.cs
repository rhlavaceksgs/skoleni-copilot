using Demolice.Demo01_Completions;
using Demolice.Demo02_NextEditSuggestions;

namespace Demolice.Demo03_CopilotChat;

public class DummyProductService
{
    public List<ProductDto> Get(string category)
    {
        return [];
    }

    public List<ProductDto> GenerateDummyProducts()
    {
        return
        [
            new ProductDto { Id = 1, Name = "Notebook Lenovo ThinkPad", Price = 25999.99m, Category = "Elektronika" },
            new ProductDto { Id = 2, Name = "Bezdrátová myš Logitech", Price = 599.99m, Category = "Elektronika" },
            new ProductDto { Id = 3, Name = "Kávovar DeLonghi", Price = 8499.99m, Category = "Domácí spotřebiče" },
            new ProductDto { Id = 4, Name = "Kniha C# 13 Pro", Price = 799.00m, Category = "Knihy" },
            new ProductDto { Id = 5, Name = "Herní klávesnice RGB", Price = 1299.99m, Category = "Elektronika" },
            new ProductDto { Id = 6, Name = "Monitor 27\" 4K", Price = 12999.00m, Category = "Elektronika" },
            new ProductDto { Id = 7, Name = "Sportovní láhev", Price = 249.00m, Category = "Sport" },
            new ProductDto { Id = 8, Name = "Sluchátka Sony WH-1000XM5", Price = 9999.00m, Category = "Elektronika" },
            new ProductDto { Id = 9, Name = "Kancelářská židle ergonomická", Price = 5499.00m, Category = "Nábytek" },
            new ProductDto { Id = 10, Name = "USB-C hub 7v1", Price = 899.00m, Category = "Elektronika" }
        ];
    }
}