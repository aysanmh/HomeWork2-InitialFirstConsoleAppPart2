public class BankAccount
{
    private decimal _balance;

    public BankAccount(decimal balance)
    {
        if(balance >= 0)
            _balance = balance;
        else
            Console.WriteLine("Balance cannot be negative!");
    }

    public void ShowMenu()
    {
        bool isRunning = true;
        while(isRunning)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Choose an option:");
            Console.WriteLine("1.Show Balance");
            Console.WriteLine("2.Withdraw");
            Console.WriteLine("3.Deposit");
            Console.WriteLine("4.Exit");

            decimal.TryParse(Console.ReadLine(),out decimal userChoice);
            Console.Clear();
            Console.ResetColor();
            switch(userChoice)
            {
                case 1:
                    ShowBalance();
                    break;
                case 2:
                {
                    Console.WriteLine("How much do you want to withdraw:");
                    if(decimal.TryParse(Console.ReadLine(), out decimal amount))
                    {
                        if(Withdraw(amount))
                            Console.WriteLine("Withdrawl successful!");
                        else
                        {
                            if(amount > _balance)
                                Console.WriteLine("[Insufficient balance.]");
                            else if(amount <= 0)
                                Console.WriteLine("[Invalid amount.]");
                        }
                    }
                }
                break;

                case 3:
                {
                    Console.WriteLine("How much do you want to deposit:");
                    if(decimal.TryParse(Console.ReadLine(), out decimal amount))
                    {
                        if(Deposit(amount))
                            Console.WriteLine("Deposit successful!");
                        else
                            Console.WriteLine("[Invalid amount.]");
                    }
                }
                break;
                case 4:
                {
                    Console.WriteLine("Exiting...");
                    isRunning = false;
                }
                break;
                default:
                    Console.WriteLine("[Invalid Input.Try Again.]");
                    break;
            }
        }
    }

    public bool Withdraw(decimal amount)
    {
        if(amount <= _balance && amount > 0)
        {
            _balance -= amount;
            return true;
        }
        return false;

    }
    public bool Deposit(decimal amount)
    {
        if(amount > 0)
        {
            _balance += amount;
            return true;
        }
        else
            return false;
    }
    public void ShowBalance()
    {
        Console.WriteLine($"[Balance: {_balance}]");
    }

}
