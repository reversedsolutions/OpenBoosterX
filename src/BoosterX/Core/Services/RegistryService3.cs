using System;
using System.Globalization;
using System.Linq;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class RegistryService3
{
	internal static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Registry path is required.");
		}
		string[] array = value.TrimEnd('\\').Split(new char[1] { '\\' }, 2);
		return array[0].ToUpperInvariant() switch
		{
			"HKCC" => "HKEY_CURRENT_CONFIG", 
			"HKU" => "HKEY_USERS", 
			"HKCR" => "HKEY_CLASSES_ROOT", 
			"HKCU" => "HKEY_CURRENT_USER", 
			"HKLM" => "HKEY_LOCAL_MACHINE", 
			_ => array[0].ToUpperInvariant(), 
		} + ((array.Length == 2) ? ("\\" + array[1]) : string.Empty);
	}

	internal static bool Validate(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = FormatText(value);
		if (text.StartsWith("HKEY_LOCAL_MACHINE\\SYSTEM\\", StringComparison.OrdinalIgnoreCase))
		{
			return text.IndexOf("\\Services", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	internal static object Compute(string value, RegistryValueKind registryValueKind)
	{
		switch (registryValueKind)
		{
		case RegistryValueKind.DWord:
		{
			if (value.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
			{
				return (int)uint.Parse(value.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			}
			if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return (int)uint.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture);
		}
		case RegistryValueKind.Binary:
		{
			string text = value.Replace(" ", string.Empty);
			if (text.Length % 2 != 0)
			{
				throw new FormatException("Binary registry data must contain complete bytes.");
			}
			return Enumerable.Range(0, text.Length / 2).Select((int value2) => byte.Parse(text.Substring(value2 * 2, 2), NumberStyles.HexNumber)).ToArray();
		}
		case RegistryValueKind.MultiString:
			if (value.Length != 0)
			{
				return value.Split(new string[2] { "\\0", "\0" }, StringSplitOptions.None);
			}
			return Array.Empty<string>();
		default:
			return value;
		}
	}

	internal static void WriteRegistryValue(string value, string text, string text2, RegistryValueKind registryValueKind, bool flag4)
	{
		string[] array = FormatText(value).Split(new char[1] { '\\' }, 2);
		if (array.Length == 2 && !string.IsNullOrWhiteSpace(array[1]))
		{
			using (RegistryKey registryKey = RegistryKey.OpenBaseKey(array[0] switch
			{
				"HKEY_CURRENT_CONFIG" => RegistryHive.CurrentConfig, 
				"HKEY_USERS" => RegistryHive.Users, 
				"HKEY_CLASSES_ROOT" => RegistryHive.ClassesRoot, 
				"HKEY_CURRENT_USER" => RegistryHive.CurrentUser, 
				"HKEY_LOCAL_MACHINE" => RegistryHive.LocalMachine, 
				_ => throw new ArgumentException("Unsupported registry hive."), 
			}, RegistryView.Registry64))
			{
				if (!flag4 || !(text2 == "Null"))
				{
					object value2 = Compute(text2, registryValueKind);
					using RegistryKey registryKey2 = registryKey.CreateSubKey(array[1], writable: true);
					if (registryKey2 == null)
					{
						throw new InvalidOperationException("Cannot open registry key: " + value);
					}
					registryKey2.SetValue((text == "/ve") ? string.Empty : text, value2, registryValueKind);
					return;
				}
				if (!(text == string.Empty))
				{
					using (RegistryKey registryKey3 = registryKey.OpenSubKey(array[1], writable: true))
					{
						registryKey3?.DeleteValue((text == "/ve") ? string.Empty : text, throwOnMissingValue: false);
						return;
					}
				}
				registryKey.DeleteSubKeyTree(array[1], throwOnMissingSubKey: false);
				return;
			}
		}
		throw new ArgumentException("A registry subkey is required.");
	}

	public static string FormatTextString(string value, string text)
	{
		if (!ReadRegistryValue(value, text, out var text2))
		{
			return "Null";
		}
		return text2;
	}

	internal static bool ReadRegistryValue(string value, string text, out string text2)
	{
		text2 = "Null";
		try
		{
			string[] array = FormatText(value).Split(new char[1] { '\\' }, 2);
			if (array.Length == 2 && !string.IsNullOrWhiteSpace(array[1]))
			{
				using (RegistryKey registryKey = RegistryKey.OpenBaseKey(array[0] switch
				{
					"HKEY_CURRENT_CONFIG" => RegistryHive.CurrentConfig, 
					"HKEY_USERS" => RegistryHive.Users, 
					"HKEY_CLASSES_ROOT" => RegistryHive.ClassesRoot, 
					"HKEY_CURRENT_USER" => RegistryHive.CurrentUser, 
					"HKEY_LOCAL_MACHINE" => RegistryHive.LocalMachine, 
					_ => throw new ArgumentException("Unsupported registry hive."), 
				}, RegistryView.Registry64))
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey(array[1]);
					object obj = registryKey2?.GetValue((text == "/ve") ? string.Empty : text, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
					if (obj == null)
					{
						return true;
					}
					text2 = FormatText2(obj);
					return true;
				}
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static string FormatText2(object value)
	{
		if (value is byte[] array)
		{
			return BitConverter.ToString(array).Replace("-", string.Empty);
		}
		if (value is string[] value2)
		{
			return string.Join("\0", value2);
		}
		object obj;
		if (value != null)
		{
			obj = value.ToString();
			if (obj != null)
			{
				goto IL_004e;
			}
		}
		obj = "Null";
		goto IL_004e;
		IL_004e:
		return (string)obj;
	}

	private static RegistryKey ResolveRegistryKey(string value)
	{
		return value switch
		{
			"hkey_classes_root" => Registry.ClassesRoot, 
			"hkcr" => Registry.ClassesRoot, 
			"hkey_current_user" => Registry.CurrentUser, 
			"hkcu" => Registry.CurrentUser, 
			"hkey_local_machine" => Registry.LocalMachine, 
			"hklm" => Registry.LocalMachine, 
			_ => Registry.LocalMachine, 
		};
	}

	public static bool ReadRegistryValueString(string value, string text)
	{
		string text2 = value.Split('\\')[0].ToLower();
		RegistryKey registryKey = ResolveRegistryKey(text2);
		string name = value.ToLower().Replace(text2 + "\\", string.Empty);
		try
		{
			return registryKey.OpenSubKey(name)?.GetValue((text == "/ve") ? string.Empty : text) != null;
		}
		catch
		{
			return false;
		}
	}
}
