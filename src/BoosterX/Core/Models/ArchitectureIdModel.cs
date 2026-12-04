using System;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using Material.Icons;

namespace BoosterX.Core;

public sealed class ArchitectureIdModel : ObservableViewModelBase
{
	private readonly CoreItem29 _architectureId;

	private readonly Version _version;

	private Version _installedVersion;

	public string ArchitectureId => _architectureId.GetText();

	public string ArchitectureDisplayName => LocalizationService.GetString(_architectureId.GetText2());

	public string DownloadUrl => _architectureId.GetText3();

	public Version InstalledVersion
	{
		get
		{
			return _installedVersion;
		}
		set
		{
			SetProperty(ref _installedVersion, value, "InstalledVersion", null, new string[5] { "InstalledVersionText", "StatusText", "StatusBrush", "StatusIcon", "NeedsUpdate" });
		}
	}

	public string InstalledVersionText
	{
		get
		{
			if (!(_installedVersion != null))
			{
				return LocalizationService.GetString("VisualCppNotInstalled");
			}
			return _installedVersion.ToString();
		}
	}

	public bool NeedsUpdate
	{
		get
		{
			if (_installedVersion == null)
			{
				return true;
			}
			return _installedVersion.CompareTo(_version) < 0;
		}
	}

	public string StatusText
	{
		get
		{
			if (_installedVersion == null)
			{
				return LocalizationService.GetString("VisualCppStatusMissing");
			}
			if (NeedsUpdate)
			{
				return string.Format(LocalizationService.GetString("VisualCppStatusUpdateRequired"), _installedVersion);
			}
			return string.Format(LocalizationService.GetString("VisualCppStatusUpToDate"), _installedVersion);
		}
	}

	public SolidColorBrush StatusBrush
	{
		get
		{
			if (_installedVersion == null)
			{
				return VisualUtils.redColor;
			}
			if (!NeedsUpdate)
			{
				return VisualUtils.greenColor2;
			}
			return VisualUtils.yellowColor;
		}
	}

	public MaterialIconKind StatusIcon
	{
		get
		{
			if (_installedVersion == null)
			{
				return MaterialIconKind.AlertCircleOutline;
			}
			if (!NeedsUpdate)
			{
				return MaterialIconKind.CheckCircleOutline;
			}
			return MaterialIconKind.AlertCircleOutline;
		}
	}

	public ArchitectureIdModel(CoreItem29 coreItem29, Version version)
	{
		_architectureId = coreItem29;
		_version = version;
	}
}
