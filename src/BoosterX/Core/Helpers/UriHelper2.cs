using System;

namespace BoosterX.Core;

public static class UriHelper2
{
	public static Uri ResolveUri(StoreXWARNKind storeXWARNKind)
	{
		return storeXWARNKind switch
		{
			(StoreXWARNKind)0 => CoreUtility19.Uri9, 
			(StoreXWARNKind)1 => CoreUtility19.Uri10, 
			(StoreXWARNKind)2 => CoreUtility19.Uri11, 
			(StoreXWARNKind)3 => CoreUtility19.Uri12, 
			(StoreXWARNKind)4 => CoreUtility19.Uri13, 
			(StoreXWARNKind)5 => CoreUtility19.Uri14, 
			(StoreXWARNKind)6 => CoreUtility19.Uri15, 
			_ => CoreUtility19.Uri9, 
		};
	}

	public static Uri ResolveUriStoreXWARNKind(StoreXWARNKind storeXWARNKind)
	{
		return storeXWARNKind switch
		{
			(StoreXWARNKind)1 => CoreUtility19.Uri17, 
			(StoreXWARNKind)0 => CoreUtility19.Uri16, 
			_ => CoreUtility19.Uri16, 
		};
	}

	public static string FormatText(DesktopMode desktopMode)
	{
		return desktopMode switch
		{
			DesktopMode.Desktop => "Windows.Desktop", 
			DesktopMode.Mobile => "Windows.Mobile", 
			DesktopMode.Xbox => "Windows.Xbox", 
			DesktopMode.ServerCore => "Windows.Server", 
			DesktopMode.IotCore => "Windows.Iot", 
			DesktopMode.HoloLens => "Windows.Holographic", 
			DesktopMode.Andromeda => "Windows.8828080", 
			DesktopMode.Universal => "Windows.Universal", 
			DesktopMode.WCOS => "Windows.Core", 
			_ => throw new CustomCustomBoosterXException5("Undefined DeviceFamily " + desktopMode), 
		};
	}

	public static BoosterXOptionKind8 ResolveBoosterXOptionKind8(string value)
	{
		return value switch
		{
			"UAP" => (BoosterXOptionKind8)0, 
			"AppX" => (BoosterXOptionKind8)2, 
			"XAP" => (BoosterXOptionKind8)1, 
			_ => (BoosterXOptionKind8)3, 
		};
	}
}
