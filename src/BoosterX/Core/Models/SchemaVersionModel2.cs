using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class SchemaVersionModel2
{
	public int SchemaVersion { get; set; } = 1;


	public string IntentId { get; set; } = string.Empty;


	public string PlanFingerprint { get; set; } = string.Empty;


	public string SnapshotHash { get; set; } = string.Empty;


	public string CatalogFingerprint { get; set; } = string.Empty;


	public string ProviderId { get; set; } = string.Empty;


	public VendorModel Board { get; set; } = VendorModel.GetInstance();


	public ToolNameModel Tool { get; set; } = ToolNameModel.GetInstance();


	public IReadOnlyList<FieldModel> Patches { get; set; } = Array.Empty<FieldModel>();


	public string BackupPath { get; set; } = string.Empty;


	public string BackupExportHash { get; set; } = string.Empty;


	public bool BackupIsFullFirmware => false;

	public string BackupScopeNote => "AmdFirmwareBackupExportOnlyNotFullFirmware";

	public IntentRecordedMode State { get; set; }

	public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;


	public DateTime? UpdatedUtc { get; set; }

	public string OutcomeReason { get; set; } = string.Empty;


	public SuccessModel2 ProviderResult { get; set; }
}
