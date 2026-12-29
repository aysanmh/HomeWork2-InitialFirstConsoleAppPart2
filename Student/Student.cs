public class Student
{
    private string _name;
    private int _age;

    public string Name
    {
        get => _name;
        set
        {
            if(!string.IsNullOrWhiteSpace(value))
                _name = value;
            else
                Console.WriteLine("Name cannot be empty!");
        }

    }
    public int Age
    {
        get =>_age;
        set
        {
            if(value > 0)
                _age = value;
            else
                Console.WriteLine("Age cannot be negative!");

        }
    }

    public Student(string name, int age)
    {
        Name = name;
        Age = age;
    }
    public void Introduce()
    {
        Console.WriteLine($"Hello,my name is {Name} and I am {Age} years old.");
    }
}
