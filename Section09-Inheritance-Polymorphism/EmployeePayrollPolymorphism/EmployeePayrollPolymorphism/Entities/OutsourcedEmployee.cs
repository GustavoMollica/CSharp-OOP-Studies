namespace EmployeePayrollPolymorphism.Entities;

public class OutsourcedEmployee : Employee
{
    private const decimal BonusRate = 1.10m;
    public decimal AdditionalCharge { get; }

    public OutsourcedEmployee(string name, int hours, decimal hourlyRate, decimal additionalCharge) : base(name, hours, hourlyRate)
    {
        AdditionalCharge = additionalCharge;
    }

    public sealed override decimal Payment()
    {
        var basePayment = base.Payment();
        return basePayment + (BonusRate * AdditionalCharge);
    }
}
