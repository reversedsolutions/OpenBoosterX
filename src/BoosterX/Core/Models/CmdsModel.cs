using System.Collections.ObjectModel;
using BoosterX.Modules.AppFeatures.Modules.Usefulcmds;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class CmdsModel : ObservableViewModelBase
{
	private ObservableCollection<UsefulcmdsViewModel> _cmds;

	public ObservableCollection<UsefulcmdsViewModel> Cmds
	{
		get
		{
			return _cmds;
		}
		set
		{
			_cmds = value;
			OnPropertyChanged("Cmds");
		}
	}

	public CmdsModel()
	{
		SetCmds();
	}

	private void SetCmds()
	{
		Cmds = new ObservableCollection<UsefulcmdsViewModel>
		{
			new UsefulcmdsViewModel
			{
				Name = "BIOSReload",
				Cmd = "shutdown /r /fw",
				Icon = MaterialIconKind.Abacus
			},
			new UsefulcmdsViewModel
			{
				Name = "ShutdownPC",
				Cmd = "shutdown -r -t CUSTOMTIME",
				Icon = MaterialIconKind.Abacus
			}
		};
	}
}
