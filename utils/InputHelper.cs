public static class InputHelper
{
    public static string ReadNonEmptyLine(string prompt)
    {
        string? input;
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                Console.WriteLine("⚠️ Por favor, ingrese un valor válido.");
        } while (string.IsNullOrWhiteSpace(input));

        return input;
    }

    public static byte ReadByte(string prompt)
    {
        byte value;
        while (true)
        {
            string input = ReadNonEmptyLine(prompt);
            if (byte.TryParse(input, out value))
                return value;
            Console.WriteLine("⚠️ Ingrese un número válido (0-255).");
        }
    }
}
