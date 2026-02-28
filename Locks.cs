using System;

namespace hometask;

public class Locks
{
    public bool On { get; set; }
    public bool Off { get; set; }
    public void TurnOff()
    {
        Off = true;
        Console.WriteLine("Is not locked!");
    }

    public void TurnOn()
    {
        On = true;
        Console.WriteLine("Locked!");
    }
    public void GetInfo()
    {
        if(On == true)
        {
            System.Console.WriteLine("Is not locked!");
        }
        else
        {
            System.Console.WriteLine("Locked!");
        }
    }
}
