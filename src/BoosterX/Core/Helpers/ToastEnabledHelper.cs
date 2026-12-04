using System;
using System.Linq;

namespace BoosterX.Core;

internal static class ToastEnabledHelper
{
	private static readonly Guid _id = new Guid("4becd628-2b0b-5196-b6db-b03632dee3d7");

	private static readonly (string, string, string)[] _valueTupleArray = new(string, string, string)[6]
	{
		("HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Notifications\\Settings", "NOC_GLOBAL_SETTING_ALLOW_TOASTS_ABOVE_LOCK", "0"),
		("HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Notifications\\Settings", "NOC_GLOBAL_SETTING_ALLOW_CRITICAL_TOASTS_ABOVE_LOCK", "0"),
		("HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Notifications\\Settings", "NOC_GLOBAL_SETTING_TOASTS_ENABLED", "0"),
		("HKLM\\Software\\Microsoft\\Windows\\CurrentVersion\\PushNotifications", "ToastEnabled", "0"),
		("HKCU\\Software\\Policies\\Microsoft\\Windows\\CurrentVersion\\PushNotifications", "NoTileApplicationNotification", "1"),
		("HKCU\\Software\\Policies\\Microsoft\\Windows\\CurrentVersion\\PushNotifications", "NoToastApplicationNotification", "1")
	};

	internal static bool Matches(Guid id, string text, string text2, string text3, Func<string, string, string> selector, Action<string, string> callback)
	{
		if (!(id != _id) && !(text3 != "1") && string.Equals(RegistryService3.FormatText(text), RegistryService3.FormatText("HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\PushNotifications"), StringComparison.OrdinalIgnoreCase) && string.Equals(text2, "ToastEnabled", StringComparison.OrdinalIgnoreCase))
		{
			if (!_valueTupleArray.All(((string, string, string) valueTuple2) => selector(valueTuple2.Item1, valueTuple2.Item2) == valueTuple2.Item3))
			{
				return false;
			}
			(string, string, string)[] valueTupleArray = _valueTupleArray;
			for (int i = 0; i < valueTupleArray.Length; i++)
			{
				(string, string, string) tuple = valueTupleArray[i];
				callback(tuple.Item1, tuple.Item2);
			}
			return true;
		}
		return false;
	}
}
