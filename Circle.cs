using System;

namespace hometask;

public class Circle : Shape
{
    public double Radius { get; set; }
    public Circle(string Color, double Radius) : base(Color)
    {
        this.Radius = Radius;
    }

    public override double Area()
    {
        return 3.14 * (Radius * Radius);
    }

    public override double Perimetr()
    {
        return 2 * 3.14 * Radius;
    }
    public override string ToString()
    {
        return $"{Radius}";
    }
}
