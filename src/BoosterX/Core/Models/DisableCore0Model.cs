using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.GameModeX;

namespace BoosterX.Core;

internal sealed class DisableCore0Model : ObservableViewModelBase
{
	private BoosterX.Modules.AppFeatures.Modules.GameModeX.ExeNameModel _name;

	public List<CoreModel3> List = new List<CoreModel3>();

	private bool _disableCore0;

	private bool _disableHyperThreading;

	private bool _onlyPCores;

	private bool _isChecked;

	private BitmapSource _icon;

	public bool DisableCore0
	{
		get
		{
			return _disableCore0;
		}
		set
		{
			_disableCore0 = value;
			List.FindAll((CoreModel3 coreModel316) => coreModel316.Core == 0).ForEach(delegate(CoreModel3 coreModel321)
			{
				coreModel321.IsChosen = !value;
			});
			OnPropertyChanged("DisableCore0");
		}
	}

	public bool DisableHyperThreading
	{
		get
		{
			return _disableHyperThreading;
		}
		set
		{
			_disableHyperThreading = value;
			List.FindAll((CoreModel3 coreModel317) => !coreModel317.IsECore && coreModel317.Thread % 2 == 1).ForEach(delegate(CoreModel3 coreModel32)
			{
				coreModel32.IsChosen = !value;
			});
			OnPropertyChanged("DisableHyperThreading");
		}
	}

	public bool OnlyPCores
	{
		get
		{
			return _onlyPCores;
		}
		set
		{
			_onlyPCores = value;
			List.FindAll((CoreModel3 coreModel318) => coreModel318.IsECore).ForEach(delegate(CoreModel3 coreModel323)
			{
				coreModel323.IsChosen = !value;
			});
			OnPropertyChanged("OnlyPCores");
		}
	}

	public bool IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			_isChecked = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public string Name => _name.GetText2();

	public string FoundIn
	{
		get
		{
			return _name.FoundIn;
		}
		set
		{
			_name.FoundIn = value;
			OnPropertyChanged("FoundIn");
		}
	}

	public string ExeName
	{
		get
		{
			return _name.ExeName;
		}
		set
		{
			_name.ExeName = value;
			OnPropertyChanged("ExeName");
		}
	}

	public string GamePath
	{
		get
		{
			return _name.GetText3();
		}
		set
		{
			_name.RunAction(value);
			OnPropertyChanged("GamePath");
		}
	}

	public string LaunchDelay
	{
		get
		{
			return _name.LaunchDelay;
		}
		set
		{
			_name.LaunchDelay = value;
			OnPropertyChanged("LaunchDelay");
		}
	}

	public BitmapSource Icon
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

	public string Affinity
	{
		get
		{
			return _name.Affinity;
		}
		set
		{
			_name.Affinity = value;
			OnPropertyChanged("Affinity");
		}
	}

	public bool? DisableDWM
	{
		get
		{
			return _name.DisableDWM;
		}
		set
		{
			if (!UseGlobalProfile.GetValueOrDefault())
			{
				if (value.GetValueOrDefault())
				{
					DisableExplorer = true;
				}
				_name.DisableDWM = value;
				OnPropertyChanged("DisableDWM");
			}
		}
	}

	public bool? ThreadCompatibility
	{
		get
		{
			return _name.ThreadCompatibility;
		}
		set
		{
			if (value.Value)
			{
				DisableHyperThreading = false;
				DisableCore0 = false;
				List.ForEach(delegate(CoreModel3 coreModel319)
				{
					coreModel319.IsChosen = true;
				});
				OnlyPCores = true;
			}
			_name.ThreadCompatibility = value;
			OnPropertyChanged("ThreadCompatibility");
		}
	}

	public bool? DisableExplorer
	{
		get
		{
			return _name.DisableExplorer;
		}
		set
		{
			if (!UseGlobalProfile.GetValueOrDefault())
			{
				_name.DisableExplorer = value;
				OnPropertyChanged("DisableExplorer");
			}
		}
	}

	public bool? UseGlobalProfile
	{
		get
		{
			return _name.UseGlobalProfile;
		}
		set
		{
			if (value.GetValueOrDefault())
			{
				DisableExplorer = null;
				DisableDWM = null;
			}
			_name.UseGlobalProfile = value;
			if (value == false && (!DisableExplorer.HasValue || !DisableDWM.HasValue))
			{
				DisableExplorer = true;
				DisableDWM = false;
			}
			OnPropertyChanged("DisableExplorer");
			OnPropertyChanged("DisableDWM");
			OnPropertyChanged("UseGlobalProfile");
		}
	}

	public DisableCore0Model(string value)
	{
		_name = new BoosterX.Modules.AppFeatures.Modules.GameModeX.ExeNameModel(value);
		RunAction3();
		ResetState();
	}

	private void ResetState()
	{
		List.Clear();
		bool flag = false;
		List<string> source = new List<string>();
		if (Affinity != null && Affinity != string.Empty)
		{
			source = Affinity.Split(',').ToList();
		}
		else
		{
			flag = true;
		}
		foreach (CoreModel4 coreModel4 in BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List)
		{
			List.Add(new CoreModel3
			{
				Core = coreModel4.Core,
				IsChosen = (flag || source.Any((string value4) => value4 == coreModel4.Thread.ToString())),
				Thread = coreModel4.Thread,
				IsECore = coreModel4.IsECore,
				ShowCoreType = !string.IsNullOrWhiteSpace(coreModel4.TopologyLabel),
				TopologyLabel = coreModel4.TopologyLabel,
				IsCcdTopology = coreModel4.GetNullable().HasValue
			});
		}
		RunAction2();
		List.ForEach(ApplyCoreModel3);
	}

	private void RunAction2()
	{
		DisableHyperThreading = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled && List.FindAll((CoreModel3 coreModel39) => !coreModel39.IsECore && coreModel39.Thread % 2 == 1).All((CoreModel3 coreModel310) => !coreModel310.IsChosen);
		DisableCore0 = List.FindAll((CoreModel3 coreModel311) => coreModel311.Core == 0).All((CoreModel3 coreModel312) => !coreModel312.IsChosen);
		OnlyPCores = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.Count4 != 0 && List.FindAll((CoreModel3 coreModel313) => coreModel313.IsECore).All((CoreModel3 coreModel314) => !coreModel314.IsChosen);
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		List<string> list = new List<string>();
		List.FindAll((CoreModel3 coreModel315) => coreModel315.IsChosen).ForEach(delegate(CoreModel3 coreModel36)
		{
			list.Add(coreModel36.Thread.ToString());
		});
		Affinity = string.Join(",", list);
	}

	public void RunAction3()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		string text = await HttpService3.WriteFileAsync(Name.EndsWith(".exe") ? Name.Replace(".exe", string.Empty) : Name);
		if (text != null && !(text == string.Empty))
		{
			Icon = FileUtilsService.UpdateUi(text);
		}
		else
		{
			Icon = await FileUtilsService.UpdateUiAsync(GamePath);
		}
	}

	private void ApplyCoreModel3(CoreModel3 coreModel3)
	{
		coreModel3.PropertyChanged += OnPropertyChanged;
	}
}
