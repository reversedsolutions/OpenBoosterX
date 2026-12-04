using System;
using System.IO;
using System.Management;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using Microsoft.Win32;

namespace BoosterX.Core;

internal static class WmiQueryHelper6
{
	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(5.0);

	internal static DateTimeManager ResolveDateTimeManager(Func<string> selector, Func<bool> selector2, Func<DateTime?> selector3, Func<DateTime?> selector4)
	{
		string text;
		try
		{
			text = (selector ?? new Func<string>(AmdPboRecoveryHelper.QueryWmi))();
		}
		catch (Exception)
		{
			text = "unknown";
		}
		bool flag = false;
		bool flag2 = false;
		try
		{
			flag2 = (selector2 ?? new Func<bool>(ReadRegistryValue))();
		}
		catch (Exception)
		{
			flag = true;
		}
		DateTime? dateTime = null;
		try
		{
			dateTime = (selector3 ?? new Func<DateTime?>(QueryWmi))();
		}
		catch (Exception)
		{
			dateTime = null;
			flag = true;
		}
		DateTime? dateTime2 = null;
		try
		{
			dateTime2 = (selector4 ?? new Func<DateTime?>(GetDateTime))();
		}
		catch (Exception)
		{
			dateTime2 = null;
			flag = true;
		}
		DateTimeManager dateTimeManager = new DateTimeManager();
		dateTimeManager.SetText(text);
		dateTimeManager.SetFlag(flag2);
		dateTimeManager.SetDateTime(dateTime);
		dateTimeManager.SetDateTime2(dateTime2);
		dateTimeManager.SetFlag2(flag || !dateTime.HasValue || dateTime2.HasValue || flag2);
		dateTimeManager.SetFlagBoolean(IsValidDateTime(dateTime, dateTime2));
		return dateTimeManager;
	}

	internal static bool IsValidDateTime(DateTime? timestamp, DateTime? timestamp2)
	{
		if (timestamp.HasValue && timestamp2.HasValue)
		{
			return timestamp2.Value > timestamp.Value + _duration;
		}
		return false;
	}

	private static bool ReadRegistryValue()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power");
		return registryKey?.GetValue("HiberbootEnabled") is int num && num != 0;
	}

	private static DateTime? QueryWmi()
	{
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT LastBootUpTime FROM Win32_OperatingSystem");
		try
		{
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				string text = item["LastBootUpTime"]?.ToString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return ManagementDateTimeConverter.ToDateTime(text).ToUniversalTime();
				}
			}
			return null;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static DateTime? GetDateTime()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		if (string.IsNullOrWhiteSpace(folderPath))
		{
			return null;
		}
		string path = FormatText(folderPath);
		try
		{
			File.GetAttributes(path);
			return File.GetLastWriteTimeUtc(path);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (DirectoryNotFoundException)
		{
			return null;
		}
	}

	internal static string FormatText(string value)
	{
		return Path.Combine(Path.GetPathRoot(Path.GetFullPath(value)), "hiberfil.sys");
	}
}
