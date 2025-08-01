namespace SimpleCalc
{
    public class TriangleIdentifier
    {
        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("-------- Triangle Type Identifier --------");

            double side1 = GetSideInput("Enter length of side 1: ");
            double side2 = GetSideInput("Enter length of side 2: ");
            double side3 = GetSideInput("Enter length of side 3: ");

            // Check for valid triangle first (triangle inequality)
            if (IsValidTriangle(side1, side2, side3))
            {
                if (side1 == side2 && side2 == side3)
                {
                    Console.WriteLine("\nThe triangle is: Equilateral");
                }
                else if (side1 == side2 || side2 == side3 || side1 == side3)
                {
                    Console.WriteLine("\nThe triangle is: Isosceles");
                }
                else
                {
                    Console.WriteLine("\nThe triangle is: Scalene");
                }
            }
            else
            {
                Console.WriteLine("\nThe sides do not form a valid triangle.");
            }

            Console.WriteLine("\nPress Enter to return to the main menu...");
            Console.ReadLine();
        }

        private static double GetSideInput(string prompt)
        {
            double side;

            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (double.TryParse(input, out side) && side > 0)
                    return side;
                else
                    Console.WriteLine("Invalid input. Please enter a positive number.");
            }
        }

        private static bool IsValidTriangle(double a, double b, double c)
        {
            return a + b > c && a + c > b && b + c > a;
        }
    }
}
