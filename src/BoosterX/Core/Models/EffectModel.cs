using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class EffectModel
{
	public string Id { get; set; } = string.Empty;


	public string Effect { get; set; } = string.Empty;


	public string Status { get; set; } = string.Empty;


	public QuestionIdModel Expression { get; set; }

	public List<SourceOffsetModel> RawProgram { get; set; } = new List<SourceOffsetModel>();

}
