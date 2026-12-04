using BoosterX.Modules.Tweaking.Modules.Nvidia;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Core;

public sealed class CustomNvidiaException : NvidiaException
{
	public readonly string Name;

	public CustomNvidiaException(string value)
		: base("DRS_CreateApplication", NVAPI_STATUS.NVAPI_EXECUTABLE_ALREADY_IN_USE)
	{
		Name = value;
	}
}
