namespace SulyEcom.Application.Models.Products;
public record ProductRequest(
    string ProductName,
    string ProductSlug,
    string? ProductDescription,
    decimal ProductPrice,
    int ProductStock,
    bool ProductIsPopular,
    List<int> CategoryIDs
);
