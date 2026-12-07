namespace TaxPayerAbstraction.Entities;

public class Company : TaxPayer
{
    private const int EmployeeCountThreshold = 10;
    private decimal TaxRate => EmployeeCount > EmployeeCountThreshold ? 0.14m : 0.16m;
    public int EmployeeCount { get; }

    public Company(string name, decimal annualIncome, int employeeCount) : base(name, annualIncome)
    {
        EmployeeCount = employeeCount;
    }

    public sealed override decimal CalculateTax()
    {
        return AnnualIncome * TaxRate;
    }
}
