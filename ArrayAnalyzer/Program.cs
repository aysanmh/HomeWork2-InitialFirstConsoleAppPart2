Console.WriteLine("How many numbers do you want to add:");
int length = Convert.ToInt32(Console.ReadLine());
while(length < 0)
{
    Console.WriteLine("Invalid input!How many numbers do you want to add:");
    length = Convert.ToInt32(Console.ReadLine());
    Console.Clear();
}
int[] numbers = new int[length];
for(int i = 0; i < length; i++)
{
    Console.WriteLine($"Enter number[{i+1}]:");
    int number =  Convert.ToInt32(Console.ReadLine());
    numbers[i] = number;
    Console.Clear();
}

int max = length > 0 ? numbers[0] : 0;
double average;
ArrayAnalyzer arrayAnalyzer = new ArrayAnalyzer();
arrayAnalyzer.AnalyzeArray(numbers,ref max , out average);


public class ArrayAnalyzer
{
    public void AnalyzeArray(int[] numbers, ref int max, out double average)
    {
        int length = numbers.Length;
        if(length != 0)
        {
            long sum = 0;
            for(int i = 0; i < length; i++)
            {
                if(max < numbers[i])
                    max = numbers[i];
                sum += numbers[i];
            }
            average = (double)sum / length;
        }
        else
        {
            max = 0;
            average = 0.0;
        }
        Console.WriteLine($"Maximum number: {max}\nAverage:{average:F2}");
    }
}
