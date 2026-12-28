namespace Banking_System
{
    public class Bank
    {
        private readonly List<BankAccount> _accounts = new List<BankAccount>();
        public IReadOnlyList<BankAccount> Accounts => _accounts.AsReadOnly();
        public BankAccount CreateAccount(decimal initialBalance, string owner)
        {
            var account = new BankAccount(initialBalance, owner);
            _accounts.Add(account);
            return account;
        }
        public BankAccount? FindAccount(Guid id)
        {
            foreach (var account in _accounts)
            {
                if (account.Id == id)
                    return account;
            }
            return null;
        }
    }
}