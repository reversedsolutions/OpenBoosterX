using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class SchemaVersionModel4
{
	public int SchemaVersion { get; set; } = 1;


	public string ScopeHash { get; set; }

	public string ReviewId { get; set; }

	public string CodecTestArtifactSha256 { get; set; }

	public string LicenseEvidenceSha256 { get; set; }

	public string BeforeExportSha256 { get; set; }

	public string ImportScriptSha256 { get; set; }

	public string AfterExportSha256 { get; set; }

	public string PostRebootExportSha256 { get; set; }

	public string CompletedJournalSha256 { get; set; }

	public string HardwareSessionId { get; set; }

	public DateTime ReviewedUtc { get; set; }

	public IReadOnlyList<string> QualifiedFieldKeys { get; set; } = Array.Empty<string>();


	internal bool Validate()
	{
		return ValidateString(LicenseEvidenceSha256);
	}

	internal bool Validate2()
	{
		if (!string.IsNullOrWhiteSpace(HardwareSessionId))
		{
			IReadOnlyList<string> qualifiedFieldKeys = QualifiedFieldKeys;
			if (qualifiedFieldKeys != null && qualifiedFieldKeys.Count > 0 && QualifiedFieldKeys.All((string value3) => !string.IsNullOrWhiteSpace(value3)))
			{
				return new string[5] { BeforeExportSha256, ImportScriptSha256, AfterExportSha256, PostRebootExportSha256, CompletedJournalSha256 }.All(ValidateString);
			}
		}
		return false;
	}

	internal bool Validate3()
	{
		if (SchemaVersion == 1 && !string.IsNullOrWhiteSpace(ReviewId) && ReviewedUtc > new DateTime(2026, 1, 1) && ValidateString(ScopeHash) && ValidateString(CodecTestArtifactSha256) && (Validate() || Validate2()) && (string.IsNullOrEmpty(LicenseEvidenceSha256) || Validate()))
		{
			if (string.IsNullOrEmpty(HardwareSessionId) && string.IsNullOrEmpty(BeforeExportSha256) && string.IsNullOrEmpty(ImportScriptSha256) && string.IsNullOrEmpty(AfterExportSha256) && string.IsNullOrEmpty(PostRebootExportSha256) && string.IsNullOrEmpty(CompletedJournalSha256))
			{
				IReadOnlyList<string> qualifiedFieldKeys = QualifiedFieldKeys;
				if (qualifiedFieldKeys != null && qualifiedFieldKeys.Count == 0)
				{
					return true;
				}
			}
			return Validate2();
		}
		return false;
	}

	private static bool ValidateString(string value)
	{
		if (value != null && value.Length == 64)
		{
			return value.All(Uri.IsHexDigit);
		}
		return false;
	}
}
