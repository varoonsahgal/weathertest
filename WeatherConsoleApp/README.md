# Weather Console Application

Retrieves and displays current weather for a specified city using the free (no key) Open-Meteo API.

## Project Structure

- **Program.cs**: Entry point.
- **WeatherService.cs**: Geocoding + current weather logic (Open-Meteo).
- **Models/WeatherInfo.cs**: Data model.
- **WeatherConsoleApp.csproj**: Project config.

## Prerequisites

- .NET SDK 8.0 (or compatible)

## Run

```
dotnet restore
dotnet run --project WeatherConsoleApp/WeatherConsoleApp.csproj
```

Enter a city (e.g., London, New York, Tokyo).

## Notes

- No API key needed (Open-Meteo).
- If the city cannot be resolved you get "City not found."
- Network or API errors are surfaced with a concise message.

## Example

```
Enter the city name: London
City: London
Temperature: 17.2°C
Condition: Partly cloudy
```