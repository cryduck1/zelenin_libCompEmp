// CEConsole — консольное приложение
// Автор: Arseniy Zelenin

namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int value))
            {
                ViewUtils.Error("Введите целое число.");
                continue;
            }

            if (value < min || value > max)
            {
                ViewUtils.Error($"Допустимый диапазон: от {min} до {max}.");
                continue;
            }

            return value;
        }
    }

    public static string? ReadText(string prompt)
    {
        Console.Write(prompt);
        string? text = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(text))
            return null;

        return text.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        while (true)
        {
            Console.Write(prompt);
            string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (answer)
            {
                case "y":
                case "yes":
                case "да":
                case "д":
                    return true;
                case "n":
                case "no":
                case "нет":
                case "н":
                    return false;
                default:
                    ViewUtils.Error("Ответьте y или n.");
                    break;
            }
        }
    }
}
