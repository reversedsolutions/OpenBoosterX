using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using PIManagerX;

namespace BoosterX.Core;

internal static class BcdeditHelper
{
	private sealed class SubEntry
	{
		private readonly string _text;

		private readonly string _text2;

		public SubEntry(string value, string text)
		{
			_text = value;
			_text2 = text;
		}

		internal string GetText()
		{
			return _text;
		}

		internal string GetText2()
		{
			return _text2;
		}
	}

	internal struct Entry : IEquatable<Entry>
	{
		private int _number;

		private string _text;

		public Entry(int value, string text)
		{
			_number = value;
			_text = text;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("ProcessResult");
			stringBuilder.Append(" { ");
			if (BuildText(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		private bool BuildText(StringBuilder builder)
		{
			builder.Append("ExitCode = ");
			builder.Append(GetNumber().ToString());
			builder.Append(", Output = ");
			builder.Append((object)GetText());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Entry entry, Entry entry2)
		{
			return !(entry == entry2);
		}

		[CompilerGenerated]
		public static bool operator ==(Entry entry, Entry entry2)
		{
			return entry.Equals(entry2);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(_number) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_text);
		}

		[CompilerGenerated]
		public override bool Equals(object value)
		{
			if (value is Entry)
			{
				return Equals((Entry)value);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Entry entry)
		{
			if (EqualityComparer<int>.Default.Equals(_number, entry._number))
			{
				return EqualityComparer<string>.Default.Equals(_text, entry._text);
			}
			return false;
		}

		bool IEquatable<Entry>.Equals(Entry entry)
		{

			return this.Equals(entry);
		}

		public void TryResolve(out int value, out string text)
		{
			value = GetNumber();
			text = GetText();
		}
	}

	private sealed class SubEntry2
	{
		private readonly IReadOnlyList<string> _readOnlyList;

		public SubEntry2(IReadOnlyList<string> items)
		{
			_readOnlyList = items;
		}

		internal IReadOnlyList<string> GetReadOnlyList()
		{
			return _readOnlyList;
		}
	}

	private static readonly Regex _regex = new Regex("\\{[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\\}", RegexOptions.Compiled);

	internal static IReadOnlyList<CoreController9> GetCoreController9()
	{
		string b = MatchPattern();
		using ManagementObject managementObject = GetManagementObject();
		Dictionary<string, SubEntry> dictionary = ResolveDictionary(managementObject);
		List<CoreController9> list = new List<CoreController9>();
		foreach (string item in ResolveString(managementObject, 603979777u))
		{
			string text = MatchPatternString(item);
			if (text != null && !string.Equals(text, b, StringComparison.OrdinalIgnoreCase) && dictionary.TryGetValue(text, out var value))
			{
				string text2 = FormatText2(value.GetText2());
				string text3 = (string.IsNullOrWhiteSpace(text2) ? FormatTextString(text) : text2);
				CoreController9 coreController = new CoreController9();
				coreController.SetText(text);
				coreController.SetTextString(value.GetText() + " — " + text3);
				list.Add(coreController);
			}
		}
		return list;
	}

	internal static void RunAction(string value)
	{
		string text = MatchPatternString(value);
		if (text != null && GetCoreController9().Any((CoreController9 coreController5) => string.Equals(coreController5.GetText(), text, StringComparison.OrdinalIgnoreCase)))
		{
			SubEntry2 subEntry = CreateSubEntry2();
			Entry entry = LaunchProcess("bcdedit.exe", "/bootsequence " + text);
			if (entry.GetNumber() != 0)
			{
				throw new Win32Exception(entry.GetNumber(), "bcdedit failed: " + entry.GetText());
			}
			Entry entry2 = LaunchProcess("shutdown.exe", "/r /t 0");
			if (entry2.GetNumber() != 0)
			{
				bool flag = false;
				try
				{
					ApplySubEntry2(subEntry, text);
				}
				catch (Exception exception)
				{
					flag = true;
					AppLogger.Error("Failed to restore the previous boot sequence.", exception);
				}
				throw new BoosterXException16("shutdown failed: " + entry2.GetText(), flag, new Win32Exception(entry2.GetNumber()));
			}
			return;
		}
		throw new BoosterXException4("The selected Windows boot entry is no longer available.");
	}

	private static Dictionary<string, SubEntry> ResolveDictionary(ManagementObject managementObject)
	{
		using ManagementBaseObject managementBaseObject = managementObject.GetMethodParameters("EnumerateObjects");
		managementBaseObject["Type"] = 270532611u;
		using ManagementBaseObject managementBaseObject2 = managementObject.InvokeMethod("EnumerateObjects", managementBaseObject, null) ?? throw new InvalidOperationException("The BCD provider returned no loader enumeration result.");
		if (!(bool)managementBaseObject2["ReturnValue"])
		{
			throw new InvalidOperationException("The BCD provider failed to enumerate Windows loaders.");
		}
		Dictionary<string, SubEntry> dictionary = new Dictionary<string, SubEntry>(StringComparer.OrdinalIgnoreCase);
		if (!(managementBaseObject2["Objects"] is ManagementBaseObject[] array))
		{
			return dictionary;
		}
		ManagementBaseObject[] array2 = array;
		foreach (ManagementBaseObject managementBaseObject3 in array2)
		{
			using (managementBaseObject3)
			{
				using ManagementObject managementObject2 = ResolveManagementObjectManagementScope(managementObject.Scope, managementBaseObject3, null);
				string text = MatchPatternString(managementObject2["Id"]?.ToString());
				if (text != null)
				{
					dictionary[text] = new SubEntry(FormatText(managementObject2), FormatTextManagementObject(managementObject2));
				}
			}
		}
		return dictionary;
	}

	private static string FormatText(ManagementObject managementObject)
	{
		using ManagementBaseObject managementBaseObject = ResolveManagementBaseObject(managementObject, 301989892u);
		string text = managementBaseObject?["String"]?.ToString();
		return string.IsNullOrWhiteSpace(text) ? LocalizationService.GetString("DualBootScriptUnknownOs") : text;
	}

	private static string FormatTextManagementObject(ManagementObject managementObject)
	{
		using ManagementBaseObject managementBaseObject = ResolveManagementBaseObject(managementObject, 553648129u);
		if (managementBaseObject?["Device"] is ManagementBaseObject managementBaseObject2)
		{
			using (managementBaseObject2)
			{
				return managementBaseObject2["Path"]?.ToString();
			}
		}
		return null;
	}

	private static ManagementBaseObject ResolveManagementBaseObject(ManagementObject managementObject, uint count)
	{
		using ManagementBaseObject managementBaseObject = managementObject.GetMethodParameters("GetElement");
		managementBaseObject["Type"] = count;
		ManagementBaseObject managementBaseObject2;
		try
		{
			managementBaseObject2 = managementObject.InvokeMethod("GetElement", managementBaseObject, null);
		}
		catch (ManagementException ex) when (ex.ErrorCode == ManagementStatus.NotFound)
		{
			return null;
		}
		catch (COMException ex2) when (Validate(ex2.HResult))
		{
			return null;
		}
		if (managementBaseObject2 != null)
		{
			using (managementBaseObject2)
			{
				return ((bool)managementBaseObject2["ReturnValue"]) ? (managementBaseObject2["Element"] as ManagementBaseObject) : null;
			}
		}
		return null;
	}

	internal static bool Validate(int value)
	{
		if (value != -2147217406)
		{
			return value == -805305819;
		}
		return true;
	}

	private static IReadOnlyList<string> ResolveString(ManagementObject managementObject, uint count)
	{
		using ManagementObject managementObject2 = ResolveManagementObject(managementObject, "{9dea862c-5cdd-4e70-acc1-f32b344d4795}");
		using ManagementBaseObject managementBaseObject = ResolveManagementBaseObject(managementObject2, count);
		return (managementBaseObject?["Ids"] is string[] array) ? array : Array.Empty<string>();
	}

	private static SubEntry2 CreateSubEntry2()
	{
		using ManagementObject managementObject = GetManagementObject();
		return new SubEntry2(ResolveString(managementObject, 603979778u));
	}

	private static void ApplySubEntry2(SubEntry2 subEntry2, string text)
	{
		string text2 = ((subEntry2.GetReadOnlyList().Count > 0) ? ("/bootsequence " + string.Join(" ", subEntry2.GetReadOnlyList())) : ("/bootsequence " + text + " /remove"));
		Entry entry = LaunchProcess("bcdedit.exe", text2);
		if (entry.GetNumber() != 0)
		{
			throw new Win32Exception(entry.GetNumber(), "bcdedit rollback failed: " + entry.GetText());
		}
	}

	private static ManagementObject GetManagementObject()
	{
		ConnectionOptions options = new ConnectionOptions
		{
			EnablePrivileges = true,
			Impersonation = ImpersonationLevel.Impersonate
		};
		ManagementScope managementScope = new ManagementScope("\\\\.\\root\\WMI", options);
		managementScope.Connect();
		ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("BcdStore"), null);
		try
		{
			using ManagementBaseObject managementBaseObject = managementClass.GetMethodParameters("OpenStore");
			managementBaseObject["File"] = string.Empty;
			using ManagementBaseObject managementBaseObject2 = managementClass.InvokeMethod("OpenStore", managementBaseObject, null) ?? throw new InvalidOperationException("The BCD provider returned no store result.");
			if (!(bool)managementBaseObject2["ReturnValue"])
			{
				throw new InvalidOperationException("The BCD provider failed to open the system store.");
			}
			return ResolveManagementObjectManagementScope(managementScope, managementBaseObject2["Store"] as ManagementBaseObject, "BcdStore.FilePath=\"\"");
		}
		finally
		{
			((IDisposable)managementClass).Dispose();
		}
	}

	private static ManagementObject ResolveManagementObject(ManagementObject managementObject, string text)
	{
		using ManagementBaseObject managementBaseObject = managementObject.GetMethodParameters("OpenObject");
		managementBaseObject["Id"] = text;
		using ManagementBaseObject managementBaseObject2 = managementObject.InvokeMethod("OpenObject", managementBaseObject, null) ?? throw new InvalidOperationException("The BCD provider returned no object result.");
		if (!(bool)managementBaseObject2["ReturnValue"])
		{
			throw new InvalidOperationException("The BCD provider failed to open " + text + ".");
		}
		return ResolveManagementObjectManagementScope(managementObject.Scope, managementBaseObject2["Object"] as ManagementBaseObject, null);
	}

	private static ManagementObject ResolveManagementObjectManagementScope(ManagementScope managementScope, ManagementBaseObject managementBaseObject, string text2)
	{
		string text3 = managementBaseObject?["__RELPATH"]?.ToString();
		if (string.IsNullOrWhiteSpace(text3))
		{
			text3 = text2;
		}
		if (string.IsNullOrWhiteSpace(text3))
		{
			throw new InvalidOperationException("The BCD provider returned an object without a path.");
		}
		ManagementObject managementObject = new ManagementObject(managementScope, new ManagementPath(text3), null);
		managementObject.Get();
		return managementObject;
	}

	private static string MatchPattern()
	{
		Entry entry = LaunchProcess("bcdedit.exe", "/enum {current} /v");
		if (entry.GetNumber() != 0)
		{
			throw new Win32Exception(entry.GetNumber(), "bcdedit enumeration failed: " + entry.GetText());
		}
		Match match = _regex.Match(entry.GetText());
		if (!match.Success)
		{
			throw new InvalidOperationException("The current Windows boot loader identifier was not found.");
		}
		return match.Value.ToLowerInvariant();
	}

	private static string MatchPatternString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		Match match = _regex.Match(value);
		if (!match.Success)
		{
			return null;
		}
		return match.Value.ToLowerInvariant();
	}

