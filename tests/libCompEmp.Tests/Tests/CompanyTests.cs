// Тесты библиотеки libCompEmp
// Автор: Arseniy Zelenin

using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class CompanyTests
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
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);

        var company = repository.AddCompany("Ромашка");

        Assert.Null(company);
        Assert.Empty(context.Companies);
    }

    [Fact]
    public void AddCompany_WithFactory_ReturnsCompanyWithIdOne()
    {
        var (context, repository, _) = NewEnvironment();

        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Equal("Ромашка", company.Name);
        Assert.Contains(company, context.Companies);
    }

    [Fact]
    public void AddCompany_Multiple_IdsAreSequential()
    {
        var (_, repository, _) = NewEnvironment();

        var first = repository.AddCompany("Первая");
        var second = repository.AddCompany("Вторая");
        var third = repository.AddCompany("Третья");

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.NotNull(third);
        Assert.Equal(new[] { 1, 2, 3 }, new[] { first.Id, second.Id, third.Id });
    }

    [Fact]
    public void AddCompanies_ReplacesCollection()
    {
        var (context, repository, _) = NewEnvironment();
        repository.AddCompany("Старая");

        var first = new Company("Первая", 1);
        var second = new Company("Вторая", 2);

        int loaded = repository.AddCompanies(new List<Company> { first, second });

        Assert.Equal(2, loaded);
        Assert.Equal(2, context.Companies.Count);
        Assert.DoesNotContain(context.Companies, c => c.Name == "Старая");
        Assert.Contains(first, context.Companies);
        Assert.Contains(second, context.Companies);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        var (_, repository, _) = NewEnvironment();
        repository.AddCompany("Первая");
        repository.AddCompany("Вторая");

        var companies = repository.GetCompanies().ToList();

        Assert.Equal(2, companies.Count);
        Assert.Contains(companies, c => c.Name == "Первая");
        Assert.Contains(companies, c => c.Name == "Вторая");
    }

    [Fact]
    public void GetCompany_ById_ReturnsCompany()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        var found = repository.GetCompany(company.Id);

        Assert.Same(company, found);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void GetCompany_InvalidId_ReturnsNull(int id)
    {
        var (_, repository, _) = NewEnvironment();
        repository.AddCompany("Ромашка");

        var found = repository.GetCompany(id);

        Assert.Null(found);
    }

    [Fact]
    public void UpdateCompany_ChangesName()
    {
        var (_, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Старое имя");

        Assert.NotNull(company);
        var updated = repository.UpdateCompany(new Company("Новое имя", company.Id));

        Assert.NotNull(updated);
        Assert.Equal("Новое имя", updated.Name);
        Assert.Equal(company.Id, updated.Id);
    }

    [Fact]
    public void UpdateCompany_NotFound_ReturnsNull()
    {
        var (_, repository, _) = NewEnvironment();
        repository.AddCompany("Ромашка");

        var updated = repository.UpdateCompany(new Company("Новое имя", 42));

        Assert.Null(updated);
    }

    [Fact]
    public void RemoveCompany_RemovesAndDetachesEmployees()
    {
        var (context, repository, _) = NewEnvironment();
        var company = repository.AddCompany("Ромашка");

        Assert.NotNull(company);
        var first = repository.AddEmployee("Иван", company);
        var second = repository.AddEmployee("Пётр", company);

        Assert.NotNull(first);
        Assert.NotNull(second);

        repository.RemoveCompany(company);

        Assert.Empty(context.Companies);
        Assert.Empty(company.Employees);
        Assert.Null(first.Company);
        Assert.Null(second.Company);
        Assert.Null(repository.GetCompany(company.Id));
    }

    [Fact]
    public void CreateCompany_AfterDispose_Throws()
    {
        var (_, _, factory) = NewEnvironment();
        factory.Dispose();

        Assert.Throws<ObjectDisposedException>(() => factory.CreateCompany("Ромашка"));
    }
}
