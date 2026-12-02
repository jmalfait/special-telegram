using PaymentApp.Services;

namespace PaymentApp.Tests;

public class PricingTests
{
    private static Catalog CreateCatalog() => new()
    {
        Products =
        [
            new()
            {
                Id = "base", Name = "Base", Price = 50m, Active = true,
                Options =
                [
                    new() { Id = "premium", Name = "Premium", Price = 15m, Active = true },
                    new() { Id = "delivery", Name = "Delivery", Price = 5m, Active = true },
                    new() { Id = "personalisation", Name = "Personalisation", Price = 3.50m, Active = true },
                    new() { Id = "inactive", Name = "Unavailable", Price = 1m, Active = false }
                ]
            },
            new()
            {
                Id = "other", Name = "Other", Price = 1m, Active = true,
                Options = [new() { Id = "other-option", Name = "Other option", Price = 1m, Active = true }]
            }
        ]
    };

    [Fact]
    public void CalculatesExampleUsingServerPrices()
    {
        var catalog = CreateCatalog();
        var result = new PriceCalculationService(catalog).Calculate("base",
            ["premium", "delivery", "personalisation"]);
        Assert.True(result.IsSuccess);
        Assert.Equal(73.50m, result.Quote!.Total);
        Assert.Equal(7350m, result.Quote.Total * 100);
        catalog.Products[0].Options[0].Price = 999m;
        Assert.Equal(15m, result.Quote.Options[0].Price);
        Assert.Equal(73.50m, result.Quote.Total);
    }

    [Theory]
    [InlineData("premium", "premium")]
    [InlineData("inactive", "delivery")]
    [InlineData("unknown", "delivery")]
    [InlineData("other-option", "delivery")]
    [InlineData("", "delivery")]
    public void RejectsInvalidOptions(string first, string second)
    {
        var result = new PriceCalculationService(CreateCatalog()).Calculate("base", [first, second]);
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public void RejectsUnknownProduct() =>
        Assert.False(new PriceCalculationService(CreateCatalog()).Calculate("missing", []).IsSuccess);

    [Fact]
    public void RejectsInvalidCatalogPrices()
    {
        var catalog = CreateCatalog();
        catalog.Products[0].Price = 1.001m;
        Assert.Throws<InvalidOperationException>(catalog.Validate);
    }

    [Fact]
    public void ReferencesAreHumanReadableAndDistinct()
    {
        var generator = new OrderReferenceGenerator();
        var references = Enumerable.Range(0, 1000).Select(_ => generator.Generate()).ToArray();
        Assert.All(references, reference => Assert.StartsWith("ORD-", reference));
        Assert.Equal(references.Length, references.Distinct().Count());
    }
}
