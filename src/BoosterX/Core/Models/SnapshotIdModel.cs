using System;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class SnapshotIdModel
{
	public string SnapshotId { get; set; } = Guid.NewGuid().ToString("N");


	public string TargetId { get; set; } = string.Empty;


	public string ItemId { get; set; } = string.Empty;


	public string CanonicalId { get; set; } = string.Empty;


	public string ParentItemId { get; set; } = string.Empty;


	public ShellVerbMode ItemKind { get; set; }

	public string Title { get; set; } = string.Empty;


	public string IconPath { get; set; } = string.Empty;


	public string CommandPath { get; set; } = string.Empty;


	public string CommandArguments { get; set; } = string.Empty;


	public string Clsid { get; set; } = string.Empty;


	public string ProgId { get; set; } = string.Empty;


	public string ShellNewMode { get; set; } = string.Empty;


	public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;


	public bool CreatedByDangerousAction { get; set; }

	public List<HiveModel2> Trees { get; set; } = new List<HiveModel2>();


	public List<HiveModel> Values { get; set; } = new List<HiveModel>();


	public List<PathModel13> Files { get; set; } = new List<PathModel13>();

}
