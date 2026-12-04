using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using Microsoft.Win32;

namespace BoosterX.Core;

internal abstract class RegistryStorageService
{
	private static readonly object _syncRoot = new object();

	private static readonly Dictionary<string, string> _cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	protected internal RegistryStorageService()
	{
	}

	public static string ReadString(string value, string text)
	{
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
		{
			string key = text + ":" + value;
			lock (_syncRoot)
			{
				if (_cache.TryGetValue(key, out var value2))
				{
					return value2;
				}
			}
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\" + text, writable: false);
				string text2 = registryKey?.GetValue(value)?.ToString();
				lock (_syncRoot)
				{
					_cache[key] = text2;
				}
				return text2;
			}
			catch (Exception exception) when (IsValidException(exception))
			{
				AppLogger.WarnString("[StoredSettings] Failed to read '" + text + "\\" + value + "'.", exception);
				lock (_syncRoot)
				{
					_cache[key] = null;
				}
				return null;
			}
		}
		return null;
	}

	public static T ReadValue<T>(string value, T item2, string text2)
	{
		string text3 = ReadString(value, text2);
		if (string.IsNullOrEmpty(text3))
		{
			return item2;
		}
		try
		{
			Type type = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
			return (T)((type == typeof(string)) ? text3 : ((type == typeof(bool)) ? ((object)Matches(text3)) : Convert.ChangeType(text3, type, CultureInfo.InvariantCulture)));
		}
		catch (Exception ex) when (ex is FormatException || ex is InvalidCastException || ex is OverflowException || ex is ArgumentException)
		{
			AppLogger.WarnString("[StoredSettings] Failed to convert '" + text2 + "\\" + value + "' to " + typeof(T).Name + ".", ex);
			return item2;
		}
	}

	public static void WriteString(string value, string text, string text2)
	{
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text2))
		{
			string key = text2 + ":" + value;
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE", writable: true);
				object obj;
				if (registryKey != null)
				{
					obj = registryKey.OpenSubKey(text2, writable: true);
					if (obj != null)
					{
						goto IL_0057;
					}
				}
				obj = registryKey?.CreateSubKey(text2, writable: true);
				goto IL_0057;
				IL_0057:
				using RegistryKey registryKey2 = (RegistryKey)obj;
				if (registryKey2 == null)
				{
					throw new UnauthorizedAccessException("The BoosterX registry key could not be opened for writing.");
				}
				if (!string.IsNullOrEmpty(text) && !string.Equals(text, "null", StringComparison.OrdinalIgnoreCase))
				{
					registryKey2.SetValue(value, text, RegistryValueKind.String);
					lock (_syncRoot)
					{
						_cache[key] = text;
						return;
					}
				}
				registryKey2.DeleteValue(value, throwOnMissingValue: false);
				lock (_syncRoot)
				{
					_cache.Remove(key);
					return;
				}
			}
			catch (Exception exception) when (IsValidException(exception))
			{
				AppLogger.WarnString("[StoredSettings] Failed to write '" + text2 + "\\" + value + "'.", exception);
				return;
			}
		}
		AppLogger.Warn("[StoredSettings] Skipped write with invalid key/app name: '" + text2 + "\\" + value + "'.");
	}

	public static void WriteValue<T>(string value, T item2, string text2)
	{
		string text3 = ((item2 == null) ? null : (((object)item2 is IFormattable formattable) ? formattable.ToString(null, CultureInfo.InvariantCulture) : Convert.ToString(item2, CultureInfo.InvariantCulture)));
		WriteString(value, text3, text2);
	}

	public static List<string> ReadStringList(string value, string text)
	{
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
		{
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\" + text + "\\" + value, writable: false);
				return (registryKey == null) ? new List<string>() : new List<string>(registryKey.GetSubKeyNames());
			}
			catch (Exception exception) when (IsValidException(exception))
			{
				AppLogger.WarnString("[StoredSettings] Failed to enumerate '" + text + "\\" + value + "'.", exception);
				return new List<string>();
			}
		}
		return new List<string>();
	}

	private static bool IsValidException(Exception exception)
	{
		if (!(exception is SecurityException) && !(exception is UnauthorizedAccessException) && !(exception is IOException) && !(exception is ArgumentException))
		{
			return exception is InvalidOperationException;
		}
		return true;
	}

	private static bool Matches(string value)
	{
		if (string.Equals(value, "1", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (string.Equals(value, "0", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return bool.Parse(value);
	}
}
