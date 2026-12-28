# Banking System

Training console banking application in C# and .NET,
designed for learning OOP, business logic
and unit testing.

## Functionality

- Creation of bank accounts.
- Generation of unique account identifiers.
- Replenishment of balance.
- Withdrawal of funds.
- Transfers between accounts.
- Transaction history.
- Search for accounts by ID.
- Checking the correctness of banking transactions.
- Exception handling.

## Technologies

- C#
- .NET 10
- xUnit
- Git

## Architecture

- BankAccount - bank account management.
- Bank - creation, storage and search of accounts.
- Transaction — information about the transaction.
- TransactionType—type of banking transaction.
- Program - demonstration of the application.
- BankingSystem.Tests - unit tests.

## Launching the application

Requires .NET SDK 11 installed.

```bash
dotnet run --project Banking_System/Banking_System.csproj
```

## Running tests

```bash
dotnet test BankingSystem.Tests/Banking_System.Tests.csproj
```

## Concepts learned

- Object-oriented programming.
- Encapsulation.
- Collections.
- Exception handling.
- Single Responsibility Principle (SRP).
- Unit testing.
- Refactoring.

## Limitations

The application is an educational project.
Data is stored in RAM and is not saved
after completion of the program.
