namespace Banking_System
{
    public class BankAccount
    {
        public decimal Balance { get; private set; }
        public string Owner { get; private set; }
        public Guid Id { get; }
        private readonly List<Transaction> _transactions;
        public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();
        public BankAccount(decimal initialBalance, string accountName)
        {
            if (initialBalance < 0)
                throw new ArgumentException("Начальный баланс не может быть отрицательным.");
            if (string.IsNullOrWhiteSpace(accountName))
                throw new ArgumentException("Имя счета не может быть пустым.");
            Balance = initialBalance;
            Owner = accountName;
            Id = Guid.NewGuid();
            _transactions = new List<Transaction>();
            var opening = new Transaction(TransactionType.Opening, initialBalance, Balance);
            _transactions.Add(opening);
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма депозита должна быть положительной.");
            Balance += amount;
            var deposit = new Transaction(TransactionType.Deposit, amount, Balance);
            _transactions.Add(deposit);
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма снятия должна быть положительной.");
            if (amount <= Balance)
                Balance -= amount;
            else
                throw new ArgumentException("Недостаточно средств на счете.");
            var withdraw = new Transaction(TransactionType.Withdraw, -amount, Balance);
            _transactions.Add(withdraw);
        }
        public void TransferTo(BankAccount recipient, decimal amount)
        {
            if (recipient == null)
                throw new ArgumentException("Получатель перевода не может быть null.");
            if (recipient == this)
                throw new ArgumentException("Невозможно перевести средства на тот же счет.");
            if (amount <= 0)
                throw new ArgumentException("Сумма перевода должна быть положительной.");
            if (amount > Balance)
                throw new ArgumentException("Недостаточно средств на счете для перевода.");
            Withdraw(amount);
            recipient.Deposit(amount);
        }
    }
}