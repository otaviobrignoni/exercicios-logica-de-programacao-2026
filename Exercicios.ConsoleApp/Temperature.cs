namespace Exercicios.ConsoleApp;

public class Temperature
{
    public TemperatureType Type;
    public decimal Value;

    public void Convert(TemperatureType targetType)
    {
        if (Type == targetType) return;
        switch (Type)
        {
            case TemperatureType.Celsius:
                if (targetType == TemperatureType.Fahrenheit)
                    Value = (Value * 9m / 5m) + 32m;
                else
                    Value += 273.15m;
                break;
            case TemperatureType.Fahrenheit:
                if (targetType == TemperatureType.Celsius)
                    Value = (Value - 32m) * (5m / 9m);
                else
                    Value = (Value - 32m) * (5m / 9m) + 273.15m;
                break;
            case TemperatureType.Kelvin:
                if (targetType == TemperatureType.Celsius)
                    Value -= 273.15m;
                else
                    Value = ((Value - 273.15m) * 9m / 5m) + 32m;
                break;
        }
        Type = targetType;
    }
}
