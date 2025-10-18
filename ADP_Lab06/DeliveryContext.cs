namespace ADP_Lab06;

public class DeliveryContext
{
    private IShippingStrategy? _shippingStrategy;

    public void SetStrategy(IShippingStrategy shippingStrategy)
    {
        _shippingStrategy = shippingStrategy;
    }

    public decimal CalculateShippingCost(decimal weight, decimal distance)
    {
        if (_shippingStrategy != null)
        {
            return _shippingStrategy.CalculateShippingCost(weight, distance);
        }
        else
        {
            throw new Exception("No shipping strategy");
        }
    }
}