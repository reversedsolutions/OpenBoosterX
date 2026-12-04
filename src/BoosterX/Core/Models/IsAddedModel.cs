using System.Windows.Media.Imaging;
using BoosterX.Modules.AppFeatures.Modules.GameModeX;

namespace BoosterX.Core;

public sealed class IsAddedModel : ObservableViewModelBase
{
	private bool _isAdded;

	private string _name;

	private string _exeName;

	private string _exeDir;

	private BitmapSource _icon;

	private string _text;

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
			RunAction2();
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
			return GetText();
		}
		set
		{
			SetText(value);
			OnPropertyChanged("FoundIn");
		}
	}

	public IsAddedModel()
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
	}

	private string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	private void ExecuteAdd(object value)
	{
		IsAddedModelHandler.ApplyIsAddedModel(this);
		IsAdded = true;
	}
}
