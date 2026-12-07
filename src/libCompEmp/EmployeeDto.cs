// libCompEmp — библиотека бизнес-логики
// Автор: Arseniy Zelenin

namespace libCompEmp;

public class EmployeeDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int CompanyId { get; set; }
}
