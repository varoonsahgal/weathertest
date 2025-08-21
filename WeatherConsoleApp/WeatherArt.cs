using System;

namespace WeatherConsoleApp
{
    internal static class WeatherArt
    {
        public static string GetArt(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition)) return Unknown();
            var c = condition.ToLowerInvariant();

            if (c.Contains("thunder")) return Thunderstorm(condition);
            if (c.Contains("snow")) return Snow(condition);
            if (c.Contains("drizzle") || c.Contains("rain") || c.Contains("shower")) return Rain(condition);
            if (c.Contains("fog") || c.Contains("mist") || c.Contains("rime")) return Fog(condition);
            if (c.Contains("cloud") || c.Contains("overcast")) return Cloudy(condition);
            if (c.Contains("clear")) return Clear(condition);

            return Unknown(condition);
        }

        private static string Clear(string label) => $@"{label}
    \\   /    
     .-.     
  ― (   ) ―  
     `-'     
    /   \\    
      Sun";

        private static string Cloudy(string label) => $@"{label}
      .--.    
   .-(    ).  
  (___.__)__) 
    Clouds";

        private static string Rain(string label) => $@"{label}
      .--.    
   .-(    ).  
  (___.__)__) 
   ' ' ' ' '  
     Rain";

        private static string Snow(string label) => $@"{label}
      .--.    
   .-(    ).  
  (___.__)__) 
   *  *  * *  
     Snow";

        private static string Thunderstorm(string label) => $@"{label}
      .--.    
   .-(    ).  
  (___.__)__) 
    ⚡  ⚡     
    Thunder";

        private static string Fog(string label) => $@"{label}
  _ - _ - _ - 
   Fog / Haze 
  _ - _ - _ -";

        private static string Unknown(string label = "Unknown") => $@"{label}
 (no art available)";
    }
}
