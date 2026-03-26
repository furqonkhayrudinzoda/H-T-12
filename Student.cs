using System;

namespace H_T_12;

public class Student : Person
{
    public Student(string name) : base(name)
    {
    }
     public void Study()
    {
        Console.WriteLine($"{Name}: The student is studying");
    }
}
