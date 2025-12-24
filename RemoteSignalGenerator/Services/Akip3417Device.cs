using RemoteSignalGenerator.Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemoteSignalGenerator.Services
{
    public class Akip3417Device : IDevice
    {
        private readonly IDeviceTransport _transport;
        private readonly CultureInfo _ci = CultureInfo.InvariantCulture;

        public Akip3417Device(IDeviceTransport transport)
        {
            _transport = transport;
        }

        private async Task<string?> QueryAsync(string cmd)
        {
            await _transport.WriteAsync(cmd + "?");
            return await _transport.ReadAsync();
        }

        private Task SendAsync(string cmd) => _transport.WriteAsync(cmd);

        public Task ApplySineCHA(double freqHz, double ampVpp) =>
            SendAsync($"APPL:CHA:SIN {freqHz.ToString("G", _ci)},{ampVpp.ToString("G", _ci)}");

        public Task SetFrequencyCHA(double freqHz) =>
            SendAsync($"FREQ:CHA {freqHz.ToString("G", _ci)}");

        public Task SetAmplitudeCHA(double ampVpp) =>
            SendAsync($"VOLT:CHA {ampVpp.ToString("G", _ci)}");

        public Task OutputOnCHA(bool on) =>
            SendAsync($"OUTP:CHA {(on ? "ON" : "OFF")}");

        public async Task<double?> ReadFrequencyCHAAsync()
        {
            var s = await QueryAsync("FREQ:CHA");
            if (double.TryParse(s, NumberStyles.Float, _ci, out var v))
                return v;
            return null;
        }

        public async Task<double?> ReadAmplitudeCHAAsync()
        {
            var s = await QueryAsync("VOLT:CHA");
            if (double.TryParse(s, NumberStyles.Float, _ci, out var v))
                return v;
            return null;
        }
    }
}
