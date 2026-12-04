using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BoosterXException6 : Exception
{
	public MetadataMode Kind { get; }

	public BoosterXException6(MetadataMode metadataMode, string text, Exception exception = null)
		: base(text, exception)
	{
		Kind = metadataMode;
	}
}
