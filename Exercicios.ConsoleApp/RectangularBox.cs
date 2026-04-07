namespace Exercicios.ConsoleApp;

public class RectangularBox
{
    public decimal Length;
    public decimal Width;
    public decimal Height;

    public decimal GetVolume() => Length * Width * Height;
}
