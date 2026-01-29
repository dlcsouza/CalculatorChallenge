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

        // Check for custom delimiter
        char[] delimiters = { ',', '\n' };
        string numberString = numbers;

        if (numbers.StartsWith("//"))
        {
            // Extract custom delimiter and numbers
            var firstNewline = numbers.IndexOf('\n');
            if (firstNewline > 2)
            {
                var customDelimiter = numbers[2]; // Character after "//"
                delimiters = new[] { customDelimiter };
                numberString = numbers.Substring(firstNewline + 1);
            }
        }

        // Split by delimiters
        var parts = numberString.Split(delimiters, StringSplitOptions.None);

        // Parse all numbers
        var parsedNumbers = new List<int>();
        foreach (var part in parts)
        {
            parsedNumbers.Add(ParseNumber(part));
        }

        // Check for negative numbers
        var negatives = parsedNumbers.Where(n => n < 0).ToList();
        if (negatives.Any())
        {
            var negativesList = string.Join(", ", negatives);
            throw new ArgumentException($"Negatives not allowed: {negativesList}");
        }

        // Sum all numbers (ignoring values > 1000)
        return parsedNumbers.Where(n => n <= 1000).Sum();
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
