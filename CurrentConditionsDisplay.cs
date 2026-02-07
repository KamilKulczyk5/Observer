using System;

class CurrentConditionsDisplay : IObserver
{
    private float temperature;
    private float humidity;

    public void Update(float temperature, float humidity)
    {
        this.temperature = temperature;
        this.humidity = humidity;
        Display();
    }

    private void Display()
    {
        Console.WriteLine(
            "Current conditions: " + temperature + "°C, " + humidity + "%"
        );
    }
}