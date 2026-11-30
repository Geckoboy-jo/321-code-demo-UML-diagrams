
public class Manager
{
    private List<Shape> shapes = new List<Shape>();
    public Manager(){}
        
    public void AddShape(Shape shape)
    {
        shapes.Add(shape);
    }
        
    public List<Shape> GetShapes()
    {
        return shapes;
    }
    public double GetTotalArea()
    {
        double totalArea = 0;
        foreach (var shape in shapes)
        {
            totalArea += shape.GetArea();
        }
        return totalArea;
    }
        
    public double GetTotalPerimeter()
    {
        double totalPerimeter = 0;
        foreach (var shape in shapes)
        {
            totalPerimeter += shape.GetPerimeter();
        }
        return totalPerimeter;
    }

    public string ListShapes()
    {
        if(shapes.Count <= 0) return "No shapes created.";

        string output = "";
        output += shapes[0].GetDescription();

        for(int i = 1; i < shapes.Count; i++)
        {
            output += ", ";
            output += shapes[i].GetDescription();
        }

        return output;
    }
}
