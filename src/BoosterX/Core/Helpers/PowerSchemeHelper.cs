using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class PowerSchemeHelper
{
	private sealed class SubEntry
	{
		private readonly string _text;

		private readonly string _text2;

		private readonly string _text3;

		private readonly IReadOnlyList<NameItem> _readOnlyList;

		internal SubEntry(string value, string text, string text2, IReadOnlyList<NameItem> items)
		{
			_text = value;
			_text2 = text;
			_text3 = text2;
			_readOnlyList = items;
		}

		internal string GetText()
		{
			return _text;
		}

		internal string GetText2()
		{
			return _text2;
		}

		internal string GetText3()
		{
			return _text3;
		}

		internal IReadOnlyList<NameItem> GetReadOnlyList()
		{
			return _readOnlyList;
		}
	}

	internal sealed class NameItem
	{
		private readonly string _text;

		private readonly string _text2;

		private readonly uint _uInt32;

		internal string Name { get; }

		internal NameItem(string value, string text, uint count2, string text3)
		{
			_text = value;
			_text2 = text;
			_uInt32 = count2;
			Name = text3;
		}

		internal string GetText()
		{
			return _text;
		}

		internal string GetText2()
		{
			return _text2;
		}

		internal uint GetUInt32()
		{
			return _uInt32;
		}
	}

	private static readonly IReadOnlyList<NameItem> _list = new BoosterX.Core.ArrayReadOnlyList<NameItem>(new NameItem[21]
	{
		CreateNameItem("2a737441-1930-4402-8d77-b2bebba308a3", "48e6b7a6-50f5-4782-a5d4-53bb8f07e226", 0u, "USB selective suspend"),
		CreateNameItem("501a4d13-42af-4429-9fd1-a8218c268e20", "ee12f906-d277-404b-b6da-e5fa1a576df5", 0u, "PCIe link state power management"),
		CreateNameItem("48672f38-7a9a-4bb2-8bf8-3d85be19de4e", "73cde64d-d720-4bb2-a860-c755afe77ef2", 10000u, "Interrupt steering target load"),
		CreateNameItem("48672f38-7a9a-4bb2-8bf8-3d85be19de4e", "d6ba4903-386f-4c2c-8adb-5c21b3328d25", 0u, "Interrupt steering unparked time trigger"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "8baa4a8a-14c6-4451-8e8b-14bdbd197537", 1u, "Processor autonomous mode"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "be337238-0d82-4146-a960-4f3749d470c7", 2u, "Processor boost mode"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "36687f9e-e3a5-4dbf-b1dc-15eb381c6863", 0u, "Processor EPP"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "36687f9e-e3a5-4dbf-b1dc-15eb381c6864", 0u, "Processor EPP class 1"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "893dee8e-2bef-41e0-89c6-b55d0929964c", 100u, "Minimum processor state"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "893dee8e-2bef-41e0-89c6-b55d0929964d", 100u, "Minimum processor state class 1"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "bc5038f7-23e0-4960-96da-33abaf5935ec", 100u, "Maximum processor state"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "bc5038f7-23e0-4960-96da-33abaf5935ed", 100u, "Maximum processor state class 1"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "0cc5b647-c1df-4637-891a-dec35c318583", 100u, "Core parking minimum cores"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "0cc5b647-c1df-4637-891a-dec35c318584", 100u, "Core parking minimum cores class 1"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "93b8b6dc-0698-4d1c-9ee4-0644e900c85d", 2u, "Long thread scheduling policy"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "bae08b81-2d5e-4688-ad6a-13243356654b", 1u, "Short thread scheduling policy"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "06cadf0e-64ed-448a-8927-ce7bf90eb35d", 1u, "Performance increase threshold"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "06cadf0e-64ed-448a-8927-ce7bf90eb35e", 1u, "Performance increase threshold class 1"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "12a0ab44-fe28-4fa9-b3bd-4b64f44960a6", 1u, "Performance decrease threshold"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "12a0ab44-fe28-4fa9-b3bd-4b64f44960a7", 1u, "Performance decrease threshold class 1"),
		CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "4d2b0152-7d5c-498b-88e2-34345392a2c5", 5000u, "Processor performance check interval")
	});

	private static readonly IReadOnlyList<NameItem> _list2;

	static PowerSchemeHelper()
	{
		IReadOnlyList<NameItem> list = _list;
		int num = 0;
		NameItem[] array = new NameItem[8 + list.Count];
		foreach (NameItem item in list)
		{
			array[num] = item;
			num++;
		}
		array[num] = CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "be337238-0d82-4146-a960-4f3749d470c7", 1u, "Processor boost mode");
		num++;
		array[num] = CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "36687f9e-e3a5-4dbf-b1dc-15eb381c6863", 10u, "Processor EPP");
		num++;
		array[num] = CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "36687f9e-e3a5-4dbf-b1dc-15eb381c6864", 20u, "Processor EPP class 1");
		num++;
		array[num] = CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "893dee8e-2bef-41e0-89c6-b55d0929964c", 5u, "Minimum processor state");
		num++;
		array[num] = CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "893dee8e-2bef-41e0-89c6-b55d0929964d", 5u, "Minimum processor state class 1");
		num++;
		array[num] = CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "0cc5b647-c1df-4637-891a-dec35c318583", 50u, "Core parking minimum cores");
		num++;
		array[num] = CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "0cc5b647-c1df-4637-891a-dec35c318584", 25u, "Core parking minimum cores class 1");
		num++;
		array[num] = CreateNameItem("54533251-82be-4824-96c1-47b60b740d00", "bae08b81-2d5e-4688-ad6a-13243356654b", 5u, "Short thread scheduling policy");
		_list2 = new BoosterX.Core.ArrayReadOnlyList<NameItem>(array);
	}

	internal static void LaunchProcess(string value, string text)
	{
		SubEntry subEntry = ResolveSubEntry(value, text);
		if (!string.Equals(value, subEntry.GetText(), StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("Unexpected source " + value + " for BoosterX power scheme target " + text + ".");
		}
		string text2 = Guid.NewGuid().ToString("N");
		string text3 = Path.Combine(DisabledDevicesService.Text11, "BoosterX.PowerScheme." + text2 + ".cmd");
		string text4 = Path.Combine(DisabledDevicesService.Text11, "BoosterX.PowerScheme." + text2 + ".log");
		Directory.CreateDirectory(DisabledDevicesService.Text11);
		File.WriteAllLines(text3, ResolveString(subEntry, text4), Encoding.ASCII);
		AppLogger.Info("[PowerScheme] start; source=" + value + "; target=" + text + "; profile=" + (subEntry.GetText3() ?? "native"));
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = (Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe"),
				Arguments = "/d /c \"\"" + text3 + "\"\"",
				Verb = "runas",
				UseShellExecute = true,
				WindowStyle = ProcessWindowStyle.Hidden
			});
			if (process == null)
			{
				throw new InvalidOperationException("Failed to start power scheme provisioner.");
			}
			process.WaitForExit();
			string text5 = (File.Exists(text4) ? File.ReadAllText(text4, Encoding.Default).Trim() : "Power scheme log was not created.");
			if (process.ExitCode != 0)
			{
				AppLogger.Warn($"[PowerScheme] failed; exitCode={process.ExitCode}; source={value}; target={text}; log={text5}");
				throw new InvalidOperationException($"Power scheme provisioning failed with exit code {process.ExitCode}.");
			}
			AppLogger.Info("[PowerScheme] completed; source=" + value + "; target=" + text + "; log=" + text5);
		}
		finally
		{
			DeletePath(text3);
			DeletePath(text4);
		}
	}

	private static SubEntry ResolveSubEntry(string value, string text)
	{
		return text.ToLowerInvariant() switch
		{
			"77777777-7777-7777-7777-777777777777" => new SubEntry("e9a42b02-d5df-448d-aa00-03f14749eb61", text, "PowerX v3.1", _list2), 
			"66666666-6666-6666-6666-666666666666" => new SubEntry("e9a42b02-d5df-448d-aa00-03f14749eb61", text, "PowerX v2.1", _list), 
			"44444444-4444-4444-4444-444444444444" => CreateSubEntry("a1841308-3541-4fab-bc81-f71556f20b4a", text), 
			"33333333-3333-3333-3333-333333333333" => CreateSubEntry("381b4222-f694-41f0-9685-ff5bb260df2e", text), 
			"22222222-2222-2222-2222-222222222222" => CreateSubEntry("8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", text), 
			"11111111-1111-1111-1111-111111111111" => CreateSubEntry("e9a42b02-d5df-448d-aa00-03f14749eb61", text), 
			_ => throw new InvalidOperationException("Unknown BoosterX power scheme target: " + text), 
		};
	}

	private static SubEntry CreateSubEntry(string value, string text)
	{
		return new SubEntry(value, text, null, Array.Empty<NameItem>());
	}

	private static IEnumerable<string> ResolveString(SubEntry subEntry, string text)
	{
		string text2 = Guid.NewGuid().ToString("D");
		List<string> list = new List<string>();
		list.Add("@echo off");
		list.Add("setlocal");
		list.Add("set \"LOG=" + text + "\"");
		list.Add("> \"%LOG%\" echo [START] source=" + subEntry.GetText() + " target=" + subEntry.GetText2() + " temporary=" + text2);
		list.Add("powercfg /duplicatescheme " + subEntry.GetText() + " " + text2 + " >> \"%LOG%\" 2>&1");
		list.Add("if errorlevel 1 goto :fail");
		list.Add("powercfg /list | findstr /i /c:\"" + subEntry.GetText2() + "\" >nul");
		list.Add("if not errorlevel 1 (");
		list.Add("  powercfg /getactivescheme | findstr /i /c:\"" + subEntry.GetText2() + "\" >nul");
		list.Add("  if not errorlevel 1 (");
		list.Add("    powercfg /setactive " + text2 + " >> \"%LOG%\" 2>&1");
		list.Add("    if errorlevel 1 goto :fail");
		list.Add("  )");
		list.Add("  powercfg /delete " + subEntry.GetText2() + " >> \"%LOG%\" 2>&1");
		list.Add("  if errorlevel 1 goto :fail");
		list.Add(")");
		list.Add("powercfg /duplicatescheme " + text2 + " " + subEntry.GetText2() + " >> \"%LOG%\" 2>&1");
		list.Add("if errorlevel 1 goto :fail");
		List<string> list2 = list;
		if (!string.IsNullOrEmpty(subEntry.GetText3()))
		{
			list2.Add("powercfg /changename " + subEntry.GetText2() + " \"" + subEntry.GetText3() + "\" >> \"%LOG%\" 2>&1");
			list2.Add("if errorlevel 1 goto :fail");
		}
		foreach (NameItem item in ResolveNameItem(subEntry.GetReadOnlyList()))
		{
			list2.Add($"powercfg /setacvalueindex {subEntry.GetText2()} {item.GetText()} {item.GetText2()} {item.GetUInt32()} >> \"%LOG%\" 2>&1");
			list2.Add($"if errorlevel 1 (echo [SKIP] {item.Name}>> \"%LOG%\") else (echo [OK] {item.Name}={item.GetUInt32()}>> \"%LOG%\")");
		}
		list2.Add("powercfg /setactive " + subEntry.GetText2() + " >> \"%LOG%\" 2>&1");
		list2.Add("if errorlevel 1 goto :fail");
		list2.Add("powercfg /delete " + text2 + " >> \"%LOG%\" 2>&1");
		list2.Add("echo [SUCCESS]>> \"%LOG%\"");
		list2.Add("exit /b 0");
		list2.Add(":fail");
		list2.Add("set \"POWER_EXIT=%ERRORLEVEL%\"");
		list2.Add("echo [FAILED] exitCode=%POWER_EXIT%>> \"%LOG%\"");
		list2.Add("exit /b %POWER_EXIT%");
		return list2;
	}

	private static IEnumerable<NameItem> ResolveNameItem(IReadOnlyList<NameItem> items)
	{
		Dictionary<string, NameItem> dictionary = new Dictionary<string, NameItem>();
		foreach (NameItem item in items)
		{
			dictionary[item.GetText() + "|" + item.GetText2()] = item;
		}
		return dictionary.Values;
	}

	private static NameItem CreateNameItem(string value, string text, uint count2, string text3)
	{
		return new NameItem(value, text, count2, text3);
	}

	private static void DeletePath(string value)
	{
		try
		{
			if (File.Exists(value))
			{
				File.Delete(value);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PowerScheme] Failed to delete temporary file: " + value, exception);
		}
	}
}
