namespace ADP_Lab06;

public class WeatherDisplay : IObserver
{
    private string _name;

    public WeatherDisplay(string name)
    {
        _name = name;
    }
    public void Update(float temperature)
    {
        Console.WriteLine($"{_name} get temp: {temperature}°C");
    }
}