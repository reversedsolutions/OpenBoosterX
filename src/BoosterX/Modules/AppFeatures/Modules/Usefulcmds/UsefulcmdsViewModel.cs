using BoosterX.Core;
using Material.Icons;

namespace BoosterX.Modules.AppFeatures.Modules.Usefulcmds;

internal sealed class UsefulcmdsViewModel : ObservableViewModelBase
{
	private string _name;

	private string _description;

	private MaterialIconKind _icon;

	private RelayCommand _runCommand;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = LocalizationService.GetString(value);
			OnPropertyChanged("Name");
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = LocalizationService.GetString(value + "Desc");
			OnPropertyChanged("Description");
		}
	}

	public MaterialIconKind Icon
	{
		get
		{
			return _icon;
		}
		set
		{
			_icon = value;
			OnPropertyChanged("Icon");
		}
	}

	public bool ShowDescription { get; set; }

	public string Cmd { get; set; }

	public string CmdAdd { get; set; }

	public RelayCommand RunCommand => _runCommand ?? (_runCommand = new RelayCommand(delegate
	{
	}));
}
