// libCompEmp — библиотека бизнес-логики
// Автор: Arseniy Zelenin

namespace libCompEmp;

public class Company
{
    public int Id { get; private set; }

    public string Name { get; set; }

    public List<Employee> Employees { get; set; }

    public Company(string name, int id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название компании не может быть пустым.", nameof(name));

        Name = name.Trim();
        Id = id;
        Employees = new List<Employee>();
    }
}
