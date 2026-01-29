namespace CalculatorChallenge;

class Program
{
    static void Main(string[] args)
    {
        var calculator = new StringCalculator();

        Console.WriteLine("String Calculator - Enter numbers to add (or 'exit' to quit):");

        while (true)
        {
            Console.Write("\nInput: ");
            var input = Console.ReadLine();

            if (input?.ToLower() == "exit")
            {
                break;
            }

            try
            {
                var result = calculator.Add(input ?? "");
                Console.WriteLine($"Result: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
