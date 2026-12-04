using System;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Core;

public sealed class NvidiaDrsService
{
	public static volatile IntPtr Handle;

	public static volatile bool IsEnabled = true;

	private static object _state = new object();

	public static T Compute<T>(Func<IntPtr, T> selector, bool flag, bool flag2)
	{
		lock (_state)
		{
			if (!IsEnabled || flag)
			{
				return ComputeIntPtr(selector, flag2);
			}
			if (Handle == IntPtr.Zero)
			{
				NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_CreateSession(ref Handle);
				if (nVAPI_STATUS != 0)
				{
					throw new NvidiaException("DRS_CreateSession", nVAPI_STATUS);
				}
				if (!flag2)
				{
					NVAPI_STATUS nVAPI_STATUS2 = NVAPIDrsWrapper.DRS_LoadSettings(Handle);
					if (nVAPI_STATUS2 != 0)
					{
						throw new NvidiaException("DRS_LoadSettings", nVAPI_STATUS2);
					}
				}
			}
		}
		if (Handle != IntPtr.Zero)
		{
			return selector(Handle);
		}
		throw new Exception("GlobalSession is Zero!");
	}

	public static void RunAction()
	{
		lock (_state)
		{
			if (Handle != IntPtr.Zero)
			{
				NVAPIDrsWrapper.DRS_DestroySession(Handle);
				Handle = IntPtr.Zero;
			}
		}
	}

	private static T ComputeIntPtr<T>(Func<IntPtr, T> selector, bool flag)
	{
		IntPtr phSession = IntPtr.Zero;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_CreateSession(ref phSession);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_CreateSession", nVAPI_STATUS);
		}
		try
		{
			if (!flag)
			{
				NVAPI_STATUS nVAPI_STATUS2 = NVAPIDrsWrapper.DRS_LoadSettings(phSession);
				if (nVAPI_STATUS2 != 0)
				{
					throw new NvidiaException("DRS_LoadSettings", nVAPI_STATUS2);
				}
			}
			return selector(phSession);
		}
		finally
		{
			NVAPI_STATUS nVAPI_STATUS3 = NVAPIDrsWrapper.DRS_DestroySession(phSession);
			if (nVAPI_STATUS3 != 0)
			{
				throw new NvidiaException("DRS_DestroySession", nVAPI_STATUS3);
			}
		}
	}
}
