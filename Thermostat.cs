using System;

namespace hometask;

public class Thermostat
{
    public bool On { get; set; }
    public bool Off { get; set; }
    public void TurnOff()
    {
        Off = true;
        Console.WriteLine("Thermostat is turned off!");
    }

    public void TurnOn()
    {
        On = true;
        Console.WriteLine("Thermostat is turned on!");
    }
    public void GetInfo()
    {
        if(On == true)
        {
            System.Console.WriteLine("Thermostat is turned on!");
        }
        else
        {
            System.Console.WriteLine("Thermostat is turned off!");
        }
    }
}
