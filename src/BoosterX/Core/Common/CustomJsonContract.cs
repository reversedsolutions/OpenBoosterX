using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonContract : JsonContract
{
	public CustomJsonContract(Type type)
		: base(type)
	{
		_jsonContractKind2 = (JsonContractKind2)8;
	}
}
