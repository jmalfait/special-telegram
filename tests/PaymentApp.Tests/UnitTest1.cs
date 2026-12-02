namespace PaymentApp.Tests;

public class UnitTest1
{
    [Fact]
    public void CatalogRequiresAtLeastOneProduct()
    {
        Assert.Throws<InvalidOperationException>(() => new Services.Catalog().Validate());
    }
}
