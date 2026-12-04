using System;

namespace BoosterX.Core;

internal sealed class CoreItem : JsonConverterJsonContract
{
	public BoosterX.Core.ParameterizedConstructor<object> ParameterizedConstructor { get; set; }

	public CoreItem(Type type)
		: base(type)
	{
		_jsonContractKind2 = (JsonContractKind2)7;
	}
}
