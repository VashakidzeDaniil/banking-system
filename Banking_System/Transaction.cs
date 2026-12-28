namespace Banking_System
{
    public class Transaction
    {
        public TransactionType Type { get; }
        public decimal Amount { get; }
        public decimal BalanceAfter { get; }
        public DateTime CreatedAt { get; }
        public Transaction(TransactionType type, decimal amount, decimal balanceAfter)
        {
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            CreatedAt = DateTime.UtcNow;
        }
    }
}