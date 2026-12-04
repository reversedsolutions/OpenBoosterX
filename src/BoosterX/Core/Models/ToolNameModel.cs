using System;

namespace BoosterX.Core;

internal sealed class ToolNameModel
{
	public string ToolName { get; set; } = string.Empty;


	public string Version { get; set; } = string.Empty;


	public string Sha256 { get; set; } = string.Empty;


	public bool IntegrityVerified { get; set; }

	public NotVerifiedMode LicenseStatus { get; set; }

	internal static ToolNameModel GetInstance()
	{
		return new ToolNameModel();
	}

	internal bool Validate()
	{
		if (!string.IsNullOrWhiteSpace(ToolName))
		{
			return !string.IsNullOrWhiteSpace(Sha256);
		}
		return false;
	}

	internal bool Matches(ToolNameModel toolNameModel)
	{
		if (toolNameModel != null && string.Equals(ToolName, toolNameModel.ToolName, StringComparison.OrdinalIgnoreCase) && string.Equals(Version, toolNameModel.Version, StringComparison.Ordinal))
		{
			return string.Equals(Sha256, toolNameModel.Sha256, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal bool MatchesToolNameModel(ToolNameModel toolNameModel)
	{
		if (toolNameModel == null)
		{
			return false;
		}
		if (string.Equals(ToolName, toolNameModel.ToolName, StringComparison.OrdinalIgnoreCase) && string.Equals(Version, toolNameModel.Version, StringComparison.OrdinalIgnoreCase) && string.Equals(Sha256, toolNameModel.Sha256, StringComparison.OrdinalIgnoreCase) && IntegrityVerified == toolNameModel.IntegrityVerified)
		{
			return LicenseStatus == toolNameModel.LicenseStatus;
		}
		return false;
	}

	internal string GetTool()
	{
		return string.Join("|", ToolName ?? string.Empty, Version ?? string.Empty, Sha256 ?? string.Empty, IntegrityVerified, LicenseStatus);
	}
}
