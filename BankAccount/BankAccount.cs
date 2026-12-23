public class BankAccount
{
    private int _balance;

    public BankAccount(int balance)
    {
        _balance = balance;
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

            int userChoice = Convert.ToInt32(Console.ReadLine());
            Console.Clear();
            Console.ResetColor();
            switch(userChoice)
            {
                case 1:
                    ShowBalance();
                    break;
                case 2:
                    Withdraw();
                    break;
                case 3:
                    Deposit();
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

    public void Withdraw()
    {
        Console.WriteLine("How much do you want to withdraw:");
        double amount = Convert.ToDouble(Console.ReadLine());
        if(amount < _balance && amount > 0.0)
            _balance -= (int)amount;
        else
        {
            if(amount > _balance)
            {
                ShowBalance();
                Console.WriteLine($"[Balance is not enough to withdraw {amount}.]");
            }
            if(amount < 0)
                Console.WriteLine("[Invalid amount.]");
        }

    }
    public void Deposit()
    {
        Console.WriteLine("How much do you want to deposit:");
        double amount = Convert.ToDouble(Console.ReadLine());
        if(amount > 0)
            _balance += (int)amount;
        else
            Console.WriteLine("[Invalid amount.]");
    }
    public void ShowBalance()
    {
        Console.WriteLine($"[Balance: {_balance}]");
    }

}
