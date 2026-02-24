namespace SOLID_Fundamentals.Refactored
{
    // Базовый абстрактный класс для всех счетов
    public abstract class Account
    {
        public decimal Balance { get; protected set; }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения должна быть положительной");

            Balance += amount;
            Console.WriteLine($"Пополнено: {amount:C}. Текущий баланс: {Balance:C}");
        }

        public abstract void Withdraw(decimal amount);
    }

    // Интерфейс для счетов с возможностью начисления процентов
    public interface IInterestBearingAccount
    {
        decimal CalculateInterest();
    }

    // Сберегательный счет (с минимальным балансом)
    public class SavingsAccount : Account, IInterestBearingAccount
    {
        private readonly decimal _minimumBalance;
        private readonly decimal _interestRate;

        public SavingsAccount(decimal minimumBalance = 100m, decimal interestRate = 0.01m)
        {
            _minimumBalance = minimumBalance;
            _interestRate = interestRate;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма снятия должна быть положительной");

            if (Balance - amount < _minimumBalance)
            {
                throw new InvalidOperationException(
                    $"Нельзя снять {amount:C}. Минимальный баланс должен быть {_minimumBalance:C}");
            }

            Balance -= amount;
            Console.WriteLine($"Снято: {amount:C}. Текущий баланс: {Balance:C}");
        }

        public decimal CalculateInterest()
        {
            return Balance * _interestRate;
        }
    }

    // Расчетный счет (с овердрафтом)
    public class CheckingAccount : Account
    {
        private readonly decimal _overdraftLimit;

        public CheckingAccount(decimal overdraftLimit = 500m)
        {
            _overdraftLimit = overdraftLimit;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма снятия должна быть положительной");

            if (Balance - amount < -_overdraftLimit)
            {
                throw new InvalidOperationException(
                    $"Нельзя снять {amount:C}. Лимит овердрафта: {_overdraftLimit:C}");
            }

            Balance -= amount;
            Console.WriteLine($"Снято: {amount:C}. Текущий баланс: {Balance:C}");
        }
    }

    // Срочный депозит (с датой погашения)
    public class FixedDepositAccount : Account, IInterestBearingAccount
    {
        private readonly DateTime _maturityDate;
        private readonly decimal _interestRate;
        private bool _isMatured;

        public FixedDepositAccount(DateTime maturityDate, decimal initialDeposit, decimal interestRate = 0.05m)
        {
            if (maturityDate <= DateTime.Now)
                throw new ArgumentException("Дата погашения должна быть в будущем");

            _maturityDate = maturityDate;
            _interestRate = interestRate;
            Balance = initialDeposit;
        }

        public bool IsMatured => DateTime.Now >= _maturityDate;

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма снятия должна быть положительной");

            if (!IsMatured)
            {
                throw new InvalidOperationException(
                    $"Нельзя снять до даты погашения: {_maturityDate:dd.MM.yyyy}");
            }

            if (amount > Balance)
            {
                throw new InvalidOperationException(
                    $"Недостаточно средств. Доступно: {Balance:C}, запрошено: {amount:C}");
            }

            Balance -= amount;
            Console.WriteLine($"Снято: {amount:C}. Текущий баланс: {Balance:C}");
        }

        public decimal CalculateInterest()
        {
            return Balance * _interestRate;
        }

        public DateTime GetMaturityDate()
        {
            return _maturityDate;
        }
    }

    // Результат операции
    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal? NewBalance { get; set; }

        public static OperationResult Ok(string message, decimal newBalance) =>
            new OperationResult { Success = true, Message = message, NewBalance = newBalance };

        public static OperationResult Fail(string message) =>
            new OperationResult { Success = false, Message = message };
    }

    // Банк с улучшенной обработкой операций
    public class Bank
    {
        private readonly List<Account> _accounts = new List<Account>();

        public void AddAccount(Account account)
        {
            _accounts.Add(account);
            Console.WriteLine($"Счет добавлен. Тип: {account.GetType().Name}");
        }

        public OperationResult ProcessWithdrawal(Account account, decimal amount)
        {
            try
            {
                account.Withdraw(amount);
                return OperationResult.Ok($"Успешно снято {amount:C}", account.Balance);
            }
            catch (InvalidOperationException ex)
            {
                return OperationResult.Fail($"Ошибка операции: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return OperationResult.Fail($"Ошибка ввода: {ex.Message}");
            }
        }

        public OperationResult ProcessTransfer(Account from, Account to, decimal amount)
        {
            try
            {
                // Проверяем, не является ли счет-отправитель срочным депозитом без права досрочного снятия
                if (from is FixedDepositAccount fixedDeposit && !fixedDeposit.IsMatured)
                {
                    return OperationResult.Fail("Нельзя переводить средства с несозревшего депозита");
                }

                from.Withdraw(amount);
                to.Deposit(amount);

                return OperationResult.Ok(
                    $"Успешно переведено {amount:C} со счета {from.GetType().Name} на счет {to.GetType().Name}",
                    from.Balance);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Ошибка перевода: {ex.Message}");
            }
        }

        public void PrintAccountInfo(Account account)
        {
            Console.WriteLine($"\n--- Информация о счете ---");
            Console.WriteLine($"Тип счета: {account.GetType().Name}");
            Console.WriteLine($"Баланс: {account.Balance:C}");

            if (account is IInterestBearingAccount interestAccount)
            {
                Console.WriteLine($"Начисленные проценты: {interestAccount.CalculateInterest():C}");
            }

            if (account is FixedDepositAccount fixedDeposit)
            {
                Console.WriteLine($"Дата погашения: {fixedDeposit.GetMaturityDate():dd.MM.yyyy}");
                Console.WriteLine($"Статус: {(fixedDeposit.IsMatured ? "Созрел" : "Не созрел")}");
            }
        }
    }
}

// Пример использования
namespace SOLID_Fundamentals
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создаем банк
            var bank = new Refactored.Bank();

            // Создаем разные типы счетов
            var savingsAccount = new Refactored.SavingsAccount(minimumBalance: 100m);
            var checkingAccount = new Refactored.CheckingAccount(overdraftLimit: 500m);
            var fixedDeposit = new Refactored.FixedDepositAccount(
                maturityDate: DateTime.Now.AddMonths(6),
                initialDeposit: 10000m);

            // Добавляем счета в банк
            bank.AddAccount(savingsAccount);
            bank.AddAccount(checkingAccount);
            bank.AddAccount(fixedDeposit);

            // Пополняем счета
            savingsAccount.Deposit(1000m);
            checkingAccount.Deposit(500m);

            // Пробуем снять средства
            Console.WriteLine("\n--- Попытка снятия со сберегательного счета ---");
            var result1 = bank.ProcessWithdrawal(savingsAccount, 950m);
            Console.WriteLine(result1.Message);

            Console.WriteLine("\n--- Попытка снятия со срочного депозита (до даты погашения) ---");
            var result2 = bank.ProcessWithdrawal(fixedDeposit, 1000m);
            Console.WriteLine(result2.Message);

            // Пробуем перевести средства
            Console.WriteLine("\n--- Попытка перевода со срочного депозита ---");
            var result3 = bank.ProcessTransfer(fixedDeposit, checkingAccount, 1000m);
            Console.WriteLine(result3.Message);

            // Выводим информацию о счетах
            bank.PrintAccountInfo(savingsAccount);
            bank.PrintAccountInfo(checkingAccount);
            bank.PrintAccountInfo(fixedDeposit);
        }
    }
}