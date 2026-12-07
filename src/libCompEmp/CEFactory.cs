// libCompEmp — библиотека бизнес-логики
// Автор: Arseniy Zelenin

namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repository;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ThrowIfDisposed();

        var companies = _repository.Context.Companies;
        int id = NextId(companies.Select(c => c.Id));

        var company = new Company(companyName, id);
        companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();

        var company = _repository.Context.Companies.FirstOrDefault(c => c.Id == companyId);
        if (company is null)
            return null;

        return CreateEmployee(employeeName, company);
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        ThrowIfDisposed();

        if (company is null)
            return null;

        int id = NextId(company.Employees.Select(e => e.Id));
        var employee = new Employee(employeeName, id, company);

        company.Employees.Add(employee);
        return employee;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private static int NextId(IEnumerable<int> usedIds)
    {
        var ids = usedIds.ToList();
        return ids.Count == 0 ? 1 : ids.Max() + 1;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));
    }
}
