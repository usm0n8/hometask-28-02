using System;

namespace hometask;

public abstract class Shape
{
    string? color;
    public Shape(string Color)
    {
        color = Color;
    }
    public abstract double Area();
    public abstract double Perimetr();
    public virtual string ToString()
    {
        return $"{color}";
    }
}
