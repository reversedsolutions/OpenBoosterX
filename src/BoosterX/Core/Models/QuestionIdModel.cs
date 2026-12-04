using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class QuestionIdModel
{
	public string Op { get; set; } = string.Empty;


	public string QuestionId { get; set; } = string.Empty;


	public string OtherQuestionId { get; set; } = string.Empty;


	public KindModel9 Value { get; set; }

	public List<KindModel9> Values { get; set; } = new List<KindModel9>();


	public List<QuestionIdModel> Children { get; set; } = new List<QuestionIdModel>();

}
