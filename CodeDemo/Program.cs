using System;
using System.IO.Pipes;
using System.Runtime.InteropServices;




Manager manager = new Manager();
string menu = "1. Add Triangle\n2. Add Rectangle\n3. Show Total Area\n4. Show Total Perimeter\n5. Exit\n";


while (true)
{
    Console.WriteLine(menu);
    int choice = int.Parse(Console.ReadLine());
    switch (choice)
    {
        case 1:
            Console.WriteLine("Enter height and base length of triangle:");
            double height = double.Parse(Console.ReadLine());
            double baseLength = double.Parse(Console.ReadLine());
            manager.AddShape(new Triangle(height, baseLength));
            break;
        case 2:
            Console.WriteLine("Enter width and height of rectangle:");
            double width = double.Parse(Console.ReadLine());
            double rectHeight = double.Parse(Console.ReadLine());
            break;
        case 3:
            Console.WriteLine("Total Area: " + manager.GetTotalArea());
            break;
        case 4:
            Console.WriteLine("Total Perimeter: " + manager.GetTotalPerimeter());
            break;
        case 5:
            return 0;
        default:
            Console.WriteLine("Invalid choice");
            break;
    }

}