	private static string FormatTextString(string value)
	{
		string text = value.Trim('{', '}');
		if (text.Length > 8)
		{
			return "{" + text.Substring(0, 8) + "…}";
		}
		return "{" + text + "}";
	}

	private static string FormatText2(string value)
	{
		string text = FormatText3(value);
		if (text == null)
		{
			return null;
		}
		try
		{
			DriveInfo driveInfo = new DriveInfo(text);
			return string.IsNullOrWhiteSpace(driveInfo.VolumeLabel) ? text : (text + " (" + driveInfo.VolumeLabel + ")");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to read the volume label for " + text + ".", exception);
			return text;
		}
	}

	private static string FormatText3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		if (value.Length >= 2 && value[1] == ':')
		{
			return value.Substring(0, 2).ToUpperInvariant();
		}
		string[] logicalDrives = Directory.GetLogicalDrives();
		int num = 0;
		string text;
		while (true)
		{
			if (num < logicalDrives.Length)
			{
				text = logicalDrives[num].Substring(0, 2);
				string[] dosDeviceTargets = PManagerX.GetDosDeviceTargets(text);
				if (dosDeviceTargets.Length != 0 && string.Equals(dosDeviceTargets[0], value, StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return text.ToUpperInvariant();
	}

	private static Entry LaunchProcess(string value, string text)
	{
		string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), value);
		StringBuilder builder = new StringBuilder();
		using Process process = new Process
		{
			StartInfo = new ProcessStartInfo
			{
				FileName = text2,
				Arguments = text,
				CreateNoWindow = true,
				RedirectStandardError = true,
				RedirectStandardOutput = true,
				UseShellExecute = false
			}
		};
		process.OutputDataReceived += delegate(object value2, DataReceivedEventArgs e2P1)
		{
			if (e2P1.Data != null)
			{
				builder.AppendLine(e2P1.Data);
			}
		};
		process.ErrorDataReceived += delegate(object value3, DataReceivedEventArgs e3P1)
		{
			if (e3P1.Data != null)
			{
				builder.AppendLine(e3P1.Data);
			}
		};
		if (!process.Start())
		{
			throw new InvalidOperationException("Unable to start " + text2 + ".");
		}
		process.BeginOutputReadLine();
		process.BeginErrorReadLine();
		process.WaitForExit();
		return new Entry(process.ExitCode, builder.ToString().Trim());
	}
}
