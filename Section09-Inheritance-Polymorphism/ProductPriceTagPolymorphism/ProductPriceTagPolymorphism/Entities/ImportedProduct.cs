namespace ProductPriceTagPolymorphism.Entities;

public class ImportedProduct : Product
{
    public decimal CustomsFee { get; }

    public ImportedProduct(string name, decimal price, decimal customsFee) : base(name, price)
    {
        CustomsFee = customsFee;
    }

    public sealed override string PriceTag()
    {
        return $"{Name} $ {TotalPrice():F2} (Taxa de alfandega: $ {CustomsFee:F2})";
    }

    public decimal TotalPrice()
    {
        return Price + CustomsFee;
    }
}
