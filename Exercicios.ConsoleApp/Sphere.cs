namespace Exercicios.ConsoleApp;

public class Sphere
{
    public decimal Radius;
    public decimal GetVolume() => Constants.Pi * Radius * Radius * Radius * (4m / 3m);
}
