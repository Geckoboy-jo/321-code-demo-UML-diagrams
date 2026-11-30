
public class Rectangle : Shape
{
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }
    public double Width { get; set; }
    public double Height { get; set; }

    public override double GetArea(){return Width * Height;}

    public override double GetPerimeter(){return 2 * (Width + Height);}

    public override string GetDescription() {return "Rectangle:(w:" + Width + ", h:" + Height + ")";}
}
