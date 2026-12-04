using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class HeaderModel : ObservableViewModelBase
{
	private readonly IReadOnlyList<MarginModel3> _canApply;

	private readonly Action _callback;

	private bool _isExpanded = true;

	private bool _toApply;

	public string Name { get; }

	public string Header => $"{Name} ({Rows.Count})";

	public MaterialIconKind Icon { get; }

	public ObservableCollection<IconModel5> Rows { get; }

	public bool CanApply
	{
		get
		{
			if (_canApply.Count > 0)
			{
				return Rows.Any((IconModel5 iconModel53) => iconModel53.CanApply);
			}
			return false;
		}
	}

	public ICommand ToggleExpandedCommand { get; }

	public bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			SetProperty(ref _isExpanded, value, "IsExpanded", null, Array.Empty<string>());
		}
	}

	public bool ToApply
	{
		get
		{
			return _toApply;
		}
		set
		{
			if (!SetProperty(ref _toApply, value, "ToApply", null, Array.Empty<string>()))
			{
				return;
			}
			foreach (MarginModel3 item in _canApply)
			{
				item.ToApply = value;
			}
			_callback?.Invoke();
		}
	}

	public HeaderModel(string value, MaterialIconKind materialIconKind, IEnumerable<IconModel5> items, IReadOnlyList<MarginModel3> items2, Action callback)
	{
		Name = value;
		Icon = materialIconKind;
		Rows = new ObservableCollection<IconModel5>(items);
		_canApply = items2;
		_toApply = CanApply;
		_callback = callback;
		ToggleExpandedCommand = new RelayCommand(ExecuteToggleExpanded);
	}

	private void ExecuteToggleExpanded(object value)
	{
		IsExpanded = !IsExpanded;
	}
}
