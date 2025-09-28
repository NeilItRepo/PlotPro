using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plot.Application.Services
{
    public interface IAppLogger
    {
        Task Info(string message);
        Task Warn(string message);
        Task Error(string message);
        Task Error(Exception ex, string? message = null);
    }

    public interface IAppLoggerFactory
    {
        IAppLogger Create(string name);
        IAppLogger Create<T>() => Create(typeof(T).FullName ?? typeof(T).Name);
    }
}
