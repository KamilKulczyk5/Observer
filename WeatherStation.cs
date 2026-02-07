using System.Collections.Generic;

class WeatherStation
{
    private List<IObserver> observers;
    private float temperature;
    private float humidity;

    public WeatherStation()
    {
        observers = new List<IObserver>();
    }

    public void AddObserver(IObserver observer)
    {
        observers.Add(observer);
    }

    public void RemoveObserver(IObserver observer)
    {
        observers.Remove(observer);
    }

    public void SetWeather(float newTemperature, float newHumidity)
    {
        temperature = newTemperature;
        humidity = newHumidity;
        NotifyObservers();
    }

    private void NotifyObservers()
    {
        foreach (IObserver observer in observers)
        {
            observer.Update(temperature, humidity);
        }
    }
}