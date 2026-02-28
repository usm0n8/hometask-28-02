using System;

namespace hometask;

public class Rectangle : Shape
{

    public double Length { get; set; }
    public double Width { get; set; }
    public Rectangle(string Color, double Width, double Length) : base(Color)
    {
        this.Length = Length;
        this.Width = Width;
    }
    
    public override double Area()
    {
        return Length * Width;
    }

    public override double Perimetr()
    {
        return 2 * (Length + Width);
    }
    public override string ToString()
    {
        return $"{Width} {Length}";
    }
}
