namespace SOLID_Fundamentals.Refactored
{
    // Абстракции для сервисов уведомлений
    public interface IEmailSender
    {
        void SendEmail(string to, string subject, string body);
    }

    public interface ISmsSender
    {
        void SendSms(string phoneNumber, string message);
    }

    // Конкретные реализации
    public class SmtpEmailSender : IEmailSender
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Sending email to {to}: {subject}");
            // Здесь реальная логика отправки через SMTP
        }
    }

    public class TwilioSmsSender : ISmsSender
    {
        public void SendSms(string phoneNumber, string message)
        {
            Console.WriteLine($"Sending SMS to {phoneNumber}: {message}");
            // Здесь реальная логика отправки через Twilio
        }
    }

    // Альтернативные реализации для тестирования
    public class MockEmailSender : IEmailSender
    {
        public void SendEmail(string to, string subject, string body)
        {
            // Для тестирования - ничего не делаем
        }
    }

    public class MockSmsSender : ISmsSender
    {
        public void SendSms(string phoneNumber, string message)
        {
            // Для тестирования - ничего не делаем
        }
    }

    // Сервис заказов с инъекцией зависимостей через конструктор
    public class OrderService
    {
        private readonly IEmailSender _emailSender;
        private readonly ISmsSender _smsSender;

        public OrderService(IEmailSender emailSender, ISmsSender smsSender)
        {
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _smsSender = smsSender ?? throw new ArgumentNullException(nameof(smsSender));
        }

        public void PlaceOrder(Order order)
        {
            // Бизнес-логика размещения заказа
            _emailSender.SendEmail(order.CustomerEmail, "Order Confirmation", "Your order has been placed");
            _smsSender.SendSms(order.CustomerPhone, "Your order has been placed");
        }
    }

    // Сервис уведомлений с инъекцией зависимостей
    public class NotificationService
    {
        private readonly IEmailSender _emailSender;

        public NotificationService(IEmailSender emailSender)
        {
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
        }

        public void SendPromotion(string email, string promotion)
        {
            _emailSender.SendEmail(email, "Special Promotion", promotion);
        }
    }
}