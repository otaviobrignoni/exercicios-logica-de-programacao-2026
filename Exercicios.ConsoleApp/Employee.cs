namespace Exercicios.ConsoleApp;

public class Employee
{
    public decimal BaseSalary;
    public decimal Sales;
    public decimal CommissionPercentage;
    public decimal Commission() => Sales * (CommissionPercentage / 100m);
    public decimal Salary() => BaseSalary + Commission();
}
