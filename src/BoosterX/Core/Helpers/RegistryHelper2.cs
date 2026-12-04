using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

public static class RegistryHelper2
{
	public enum Kind : uint
	{

	}

	public sealed class NameItem
	{
		public Guid Id { get; set; }

		public string Name { get; set; }
	}

	private static readonly Regex _regex = new Regex("\\(([a-fA-F0-9-]+)\\)", RegexOptions.Compiled);

	private static readonly Regex _regex2 = new Regex("(.*?) \\(", RegexOptions.Compiled);

	public static string ReadFile()
	{
		string text = ReadRegistryValue();
		string text2 = Path.Combine(DisabledDevicesService.Text11, "BackUpPower.pow");
		ProcessUtilsHelper.LaunchProcess3("powercfg /export \"" + text2 + "\" " + text);
		string result = JsonConvert.SerializeObject2(new
		{
			Data = File.ReadAllBytes(text2).ResolveByte()
		});
		File.Delete(text2);
		return result;
	}

	public static byte[] ReadFile2()
	{
		string text = ReadRegistryValue();
		if (text.IsNullOrEmptyOrLiteralNull())
		{
			return null;
		}
		string text2 = Path.Combine(DisabledDevicesService.Text11, "BackUpPower.pow");
		ProcessUtilsHelper.LaunchProcess3("powercfg /export \"" + text2 + "\" " + text);
		if (!File.Exists(text2))
		{
			return null;
		}
		byte[] result = File.ReadAllBytes(text2).ResolveByte();
		try
		{
			File.Delete(text2);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to delete power backup file", exception);
		}
		return result;
	}

	public static string GetText()
	{
		return FormatText(Guid.Parse(ReadRegistryValue()));
	}

	public static string FormatText(Guid id)
	{
		uint BufferSize = 1024u;
		IntPtr intPtr = Marshal.AllocHGlobal(1024);
		try
		{
			PManagerX.PowerReadFriendlyName(IntPtr.Zero, ref id, IntPtr.Zero, IntPtr.Zero, intPtr, ref BufferSize);
			return Marshal.PtrToStringUni(intPtr);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static IEnumerable<Guid> CreateGuid()
	{
		Guid Buffer = Guid.Empty;
		uint BufferSize = (uint)Marshal.SizeOf(typeof(Guid));
		for (uint num = 0u; PManagerX.PowerEnumerate(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 16u, num, ref Buffer, ref BufferSize) == 0; num++)
		{
			yield return Buffer;
		}
	}

	public static string[] GetString()
	{
		IEnumerable<Guid> enumerable = CreateGuid();
		string[] array = new string[50];
		int num = 0;
		foreach (Guid item in enumerable)
		{
			array[num] = item.ToString();
			num++;
		}
		return array;
	}

	public static string ReadRegistryValue()
	{
		try
		{
			return (string)Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power\\User\\PowerSchemes").GetValue("ActivePowerScheme");
		}
		catch
		{
			return null;
		}
	}

	public static string ReadRegistryValue2()
	{
		try
		{
			string text = (string)Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power\\User\\PowerSchemes").GetValue("ActivePowerScheme");
			return (string)Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power\\User\\PowerSchemes\\" + text).GetValue("FriendlyName");
		}
		catch
		{
			return null;
		}
	}

	public static bool ReadRegistryValue3()
	{
		try
		{
			string text = (string)Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power\\User\\PowerSchemes").GetValue("ActivePowerScheme");
			string text2 = (string)Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power\\User\\PowerSchemes\\" + text).GetValue("FriendlyName");
			if (!text2.Contains("Balanced") && !text2.Contains("High") && !text2.Contains("Saver"))
			{
				return true;
			}
			return false;
		}
		catch
		{
			return true;
		}
	}
}
