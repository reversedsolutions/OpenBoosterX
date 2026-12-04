using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class KeyModel14
{
	public string Key { get; set; } = string.Empty;


	public int PackageIndex { get; set; }

	public string FormSetKey { get; set; } = string.Empty;


	public string FormKey { get; set; } = string.Empty;


	public string QuestionType { get; set; } = string.Empty;


	public string QuestionId { get; set; } = string.Empty;


	public string Prompt { get; set; } = string.Empty;


	public string Help { get; set; } = string.Empty;


	public string VarStoreId { get; set; } = string.Empty;


	public string VarStoreInfo { get; set; } = string.Empty;


	public int? WidthBits { get; set; }

	public string Min { get; set; } = string.Empty;


	public string Max { get; set; } = string.Empty;


	public string Step { get; set; } = string.Empty;


	public bool SchemaWritable { get; set; }

	public List<TextModel> Options { get; set; } = new List<TextModel>();


	public List<DefaultIdModel> Defaults { get; set; } = new List<DefaultIdModel>();


	public List<string> ConditionIds { get; set; } = new List<string>();


	public int Order { get; set; }
}
