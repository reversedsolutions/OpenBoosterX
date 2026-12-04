using System;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public class NvidiaException : Exception
{
	public readonly NVAPI_STATUS NVAPI_STATUS;

	public NvidiaException(string value, NVAPI_STATUS nVAPI_STATUS)
		: base(value + " failed: " + nVAPI_STATUS)
	{
		NVAPI_STATUS = nVAPI_STATUS;
	}
}
