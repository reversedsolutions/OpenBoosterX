using System;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StableIdModel
{
	public string StableId { get; set; } = string.Empty;


	public RegistryMode Source { get; set; }

	public string DisplayName { get; set; } = string.Empty;


	public string Publisher { get; set; } = string.Empty;


	public string DisplayVersion { get; set; } = string.Empty;


	public string InstallLocation { get; set; } = string.Empty;


	public string DisplayIcon { get; set; } = string.Empty;


	public string UninstallString { get; set; } = string.Empty;


	public string QuietUninstallString { get; set; } = string.Empty;


	public string RegistryPath { get; set; } = string.Empty;


	public string PackageName { get; set; } = string.Empty;


	public long EstimatedSizeKb { get; set; }

	public Dictionary<string, string> RegistryValues { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);


	public bool IsUninstallable
	{
		get
		{
			if (Source != RegistryMode.Uwp && string.IsNullOrWhiteSpace(QuietUninstallString))
			{
				return !string.IsNullOrWhiteSpace(UninstallString);
			}
			return true;
		}
	}

	public string PreferredUninstallString
	{
		get
		{
			if (string.IsNullOrWhiteSpace(QuietUninstallString))
			{
				return UninstallString;
			}
			return QuietUninstallString;
		}
	}
}
