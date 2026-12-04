using BoosterX.Modules.AppFeatures.Modules.Cs2;
using Material.Icons;

namespace BoosterX.Core;

public sealed class NameModel23 : ObservableViewModelBase
{
	private ProfileVMService _profileVMService;

	public bool IsChecked2 = true;

	private MaterialIconKind _materialIconKind;

	public string _Name { get; set; }

	public string Name
	{
		get
		{
			return LocalizationService.GetString(_Name);
		}
		set
		{
			_Name = value;
			OnPropertyChanged("Name");
		}
	}

	public string Description => LocalizationService.GetString(_Name + "Desc");

	public string _Param { get; set; }

	public string Param
	{
		get
		{
			return _Param;
		}
		set
		{
			_Param = value;
			SetIsChecked();
			OnPropertyChanged("Param");
		}
	}

	public bool _IsChecked { get; set; }

	public bool IsChecked
	{
		get
		{
			return _IsChecked;
		}
		set
		{
			_IsChecked = value;
			OnPropertyChanged("IsChecked");
			if (IsChecked2)
			{
				IsChecked2 = false;
			}
			else if (value)
			{
				RunAction2();
			}
			else
			{
				RunAction3();
			}
		}
	}

	public MaterialIconKind Icon
	{
		get
		{
			return GetMaterialIconKind();
		}
		set
		{
			SetMaterialIconKind(value);
			OnPropertyChanged("Icon");
		}
	}

	public NameModel23(ProfileVMService profileVMService)
	{
		_profileVMService = profileVMService;
	}

	public void RunAction2()
	{
		if (_profileVMService.CSGOLaunchOptions == string.Empty)
		{
			_profileVMService.CSGOLaunchOptions += Param;
			return;
		}
		ProfileVMService profileVMService = _profileVMService;
		profileVMService.CSGOLaunchOptions = profileVMService.CSGOLaunchOptions + " " + Param;
	}

	public void RunAction3()
	{
		_profileVMService.CSGOLaunchOptions = _profileVMService.CSGOLaunchOptions.Replace(Param, string.Empty);
		if (_profileVMService.CSGOLaunchOptions.StartsWith(" "))
		{
			_profileVMService.CSGOLaunchOptions.Substring(1);
		}
	}

	public void SetIsChecked()
	{
		IsChecked = _profileVMService.CSGOLaunchOptions.Contains(Param);
	}

	private MaterialIconKind GetMaterialIconKind()
	{
		return _materialIconKind;
	}

	private void SetMaterialIconKind(MaterialIconKind materialIconKind)
	{
		_materialIconKind = materialIconKind;
	}
}
