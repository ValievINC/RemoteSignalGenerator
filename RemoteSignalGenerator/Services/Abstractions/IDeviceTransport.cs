using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemoteSignalGenerator.Services.Abstractions
{
    public interface IDeviceTransport
    {
        Task WriteAsync(string command);
        Task<string?> ReadAsync();
    }
}
