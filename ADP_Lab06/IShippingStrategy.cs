namespace ADP_Lab06;

public interface IShippingStrategy
{
    decimal CalculateShippingCost(decimal weight, decimal distance);
}