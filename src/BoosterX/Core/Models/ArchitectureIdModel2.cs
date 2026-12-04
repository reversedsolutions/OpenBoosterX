using System;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using Material.Icons;

namespace BoosterX.Core;

public sealed class ArchitectureIdModel2 : ObservableViewModelBase
{
	private readonly CoreController3 _architectureId;

	private readonly Version _version;

	private Version _installedVersion;

	public string ArchitectureId => _architectureId.GetText();

	public string ArchitectureDisplayName => LocalizationService.GetString(_architectureId.GetText2());

	public string DownloadUrl => _architectureId.GetText4();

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
				return LocalizationService.GetString("DirectXNotInstalled");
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
				return LocalizationService.GetString("DirectXStatusMissing");
			}
			if (NeedsUpdate)
			{
				return string.Format(LocalizationService.GetString("DirectXStatusUpdateRequired"), _installedVersion);
			}
			return string.Format(LocalizationService.GetString("DirectXStatusUpToDate"), _installedVersion);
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

	public ArchitectureIdModel2(CoreController3 coreController3, Version version)
	{
		_architectureId = coreController3;
		_version = version;
	}
}
