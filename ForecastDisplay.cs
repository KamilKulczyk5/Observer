using System;

class ForecastDisplay : IObserver
{
    private float temperature;
    private float lastTemperature;

    public void Update(float temperature, float humidity)
    {
        lastTemperature = this.temperature;
        this.temperature = temperature;
        Display();
    }

    private void Display()
    {
        if (temperature > lastTemperature)
            Console.WriteLine("Forecast: warming up");
        else if (temperature < lastTemperature)
            Console.WriteLine("Forecast: cooling down");
        else
            Console.WriteLine("Forecast: stable");
    }
}