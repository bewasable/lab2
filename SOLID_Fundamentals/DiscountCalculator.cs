namespace SOLID_Fundamentals.Refactored
{
    // Интерфейс для стратегии расчета скидки
    public interface IDiscountStrategy
    {
        decimal CalculateDiscount(decimal orderAmount);
        string CustomerType { get; }
    }

    // Конкретные стратегии скидок
    public class RegularCustomerDiscount : IDiscountStrategy
    {
        public string CustomerType => "Regular";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.05m;
    }

    public class PremiumCustomerDiscount : IDiscountStrategy
    {
        public string CustomerType => "Premium";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.10m;
    }

    public class VIPCustomerDiscount : IDiscountStrategy
    {
        public string CustomerType => "VIP";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.15m;
    }

    public class StudentCustomerDiscount : IDiscountStrategy
    {
        public string CustomerType => "Student";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.08m;
    }

    public class SeniorCustomerDiscount : IDiscountStrategy
    {
        public string CustomerType => "Senior";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.07m;
    }

    // Интерфейс для стратегии расчета доставки
    public interface IShippingStrategy
    {
        decimal CalculateShippingCost(decimal weight, string destination);
        string ShippingMethod { get; }
    }

    // Конкретные стратегии доставки
    public class StandardShipping : IShippingStrategy
    {
        public string ShippingMethod => "Standard";
        public decimal CalculateShippingCost(decimal weight, string destination) => 5.00m + (weight * 0.5m);
    }

    public class ExpressShipping : IShippingStrategy
    {
        public string ShippingMethod => "Express";
        public decimal CalculateShippingCost(decimal weight, string destination) => 15.00m + (weight * 1.0m);
    }

    public class OvernightShipping : IShippingStrategy
    {
        public string ShippingMethod => "Overnight";
        public decimal CalculateShippingCost(decimal weight, string destination) => 25.00m + (weight * 2.0m);
    }

    public class InternationalShipping : IShippingStrategy
    {
        public string ShippingMethod => "International";

        private readonly Dictionary<string, decimal> _destinationRates = new()
        {
            ["USA"] = 30.00m,
            ["Europe"] = 35.00m,
            ["Asia"] = 40.00m
        };

        public decimal CalculateShippingCost(decimal weight, string destination)
        {
            return _destinationRates.TryGetValue(destination, out decimal rate) ? rate : 50.00m;
        }
    }

    // Калькулятор, использующий стратегии
    public class DiscountCalculator
    {
        private readonly Dictionary<string, IDiscountStrategy> _discountStrategies;

        public DiscountCalculator(IEnumerable<IDiscountStrategy> discountStrategies)
        {
            _discountStrategies = discountStrategies.ToDictionary(s => s.CustomerType);
        }

        public decimal CalculateDiscount(string customerType, decimal orderAmount)
        {
            if (_discountStrategies.TryGetValue(customerType, out var strategy))
            {
                return strategy.CalculateDiscount(orderAmount);
            }

            return 0;
        }
    }

    public class ShippingCalculator
    {
        private readonly Dictionary<string, IShippingStrategy> _shippingStrategies;

        public ShippingCalculator(IEnumerable<IShippingStrategy> shippingStrategies)
        {
            _shippingStrategies = shippingStrategies.ToDictionary(s => s.ShippingMethod);
        }

        public decimal CalculateShippingCost(string shippingMethod, decimal weight, string destination)
        {
            if (_shippingStrategies.TryGetValue(shippingMethod, out var strategy))
            {
                return strategy.CalculateShippingCost(weight, destination);
            }

            return 0;
        }
    }
}