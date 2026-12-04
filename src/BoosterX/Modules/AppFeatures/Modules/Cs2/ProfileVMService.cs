using System;
using System.Collections.Generic;
using System.IO;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.GameFinder;
using Material.Icons;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2;

public sealed class ProfileVMService : ObservableViewModelBase
{
	private string _name;

	private string _iD;

	private FilePathModel _autoexec;

	private List<DescriptionModel5> _groupCommands;

	private List<string> _list = new List<string> { "Software", "Valve", "Steam", "apps", "730" };

	private VPropertyManager _vPropertyManager;

	private List<NameModel23> _cSGOLaunchOptionsVMs;

	public string FullName => Name + " [ID:" + ID + "]";

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	public string ID
	{
		get
		{
			return _iD;
		}
		set
		{
			_iD = value;
			OnPropertyChanged("ID");
		}
	}

	public FilePathModel Autoexec
	{
		get
		{
			if (_autoexec != null)
			{
				return _autoexec;
			}
			_autoexec = new FilePathModel(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() + "\\game\\csgo\\cfg\\autoexec.cfg");
			return _autoexec;
		}
	}

	public List<DescriptionModel5> GroupCommands
	{
		get
		{
			if (_groupCommands != null)
			{
				return _groupCommands;
			}
			_groupCommands = ResolveDescriptionModel5(Autoexec);
			return _groupCommands;
		}
	}

	public string CSGOLaunchOptions
	{
		get
		{
			return GetText().Replace("  ", " ");
		}
		set
		{
			RunActionString(value);
			OnPropertyChanged("CSGOLaunchOptions");
		}
	}

	public List<NameModel23> CSGOLaunchOptionsVMs
	{
		get
		{
			if (_cSGOLaunchOptionsVMs != null)
			{
				return _cSGOLaunchOptionsVMs;
			}
			_cSGOLaunchOptionsVMs = ResolveNameModel23(this);
			return _cSGOLaunchOptionsVMs;
		}
	}

	public ProfileVMService(KeyValuePair<string, string> keyValuePair)
	{
		Name = keyValuePair.Key;
		ID = keyValuePair.Value;
	}

	private string GetText()
	{
		if (_vPropertyManager == null)
		{
			_vPropertyManager = new VPropertyManager(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText3() + "\\userdata\\" + ID + "\\config\\localconfig.vdf").ReadFile();
		}
		FileStream fileStream = new FileStream(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText3() + "\\userdata\\" + ID + "\\config\\localconfig.vdf", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		try
		{
			StreamReader streamReader = new StreamReader(fileStream);
			try
			{
				if (streamReader.ReadToEnd().Contains("\"steam\""))
				{
					_list[2] = "steam";
				}
			}
			finally
			{
				((IDisposable)streamReader).Dispose();
			}
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
		try
		{
			if (_vPropertyManager.FormatText(_list, "LaunchOptions") == null)
			{
				try
				{
					_vPropertyManager.ResolveVPropertyManager(_list, "LaunchOptions", string.Empty).WriteFile();
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("Failed to set empty LaunchOptions in VDF", exception);
					return string.Empty;
				}
			}
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[ProfileVM] Failed to get CS2 launch options from VDF file", exception2);
		}
		return _vPropertyManager.FormatText(_list, "LaunchOptions").TrimEnd(' ').TrimStart(' ');
	}

	private void RunActionString(string value)
	{
		try
		{
			_vPropertyManager.ResolveVPropertyManager(_list, "LaunchOptions", value).WriteFile();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProfileVM] Failed to set CS2 launch options in VDF file", exception);
		}
	}

	public List<NameModel23> ResolveNameModel23(ProfileVMService profileVMService)
	{
		return new List<NameModel23>
		{
			new NameModel23(profileVMService)
			{
				Name = "startupscreen",
				Icon = MaterialIconKind.PanoramaVariant,
				Param = "-novid"
			},
			new NameModel23(profileVMService)
			{
				Name = "limitparticles",
				Icon = MaterialIconKind.DotsHexagon,
				Param = "-particles 512"
			},
			new NameModel23(profileVMService)
			{
				Name = "joysticksupport",
				Icon = MaterialIconKind.GamepadVariant,
				Param = "-nojoy"
			},
			new NameModel23(profileVMService)
			{
				Name = "englishlang",
				Icon = MaterialIconKind.AbTesting,
				Param = "-language english"
			},
			new NameModel23(profileVMService)
			{
				Name = "openconsole",
				Icon = MaterialIconKind.Console,
				Param = "-console"
			},
			new NameModel23(profileVMService)
			{
				Name = "3partysoftware",
				Icon = MaterialIconKind.Overscan,
				Param = "-allow_third_party_software"
			}
		};
	}

	public List<DescriptionModel5> ResolveDescriptionModel5(FilePathModel filePathModel)
	{
		return new List<DescriptionModel5>
		{
			new DescriptionModel5(filePathModel)
			{
				Name = "SPUNJBinds",
				Icon = MaterialIconKind.WeatherFog,
				CVars = new List<NameModel7>
				{
					new NameModel7("bind d \"+right;\""),
					new NameModel7("bind a \"+left;\""),
					new NameModel7("bind w \"+forward;\""),
					new NameModel7("bind s \"+back;\""),
					new NameModel7("bind ctrl \"+duck;\""),
					new NameModel7("bind shift \"+sprint;\"")
				}
			}
		};
	}
}
