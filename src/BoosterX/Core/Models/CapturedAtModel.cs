using System;

namespace BoosterX.Core;

internal sealed class CapturedAtModel : ObservableViewModelBase
{
	private bool _isBaseline;

	public string Name { get; set; } = string.Empty;


	public DateTime CapturedAt { get; set; }

	public string CapturedAtDisplay => CapturedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");

	public bool IsCurrent { get; set; }

	public bool IsBaseline
	{
		get
		{
			return _isBaseline;
		}
		set
		{
			SetProperty(ref _isBaseline, value, "IsBaseline", null, Array.Empty<string>());
		}
	}

	public DateTimeManager3 ProfileMeta { get; set; }

	public byte[] NvidiaProfile { get; set; }

	public SchemaVersionDto2 SystemSnapshot { get; set; }
}
