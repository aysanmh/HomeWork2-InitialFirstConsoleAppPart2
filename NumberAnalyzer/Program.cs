
int firstNumber,secondNumber,thirdNumber;
Console.WriteLine("Enter first number:");
firstNumber = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter second number:");
secondNumber = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter third number:");
thirdNumber = Convert.ToInt32(Console.ReadLine());


Statistics statistic = new Statistics();
Console.WriteLine($"Original Values:\nFirst:{firstNumber}\nSecond:{secondNumber}\nThird:{thirdNumber}.");
Console.WriteLine("-----------------");
statistic.AnalyzeNumbers(firstNumber,ref secondNumber,out thirdNumber);
Console.WriteLine($"Modified Values:\nFirst:{firstNumber}\nSecond:{secondNumber}\nThird:{thirdNumber}.");

public class Statistics
{
    public void AnalyzeNumbers(int firstNumber, ref int secondNumber, out int thirdNumber)
    {
        thirdNumber = firstNumber + secondNumber;
        secondNumber *= secondNumber;
        Console.WriteLine($"{firstNumber}");
    }
}
