namespace OOPPrinciples
{
    public class BankAccount
    {
        // TODO 1: private string accountNumber; private double balance;
        private string accountNumber;
        private double balance;
        // TODO 2: constructor taking accountNumber and opening balance (validate balance)
        public BankAccount(string accountNumber, double openingBalance)
    {
        this.accountNumber = accountNumber;
        if(openingBalance < 0)
      {
        System.Console.WriteLine("The opening balance must be greater than 0");
        balance = 0;
      } else
      {
        balance = openingBalance;
      }
    }
        // TODO 3: public string AccountNumber { get; }
        public string AccountNumber
    {
      get { return accountNumber;}
    }
        // TODO 4: public double Balance { get; private set; } with validation in set
        public double Balance
    {
      get { return balance;}
      private set
      {
        if (value <= 0)
        {
          System.Console.WriteLine("Sorry the balance must be greater than 0");
        } else
        {
          balance = value;
        }
      }
    }
        // TODO 5: Deposit(double amount) and Withdraw(double amount) with checks

        public void Deposit(double amount)
    {
      System.Console.WriteLine($"The depposited amuont is {amount}");
      balance += amount;
    }

        public void Withdraw(double amount)
    {
      System.Console.WriteLine($"The withdrawn amount is {amount}");
      balance -= amount;
      System.Console.WriteLine($"The remaining balance is {balance}");
    }
    }
}
