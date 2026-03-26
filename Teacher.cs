using System;

namespace H_T_12;

public class Teacher : Person
{
    public Teacher(string name) : base(name)
    {
    }
    public void Explain()
    {
        System.Console.WriteLine($"{Name}: The teacher is explaining");
    }
}
