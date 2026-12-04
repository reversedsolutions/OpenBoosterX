using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class RecommendationModel
{
	private readonly RecommendationKind _recommendationKind;

	private readonly string _text;

	private readonly IReadOnlyList<NameModel17> _items;

	private readonly uint _uInt32;

	private readonly IReadOnlyList<GameReadyXOption> _readOnlyList2;

	public DisableMode Recommendation { get; }

	public RecommendationModel(RecommendationKind recommendationKind, string text, IReadOnlyList<NameModel17> items, uint count3, IReadOnlyList<GameReadyXOption> items2, DisableMode disableMode)
	{
		_recommendationKind = recommendationKind;
		_text = text;
		_items = items;
		_uInt32 = count3;
		_readOnlyList2 = items2;
		Recommendation = disableMode;
	}

	public RecommendationKind GetRecommendationKind()
	{
		return _recommendationKind;
	}

	public string GetText()
	{
		return _text;
	}

	public IReadOnlyList<NameModel17> GetReadOnlyList()
	{
		return _items;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public IReadOnlyList<GameReadyXOption> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}
}
