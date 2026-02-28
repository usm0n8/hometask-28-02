using System;

namespace hometask;

public class Student : Person
{
    public Student(int Age) : base(Age){}
    public void Study()
    {
        System.Console.WriteLine("I'm studying");
    }
    public void ShowAge()
    {
        System.Console.WriteLine($"I'm {Age} years old");
    }
}
