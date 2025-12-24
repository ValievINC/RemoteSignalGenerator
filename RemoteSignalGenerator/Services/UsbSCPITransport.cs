using RemoteSignalGenerator.Services.Abstractions;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemoteSignalGenerator.Services
{
    public class UsbSCPITransport : IDeviceTransport
    {
        private readonly SerialPort _port;

        public UsbSCPITransport(string portName)
        {
            _port = new SerialPort(portName)
            {
                BaudRate = 115200,
                DataBits = 8,
                Parity = Parity.None,
                StopBits = StopBits.One,
                Handshake = Handshake.None,
                Encoding = Encoding.ASCII,
                NewLine = "\n"
            };
            _port.Open();
        }

        public Task WriteAsync(string command)
        {
            if (!_port.IsOpen)
                _port.Open();

            _port.WriteLine(command);
            return Task.CompletedTask;
        }

        public Task<string?> ReadAsync()
        {
            if (!_port.IsOpen)
                _port.Open();

            try
            {
                var line = _port.ReadLine();
                return Task.FromResult<string?>(line);
            }
            catch
            {
                return Task.FromResult<string?>(null);
            }
        }
    }
}
