using System;

namespace WeatherConsoleApp
{
    internal static class WeatherRenderer
    {
        // ANSI color codes (foreground). Using 256-color orange for sunny.
        private const string Reset = "\u001b[0m";

        public static void WriteColored(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
            {
                Console.WriteLine(WeatherArt.GetArt(condition));
                return;
            }

            var art = WeatherArt.GetArt(condition);
            var color = GetColorCode(condition);
            Console.WriteLine(color + art + Reset);
        }

        private static string GetColorCode(string condition)
        {
            var c = condition.ToLowerInvariant();
            // Grey for cloudy/overcast/fog.
            if (c.Contains("cloud") || c.Contains("overcast") || c.Contains("fog") || c.Contains("mist"))
                return "\u001b[90m"; // bright black (grey)
            // Orange for sunny / clear.
            if (c.Contains("clear"))
                return "\u001b[38;5;208m"; // 256-color orange
            // Blue-ish for rain.
            if (c.Contains("rain") || c.Contains("drizzle") || c.Contains("shower"))
                return "\u001b[34m"; // blue
            // White for snow.
            if (c.Contains("snow"))
                return "\u001b[97m"; // bright white
            // Yellow for thunder.
            if (c.Contains("thunder"))
                return "\u001b[93m"; // bright yellow
            return "\u001b[37m"; // default light grey
        }
    }
}
