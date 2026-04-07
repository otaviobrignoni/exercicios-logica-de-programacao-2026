namespace Exercicios.ConsoleApp;

public class RouteStats
{
    public decimal Start;
    public decimal End;
    public decimal ConsumedFuel;
    public decimal Length() => End - Start;
    public decimal FuelConsumption() => Length() / ConsumedFuel;

}
