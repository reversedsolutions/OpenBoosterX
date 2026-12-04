using System;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class SecondaryTextModel : ObservableViewModelBase
{
	private string _name;

	private bool _isSelected;

	private bool _isSelectedForComparison;

	private bool _isUploaded;

	private bool _isPublished;

	private readonly DateModel _dateModel;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			SetProperty(ref _name, value, "Name", null, Array.Empty<string>());
		}
	}

	public string SecondaryText { get; }

	public MaterialIconKind ProfileIcon
	{
		get
		{
			if (!IsPublished)
			{
				return PcBenchmarkWarningBatterySaverHelper.ResolveMaterialIconKind(GetDateModel()?.GetCapturePolicyRevisionModel().ExecutionProfileKind);
			}
			return MaterialIconKind.Trophy;
		}
	}

	public bool IsUploaded
	{
		get
		{
			return _isUploaded;
		}
		internal set
		{
			SetProperty(ref _isUploaded, value, "IsUploaded", null, new string[1] { "IsPublicationActionVisible" });
		}
	}

	public bool IsPublished
	{
		get
		{
			return _isPublished;
		}
		internal set
		{
			SetProperty(ref _isPublished, value, "IsPublished", null, new string[2] { "ProfileIcon", "IsPublicationActionVisible" });
		}
	}

	public bool IsPublicationActionVisible
	{
		get
		{
			if (IsUploaded)
			{
				return !IsPublished;
			}
			return false;
		}
	}

	public bool IsCompleted => GetDateModel() != null;

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		internal set
		{
			SetProperty(ref _isSelected, value, "IsSelected", null, Array.Empty<string>());
		}
	}

	public bool IsSelectedForComparison
	{
		get
		{
			return _isSelectedForComparison;
		}
		set
		{
			SetProperty(ref _isSelectedForComparison, value, "IsSelectedForComparison", null, Array.Empty<string>());
		}
	}

	internal SecondaryTextModel(string value, string text, DateModel dateModel = null)
	{
		_name = value;
		string text2;
		if (dateModel != null)
		{
			text2 = dateModel.Date;
			if (text2 != null)
			{
				goto IL_001f;
			}
		}
		text2 = text;
		goto IL_001f;
		IL_001f:
		SecondaryText = text2;
		_dateModel = dateModel;
	}

	internal DateModel GetDateModel()
	{
		return _dateModel;
	}

	internal void SetIsSelected()
	{
		if (!_isSelected)
		{
			IsSelected = true;
		}
		else
		{
			OnPropertyChanged("IsSelected");
		}
	}
}
