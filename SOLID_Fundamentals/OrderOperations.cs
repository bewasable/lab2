namespace SOLID_Fundamentals.Refactored
{
    // Разделенные интерфейсы
    public interface IOrderCrudOperations
    {
        void CreateOrder(Order order);
        void UpdateOrder(Order order);
        void DeleteOrder(int orderId);
    }

    public interface IOrderPaymentOperations
    {
        void ProcessPayment(Order order);
    }

    public interface IOrderShippingOperations
    {
        void ShipOrder(Order order);
    }

    public interface IOrderInvoiceOperations
    {
        void GenerateInvoice(Order order);
    }

    public interface INotificationOperations
    {
        void SendNotification(Order order);
    }

    public interface IReportOperations
    {
        void GenerateReport(DateTime from, DateTime to);
        void ExportToExcel(string filePath);
    }

    public interface IDatabaseBackupOperations
    {
        void BackupDatabase();
        void RestoreDatabase();
    }

    // Полноценный менеджер заказов для администратора
    public class FullOrderManager : IOrderCrudOperations, IOrderPaymentOperations,
                                    IOrderShippingOperations, IOrderInvoiceOperations,
                                    INotificationOperations, IReportOperations,
                                    IDatabaseBackupOperations
    {
        public void CreateOrder(Order order) => Console.WriteLine("Order created");
        public void UpdateOrder(Order order) => Console.WriteLine("Order updated");
        public void DeleteOrder(int orderId) => Console.WriteLine("Order deleted");
        public void ProcessPayment(Order order) => Console.WriteLine("Payment processed");
        public void ShipOrder(Order order) => Console.WriteLine("Order shipped");
        public void GenerateInvoice(Order order) => Console.WriteLine("Invoice generated");
        public void SendNotification(Order order) => Console.WriteLine("Notification sent");
        public void GenerateReport(DateTime from, DateTime to) => Console.WriteLine("Report generated");
        public void ExportToExcel(string filePath) => Console.WriteLine("Exported to Excel");
        public void BackupDatabase() => Console.WriteLine("Database backed up");
        public void RestoreDatabase() => Console.WriteLine("Database restored");
    }

    // Клиентский портал с ограниченным функционалом
    public class CustomerPortal : IOrderCrudOperations
    {
        public void CreateOrder(Order order) => Console.WriteLine("Order created by customer");
        public void UpdateOrder(Order order) => Console.WriteLine("Order updated by customer");
        public void DeleteOrder(int orderId) => Console.WriteLine("Order deleted by customer");
    }
}