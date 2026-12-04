using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class DisplayModel
{
	public ImpossibleScoreMode Value { get; }

	public string Display { get; }

	internal DisplayModel(ImpossibleScoreMode impossibleScoreMode, string text)
	{
		Value = impossibleScoreMode;
		Display = text;
	}
}
