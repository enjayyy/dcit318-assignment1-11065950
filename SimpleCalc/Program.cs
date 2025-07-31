using System;


namespace SimpleCalc
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("-----------------------------------Multi-Task Console Application\r\n    - Grade Calculator\r\n    - Ticket Price Calculator\r\n    - Triangle Type Identifier-------------------------------");
                Console.WriteLine("Select an option");
                Console.WriteLine("1. Grade Checker");
                Console.WriteLine("2. Ticket Price Calculator ");
                Console.WriteLine("3. Triangle Identifier");
                Console.WriteLine("4. Exit");
                Console.WriteLine("Enter choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        GradeCalculator.Run();
                        break;
                    case "2":
                        TicketPriceCalc.Run();
                        break;
                    case "3":
                        TriangleIdentifier.Run();
                        break;
                    case "4":
                        return;
                   default :
                        Console.WriteLine("Invalid choice.")
                        break;

                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
                    }


        }
    }
}
