namespace SOLID_Fundamentals.Refactored
{
    // Репозиторий для управления заказами
    public interface IOrderRepository
    {
        void Add(Order order);
        Order GetById(int orderId);
        IEnumerable<Order> GetAll();
    }

    public class OrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();

        public void Add(Order order)
        {
            _orders.Add(order);
            Console.WriteLine($"Order {order.Id} added to repository");
        }

        public Order GetById(int orderId)
        {
            return _orders.FirstOrDefault(o => o.Id == orderId);
        }

        public IEnumerable<Order> GetAll()
        {
            return _orders.ToList();
        }
    }

    // Сервис валидации заказов
    public interface IOrderValidator
    {
        bool Validate(Order order, out string errorMessage);
    }

    public class OrderValidator : IOrderValidator
    {
        public bool Validate(Order order, out string errorMessage)
        {
            if (order.TotalAmount <= 0)
            {
                errorMessage = "Invalid order amount";
                return false;
            }

            if (string.IsNullOrEmpty(order.CustomerEmail))
            {
                errorMessage = "Customer email is required";
                return false;
            }

            errorMessage = null;
            return true;
        }
    }

    // Сервис обработки платежей
    public interface IPaymentProcessor
    {
        bool ProcessPayment(string paymentMethod, decimal amount);
    }

    public class PaymentProcessor : IPaymentProcessor
    {
        public bool ProcessPayment(string paymentMethod, decimal amount)
        {
            Console.WriteLine($"Processing payment of {amount:C} via {paymentMethod}");
            return true;
        }
    }

    // Сервис управления инвентарем
    public interface IInventoryService
    {
        void UpdateInventory(List<string> items);
    }

    public class InventoryService : IInventoryService
    {
        public void UpdateInventory(List<string> items)
        {
            Console.WriteLine($"Updating inventory for {items.Count} items");
        }
    }

    // Сервис уведомлений
    public interface INotificationService
    {
        void SendOrderConfirmation(string email, int orderId);
    }

    public class EmailNotificationService : INotificationService
    {
        public void SendOrderConfirmation(string email, int orderId)
        {
            Console.WriteLine($"Sending order confirmation for order {orderId} to {email}");
        }
    }

    // Сервис логирования
    public interface ILogger
    {
        void Log(string message);
    }

    public class DatabaseLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Logging to database: {message}");
        }
    }

    // Сервис генерации квитанций
    public interface IReceiptGenerator
    {
        void GenerateReceipt(Order order);
    }

    public class ReceiptGenerator : IReceiptGenerator
    {
        public void GenerateReceipt(Order order)
        {
            Console.WriteLine($"Generating receipt for order {order.Id}");
        }
    }

    // Сервис отчетов
    public interface IReportGenerator
    {
        void GenerateMonthlyReport(IEnumerable<Order> orders);
    }

    public class ReportGenerator : IReportGenerator
    {
        public void GenerateMonthlyReport(IEnumerable<Order> orders)
        {
            var orderList = orders.ToList();
            decimal totalRevenue = orderList.Sum(o => o.TotalAmount);
            int totalOrders = orderList.Count;
            Console.WriteLine($"Monthly Report: {totalOrders} orders, Revenue: {totalRevenue:C}");
        }
    }

    // Сервис экспорта
    public interface IExportService
    {
        void ExportToExcel(IEnumerable<Order> orders, string filePath);
    }

    public class ExcelExportService : IExportService
    {
        public void ExportToExcel(IEnumerable<Order> orders, string filePath)
        {
            Console.WriteLine($"Exporting {orders.Count()} orders to {filePath}");
        }
    }

    // Главный процессор заказов с инъекцией зависимостей
    public class OrderProcessor
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderValidator _validator;
        private readonly IPaymentProcessor _paymentProcessor;
        private readonly IInventoryService _inventoryService;
        private readonly INotificationService _notificationService;
        private readonly ILogger _logger;
        private readonly IReceiptGenerator _receiptGenerator;

        public OrderProcessor(
            IOrderRepository orderRepository,
            IOrderValidator validator,
            IPaymentProcessor paymentProcessor,
            IInventoryService inventoryService,
            INotificationService notificationService,
            ILogger logger,
            IReceiptGenerator receiptGenerator)
        {
            _orderRepository = orderRepository;
            _validator = validator;
            _paymentProcessor = paymentProcessor;
            _inventoryService = inventoryService;
            _notificationService = notificationService;
            _logger = logger;
            _receiptGenerator = receiptGenerator;
        }

        public void AddOrder(Order order)
        {
            _orderRepository.Add(order);
        }

        public bool TryProcessOrder(int orderId, out string errorMessage)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null)
            {
                errorMessage = $"Order {orderId} not found";
                return false;
            }

            Console.WriteLine($"Processing order {orderId}");

            if (!_validator.Validate(order, out errorMessage))
            {
                return false;
            }

            if (!_paymentProcessor.ProcessPayment(order.PaymentMethod, order.TotalAmount))
            {
                errorMessage = "Payment processing failed";
                return false;
            }

            _inventoryService.UpdateInventory(order.Items);
            _notificationService.SendOrderConfirmation(order.CustomerEmail, order.Id);
            _logger.Log($"Order {orderId} processed at {DateTime.Now}");
            _receiptGenerator.GenerateReceipt(order);

            errorMessage = null;
            return true;
        }
    }

    // Отдельный класс для операций с отчетами и экспортом
    public class ReportingService
    {
        private readonly IReportGenerator _reportGenerator;
        private readonly IExportService _exportService;
        private readonly IOrderRepository _orderRepository;

        public ReportingService(
            IReportGenerator reportGenerator,
            IExportService exportService,
            IOrderRepository orderRepository)
        {
            _reportGenerator = reportGenerator;
            _exportService = exportService;
            _orderRepository = orderRepository;
        }

        public void GenerateMonthlyReport()
        {
            var orders = _orderRepository.GetAll();
            _reportGenerator.GenerateMonthlyReport(orders);
        }

        public void ExportToExcel(string filePath)
        {
            var orders = _orderRepository.GetAll();
            _exportService.ExportToExcel(orders, filePath);
        }
    }
}