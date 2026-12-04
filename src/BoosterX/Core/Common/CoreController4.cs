using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
internal sealed class CoreController4 : JsonContainerAttribute
{
	public new bool IsEnabled { get; set; }

	public CoreController4()
	{
	}

	public CoreController4(bool enabled)
	{
		IsEnabled = enabled;
	}

	public CoreController4(string value)
		: base(value)
	{
	}
}
