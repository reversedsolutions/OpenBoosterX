using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
internal sealed class CoreItem27 : JsonContainerAttribute
{
	public CoreItem27()
	{
	}

	public CoreItem27(string value)
		: base(value)
	{
	}
}
