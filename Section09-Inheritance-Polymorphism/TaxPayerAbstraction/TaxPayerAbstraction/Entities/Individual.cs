namespace TaxPayerAbstraction.Entities;

public class Individual : TaxPayer
{
    private const decimal IncomeThreshold = 20000.00m;
    private const decimal HealthExpenseDeductionRate = 0.50m;
    private decimal TaxRate => AnnualIncome >= IncomeThreshold ? 0.25m : 0.15m;
    public decimal HealthExpenses { get; }

    public Individual(string name, decimal annualIncome, decimal healthExpenses) : base(name, annualIncome)
    {
        HealthExpenses = healthExpenses;
    }

    public sealed override decimal CalculateTax()
    {
        var tax = (AnnualIncome * TaxRate) - (HealthExpenses * HealthExpenseDeductionRate);
        return tax < 0 ? 0 : tax;
    }
}
