abstract class Shape
{
    public abstract double CalculateArea();
}
class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }
    public override double CalculateArea()
    {
        return Width * Height;
    }
}
class Circle : Shape
{
    public double Radius { get; set; }
    public Circle(double radius)
    {
        Radius = radius;
    }
    public override double CalculateArea()
    {
        return 3.14 * Radius * Radius;
    }
}
class Triangle : Shape
{
    public double Base { get; set; }
    public double Height { get; set; }

    public Triangle(double b, double h)
    {
        Base = b;
        Height = h;
    }
    public override double CalculateArea()
    {
        return 0.5 * Base * Height;
    }
}
class Program
{

    static void Foo()
    {
        Console.WriteLine("аошлуаощ");
    }


    static void Main(string[] args)
    {

        Foo();

    }
