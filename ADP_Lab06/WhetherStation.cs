namespace ADP_Lab06;

public class WeatherStation : ISubject
{
    private List<IObserver> observers;
    private float temperature;

    public WeatherStation()

    {
        observers = new List<IObserver>();
    }


    public void Attach(IObserver observer)

    {
        observers.Add(observer);
    }


    public void Detach(IObserver observer)

    {
        if (observer != null)
        {
            observers.Remove(observer);
        }
        else
        {
            Console.WriteLine("cann't find observer");
        }
    }


    public void Notify()

    {
        foreach (var observer in observers)

        {
            observer.Update(temperature);
        }
    }


    public void SetTemperature(float newTemperature)

    {
        Console.WriteLine($"change temp: {newTemperature}°C");

        temperature = newTemperature;

        Notify();
    }
}