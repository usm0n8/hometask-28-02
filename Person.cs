using System;
using System.Security.Cryptography;

namespace hometask;

public class Person
{
    public int Age { get; set; }
    public Person(int Age)
    {
        this.Age = Age;
    }
    public void Greet()
    {
        Console.WriteLine("Hello");
    }
    public void SetAge(int Age)
    {
        this.Age = Age;
    }
}
