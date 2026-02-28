using System;
using System.Net.WebSockets;

namespace hometask;

public class Lamp : IDevice
{
    public bool On { get; set; }
    public bool Off { get; set; }
    public void TurnOff()
    {
        Off = true;
        Console.WriteLine("Lamp is turned off!");
    }

    public void TurnOn()
    {
        On = true;
        Console.WriteLine("Lamp is turned on!");
    }
    public void GetInfo()
    {
        if(On == true)
        {
            System.Console.WriteLine("Lamp is turned on!");
        }
        else
        {
            System.Console.WriteLine("Lamp is turned off!");
        }
    }
}
