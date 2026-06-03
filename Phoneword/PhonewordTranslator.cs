namespace Phoneword;

public static class PhonewordTranslator
{
    public static string ToNumber(string rawButtonText)
    {
        if (string.IsNullOrWhiteSpace(rawButtonText))
            return string.Empty;

        rawButtonText = rawButtonText.ToUpperInvariant();
        var newNumber = new System.Text.StringBuilder();

        foreach (var character in rawButtonText)
        {
            if (" -0123456789".Contains(character))
            {
                newNumber.Append(character);
            }
            else
            {
                var resultDigit = TranslateCharacter(character);
                if (resultDigit != null)
                    newNumber.Append(resultDigit);
            }
        }
        return newNumber.ToString();
    }

    private static int? TranslateCharacter(char character)
    {
        return character switch
        {
            'A' or 'B' or 'C' => 2,
            'D' or 'E' or 'F' => 3,
            'G' or 'H' or 'I' => 4,
            'J' or 'K' or 'L' => 5,
            'M' or 'N' or 'O' => 6,
            'P' or 'Q' or 'R' or 'S' => 7,
            'T' or 'U' or 'V' => 8,
            'W' or 'X' or 'Y' or 'Z' => 9,
            _ => null
        };
    }
}