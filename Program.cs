public namespace CodeDemo
{
    static Manager manager = new Manager();
    static string menu = "1. Add Triangle\n2. Add Rectangle\n3. Show Total Area\n4. Show Total Perimeter\n5. Exit\n";
    static int Main()
    {
        while (true)
        {
            Console.WriteLine(menu);
            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    manager.AddShape(new Triangle(3, 4));
                    break;
                case 2:
                    manager.AddShape(new Rectangle(7, 8));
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
    }
}   