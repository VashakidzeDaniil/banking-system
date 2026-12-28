namespace Banking_System
{
    public class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();
            BankAccount mainAccount = bank.CreateAccount(1000, "Alex");
            BankAccount secondAccount = bank.CreateAccount(500, "Daniel");
            BankAccount thirdAccount = bank.CreateAccount(2000, "Sophia");
            mainAccount.TransferTo(secondAccount, 500);

            try
            {
                mainAccount.TransferTo(secondAccount, 10000);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка перевода: {ex.Message}");
            }
            try
            {
                mainAccount.TransferTo(secondAccount, 0);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка перевода: {ex.Message}");
            }
            try
            {
                mainAccount.TransferTo(secondAccount, -500);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка перевода: {ex.Message}");
            }
            try
            {
            mainAccount.TransferTo(null!, 100);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка перевода: {ex.Message}");
            }
            try
            {
                mainAccount.TransferTo(mainAccount, 100);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка перевода: {ex.Message}");
            }
            PrintHistory(mainAccount);
            PrintHistory(secondAccount);
            PrintAllAccounts(bank);
            var account = bank.FindAccount(mainAccount.Id);
            if (account != null)
            {
                PrintInfo(account);
            }
        }
        private static void PrintInfo(BankAccount account)
        {
            Console.WriteLine($"ID счета: {account.Id}, Имя счета: {account.Owner}, Баланс: {account.Balance}");
        }
        private static void PrintHistory(BankAccount account)
        {
            Console.WriteLine($"История транзакций для счета {account.Owner}:");
            foreach (var transaction in account.Transactions)
            {
                Console.WriteLine($"{transaction.CreatedAt}: {transaction.Type} - Сумма: {transaction.Amount}, Баланс после: {transaction.BalanceAfter}");
            }
        }
        private static void PrintAllAccounts(Bank bank)
        {
            foreach (var account in bank.Accounts)
            {
                PrintInfo(account);
            }
        }
    }
}