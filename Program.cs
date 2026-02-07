class Program
{
    static void Main()
    {
        WeatherStation station = new WeatherStation();

        IObserver currentDisplay = new CurrentConditionsDisplay();
        IObserver forecastDisplay = new ForecastDisplay();

        station.AddObserver(currentDisplay);
        station.AddObserver(forecastDisplay);

        station.SetWeather(20.0f, 55.0f);
        station.SetWeather(22.0f, 50.0f);

        station.RemoveObserver(forecastDisplay);

        station.SetWeather(19.0f, 60.0f);
    }
}