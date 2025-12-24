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
    public class FrontPanelViewModel : ViewModelBase
    {
        public ChannelViewModel ChannelA { get; }
        public ChannelViewModel ChannelB { get; }

        private string _status = "Готово";
        public string Status
        {
            get => _status;
            set => Set(ref _status, value);
        }

        public ICommand NumericKeyCommand { get; }
        public ICommand EnterCommand { get; }

        private string _activeInput = "Frequency"; // либо "Amplitude"
        private string _inputBuffer = string.Empty;

        public FrontPanelViewModel(IDevice device)
        {
            ChannelA = new ChannelViewModel(device, true);
            ChannelB = new ChannelViewModel(device, false);

            NumericKeyCommand = new RelayCommand(p => OnNumericKey(p as string));
            EnterCommand = new RelayCommand(_ => OnEnter());
        }

        private void OnNumericKey(string? key)
        {
            if (string.IsNullOrEmpty(key)) return;

            if (key == "CLR")
            {
                _inputBuffer = string.Empty;
                Status = "Ввод очищен";
                return;
            }

            _inputBuffer += key;
            Status = $"Ввод: {_inputBuffer}";
        }

        private void OnEnter()
        {
            if (double.TryParse(_inputBuffer.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture, out var val))
            {
                if (_activeInput == "Frequency")
                    ChannelA.Frequency = val;
                else
                    ChannelA.Amplitude = val;

                Status = $"{_activeInput}: {val}";
            }
            else
            {
                Status = "Ошибка ввода";
            }

            _inputBuffer = string.Empty;
        }
    }
}
