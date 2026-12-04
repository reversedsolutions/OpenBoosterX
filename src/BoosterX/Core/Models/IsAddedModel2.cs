using System.Windows.Media.Imaging;
using BoosterX.Modules.AppFeatures.Modules.GameModeX;

namespace BoosterX.Core;

public sealed class IsAddedModel2 : ObservableViewModelBase
{
	private bool _isAdded;

	private string _name;

	private string _exeName;

	private string _exeDir;

	private BitmapSource _icon;

	private string _foundIn;

	public bool IsAdded
	{
		get
		{
			return _isAdded;
		}
		set
		{
			_isAdded = value;
			SetFoundIn();
			OnPropertyChanged("IsAdded");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			RunAction2();
			OnPropertyChanged("Name");
		}
	}

	public RelayCommand AddCommand { get; set; }

	public string ExeName
	{
		get
		{
			return _exeName;
		}
		set
		{
			_exeName = value;
			OnPropertyChanged("ExeName");
		}
	}

	public string ExeDir
	{
		get
		{
			return _exeDir;
		}
		set
		{
			_exeDir = value;
			OnPropertyChanged("ExeDir");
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

	public string FoundIn
	{
		get
		{
			return _foundIn;
		}
		set
		{
			_foundIn = value;
			OnPropertyChanged("FoundIn");
		}
	}

	public IsAddedModel2()
	{
		AddCommand = new RelayCommand(ExecuteAdd);
	}

	private void SetFoundIn()
	{
		if (IsAdded)
		{
			IsAddedModelHandler.RunAction();
			FoundIn = LocalizationService.GetString("added");
		}
	}

	public async void RunAction2()
	{
		Icon = await FileUtilsService.UpdateUiAsync(ExeDir);
		string text = await HttpService3.WriteFileAsync(Name);
		if (text != null)
		{
			Icon = FileUtilsService.UpdateUi(text);
		}
	}

	private void ExecuteAdd(object value)
	{
		IsAddedModelHandler.ApplyIsAddedModel2(this);
		IsAdded = true;
	}
}
