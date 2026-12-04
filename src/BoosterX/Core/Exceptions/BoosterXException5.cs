using System;

namespace BoosterX.Core;

internal sealed class BoosterXException5 : Exception
{
	private readonly BoosterXExceptionKind _boosterXExceptionKind;

	internal BoosterXException5(BoosterXExceptionKind boosterXExceptionKind, string text)
		: base(text)
	{
		_boosterXExceptionKind = boosterXExceptionKind;
	}

	internal BoosterXExceptionKind GetBoosterXExceptionKind()
	{
		return _boosterXExceptionKind;
	}
}
