using System;
using System.IO.Pipes;
using System.Runtime.InteropServices;

Manager manager = new Manager();
string menu = "1. Add Triangle\n2. Add Rectangle\n3. Show Total Area\n4. Show Total Perimeter\n5. List Shapes\n6. Exit\n>";

while (true)
{
    Console.Clear();
    Console.Write(menu);
    int choice = int.Parse(Console.ReadLine());
    switch (choice)
    {
        case 1:
            Console.Clear();
            Console.Write("Enter the height of the triangle:\n>");
            double height = double.Parse(Console.ReadLine());

            Console.Clear();
            Console.Write("Enter the base length of the triangle:\n>");
            double baseLength = double.Parse(Console.ReadLine());

            manager.AddShape(new Triangle(height, baseLength));
            break;
        case 2:
            Console.Clear();
            Console.Write("Enter width of the rectangle:\n>");
            double width = double.Parse(Console.ReadLine());

            Console.Clear();
            Console.Write("Enter the height of the rectangle:\n>");
            double rectHeight = double.Parse(Console.ReadLine());

            manager.AddShape(new Rectangle(width, rectHeight));
            break;
        case 3:
            Console.Clear();
            Console.Write("Total Area: " + manager.GetTotalArea() + "\n");
            Console.Write("Press enter to return to menu.\n>");
            Console.ReadLine();
            break;
        case 4:
            Console.Clear();
            Console.Write("Total Perimeter: " + manager.GetTotalPerimeter() + "\n");
            Console.Write("Press enter to return to menu.\n>");
            Console.ReadLine();
            break;
        case 5:
            Console.Clear();
            Console.WriteLine(manager.ListShapes());
            Console.Write("Press enter to return to menu.\n>");
            Console.ReadLine();
            break;
        case 6:
            Console.Clear();
            Console.Write("Exiting program...\n");
            return 0;
        default:
            Console.Clear();
            Console.Write("Invalid selection.\n");
            Console.Write("Press enter to return to menu.\n>");
            Console.ReadLine();
            break;
    }

}

