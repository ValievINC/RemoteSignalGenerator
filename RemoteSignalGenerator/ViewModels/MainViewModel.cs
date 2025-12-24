using RemoteSignalGenerator.Services.Abstractions;
using RemoteSignalGenerator.ViewModels.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemoteSignalGenerator.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public FrontPanelViewModel FrontPanel { get; }

        public MainViewModel(IDevice device)
        {
            FrontPanel = new FrontPanelViewModel(device);
        }
    }
}
