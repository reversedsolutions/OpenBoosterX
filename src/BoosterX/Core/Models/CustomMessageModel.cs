using System;

namespace BoosterX.Core;

internal sealed class CustomMessageModel : MessageModel4
{
	public CustomMessageModel(string value, Exception exception)
		: base(value, exception)
	{
	}
}
