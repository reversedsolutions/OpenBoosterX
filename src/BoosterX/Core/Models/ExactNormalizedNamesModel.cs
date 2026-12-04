using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class ExactNormalizedNamesModel
{
	public List<string> ExactNormalizedNames { get; set; } = new List<string>();


	public List<string> NamePatterns { get; set; } = new List<string>();

}
