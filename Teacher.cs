using System;

namespace hometask;

public class Teacher : Person
{
    public Teacher(int Age) : base(Age){}
    public void Explain()
    {
        System.Console.WriteLine("I'm explaining");
    }
}
