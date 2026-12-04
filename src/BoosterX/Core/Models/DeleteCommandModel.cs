using System.Windows.Media.Imaging;
using BoosterX.Modules.AppFeatures.Modules.GameModeX;

namespace BoosterX.Core;

internal sealed class DeleteCommandModel : ObservableViewModelBase
{
	private ExeNameModel2 _name;

	private bool _isAdded;

	private BitmapSource _icon;

	private string _foundIn;

	public RelayCommand DeleteCommand { get; set; }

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

	public string Name => _name.GetText2();

	public RelayCommand AddCommand { get; set; }

	public string ExeName => _name.ExeName;

	public string ExeDir => _name.ExeDir;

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

	public DeleteCommandModel(string value)
	{
		_name = new ExeNameModel2(value);
		DeleteCommand = new RelayCommand(ExecuteDelete);
		RunAction2();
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

	private void ExecuteDelete(object value)
	{
		IsAddedModelHandler.ApplyDeleteCommandModel(this);
		IsAddedModelHandler.RunAction();
	}
}
