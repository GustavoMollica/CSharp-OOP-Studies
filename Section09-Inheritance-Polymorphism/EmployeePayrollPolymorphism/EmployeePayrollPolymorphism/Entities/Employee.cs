namespace EmployeePayrollPolymorphism.Entities;

public class Employee
{
    public string Name { get; }
    public int Hours { get; }
    public decimal HourlyRate { get; }

    public Employee(string name, int hours, decimal hourlyRate)
    {
        Name = name;
        Hours = hours;
        HourlyRate = hourlyRate;
    }

    public virtual decimal Payment()
    {
        return HourlyRate * Hours;
    }

    public override string ToString()
    {
        return Name;
    }
}
