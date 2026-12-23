public class Student
{
    private string _name;
    private int _age;

    public string Name {get => _name; set; }
    public int Age {get =>_age;set; }

    public Student(string name, int age)
    {
        _name = name;
        _age = age;
    }
    public void Introduce()
    {
        Console.WriteLine($"Hello,my name is {Name} and I am {Age} years old.");
    }
}
