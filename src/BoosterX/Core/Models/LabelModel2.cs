using System;

namespace BoosterX.Core;

internal sealed class LabelModel2 : ObservableViewModelBase
{
	private string __value = "—";

	public string Label { get; }

	public bool HasSeparator { get; }

	public string Value
	{
		get
		{
			return __value;
		}
		internal set
		{
			SetProperty(ref __value, value, "Value", null, Array.Empty<string>());
		}
	}

	internal LabelModel2(string value, bool flag = true)
	{
		Label = LocalizationService.GetString(value);
		HasSeparator = flag;
	}
}
