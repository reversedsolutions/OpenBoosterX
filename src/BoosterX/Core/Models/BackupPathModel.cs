using System;

namespace BoosterX.Core;

public sealed class BackupPathModel
{
	public string BackupPath { get; set; } = string.Empty;


	public string MetadataPath { get; set; } = string.Empty;


	public string SourceExportPath { get; set; } = string.Empty;


	public DateTime CreatedUtc { get; set; }
}
