// CEConsole — консольное приложение
// Автор: Arseniy Zelenin

using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repository;

    public Menu()
    {
        _repository = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            ViewUtils.Title("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");
            Console.WriteLine();

            int choice = ConsoleInput.ReadInt("Выберите пункт: ", 1, 5);

            switch (choice)
            {
                case 1:
                    CompaniesMenu();
                    break;
                case 2:
                    EmployeesMenu();
                    break;
                case 3:
                    ShowAllData();
                    break;
                case 4:
                    ClearAllData();
                    break;
                case 5:
                    running = false;
                    break;
            }
        }
    }

    private void CompaniesMenu()
    {
        while (true)
        {
            ViewUtils.Title("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Список компаний");
            Console.WriteLine("3. Изменить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");
            Console.WriteLine();

            int choice = ConsoleInput.ReadInt("Выберите пункт: ", 1, 5);

            switch (choice)
            {
                case 1:
                    AddCompany();
                    break;
                case 2:
                    ShowCompanies();
                    break;
                case 3:
                    UpdateCompany();
                    break;
                case 4:
                    DeleteCompany();
                    break;
                case 5:
                    return;
            }
        }
    }

    private void EmployeesMenu()
    {
        while (true)
        {
            ViewUtils.Title("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Список сотрудников компании");
            Console.WriteLine("3. Изменить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");
            Console.WriteLine();

            int choice = ConsoleInput.ReadInt("Выберите пункт: ", 1, 5);

            switch (choice)
            {
                case 1:
                    AddEmployee();
                    break;
                case 2:
                    ShowEmployees();
                    break;
                case 3:
                    UpdateEmployee();
                    break;
                case 4:
                    DeleteEmployee();
                    break;
                case 5:
                    return;
            }
        }
    }

    private void AddCompany()
    {
        ViewUtils.Title("Добавление компании");

        string? name = ConsoleInput.ReadText("Название компании: ");
        if (name is null)
        {
            ViewUtils.Error("Название не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        try
        {
            var company = _repository.AddCompany(name);

            if (company is null)
                ViewUtils.Error("Не удалось создать компанию.");
            else
                ViewUtils.Success($"Компания добавлена. ID: {company.Id}");
        }
        catch (ArgumentException ex)
        {
            ViewUtils.Error(ex.Message);
        }

        ViewUtils.Pause();
    }

    private void ShowCompanies()
    {
        ViewUtils.Title("Список компаний");

        var companies = _repository.GetCompanies().ToList();

        if (companies.Count == 0)
            ViewUtils.Info("Компаний пока нет.");
        else
            ViewUtils.Companies(companies);

        ViewUtils.Pause();
    }

    private void UpdateCompany()
    {
        ViewUtils.Title("Изменение компании");

        int id = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(id);

        if (company is null)
        {
            ViewUtils.Error("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        string? name = ConsoleInput.ReadText("Новое название: ");
        if (name is null)
        {
            ViewUtils.Error("Название не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        try
        {
            var updated = _repository.UpdateCompany(new Company(name, id));

            if (updated is null)
                ViewUtils.Error("Компания не найдена.");
            else
                ViewUtils.Success("Название обновлено.");
        }
        catch (ArgumentException ex)
        {
            ViewUtils.Error(ex.Message);
        }

        ViewUtils.Pause();
    }

    private void DeleteCompany()
    {
        ViewUtils.Title("Удаление компании");

        int id = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(id);

        if (company is null)
        {
            ViewUtils.Error("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        ViewUtils.Companies(new[] { company });

        if (!ConsoleInput.Confirm("Удалить компанию вместе с сотрудниками? (y/n): "))
        {
            ViewUtils.Info("Удаление отменено.");
            ViewUtils.Pause();
            return;
        }

        _repository.RemoveCompany(company);
        ViewUtils.Success("Компания и её сотрудники удалены.");
        ViewUtils.Pause();
    }

    private void AddEmployee()
    {
        ViewUtils.Title("Добавление сотрудника");

        int companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.Error("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        string? name = ConsoleInput.ReadText("Имя сотрудника: ");
        if (name is null)
        {
            ViewUtils.Error("Имя не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        try
        {
            var employee = _repository.AddEmployee(name, company);

            if (employee is null)
                ViewUtils.Error("Не удалось создать сотрудника.");
            else
                ViewUtils.Success($"Сотрудник добавлен. ID: {employee.Id}");
        }
        catch (ArgumentException ex)
        {
            ViewUtils.Error(ex.Message);
        }

        ViewUtils.Pause();
    }

    private void ShowEmployees()
    {
        ViewUtils.Title("Сотрудники компании");

        int companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.Error("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        var employees = _repository.GetEmployees(company).ToList();

        ViewUtils.Info($"Компания: {company.Name}");

        if (employees.Count == 0)
            ViewUtils.Info("Сотрудников нет.");
        else
            ViewUtils.Employees(employees, company.Name);

        ViewUtils.Pause();
    }

    private void UpdateEmployee()
    {
        ViewUtils.Title("Изменение сотрудника");

        int companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.Error("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        int employeeId = ConsoleInput.ReadInt("ID сотрудника: ");
        var employee = _repository.GetEmployee(employeeId, companyId);

        if (employee is null)
        {
            ViewUtils.Error("Сотрудник не найден.");
            ViewUtils.Pause();
            return;
        }

        string? name = ConsoleInput.ReadText("Новое имя: ");
        if (name is null)
        {
            ViewUtils.Error("Имя не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        try
        {
            var updated = _repository.UpdateEmployee(new Employee(name, employeeId, companyId), company);

            if (updated is null)
                ViewUtils.Error("Сотрудник не найден.");
            else
                ViewUtils.Success("Данные сотрудника обновлены.");
        }
        catch (ArgumentException ex)
        {
            ViewUtils.Error(ex.Message);
        }

        ViewUtils.Pause();
    }

    private void DeleteEmployee()
    {
        ViewUtils.Title("Удаление сотрудника");

        int companyId = ConsoleInput.ReadInt("ID компании: ");
        var company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.Error("Компания не найдена.");
            ViewUtils.Pause();
            return;
        }

        int employeeId = ConsoleInput.ReadInt("ID сотрудника: ");
        var employee = _repository.GetEmployee(employeeId, companyId);

        if (employee is null)
        {
            ViewUtils.Error("Сотрудник не найден.");
            ViewUtils.Pause();
            return;
        }

        ViewUtils.Employees(new[] { employee }, company.Name);

        if (!ConsoleInput.Confirm("Удалить сотрудника? (y/n): "))
        {
            ViewUtils.Info("Удаление отменено.");
            ViewUtils.Pause();
            return;
        }

        _repository.RemoveEmployee(employee, company);
        ViewUtils.Success("Сотрудник удалён.");
        ViewUtils.Pause();
    }

    private void ShowAllData()
    {
        ViewUtils.Title("Просмотр данных");

        var companies = _repository.GetCompanies().ToList();
        ViewUtils.Info($"Всего компаний: {companies.Count}");

        foreach (var company in companies)
        {
            ViewUtils.Separator();
            ViewUtils.Info($"[ID {company.Id}] {company.Name} — сотрудников: {company.Employees.Count}");

            if (company.Employees.Count == 0)
            {
                ViewUtils.Info("    (сотрудников нет)");
                continue;
            }

            foreach (var employee in company.Employees)
                ViewUtils.Info($"    [ID {employee.Id}] {employee.Name}");
        }

        ViewUtils.Pause();
    }

    private void ClearAllData()
    {
        ViewUtils.Title("Очистка всех данных");

        if (!ConsoleInput.Confirm("Удалить все компании и сотрудников? (y/n): "))
        {
            ViewUtils.Info("Очистка отменена.");
            ViewUtils.Pause();
            return;
        }

        _repository.Context.Companies.Clear();
        ViewUtils.Success("Все данные удалены.");
        ViewUtils.Pause();
    }
}
