using RemoteSignalGenerator.Entities;
using RemoteSignalGenerator.Services;
using RemoteSignalGenerator.Services.Abstractions;
using RemoteSignalGenerator.ViewModels.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RemoteSignalGenerator.ViewModels
{
    public class ChannelViewModel : ViewModelBase
    {
        private readonly IDevice _device;
        private readonly bool _isChannelA;

        private double _frequency = 1_000_000;
        private double _amplitude = 1.0;
        private bool _outputOn;
        private WaveformType _waveform = WaveformType.Sine;

        public double Frequency
        {
            get => _frequency;
            set => Set(ref _frequency, value);
        }

        public double Amplitude
        {
            get => _amplitude;
            set => Set(ref _amplitude, value);
        }

        public bool OutputOn
        {
            get => _outputOn;
            set => Set(ref _outputOn, value);
        }

        public WaveformType Waveform
        {
            get => _waveform;
            set => Set(ref _waveform, value);
        }

        public ICommand ApplyCommand { get; }
        public ICommand ToggleOutputCommand { get; }

        public ChannelViewModel(IDevice device, bool isChannelA)
        {
            _device = device;
            _isChannelA = isChannelA;

            ApplyCommand = new RelayCommand(async _ => await ApplyAsync());
            ToggleOutputCommand = new RelayCommand(async _ => await ToggleOutputAsync());
        }

        private async Task ApplyAsync()
        {
            if (_isChannelA)
            {
                // Пока только Sine — как на картинке (часто основное)
                await _device.ApplySineCHA(Frequency, Amplitude);
                if (OutputOn)
                    await _device.OutputOnCHA(true);
            }
            else
            {
                // TODO: реализовать CHB по аналогии
            }
        }

        private async Task ToggleOutputAsync()
        {
            OutputOn = !OutputOn;
            if (_isChannelA)
                await _device.OutputOnCHA(OutputOn);
            else
            {
                // TODO: CHB
            }
        }
    }
}
