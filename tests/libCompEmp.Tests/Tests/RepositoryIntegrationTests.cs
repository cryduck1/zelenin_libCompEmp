// Тесты библиотеки libCompEmp
// Автор: Arseniy Zelenin

using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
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
    public void FullScenario_CompaniesAndEmployeesWorkTogether()
    {
        var (context, repository, _) = NewEnvironment();

        var tech = repository.AddCompany("TechCorp");
        var studio = repository.AddCompany("SoftStudio");

        Assert.NotNull(tech);
        Assert.NotNull(studio);

        var ivan = repository.AddEmployee("Иван", tech);
        var maria = repository.AddEmployee("Мария", tech);
        var alex = repository.AddEmployee("Алекс", studio);

        Assert.NotNull(ivan);
        Assert.NotNull(maria);
        Assert.NotNull(alex);

        Assert.Equal(2, context.Companies.Count);
        Assert.Equal("TechCorp", repository.GetCompany(tech.Id)?.Name);
        Assert.Equal("SoftStudio", repository.GetCompany(studio.Id)?.Name);

        Assert.Same(ivan, repository.GetEmployee(ivan.Id, tech.Id));
        Assert.Same(alex, repository.GetEmployee(alex.Id, studio.Id));
        Assert.Equal(2, repository.GetEmployees(tech).Count());
        Assert.Single(repository.GetEmployees(studio));

        Assert.Contains(ivan, tech.Employees);
        Assert.Contains(maria, tech.Employees);
        Assert.DoesNotContain(alex, tech.Employees);
    }

    [Fact]
    public void RemoveCompany_RemovesItsEmployeesToo()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Временная компания");

        Assert.NotNull(company);
        var first = repository.AddEmployee("Первый", company);
        var second = repository.AddEmployee("Второй", company);

        Assert.NotNull(first);
        Assert.NotNull(second);

        repository.RemoveCompany(company);

        Assert.Null(repository.GetCompany(company.Id));
        Assert.Null(repository.GetEmployee(first.Id, company.Id));
        Assert.Null(first.Company);
        Assert.Null(second.Company);
    }
}
