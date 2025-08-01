namespace SimpleCalc
{
    public class TicketPriceCalc
    {
        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("-------- Ticket Price Calculator --------");

            int age;

            // Prompt for age
            while (true)
            {
                Console.Write("Enter your age: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out age) && age >= 0)
                    break;
                else
                    Console.WriteLine("Invalid input. Please enter a valid non-negative number.");
            }

            // Determine ticket price
            decimal ticketPrice;

            if (age <= 12 || age >= 65)
                ticketPrice = 7.00m;
            else
                ticketPrice = 10.00m;

            Console.WriteLine($"\nYour ticket price is: GHC{ticketPrice:0.00}");

            Console.WriteLine("\nPress Enter to return to the main menu...");
            Console.ReadLine();
        }
    }
}
