
int firstNumber,secondNumber,thirdNumber;
Console.WriteLine("Enter first number:");
int.TryParse(Console.ReadLine(),out firstNumber);

Console.WriteLine("Enter second number:");
int.TryParse(Console.ReadLine(), out secondNumber);


Statistics statistic = new Statistics();
Console.WriteLine($"Original Values:\nFirst:{firstNumber}\nSecond:{secondNumber}\nThird:No value.");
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
