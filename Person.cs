using System;

namespace H_T_12;

public class Person
{
public string? Name{get;set;}
public Person(string name)
    {
        Name = name;
    }
    public override string ToString()
    {
        return $"Name: {Name}";
    }
}
