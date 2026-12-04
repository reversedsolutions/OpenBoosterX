using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class KeysModel3 : ObservableViewModelBase
{
	private GMXAddGameVMsModel _gMXAddGameVMsModel;

	public bool IsEnabled;

	private string _name = LocalizationService.GetString("KeyPair");

	private string _text = string.Empty;

	private string _keys = LocalizationService.GetString("Click2Keys");

	private RelayCommand _editCmd;

	private RelayCommand _deleteCmd;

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

	public string Keys
	{
		get
		{
			return _keys;
		}
		set
		{
			_keys = value;
			AddEntry();
			OnPropertyChanged("Keys");
		}
	}

	public RelayCommand EditCmd => _editCmd ?? (_editCmd = new RelayCommand(ExecuteEditCmd));

	public RelayCommand DeleteCmd => _deleteCmd ?? (_deleteCmd = new RelayCommand(ExecuteDeleteCmd));

	public KeysModel3(GMXAddGameVMsModel gMXAddGameVMsModel)
	{
		_gMXAddGameVMsModel = gMXAddGameVMsModel;
	}

	private void AddEntry()
	{
		if (!IsEnabled || _keys == LocalizationService.GetString("Only2Keys") || (IsEnabled && _keys.Split('+').Any((string value3) => value3.IsNullOrEmptyOrLiteralNull())))
		{
			return;
		}
		if (AppSettings.GameModeX.GetText().IsNullOrEmptyOrLiteralNull())
		{
			AppSettings.GameModeX.RunAction(_keys);
			IsEnabled = false;
			return;
		}
		if (!AppSettings.GameModeX.GetText().Contains(_keys))
		{
			List<string> list = AppSettings.GameModeX.GetText().Split(';').ToList();
			if (_text != LocalizationService.GetString("Click2Keys") && _text.Split('+').Count() == 2 && AppSettings.GameModeX.GetText().Contains(_text))
			{
				list.Remove(_text);
			}
			list.Add(Keys);
			AppSettings.GameModeX.RunAction(string.Join(";", list));
		}
		_gMXAddGameVMsModel.ResetState();
		IsEnabled = false;
	}

	private void ExecuteEditCmd(object value)
	{
		_text = Keys;
		Keys = LocalizationService.GetString("Click2Keys");
		IsEnabled = true;
		_gMXAddGameVMsModel.GameModeX._keysModel3 = this;
		_gMXAddGameVMsModel.GameModeX.IsEnabled = true;
		_gMXAddGameVMsModel.GameModeX.Count = 2;
	}

	private void ExecuteDeleteCmd(object value)
	{
		_gMXAddGameVMsModel.RemoveEntry(this);
	}
}
