// Тесты библиотеки libCompEmp
// Автор: Arseniy Zelenin

using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class EmployeeTests
{
    private static (ApplicationContext Context, Repository Repository, CEFactory Factory) NewEnvironment()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);
        return (context, repository, factory);
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);

        var company = new Company("Ромашка", 1);
        context.Companies.Add(company);

        var employee = repository.AddEmployee("Иван", company);

        Assert.Null(employee);
    }

    [Fact]
    public void AddEmployee_WithCompany_LinksEmployee()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        var employee = repository.AddEmployee("Иван", company);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_LinksEmployee()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        var employee = repository.AddEmployee("Мария", company.Id);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    [Fact]
    public void AddEmployee_CompanyNotFound_ReturnsNull()
    {
        var (_, repository, _) = NewEnvironment();
        repository.AddCompany("Ромашка");

        var employee = repository.AddEmployee("Иван", 99);

        Assert.Null(employee);
    }

    [Fact]
    public void AddEmployee_Multiple_IdsAreSequential()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        var first = repository.AddEmployee("Иван", company);
        var second = repository.AddEmployee("Пётр", company);

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
    }

    [Fact]
    public void AddEmployees_ReplacesCompanyEmployees()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        repository.AddEmployee("Старый", company);

        var first = new Employee("Первый", 1, company.Id);
        var second = new Employee("Второй", 2, company.Id);

        int loaded = repository.AddEmployees(new List<Employee> { first, second }, company);

        Assert.Equal(2, loaded);
        Assert.Equal(2, company.Employees.Count);
        Assert.Contains(first, company.Employees);
        Assert.Contains(second, company.Employees);
        Assert.Same(company, first.Company);
        Assert.Equal(company.Id, first.CompanyId);
    }

    [Fact]
    public void GetEmployees_ReturnsCompanyEmployees()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        repository.AddEmployee("Иван", company);
        repository.AddEmployee("Пётр", company);

        var employees = repository.GetEmployees(company).ToList();

        Assert.Equal(2, employees.Count);
    }

    [Fact]
    public void GetEmployee_ById_ReturnsEmployee()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        var employee = repository.AddEmployee("Иван", company);

        Assert.NotNull(employee);
        var found = repository.GetEmployee(employee.Id, company.Id);

        Assert.Same(employee, found);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_InvalidIds_ReturnsNull(int employeeId, int companyId)
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        repository.AddEmployee("Иван", company);

        var found = repository.GetEmployee(employeeId, companyId);

        Assert.Null(found);
    }

    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        var employee = repository.AddEmployee("Иван", company);

        Assert.NotNull(employee);
        var updated = repository.UpdateEmployee(new Employee("Пётр", employee.Id, company.Id), company);

        Assert.NotNull(updated);
        Assert.Equal("Пётр", updated.Name);
        Assert.Equal(employee.Id, updated.Id);
    }

    [Fact]
    public void UpdateEmployee_NotFound_ReturnsNull()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        var updated = repository.UpdateEmployee(new Employee("Пётр", 99, company.Id), company);

        Assert.Null(updated);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCompany()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        var employee = repository.AddEmployee("Иван", company);

        Assert.NotNull(employee);
        repository.RemoveEmployee(employee, company);

        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
        Assert.Null(repository.GetEmployee(employee.Id, company.Id));
    }

    [Fact]
    public void RemoveEmployee_NotFound_DoesNotThrow()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        repository.AddEmployee("Иван", company);
        var stranger = new Employee("Чужой", 99, company.Id);

        var exception = Record.Exception(() => repository.RemoveEmployee(stranger, company));

        Assert.Null(exception);
        Assert.Single(company.Employees);
    }
}
