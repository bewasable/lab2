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