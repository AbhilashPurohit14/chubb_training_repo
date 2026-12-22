abstract class Shape
{
    public abstract int CalculateArea();
    public abstract int CalculatePerimeter();
}

class Rectangle : Shape
{
    public int Length { get; set; }
    public int Width { get; set; }
    public Rectangle(int length, int width)
    {
        Length = length;
        Width = width;
    }
    public override int CalculateArea()
    {
        return Length * Width;
    }
    public override int CalculatePerimeter()
    {
        return 2 * (Length + Width);
    }
}
class Circle : Shape
{
    public int Radius { get; set; }
    public Circle(int radius)
    {
        Radius = radius;
    }
    public override int CalculateArea()
    {
        return (int)(Math.PI * Radius * Radius);
    }
    public override int CalculatePerimeter()
    {
        return (int)(2 * Math.PI * Radius);
    }
}
class Square : Shape
{
    public int Side { get; set; }
    public Square(int side)
    {
        Side = side;
    }
    public override int CalculateArea()
    {
        return Side * Side;
    }
    public override int CalculatePerimeter()
    {
        return 4 * Side;
    }
}
