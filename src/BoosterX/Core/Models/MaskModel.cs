using System;

namespace BoosterX.Core;

public sealed class MaskModel : ObservableViewModelBase
{
	private bool _isChecked;

	public string Name { get; }

	public ulong Mask { get; }

	public string Description { get; }

	public bool IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			SetProperty(ref _isChecked, value, "IsChecked", null, Array.Empty<string>());
		}
	}

	public MaskModel(GlobalFlagOptionsModel.SubEntry.NameEntry nameEntry)
	{
		Name = nameEntry.Name;
		Mask = nameEntry.GetUInt64();
		Description = LocalizationService.GetString(nameEntry.GetText());
	}
}
