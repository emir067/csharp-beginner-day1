public static class TemperatureConverter
{
    public static double CelsiusToFahrenheit(string temperatureCelsius) =>
        double.Parse(temperatureCelsius) * 9 / 5 + 32;
}

//Tag 1 Programmieren (temperatur Converter)

namespace Umrechner
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Gib eine Temperature in Celsius ein:");
            var f = TemperatureConverter.CelsiusToFahrenheit(Console.ReadLine () ?? "0");
            Console.WriteLine($"Temperature in Fahrenheit: {f:F2}");
            Console.WriteLine("Bitte drücke eine beliebige Taste zum Beenden.");

        }
    }
}