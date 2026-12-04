using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class KeyModel5 : ObservableViewModelBase
{
	private bool _isExpanded;

	public string Key { get; }

	public string Title { get; }

	public IReadOnlyList<LabelModel3> Rows { get; }

	public IReadOnlyList<KeyModel5> Details { get; }

	public bool HasDetails => Details.Count > 0;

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

	public KeyModel5(string value, string text, IReadOnlyList<LabelModel3> items, IReadOnlyList<KeyModel5> items2 = null)
	{
		Key = value;
		Title = text;
		Rows = items;
		Details = items2 ?? Array.Empty<KeyModel5>();
	}
}
