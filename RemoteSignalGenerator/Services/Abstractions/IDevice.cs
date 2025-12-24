using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemoteSignalGenerator.Services.Abstractions
{
    public interface IDevice
    {
        Task ApplySineCHA(double freqHz, double ampVpp);
        Task SetFrequencyCHA(double freqHz);
        Task SetAmplitudeCHA(double ampVpp);
        Task OutputOnCHA(bool on);
        Task<double?> ReadFrequencyCHAAsync();
        Task<double?> ReadAmplitudeCHAAsync();
    }
}
