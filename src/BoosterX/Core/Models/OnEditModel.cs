using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;

namespace BoosterX.Core;

internal sealed class OnEditModel : ObservableViewModelBase
{
	internal TweakTypeDto _tweakTypeD;

	internal NameBModel _onEdit;

	public bool IsEnabled = true;

	public ObservableCollection<OnEditModel2> ValuesD2 = new ObservableCollection<OnEditModel2>();

	private RelayCommand _removeStepCommand;

	private ObservableCollection<string> _regTypesD;

	public bool OnEdit => _onEdit.OnEdit;

	public bool IsRegTweakD => TypeD == "REG";

	public ObservableCollection<OnEditModel2> ValuesD
	{
		get
		{
			if (ValuesD2.Count == 0 && _tweakTypeD.Values != null && _tweakTypeD.Values.Count() > 0)
			{
				foreach (ValueTypesDto value in _tweakTypeD.Values)
				{
					ValuesD2.Add(new OnEditModel2(value, this));
				}
			}
			return ValuesD2;
		}
		set
		{
			ValuesD2 = value;
			OnPropertyChanged("ValuesD");
		}
	}

	public string TweakTypeD
	{
		get
		{
			return _tweakTypeD.TweakType;
		}
		set
		{
			_tweakTypeD.TweakType = value;
			OnPropertyChanged("TweakTypeD");
		}
	}

	public string PathD
	{
		get
		{
			return _tweakTypeD.Path;
		}
		set
		{
			_tweakTypeD.Path = value;
			OnPropertyChanged("PathD");
		}
	}

	public string KeyD
	{
		get
		{
			return _tweakTypeD.Key;
		}
		set
		{
			_tweakTypeD.Key = value;
			OnPropertyChanged("KeyD");
		}
	}

	public RelayCommand RemoveStepCommand => _removeStepCommand ?? (_removeStepCommand = new RelayCommand(ExecuteRemoveStep));

	public string TypeD => _tweakTypeD.Name;

	public string RegTypeD
	{
		get
		{
			return _tweakTypeD.REG_DWORD;
		}
		set
		{
			_tweakTypeD.REG_DWORD = value;
			OnPropertyChanged("RegTypeD");
		}
	}

	public ObservableCollection<string> RegTypesD
	{
		get
		{
			if (_regTypesD == null)
			{
				_regTypesD = new ObservableCollection<string> { "REG_DWORD", "REG_SZ", "REG_BINARY", "REG_EXPAND_SZ", "REG_MULTI_SZ" };
			}
			return _regTypesD;
		}
	}

	public string HideTip
	{
		get
		{
			if (!(TypeD == "REG") && !(TypeD == "BCDEDIT"))
			{
				return "HIDE";
			}
			return "SHOW";
		}
	}

	internal OnEditModel(TweakTypeDto tweakTypeDto, NameBModel nameBModel)
	{
		_onEdit = nameBModel;
		_tweakTypeD = tweakTypeDto;
		ValuesD2.CollectionChanged += OnNotifyCollectionChanged;
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("ColChandes");
	}

	public bool Validate2()
	{
		return _tweakTypeD.CreateBoolean();
	}

	public bool Validate3()
	{
		return _tweakTypeD.CreateBoolean2();
	}

	public bool Validate4()
	{
		return _tweakTypeD.CreateBoolean3();
	}

	public bool Validate5()
	{
		return _tweakTypeD.CreateBoolean4();
	}

	private void ExecuteRemoveStep(object value)
	{
		_onEdit.RemoveEntry(this);
	}
}
