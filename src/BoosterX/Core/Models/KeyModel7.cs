using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class KeyModel7
{
	public string Key { get; set; } = string.Empty;


	public int PackageIndex { get; set; }

	public string FormSetKey { get; set; } = string.Empty;


	public string SourceFormKey { get; set; } = string.Empty;


	public string Prompt { get; set; } = string.Empty;


	public string TargetFormId { get; set; } = string.Empty;


	public string TargetQuestionId { get; set; } = string.Empty;


	public string TargetFormSetGuid { get; set; } = string.Empty;


	public List<string> ConditionIds { get; set; } = new List<string>();


	public int Order { get; set; }
}
