// CEConsole — консольное приложение
// Автор: Arseniy Zelenin

using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    private const int LineWidth = 54;

    public static void Title(string text)
    {
        if (!Console.IsOutputRedirected)
            Console.Clear();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(new string('═', LineWidth));
        Console.WriteLine($"  {text}");
        Console.WriteLine(new string('═', LineWidth));
        Console.ResetColor();
    }

    public static void Separator()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(new string('─', LineWidth));
        Console.ResetColor();
    }

    public static void Info(string text)
    {
        Console.WriteLine(text);
    }

    public static void Success(string text)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static void Error(string text)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static void Companies(IEnumerable<Company> companies)
    {
        Console.WriteLine($"{"ID",-4}{"Компания",-28}Сотрудников");
        Separator();

        foreach (var company in companies)
            Console.WriteLine($"{company.Id,-4}{company.Name,-28}{company.Employees.Count}");
    }

    public static void Employees(IEnumerable<Employee> employees, string companyName)
    {
        Console.WriteLine($"{"ID",-4}{"Сотрудник",-24}Компания");
        Separator();

        foreach (var employee in employees)
            Console.WriteLine($"{employee.Id,-4}{employee.Name,-24}{companyName} (ID {employee.CompanyId})");
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы вернуться... ");
        Console.ReadLine();
    }
}
