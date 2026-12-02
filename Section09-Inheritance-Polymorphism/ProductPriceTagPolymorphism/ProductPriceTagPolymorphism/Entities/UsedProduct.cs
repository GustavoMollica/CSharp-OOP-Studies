namespace ProductPriceTagPolymorphism.Entities;

public class UsedProduct : Product
{
    public DateOnly ManufactureDate { get; }

    public UsedProduct(string name, decimal price, DateOnly manufactureDate) : base(name, price)
    {
        ManufactureDate = manufactureDate;
    }

    public sealed override string PriceTag()
    {
        return $"{Name} (usado) $ {Price:F2} (Data de fabricacao: {ManufactureDate:dd/MM/yyyy})";
    }
}
