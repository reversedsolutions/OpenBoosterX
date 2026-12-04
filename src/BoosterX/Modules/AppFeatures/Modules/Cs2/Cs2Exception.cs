using System;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2;

public sealed class Cs2Exception : Exception
{
	public Cs2Exception()
		: base("This code has invalid csgo-sharecode structure")
	{
	}
}
