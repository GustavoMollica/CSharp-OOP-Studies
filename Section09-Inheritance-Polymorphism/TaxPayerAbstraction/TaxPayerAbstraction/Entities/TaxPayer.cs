namespace TaxPayerAbstraction.Entities;

public abstract class TaxPayer
{
    public string Name { get; }
    public decimal AnnualIncome { get; }

    protected TaxPayer(string name, decimal annualIncome)
    {
        Name = name;
        AnnualIncome = annualIncome;
    }

    public abstract decimal CalculateTax();
}
