using System.Collections.Immutable;
using System.Security.Cryptography;

namespace PaymentApp.Services;

public sealed class Catalog
{
    public List<Product> Products { get; set; } = [];

    public void Validate()
    {
        if (Products.Count == 0 || Products.Any(p => string.IsNullOrWhiteSpace(p.Id)) ||
            Products.Select(p => p.Id).Distinct(StringComparer.Ordinal).Count() != Products.Count)
            throw new InvalidOperationException("Catalog must contain products with unique identifiers.");
        foreach (var product in Products)
        {
            if (!ValidPrice(product.Price) || string.IsNullOrWhiteSpace(product.Name) ||
                product.Options.Any(o => string.IsNullOrWhiteSpace(o.Id) ||
                    string.IsNullOrWhiteSpace(o.Name) || !ValidPrice(o.Price)) ||
                product.Options.Select(o => o.Id).Distinct(StringComparer.Ordinal).Count() != product.Options.Count)
                throw new InvalidOperationException("Catalog contains invalid product data.");
        }
    }

    private static bool ValidPrice(decimal price) =>
        price >= 0 && price <= 1_000_000 && decimal.Round(price, 2) == price;
}

public sealed class Product
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public bool Active { get; set; }
    public List<ProductOption> Options { get; set; } = [];
}

public sealed class ProductOption
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public bool Active { get; set; }
}

public sealed record PriceSnapshot(string Name, decimal Price);
public sealed record PriceQuote(string ProductId, PriceSnapshot Product,
    ImmutableArray<PriceSnapshot> Options, decimal Total);
public sealed record PriceResult(PriceQuote? Quote, string? Error)
{
    public bool IsSuccess => Quote is not null;
}

public interface IPriceCalculationService
{
    PriceResult Calculate(string? productId, IReadOnlyCollection<string>? optionIds);
}

public sealed class PriceCalculationService(Catalog catalog) : IPriceCalculationService
{
    public PriceResult Calculate(string? productId, IReadOnlyCollection<string>? optionIds)
    {
        var product = catalog.Products.SingleOrDefault(p => p.Id == productId && p.Active);
        if (product is null || optionIds is null)
            return new(null, "Select a valid product and options.");

        if (optionIds.Any(string.IsNullOrWhiteSpace) ||
            optionIds.Distinct(StringComparer.Ordinal).Count() != optionIds.Count)
            return new(null, "Options must be valid and selected only once.");

        var selected = new List<PriceSnapshot>();
        foreach (var id in optionIds)
        {
            var option = product.Options.SingleOrDefault(o => o.Id == id && o.Active);
            if (option is null)
                return new(null, "An option is unavailable for this product.");
            selected.Add(new(option.Name, option.Price));
        }

        var total = product.Price + selected.Sum(o => o.Price);
        return new(new(product.Id, new(product.Name, product.Price), [.. selected], total), null);
    }
}

public interface IOrderReferenceGenerator
{
    string Generate();
}

public sealed class OrderReferenceGenerator : IOrderReferenceGenerator
{
    public string Generate() => $"ORD-{Convert.ToHexString(RandomNumberGenerator.GetBytes(12))}";
}
