namespace CalculatorChallenge;

public class StringCalculator
{
    public int Add(string numbers)
    {
        // Handle empty string
        if (string.IsNullOrEmpty(numbers))
        {
            return 0;
        }

        // Split by comma and newline
        var parts = numbers.Split(new[] { ',', '\n' }, StringSplitOptions.None);

        // Parse and sum
        int sum = 0;
        foreach (var part in parts)
        {
            sum += ParseNumber(part);
        }

        return sum;
    }

    private int ParseNumber(string input)
    {
        // Convert empty or invalid numbers to 0
        if (string.IsNullOrWhiteSpace(input))
        {
            return 0;
        }

        if (int.TryParse(input, out int result))
        {
            return result;
        }

        return 0;
    }
}
