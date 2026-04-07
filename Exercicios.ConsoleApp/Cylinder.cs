namespace Exercicios.ConsoleApp;

public class Cylinder
{
    public decimal Radius;
    public decimal Height;
    public decimal GetVolume() => Constants.Pi * Radius * Radius * Height;
}
