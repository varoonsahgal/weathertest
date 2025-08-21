using System;
using System.Threading.Tasks;
using WeatherConsoleApp;
using WeatherConsoleApp.Models;

namespace WeatherConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Write("Enter the city name: ");
            var city = Console.ReadLine() ?? "";
            var service = new WeatherService();
            try
            {
                var info = await service.GetWeatherAsync(city);
                Console.WriteLine($"City: {info.City}");
                Console.WriteLine($"Temperature: {info.Temperature}°C");
                Console.WriteLine();
                WeatherRenderer.WriteColored(info.Condition);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to get weather: {ex.Message}");
            }
        }
    }
}