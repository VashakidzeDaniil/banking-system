using Banking_System;
namespace BankingSystem.Tests
{
    public class BankAccountTests
    {
        [Fact]
        public void Deposit_ShouldIncreaseBalance()
        {
            var account = new BankAccount(1000, "Test Account");

            account.Deposit(500);
            Assert.Equal(1500, account.Balance);
        }
        [Fact]
        public void Withdraw_ShouldThrow_WhenInsufficientFunds()
        {
            var account = new BankAccount(1000, "Test Account");

            Assert.Throws<ArgumentException>(() => account.Withdraw(1200));
            Assert.Equal(1000, account.Balance);
        }
        [Fact]
        public void Withdraw_ShouldThrow_WhenAmountIsZero()
        {
            var account = new BankAccount(1000, "Test Account");

            Assert.Throws<ArgumentException>(() => account.Withdraw(0));
            Assert.Equal(1000, account.Balance);
        }
        [Fact]
        public void TransferTo_ShouldUpdateBothBalances()
        {
            var account = new BankAccount(1000, "Test Account");
            var account2 = new BankAccount(500, "Test Account 2");

            account.TransferTo(account2, 300);
            Assert.Equal(700, account.Balance);
            Assert.Equal(800, account2.Balance);
        }
        [Fact]
        public void TransferTo_ShouldThrow_WhenInsufficientFunds()
        {
            var account = new BankAccount(1000, "Test Account");
            var account2 = new BankAccount(500, "Test Account 2");

            Assert.Throws<ArgumentException>(() => account.TransferTo(account2, 1500));
            Assert.Equal(1000, account.Balance);
            Assert.Equal(500, account2.Balance);
        }
        [Fact]
        public void Withdraw_ShouldDecreaseBalance()
        {
            var account = new BankAccount(1000, "Test Account");
            account.Withdraw(500);
            Assert.Equal(500, account.Balance);
        }
    }
}