using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class ReadOnlyCollectionHandler
{
	private static readonly Version _version = new Version(1, 1, 0, 0);

	private readonly IProcessX _processX;

	private readonly IProcessX _processX2;

	private readonly object _syncRoot = new object();

	private readonly HashSet<string> __set;

	public ReadOnlyCollectionHandler()
	{
		_processX = new ProcessXService4();
		_processX2 = new ProcessXService2();
		IEnumerable<string> enumerable = RegistryHelper.ReadRegistryValue();
		__set = new HashSet<string>(enumerable ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
		List<string> list = __set.Where((string value3) => !string.IsNullOrWhiteSpace(value3)).ToList();
		if (list.Count > 0)
		{
			ApplyReadOnlyCollection(list);
		}
	}

	public void RunAction(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			List<string> items = ResolveString(FormatText(value), flag: true);
			ApplyReadOnlyCollection(items);
		}
	}

	public void RunActionString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			List<string> items = ResolveString(FormatText(value), flag: false);
			ApplyReadOnlyCollection(items);
		}
	}

	private List<string> ResolveString(string value, bool flag)
	{
		EnsureDirectory();
		lock (_syncRoot)
		{
			if (flag)
			{
				__set.Add(value);
			}
			else
			{
				__set.Remove(value);
			}
			return __set.Where((string value4) => !string.IsNullOrWhiteSpace(value4)).ToList();
		}
	}

	private void ApplyReadOnlyCollection(IReadOnlyCollection<string> items)
	{
		if (items != null && items.Count != 0)
		{
			EnsureDirectory();
			RegistryHelper.WriteRegistryValue(items);
			List<string> items2 = items.Select(FormatText3).Where((string value5) => !string.IsNullOrWhiteSpace(value5)).ToList();
			if (TryGetValue(items, out var items3))
			{
				_processX2.CleanupResources();
				if (_processX.Validate(items3))
				{
					return;
				}
				_processX.CleanupResources();
			}
			_processX2.Validate(items2);
		}
		else
		{
			_processX.CleanupResources();
			_processX2.CleanupResources();
			RegistryHelper.DeleteRegistryEntry();
			DeletePath();
		}
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = value.Trim().Trim('"');
		if (!value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return value + ".exe";
		}
		return value;
	}

	private static void EnsureDirectory()
	{
		try
		{
			string text = GetText();
			Version version = _version;
			Version version2 = ResolveVersion(text);
			if (File.Exists(text))
			{
				if (!(version != null) || (!(version2 == null) && !(version > version2)))
				{
					return;
				}
				DeletePathString(text);
			}
			string directoryName = Path.GetDirectoryName(text);
			if (!string.IsNullOrWhiteSpace(directoryName))
			{
				Directory.CreateDirectory(directoryName);
				FileUtilsService.CleanupResources("BoosterX", directoryName, "Resources.Embedded.Exes", "ProcessX.exe", flag4: false);
			}
		}
		catch
		{
		}
	}

	private static void DeletePath()
	{
		try
		{
			string text = GetText();
			DeletePathString(text);
			string directoryName = Path.GetDirectoryName(text);
			if (!string.IsNullOrWhiteSpace(directoryName) && Directory.Exists(directoryName) && !Directory.EnumerateFileSystemEntries(directoryName).Any())
			{
				Directory.Delete(directoryName, recursive: false);
			}
		}
		catch
		{
		}
	}

	private static void DeletePathString(string value)
	{
		try
		{
			if (File.Exists(value))
			{
				File.Delete(value);
			}
		}
		catch
		{
		}
	}

	private static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text52, "ProcessX.exe");
	}

	private static Version ResolveVersion(string value)
	{
		try
		{
			Version result;
			if (!string.IsNullOrWhiteSpace(value) && File.Exists(value))
			{
				return Version.TryParse(FileVersionInfo.GetVersionInfo(value)?.FileVersion, out result) ? result : null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private static bool TryGetValue(IReadOnlyCollection<string> items, out List<string> items2)
	{
		items2 = new List<string>();
		if (items != null && items.Count != 0)
		{
			ObservableCollection<ExeNameModel> exeNameModel = AppSettings.ProcessX.GetExeNameModel();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in items)
			{
				string value = FormatText(item);
				if (!string.IsNullOrWhiteSpace(value))
				{
					string text = FormatText2(value);
					if (string.IsNullOrWhiteSpace(text))
					{
						text = FormatTextString(value, exeNameModel);
					}
					if (!string.IsNullOrWhiteSpace(text))
					{
						if (hashSet.Add(text))
						{
							items2.Add(text);
						}
						continue;
					}
					items2.Clear();
					return false;
				}
				return false;
			}
			if (items2.Count == hashSet.Count)
			{
				return items2.Count > 0;
			}
			return false;
		}
		return false;
	}

	private static string FormatTextString(string value, IEnumerable<ExeNameModel> items)
	{
		if (!string.IsNullOrWhiteSpace(value) && items != null)
		{
			foreach (ExeNameModel item in items)
			{
				if (item != null && Matches(value, item))
				{
					string text = FormatText2(item.ExecutablePath);
					if (!string.IsNullOrWhiteSpace(text))
					{
						return text;
					}
				}
			}
			return null;
		}
		return null;
	}

	private static bool Matches(string value, ExeNameModel exeNameModel)
	{
		if (!string.IsNullOrWhiteSpace(value) && exeNameModel != null)
		{
			string a = FormatText(value);
			if (!string.Equals(a, FormatText(exeNameModel.ExeName), StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(a, FormatText(exeNameModel.GetText()), StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	private static string FormatText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string text = Environment.ExpandEnvironmentVariables(value.Trim().Trim('"'));
		if (!Path.IsPathRooted(text))
		{
			return null;
		}
		return text;
	}

	private static string FormatText3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = value.Trim().Trim('"');
		string value2 = text;
		if (text.IndexOf('\\') >= 0 || text.IndexOf('/') >= 0 || text.IndexOf(':') >= 0)
		{
			value2 = Path.GetFileName(text);
		}
		return FormatText(value2);
	}
}
