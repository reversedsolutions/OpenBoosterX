using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

internal static class ProtocolHelper
{
	internal static void RunAction(string value)
	{
		if (!AppSettings.Stored.GetEULAAccepted().GetValueOrDefault())
		{
			return;
		}
		try
		{
			RunActionString(value, delegate(string value3, string text3P1, string text23P2)
			{
				Registry.SetValue("HKEY_CURRENT_USER\\" + value3, text3P1, text23P2, RegistryValueKind.String);
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Protocol] Failed to register the BoosterX URI handler.", exception);
		}
	}

	internal static void RunActionString(string value, Action<string, string, string> callback)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		if (string.IsNullOrWhiteSpace(value) || value.Any((char ch4) => ch4 == '"' || char.IsControl(ch4)) || !Uri.TryCreate(value, UriKind.Absolute, out var result) || !result.IsFile || !Path.IsPathRooted(value) || !string.Equals(Path.GetExtension(value), ".exe", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("An absolute executable path is required.", "value");
		}
		string fullPath = Path.GetFullPath(value);
		callback("Software\\Classes\\boosterx", string.Empty, "URL:BoosterX Protocol");
		callback("Software\\Classes\\boosterx", "URL Protocol", string.Empty);
		callback("Software\\Classes\\boosterx\\DefaultIcon", string.Empty, "\"" + fullPath + "\",0");
		callback("Software\\Classes\\boosterx\\shell\\open\\command", string.Empty, "\"" + fullPath + "\" --open-uri \"%1\"");
	}

	internal static bool Validate(string[] values)
	{
		return values?.Any((string value5) => value5 != null && (value5.StartsWith("--open-uri", StringComparison.OrdinalIgnoreCase) || value5.StartsWith("boosterx:", StringComparison.OrdinalIgnoreCase))) ?? false;
	}

	internal static bool TryGetValue(string[] values, out Uri uri)
	{
		uri = null;
		if (values != null && values.Length == 2 && string.Equals(values[0], "--open-uri", StringComparison.OrdinalIgnoreCase))
		{
			string text = values[1];
			if (!string.IsNullOrEmpty(text) && text.Length <= 2048 && text.StartsWith("boosterx://", StringComparison.OrdinalIgnoreCase) && !CreateBoolean(text))
			{
				string text2 = Uri.UnescapeDataString(text);
				if (!CreateBoolean(text2) && text2.IndexOf('%') < 0 && Uri.TryCreate(text, UriKind.Absolute, out var result) && string.Equals(result.Scheme, "boosterx", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(result.UserInfo) && result.Port == -1)
				{
					uri = result;
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool CreateBoolean(string value)
	{
		return value.Any((char ch6) => ch6 == '"' || ch6 == '\\' || char.IsControl(ch6) || char.IsWhiteSpace(ch6));
	}

	internal static bool Validate2()
	{
		using Process process = Process.GetCurrentProcess();
		Process[] processesByName = Process.GetProcessesByName(process.ProcessName);
		try
		{
			Process[] array = processesByName;
			foreach (Process process2 in array)
			{
				try
				{
					if (process2.Id == process.Id || process2.SessionId != process.SessionId)
					{
						continue;
					}
					IntPtr mainWindowHandle = process2.MainWindowHandle;
					if (mainWindowHandle == IntPtr.Zero)
					{
						continue;
					}
					if (BoosterXWin32.IsIconic(mainWindowHandle))
					{
						BoosterXWin32.ShowWindowAsync(mainWindowHandle, 9);
					}
					BoosterXWin32.SetForegroundWindow(mainWindowHandle);
					return true;
				}
				catch (Exception ex) when (ex is Win32Exception || ex is InvalidOperationException)
				{
					AppLogger.WarnString("[Protocol] Failed to activate an existing BoosterX window.", ex);
				}
			}
		}
		finally
		{
			Process[] array = processesByName;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
		}
		return false;
	}
}
