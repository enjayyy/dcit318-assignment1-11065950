namespace SimpleCalc
{
    public class GradeCalculator
    {
        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("Enter Student Score (0-100): ");
            if (int.TryParse(Console.ReadLine(), out int score))
            {
                string grade = score switch
                {
                    >= 80 => "A",
                    >= 70 => "B",
                    >= 60 => "C",
                    >= 50 => "D",
                    _ => "F"
                };
                Console.WriteLine($"Grade: {grade}");
            }
            else
            {
                Console.WriteLine("Try again, Invalid input. Please enter a number.");

            }
        }
    }
}