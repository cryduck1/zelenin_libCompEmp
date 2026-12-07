// libCompEmp — библиотека бизнес-логики
// Автор: Arseniy Zelenin

using System.Collections.ObjectModel;

namespace libCompEmp;

public class ApplicationContext : IDisposable
{
    public ObservableCollection<Company> Companies { get; } = new();

    private bool _disposed;

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
