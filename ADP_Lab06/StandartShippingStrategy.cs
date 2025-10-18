namespace ADP_Lab06;

public class StandartShippingStrategy: IShippingStrategy
{
    public decimal CalculateShippingCost(decimal weight, decimal distance)
    {
        return (weight * 3.5m) + (distance * 1);
    }
}