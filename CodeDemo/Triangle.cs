
public class Triangle : Shape
{
    //assume right traingle
    public Triangle(double height, double baseLength)
    {
        Height = height;
        BaseLength = baseLength;
    }
    public double Height { get; set; }
    public double BaseLength { get; set; }

    public override double GetArea(){return 0.5 * BaseLength * Height;}
    // using Pythagoras theorem for the two equal sides of an isosceles triangle
    public override double GetPerimeter(){return BaseLength + 2 * Math.Sqrt((BaseLength / 2) * (BaseLength / 2) + Height * Height);}    

    public override string GetDescription() {return "Triangle:(b:" + BaseLength + ", h:" + Height + ")";}
}
