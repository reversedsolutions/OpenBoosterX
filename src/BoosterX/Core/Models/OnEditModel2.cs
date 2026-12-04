using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class OnEditModel2 : ObservableViewModelBase
{
	internal ValueTypesDto _valueTypesD;

	internal OnEditModel _onEdit;

	public bool OnEdit
	{
		get
		{
			if (!_onEdit.OnEdit)
			{
				return false;
			}
			return _onEdit.OnEdit;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			if (!(_onEdit.TypeD == "DEVICE"))
			{
				return _onEdit.TypeD == "TASK";
			}
			return true;
		}
	}

	public List<string> ValueTypesD => _valueTypesD.ValueTypes;

	public string ValueD
	{
		get
		{
			return _valueTypesD.Value;
		}
		set
		{
			if (_onEdit.OnEdit)
			{
				_valueTypesD.Value = value;
				OnPropertyChanged("ValueD");
			}
		}
	}

	public string ValueHandlerD => _valueTypesD.Name;

	public bool ContainsOpt => _valueTypesD.IsEnabled;

	public bool ContainsOn => _valueTypesD.IsEnabled2;

	public bool ContainsOff => _valueTypesD.IsEnabled3;

	public bool ContainsBest => _valueTypesD.IsEnabled4;

	public bool ContainsDefault => _valueTypesD.IsEnabled5;

	internal OnEditModel2(ValueTypesDto valueTypesDto, OnEditModel onEditModel)
	{
		_onEdit = onEditModel;
		_valueTypesD = valueTypesDto;
	}

	public bool Validate2()
	{
		return _valueTypesD.ContainsItem();
	}

	public bool Validate3()
	{
		return _valueTypesD.ContainsItem2();
	}

	public bool Validate4()
	{
		return _valueTypesD.ContainsItem3();
	}
}
