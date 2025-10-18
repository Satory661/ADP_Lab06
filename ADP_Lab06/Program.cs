namespace ADP_Lab06;

internal class Program
{
    public static void Main(string[] args)
    {
        DeliveryContext context = new DeliveryContext();

        Console.Write("Select shipping type (1-standart, 2-express, 3-international, 4-night):");
        int selection = Convert.ToInt32(Console.ReadLine());
        switch (selection)
        {
            case 1:
                context.SetStrategy(new StandartShippingStrategy());
                break;
            case 2:
                context.SetStrategy(new EspressShippingStrategy());
                break;
            case 3:
                context.SetStrategy(new InternationalShippingStrategy());
                break;
            case 4:
                context.SetStrategy(new NightShippingStrategy());
                break;
            default:
                throw new Exception("Invalid selection");
        }

        Console.Write("Enter weight: ");
        decimal weight = Convert.ToDecimal(Console.ReadLine());
        if (weight < 0)
        {
            weight = Convert.ToDecimal(Console.ReadLine());
        }

        Console.Write("Enter distance: ");
        decimal distance = Convert.ToDecimal(Console.ReadLine());
        if (distance < 0)
        {
            distance = Convert.ToDecimal(Console.ReadLine());
        }

        decimal totalPrice = context.CalculateShippingCost(weight, distance);
        Console.WriteLine("Total price: " + totalPrice);

        WeatherStation weatherStation = new WeatherStation();

        WeatherDisplay mobileApp = new WeatherDisplay("mobile");

        WeatherDisplay digitalBillboard = new WeatherDisplay("digital");
        weatherStation.Attach(mobileApp);
        weatherStation.Attach(digitalBillboard);
        weatherStation.SetTemperature(25.0f);
        weatherStation.SetTemperature(30.0f);
        weatherStation.Detach(digitalBillboard);
        weatherStation.SetTemperature(28.0f);
    }
}