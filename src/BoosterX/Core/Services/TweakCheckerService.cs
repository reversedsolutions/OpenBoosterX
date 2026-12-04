using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.ServiceProcess;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.EventX;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class TweakCheckerService
{
	private static RegistryKey _registryKey;

	private static bool? _isEnabled;

	private static bool? _isEnabled2;

	private static bool? _isEnabled3;

	private static bool? _isEnabled4;

	internal static bool ContainsItem(IsEditableDto isEditableDto)
	{
		bool flag = CreateBoolean(isEditableDto);
		if (!IsValidIsEditableDto(isEditableDto, AppSettings.Stored.GetShowExperimentalTweaks().GetValueOrDefault(), LicenseStateStore.IsProActive()))
		{
			return false;
		}
		if (!IsValidIsEditableDto3(isEditableDto) && !AppSettings.Stored.GetShowHiddenTweaks().GetValueOrDefault())
		{
			return false;
		}
		if (isEditableDto.NoSupport.Count == 0)
		{
			if (flag)
			{
				return AppSettings.Stored.GetShowHiddenTweaks().GetValueOrDefault();
			}
			return true;
		}
		if (isEditableDto.NoSupport.Contains("ADVANCEDUSER"))
		{
			if (AppSettings.Stored.GetAdvancedUserTweaks().GetValueOrDefault() && LicenseStateStore.IsProActive())
			{
				if (flag)
				{
					return AppSettings.Stored.GetShowHiddenTweaks().GetValueOrDefault();
				}
				return true;
			}
			return false;
		}
		if (AppSettings.Stored.GetShowHiddenTweaks().GetValueOrDefault())
		{
			return true;
		}
		if (flag)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("DUALBOOT") && !WmiQueryHelper.Validate())
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("CHECKVISUALSTUDIO") && !Validate3())
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("CHECKVSCODE") && !Validate2())
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("CHECKONEDRIVE") && !Validate4())
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("CHECKCORTANA") && !Validate5())
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("ONLYINTELORNVIDIA") && BackEndService.IsEnabled9)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("AMD") && !BackEndService.IsEnabled8)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("ONLYNVIDIA") && !BackEndService.IsEnabled19)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("INTELK") && BackEndService.IsEnabled10)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("OLD"))
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("22H2+") && BackEndService.IsEnabled12)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("21H2-") && !BackEndService.IsEnabled12)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("W11") && BackEndService.IsEnabled4)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("W10") && BackEndService.IsEnabled5)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("LAPTOP") && BackEndService.IsEnabled6)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("HAGS") && !BackEndService.IsEnabled7)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("PC") && !BackEndService.IsEnabled6)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("HDD") && !BackEndService.IsEnabled11)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("UCPD") && !BackEndService.IsEnabled13)
		{
			return false;
		}
		if ((isEditableDto.NoSupport.Contains("SPECTREONBEST") || isEditableDto.NoSupport.Contains("SPECTREOFFBEST")) && !BackEndService.IsEnabled15)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("SPECTREONBEST") && !BackEndService.IsEnabled17)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("SPECTREOFFBEST") && BackEndService.IsEnabled17)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("MELTDOWN") && !BackEndService.IsEnabled14)
		{
			return false;
		}
		if (isEditableDto.NoSupport.Contains("DOWNFALL") && !BackEndService.IsEnabled16)
		{
			return false;
		}
		if (!Validate(isEditableDto.NoSupport))
		{
			return false;
		}
		return true;
	}

	internal static bool IsValidIsEditableDto(IsEditableDto isEditableDto, bool flag, bool flag2)
	{
		if (isEditableDto != null && isEditableDto.ContainsItem())
		{
			return flag && flag2;
		}
		return true;
	}

	internal static bool IsValidIsEditableDto2(IsEditableDto isEditableDto)
	{
		if (!CreateBoolean(isEditableDto) && IsValidIsEditableDto3(isEditableDto))
		{
			return ContainsItemString(isEditableDto.NoSupport);
		}
		return false;
	}

	internal static bool IsValidIsEditableDto3(IsEditableDto isEditableDto)
	{
		if (isEditableDto?.Tweaks != null)
		{
			return isEditableDto.Tweaks.Where((TweakTypeDto tweakTypeDto13) => tweakTypeDto13?.TweakType == "MDM").All((TweakTypeDto tweakTypeDto14) => WmiQueryHelper4.ReadRegistryValue(tweakTypeDto14.Path, tweakTypeDto14.Key).Validate());
		}
		return true;
	}

	internal static string FormatText(TweakTypeDto tweakTypeDto, CoreController17 coreController17)
	{
		if (coreController17 == null || !coreController17.Validate())
		{
			return "UNAVAILABLE";
		}
		string text = coreController17.GetNullable().Value.ToString(CultureInfo.InvariantCulture);
		ValueTypesDto valueTypesDto38 = tweakTypeDto?.Values?.FirstOrDefault((ValueTypesDto valueTypesDto37) => valueTypesDto37?.Value == text);
		if (valueTypesDto38?.ValueTypes == null)
		{
			return "UNAVAILABLE";
		}
		if (!valueTypesDto38.IsEnabled4)
		{
			if (!valueTypesDto38.IsEnabled)
			{
				if (!valueTypesDto38.IsEnabled5)
				{
					if (!valueTypesDto38.IsEnabled2)
					{
						return "OFF";
					}
					return "ON";
				}
				return "DEFAULT";
			}
			return "OPTIMAL";
		}
		return "BEST";
	}

	internal static bool IsValidTweakTypeDto(TweakTypeDto tweakTypeDto)
	{
		if (tweakTypeDto?.TweakType != "TASK")
		{
			return false;
		}
		if (TaskManagerService.TryGetValue(tweakTypeDto.Path, out var flag))
		{
			return !flag.HasValue;
		}
		return false;
	}

	internal static bool CreateBoolean(IsEditableDto isEditableDto)
	{
		return IsValidIsEditableDto4(isEditableDto, IsValidTweakTypeDto);
	}

	internal static bool IsValidIsEditableDto4(IsEditableDto isEditableDto, Func<TweakTypeDto, bool> selector)
	{
		if (isEditableDto != null && isEditableDto.Tweaks?.Count > 0)
		{
			return isEditableDto.Tweaks.All((TweakTypeDto tweakTypeDto39) => tweakTypeDto39?.TweakType == "TASK" && selector(tweakTypeDto39));
		}
		return false;
	}

	public static bool ContainsItemString(List<string> items)
	{
		if (items != null && items.Count != 0)
		{
			if (items.Contains("ONLYINTELORNVIDIA") && BackEndService.IsEnabled9)
			{
				return false;
			}
			if (items.Contains("AMD") && !BackEndService.IsEnabled8)
			{
				return false;
			}
			if (items.Contains("ONLYNVIDIA") && !BackEndService.IsEnabled19)
			{
				return false;
			}
			if (items.Contains("INTELK") && BackEndService.IsEnabled10)
			{
				return false;
			}
			if (items.Contains("OLD"))
			{
				return false;
			}
			if (items.Contains("22H2+") && BackEndService.IsEnabled12)
			{
				return false;
			}
			if (items.Contains("21H2-") && !BackEndService.IsEnabled12)
			{
				return false;
			}
			if (items.Contains("W11") && BackEndService.IsEnabled4)
			{
				return false;
			}
			if (items.Contains("W10") && BackEndService.IsEnabled5)
			{
				return false;
			}
			if (items.Contains("HAGS") && !BackEndService.IsEnabled7)
			{
				return false;
			}
			if (items.Contains("LAPTOP") && BackEndService.IsEnabled6)
			{
				return false;
			}
			if (items.Contains("HDD") && !BackEndService.IsEnabled11)
			{
				return false;
			}
			if (items.Contains("UCPD") && !BackEndService.IsEnabled13)
			{
				return false;
			}
			if ((items.Contains("SPECTREONBEST") || items.Contains("SPECTREOFFBEST")) && !BackEndService.IsEnabled15)
			{
				return false;
			}
			if (items.Contains("SPECTREONBEST") && !BackEndService.IsEnabled17)
			{
				return false;
			}
			if (items.Contains("SPECTREOFFBEST") && BackEndService.IsEnabled17)
			{
				return false;
			}
			if (items.Contains("MELTDOWN") && !BackEndService.IsEnabled14)
			{
				return false;
			}
			if (items.Contains("DOWNFALL") && !BackEndService.IsEnabled16)
			{
				return false;
			}
			if (items.Contains("CHECKVISUALSTUDIO") && !Validate3())
			{
				return false;
			}
			if (items.Contains("CHECKVSCODE") && !Validate2())
			{
				return false;
			}
			if (items.Contains("CHECKONEDRIVE") && !Validate4())
			{
				return false;
			}
			if (items.Contains("CHECKCORTANA") && !Validate5())
			{
				return false;
			}
			if (!Validate(items))
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private static bool Validate(List<string> items)
	{
		if (items == null || items.Count == 0)
		{
			return true;
		}
		string text = items.FirstOrDefault((string value15) => value15.StartsWith("WINBUILD_"));
		if (text != null)
		{
			try
			{
				if (!WmiQueryHelper7.Validate(Convert.ToInt32(text.Split('_').Last())))
				{
					return false;
				}
			}
			catch
			{
				return false;
			}
		}
		string text2 = items.FirstOrDefault((string value16) => value16.StartsWith("WINBUILDMAX_"));
		if (text2 != null)
		{
			try
			{
				int num = Convert.ToInt32(text2.Split('_').Last());
				if (WmiQueryHelper7.ReadRegistryValue() > num)
				{
					return false;
				}
			}
			catch
			{
				return false;
			}
		}
		return true;
	}

	public static string FormatTextIsEditableDto(IsEditableDto isEditableDto, bool flag)
	{
		List<string> list = new List<string>();
		string text = string.Empty;
		foreach (TweakTypeDto tweak in isEditableDto.Tweaks)
		{
			try
			{
				string tweakType = tweak.TweakType;
				if (tweakType == null)
				{
					continue;
				}
				switch (tweakType.Length)
				{
				default:
					goto end_IL_0028;
				case 3:
					switch (tweakType[0])
					{
					default:
						goto end_IL_0028;
					case 'R':
						if (tweakType == "REG")
						{
							break;
						}
						goto end_IL_0028;
					case 'M':
						if (tweakType == "MDM")
						{
							string text2 = FormatText(tweak, WmiQueryHelper4.ReadRegistryValue(tweak.Path, tweak.Key));
							if (text2 == "UNAVAILABLE")
							{
								return text2;
							}
							list.Add(text2);
						}
						goto end_IL_0028;
					}
					break;
				case 4:
					switch (tweakType[0])
					{
					case 'W':
					{
						if (!(tweakType == "WABF"))
						{
							break;
						}
						if (!uint.TryParse(tweak.Path, out var result))
						{
							list.Add("DEFAULT");
							break;
						}
						bool? flag2 = WinABFeatureService.ResolveBoolean(result);
						if (!flag2.HasValue)
						{
							list.Add("DEFAULT");
						}
						else if (tweak.CreateBoolean())
						{
							list.Add(flag2.Value ? "BEST" : "DEFAULT");
						}
						else
						{
							list.Add(flag2.Value ? "DEFAULT" : "BEST");
						}
						break;
					}
					case 'T':
						if (tweakType == "TASK")
						{
							bool? flag3 = TaskManagerService.ResolveBoolean(tweak.Path);
							if (flag3.HasValue)
							{
								list.Add(flag3.Value ? "DEFAULT" : "BEST");
							}
						}
						break;
					case 'D':
						if (tweakType == "DISM")
						{
							list.Add(WinFeaturesService2.FormatText(tweak.Path, tweak.CreateBoolean()));
						}
						break;
					}
					goto end_IL_0028;
				case 6:
					switch (tweakType[0])
					{
					default:
						goto end_IL_0028;
					case 'R':
						if (tweakType == "REG_SZ")
						{
							break;
						}
						goto end_IL_0028;
					case 'D':
						if (tweakType == "DEVICE")
						{
							list.Add(RegistryService2.GetInstance().Validate(tweak.Path) ? "DEFAULT" : "BEST");
						}
						goto end_IL_0028;
					}
					break;
				case 7:
				{
					if (!(tweakType == "BCDEDIT"))
					{
						continue;
					}
					string value23 = BcdeditService.LaunchProcess(tweak.Path);
					foreach (ValueTypesDto value24 in tweak.Values)
					{
						if (value24.Value.Equals(value23, StringComparison.OrdinalIgnoreCase) && value24.ValueTypes.Contains("DEFAULT"))
						{
							list.Add("DEFAULT");
							break;
						}
					}
					goto end_IL_0028;
				}
				case 8:
					if (tweakType == "WEVTUTIL")
					{
						list.Add(WevtutilService.Validate(tweak.Path) ? "DEFAULT" : "BEST");
					}
					goto end_IL_0028;
				case 10:
					if (tweakType == "REG_BINARY")
					{
						break;
					}
					goto end_IL_0028;
				case 12:
					if (tweakType == "REG_MULTI_SZ")
					{
						break;
					}
					goto end_IL_0028;
				case 13:
					if (tweakType == "REG_EXPAND_SZ")
					{
						break;
					}
					goto end_IL_0028;
				case 5:
				case 9:
				case 11:
					goto end_IL_0028;
				}
				string text3 = RegistryService3.FormatTextString(tweak.Path, tweak.Key);
				if (tweak.Validate() && tweak.TweakType == "REG" && !text3.IsNullOrEmptyOrLiteralNull() && text3 != "Null")
				{
					text3 = Convert.ToString(Convert.ToInt32(text3), 16);
				}
				if (flag && text3 == "Null" && !tweak.Values.Any((ValueTypesDto valueTypesDto17) => valueTypesDto17.Value == "Null"))
				{
					list.Add("DEFAULT");
				}
				bool flag4 = false;
				foreach (ValueTypesDto value25 in tweak.Values)
				{
					if (value25.Value.Equals(text3, StringComparison.OrdinalIgnoreCase))
					{
						flag4 = true;
						if (isEditableDto.Type == "CUSTOM_VALUE" && !value25.ValueName.IsNullOrEmptyOrLiteralNull())
						{
							text = value25.ValueName;
							break;
						}
						if (value25.ValueTypes.Contains("OFF"))
						{
							list.Add("OFF");
						}
						if (value25.ValueTypes.Contains("ON"))
						{
							list.Add("ON");
						}
						if (value25.ValueTypes.Contains("BEST"))
						{
							list.Add("BEST");
						}
						else if (value25.ValueTypes.Contains("OPTIMAL"))
						{
							list.Add("OPTIMAL");
						}
						else
						{
							list.Add("DEFAULT");
						}
					}
				}
				if (!flag4 && isEditableDto.Type == "CUSTOM_VALUE")
				{
					if (text3 == "Null")
					{
						list.Add("DEFAULT");
					}
					else
					{
						list.Add("OWNVALUE");
					}
				}
				end_IL_0028:;
			}
			catch
			{
				list.Add("DEFAULT");
			}
		}
		if (isEditableDto.Type == "CUSTOM_VALUE" && !text.IsNullOrEmptyOrLiteralNull())
		{
			return text;
		}
		if (isEditableDto.CreateBoolean5())
		{
			if (!list.Any((string value18) => value18 == "OFF"))
			{
				return "BEST";
			}
			return "DEFAULT";
		}
		if (isEditableDto.CreateBoolean4())
		{
			if (!list.Any((string value19) => value19 == "ON"))
			{
				return "BEST";
			}
			return "DEFAULT";
		}
		if (list.Any((string value20) => value20 == "OWNVALUE"))
		{
			return "OWNVALUE";
		}
		if (!list.Any((string value21) => value21 == "DEFAULT") && list.Count != 0)
		{
			if (list.Any((string value22) => value22 == "OPTIMAL"))
			{
				return "OPTIMAL";
			}
			return "BEST";
		}
		return "DEFAULT";
	}

	public static string FormatText2(IsEditableDto isEditableDto)
	{
		string value = string.Empty;
		foreach (TweakTypeDto tweak in isEditableDto.Tweaks)
		{
			value = RegistryService3.FormatTextString(tweak.Path, tweak.Key);
		}
		try
		{
			return Convert.ToString(Convert.ToInt32(value), 16);
		}
		catch
		{
			return "Null";
		}
	}

	public static string FormatText3(IsEditableDto isEditableDto, string text)
	{
		try
		{
			return isEditableDto.Tweaks.First().Values.First((ValueTypesDto valueTypesDto43) => valueTypesDto43.ValueName == text).Value;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static string FormatTextString(string value)
	{
		return value switch
		{
			"HPET" => LaunchProcess3(), 
			"SYSMAIN" => ReadRegistryValue8(), 
			"SVCHOST" => GetText5(), 
			"MITWEAK" => QueryWmi2(), 
			"WUPDATES" => ReadRegistryValue2(), 
			"DOWNFALL" => ReadRegistryValueString("DOWNFALL"), 
			"VBSTWEAK" => QueryWmi(), 
			"MELTDOWN" => ReadRegistryValueString("MELTDOWN"), 
			"DEFENDER" => ReadRegistryValue11("WinDefend"), 
			"WFPTWEAK" => GetText(), 
			"RUNTRUSTED" => GetText3(), 
			"REMOVEFONTS" => ReadRegistryValue5(), 
			"SMARTSCREEN" => ReadRegistryValue6(), 
			"HYBERNATION" => ReadRegistryValue4(), 
			"HDCPDISABLE" => JsonTweakCustomRunService.Validate3() ? "BEST" : "DEFAULT", 
			"EDGEDEBLOAT" => GetText4(), 
			"WUPDATESPAUSE" => ReadRegistryValue3(), 
			"SPECTREONBEST" => ReadRegistryValueString("SPECTREONBEST"), 
			"NVIDIAPSTATES" => JsonTweakCustomRunService.GetText(), 
			"SPECTREOFFBEST" => ReadRegistryValueString("SPECTREOFFBEST"), 
			"RESERVEDSTORAGE" => LaunchProcess2(), 
			"ONEDRIVEDEBLOAT" => ReadRegistryValue10(), 
			"DEFENDERDEBLOAT" => ReadRegistryValue9(), 
			"DEVTELEMETRYOPTOUT" => GetText2(), 
			"RAMCACHECONTEXTMENU" => TaskmgrHelper.Validate() ? "BEST" : "DEFAULT", 
			"DUALBOOTCONTEXTMENU" => MsconfigHelper.Validate() ? "BEST" : "DEFAULT", 
			"POWERSCHEMECONTEXTMENU" => ProcessHelper.Validate() ? "BEST" : "DEFAULT", 
			"JUNKCLEANUPCONTEXTMENU" => CleanmgrHelper.Validate() ? "BEST" : "DEFAULT", 
			_ => "DEFAULT", 
		};
	}

	private static string GetText()
	{
		try
		{
			return WfpManager.IsEnabled() ? "BEST" : "DEFAULT";
		}
		catch
		{
			return "DEFAULT";
		}
	}

	private static bool Validate2()
	{
		if (_isEnabled2.HasValue)
		{
			return _isEnabled2.Value;
		}
		_isEnabled2 = File.Exists(Environment.ExpandEnvironmentVariables("%LOCALAPPDATA%\\Programs\\Microsoft VS Code\\Code.exe")) || File.Exists(Environment.ExpandEnvironmentVariables("%ProgramW6432%\\Microsoft VS Code\\Code.exe")) || File.Exists(Environment.ExpandEnvironmentVariables("%ProgramFiles%\\Microsoft VS Code\\Code.exe")) || File.Exists(Environment.ExpandEnvironmentVariables("%ProgramFiles(x86)%\\Microsoft VS Code\\Code.exe"));
		return _isEnabled2.Value;
	}

	private static bool Validate3()
	{
		try
		{
			if (_isEnabled.HasValue)
			{
				return _isEnabled.Value;
			}
			try
			{
				_isEnabled = ReadRegistryValue(RegistryView.Registry64) || ReadRegistryValue(RegistryView.Registry32) || ReadRegistryValueRegistryView(RegistryView.Registry64) || ReadRegistryValueRegistryView(RegistryView.Registry32) || LaunchProcess();
			}
			catch
			{
				_isEnabled = false;
			}
			return _isEnabled.Value;
		}
		catch
		{
			return false;
		}
	}

	private static bool ReadRegistryValue(RegistryView registryView)
	{
		using RegistryKey registryKey2 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, registryView);
		RegistryKey registryKey = registryKey2.OpenSubKey("SOFTWARE\\Microsoft\\VisualStudio\\SxS\\VS7");
		try
		{
			if (registryKey == null)
			{
				return false;
			}
			return registryKey.GetValueNames().Any((string value10) => !string.IsNullOrWhiteSpace(registryKey.GetValue(value10)?.ToString()));
		}
		finally
		{
			if (registryKey != null)
			{
				((IDisposable)registryKey).Dispose();
			}
		}
	}

	private static bool ReadRegistryValueRegistryView(RegistryView registryView)
	{
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, registryView);
		using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\VisualStudio\\Setup\\Instances");
		if (registryKey2 == null)
		{
			return false;
		}
		string[] subKeyNames = registryKey2.GetSubKeyNames();
		foreach (string name in subKeyNames)
		{
			using RegistryKey registryKey3 = registryKey2.OpenSubKey(name);
			if (registryKey3 == null)
			{
				continue;
			}
			string text = registryKey3.GetValue("InstallationPath")?.ToString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				try
				{
					if (Directory.Exists(text))
					{
						return true;
					}
				}
				catch
				{
					return true;
				}
			}
			string text2 = registryKey3.GetValue("ProductPath")?.ToString();
			if (string.IsNullOrWhiteSpace(text2))
			{
				continue;
			}
			try
			{
				if (File.Exists(text2))
				{
					return true;
				}
			}
			catch
			{
				return true;
			}
		}
		return false;
	}

	private static bool LaunchProcess()
	{
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
			if (string.IsNullOrWhiteSpace(folderPath))
			{
				return false;
			}
			string text = Path.Combine(folderPath, "Microsoft Visual Studio", "Installer", "vswhere.exe");
			if (File.Exists(text))
			{
				using (Process process = Process.Start(new ProcessStartInfo
				{
					FileName = text,
					Arguments = "-all -products * -format json",
					UseShellExecute = false,
					RedirectStandardOutput = true,
					RedirectStandardError = true,
					CreateNoWindow = true
				}))
				{
					if (process == null)
					{
						return false;
					}
					string text2 = process.StandardOutput.ReadToEnd();
					process.WaitForExit(1500);
					string text3 = text2?.Trim();
					return !string.IsNullOrWhiteSpace(text3) && text3 != "[]";
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static bool Validate4()
	{
		if (_isEnabled3.HasValue)
		{
			return _isEnabled3.Value;
		}
		try
		{
			_isEnabled3 = ReadRegistryValue10() == "DEFAULT";
		}
		catch
		{
			_isEnabled3 = false;
		}
		return _isEnabled3.Value;
	}

	private static bool Validate5()
	{
		if (_isEnabled4.HasValue)
		{
			return _isEnabled4.Value;
		}
		try
		{
			if (Directory.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SystemApps", "Microsoft.Windows.Cortana_cw5n1h2txyewy")))
			{
				_isEnabled4 = true;
				return true;
			}
			_isEnabled4 = TaskManager.GetInstance().GetNameItem2().Any((PowerShellUtilsHelper.NameItem nameItem23) => string.Equals(nameItem23.Name, "Microsoft.549981C3F5F10", StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrWhiteSpace(nameItem23.GetText4()) && nameItem23.GetText4().StartsWith("Microsoft.549981C3F5F10_", StringComparison.OrdinalIgnoreCase)));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[TweakChecker] Failed to detect Cortana installation", exception);
			_isEnabled4 = false;
		}
		return _isEnabled4.Value;
	}

	private static string GetText2()
	{
		if (!string.Equals(ReadFile(), "off", StringComparison.OrdinalIgnoreCase))
		{
			return "DEFAULT";
		}
		return "BEST";
	}

	private static string ReadFile()
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Code", "User", "settings.json");
			if (!File.Exists(path))
			{
				return null;
			}
			Match match = Regex.Match(File.ReadAllText(path), "\"telemetry\\.telemetryLevel\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.IgnoreCase);
			if (!match.Success)
			{
				return null;
			}
			return match.Groups[1].Value;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[TweakChecker] Failed to read VS Code telemetry setting", exception);
			return null;
		}
	}

	private static string ReadRegistryValueString(string value)
	{
		ulong result = 0uL;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management", writable: false))
		{
			object obj = registryKey?.GetValue("FeatureSettingsOverride");
			if (obj is int num)
			{
				result = (uint)num;
			}
			else if (obj is long num2)
			{
				result = (ulong)num2;
			}
			else if (obj is string s)
			{
				ulong.TryParse(s, out result);
			}
		}
		switch (value)
		{
		default:
			return "DEFAULT";
		case "DOWNFALL":
			if ((result & 0x2000000L) == 0L)
			{
				return "DEFAULT";
			}
			return "BEST";
		case "MELTDOWN":
			if ((result & 2L) == 0L)
			{
				return "DEFAULT";
			}
			return "BEST";
		case "SPECTREOFFBEST":
			if ((result & 1L) == 0L)
			{
				return "DEFAULT";
			}
			return "BEST";
		case "SPECTREONBEST":
			if ((result & 1L) != 0L)
			{
				return "DEFAULT";
			}
			return "BEST";
		}
	}

	public static string ReadRegistryValue2()
	{
		if (ReadRegistryValue11("waasmedicsvc") == "BEST" && ReadRegistryValue11("wuauserv") == "BEST" && ReadRegistryValue11("UsoSvc") == "BEST" && ReadRegistryValue11("uhssvc") == "BEST")
		{
			return "BEST";
		}
		try
		{
			string text = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings")?.GetValue("PauseUpdatesExpiryTime")?.ToString();
			if (string.IsNullOrEmpty(text))
			{
				return "DEFAULT";
			}
			if (DateTime.ParseExact(text, "yyyy-MM-ddTHH:mm:ss'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal) > DateTime.Now)
			{
				return "OPTIMAL";
			}
		}
		catch
		{
			return "DEFAULT";
		}
		return "DEFAULT";
	}

	public static string ReadRegistryValue3()
	{
		try
		{
			string text = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings")?.GetValue("PauseUpdatesExpiryTime")?.ToString();
			if (string.IsNullOrEmpty(text))
			{
				return "DEFAULT";
			}
			if (DateTime.ParseExact(text, "yyyy-MM-ddTHH:mm:ss'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal) > DateTime.Now)
			{
				return "BEST";
			}
		}
		catch
		{
			return "DEFAULT";
		}
		return "DEFAULT";
	}

	public static string QueryWmi()
	{
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\Microsoft\\Windows\\DeviceGuard");
			managementScope.Connect();
			ObjectQuery query = new ObjectQuery("SELECT VirtualizationBasedSecurityStatus FROM Win32_DeviceGuard");
			foreach (ManagementObject item in new ManagementObjectSearcher(managementScope, query).Get())
			{
				if (item["VirtualizationBasedSecurityStatus"] != null)
				{
					int num = Convert.ToInt32(item["VirtualizationBasedSecurityStatus"]);
					if (num == 0 || num == 1)
					{
						return "BEST";
					}
				}
			}
		}
		catch
		{
		}
		return "DEFAULT";
	}

	public static string QueryWmi2()
	{
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\Microsoft\\Windows\\DeviceGuard");
			managementScope.Connect();
			ObjectQuery query = new ObjectQuery("SELECT SecurityServicesRunning FROM Win32_DeviceGuard");
			foreach (ManagementObject item in new ManagementObjectSearcher(managementScope, query).Get())
			{
				object obj = item["SecurityServicesRunning"];
				if (obj == null || !(obj is Array array))
				{
					continue;
				}
				foreach (object item2 in array)
				{
					if (Convert.ToInt32(item2) == 2)
					{
						return "DEFAULT";
					}
				}
			}
		}
		catch
		{
		}
		return "BEST";
	}

	private static string ReadRegistryValue4()
	{
		try
		{
			if (Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power")?.GetValue("HibernateEnabled")?.ToString() == "0")
			{
				return "BEST";
			}
		}
		catch
		{
		}
		return "DEFAULT";
	}

	private static string ReadRegistryValue5()
	{
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Fonts");
			if (registryKey != null && registryKey.GetValueNames().Count() < 25)
			{
				return "BEST";
			}
		}
		catch
		{
		}
		return "DEFAULT";
	}

	private static string ReadRegistryValue6()
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System");
			using RegistryKey registryKey3 = registryKey.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows Defender\\SmartScreen");
			return FormatText4(registryKey2?.GetValue("EnableSmartScreen"), registryKey3?.GetValue("ConfigureAppInstallControlEnabled"), registryKey3?.GetValue("ConfigureAppInstallControl"));
		}
		catch
		{
			return "DEFAULT";
		}
	}

	internal static string FormatText4(object value, object target, object obj2)
	{
		if (!(value is int) || (int)value != 0 || !(target is int num) || num != 1 || !string.Equals(obj2 as string, "Anywhere", StringComparison.OrdinalIgnoreCase))
		{
			return "DEFAULT";
		}
		return "BEST";
	}

	private static string GetText3()
	{
		try
		{
			if (GetString().All(ReadRegistryValue7))
			{
				return "BEST";
			}
		}
		catch
		{
		}
		return "DEFAULT";
	}

	private static IEnumerable<string> GetString()
	{
		yield return "regfile";
		yield return "exefile";
		yield return "batfile";
		yield return "Microsoft.PowerShellScript.1";
		yield return "ps1file";
		yield return "SystemFileAssociations\\.ps1";
	}

	private static bool ReadRegistryValue7(string value)
	{
		using RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey(value + "\\shell\\BoosterX");
		using RegistryKey registryKey2 = Registry.ClassesRoot.OpenSubKey(value + "\\shell\\BoosterX\\Command");
		string value2 = registryKey?.GetValue("MUIVerb")?.ToString();
		string text = registryKey2?.GetValue(null)?.ToString();
		return !string.IsNullOrWhiteSpace(value2) && !string.IsNullOrWhiteSpace(text) && text.IndexOf("BoosterX", StringComparison.OrdinalIgnoreCase) >= 0 && text.Contains("%1");
	}

	private static string ReadRegistryValue8()
	{
		try
		{
			if (Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\SysMain")?.GetValue("Start")?.ToString() == "4")
			{
				return "BEST";
			}
			if (Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management\\PrefetchParameters")?.GetValue("EnableSuperfetch")?.ToString() == "2")
			{
				return "OPTIMAL";
			}
		}
		catch
		{
		}
		return "DEFAULT";
	}

	public static string GetText4()
	{
		if (!Directory.Exists("C:\\Program Files (x86)\\Microsoft\\Edge"))
		{
			return "BEST";
		}
		if (!((double)FileUtilsService.CalculateValue(new List<string> { "C:\\Program Files (x86)\\Microsoft\\Edge" }, "*", flag2: true) / 1048576.0 > 10.0))
		{
			return "BEST";
		}
		return "DEFAULT";
	}

	public static string ReadRegistryValue9()
	{
		try
		{
			Directory.GetDirectories("C:\\Windows\\SystemApps\\").Any((string value24) => value24.StartsWith("Microsoft.Windows.SecHealthUI", StringComparison.OrdinalIgnoreCase));
			return Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services").GetSubKeyNames().Any((string value25) => value25 == "WinDefend") ? "DEFAULT" : "BEST";
		}
		catch
		{
			return "BEST";
		}
	}

	private static string ReadRegistryValue10()
	{
		foreach (RegistryKey item in new List<RegistryKey>
		{
			Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall"),
			Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall")
		})
		{
			try
			{
				string[] subKeyNames = item.GetSubKeyNames();
				for (int i = 0; i < subKeyNames.Length; i++)
				{
					if (subKeyNames[i] == "OneDriveSetup.exe")
					{
						return "DEFAULT";
					}
				}
			}
			catch
			{
			}
		}
		return "BEST";
	}

	private static string LaunchProcess2()
	{
		try
		{
			Process process = new Process();
			string text;
			try
			{
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.FileName = ProcessUtilsHelper.FormatText("DISM.exe");
				process.StartInfo.Arguments = "/English /Online /Get-ReservedStorageState";
				process.Start();
				text = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
			}
			finally
			{
				((IDisposable)process).Dispose();
			}
			return text.ToLowerInvariant().Contains("enabled") ? "DEFAULT" : "BEST";
		}
		catch
		{
			return "DEFAULT";
		}
	}

	public static string ReadRegistryValue11(string value)
	{
		ServiceController[] services = ServiceController.GetServices();
		try
		{
			_registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value);
			bool flag = services.First((ServiceController serviceControl41) => serviceControl41.ServiceName.Equals(value, StringComparison.OrdinalIgnoreCase)).Status == ServiceControllerStatus.Running;
			if (_registryKey?.GetValue("Start")?.ToString() == "4")
			{
				return "BEST";
			}
			if (!flag && _registryKey?.GetValue("Start")?.ToString() == "3")
			{
				return "BEST";
			}
			return "DEFAULT";
		}
		catch
		{
			return "BEST";
		}
	}

	public static string ReadRegistryValue12(string value)
	{
		try
		{
			_registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value);
			if (_registryKey?.GetValue("Start")?.ToString() == "4")
			{
				return "BEST";
			}
			return "DEFAULT";
		}
		catch
		{
			return "BEST";
		}
	}

	public static string LaunchProcess3()
	{
		try
		{
			Process process = new Process();
			string text;
			try
			{
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.FileName = ProcessUtilsHelper.FormatText("bcdedit.exe");
				process.StartInfo.Arguments = "/enum {current} /v";
				process.Start();
				text = process.StandardOutput.ReadToEnd();
				process.WaitForExit();
			}
			finally
			{
				((IDisposable)process).Dispose();
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None).Any((string value26) => value26.Contains("disabledynamictick") && value26.Contains("Yes")) ? "BEST" : "DEFAULT";
			}
		}
		catch
		{
		}
		return "DEFAULT";
	}

	public static string GetText5()
	{
		try
		{
			return JsonTweakCustomRunService.ReadRegistryValue3() ? "BEST" : "DEFAULT";
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[TweakChecker] Failed to read selective service grouping status", exception);
			return "DEFAULT";
		}
	}

	public static bool DeletePath()
	{
		string[] source = new string[3] { "wuauserv", "bits", "cryptsvc" };
		if (source.Any(SvchostService.CreateBooleanString))
		{
			FileUtilsService.CleanupResources("BoosterX", DisabledDevicesService.Text11, "Resources.Embedded.Tweaks.Updates", "enable.bat", flag4: false);
			ProcessHelper3.Validate("cmd.exe /c " + Path.Combine(DisabledDevicesService.Text11, "enable.bat"), flag: false);
			File.Delete(Path.Combine(DisabledDevicesService.Text11, "enable.bat"));
		}
		try
		{
			if (source.All((string value27) => SvchostService.ConfigureWindowsService6(value27)))
			{
				return true;
			}
			int num = 0;
			do
			{
				if (num++ < 3)
				{
					if (source.Any((string value28) => SvchostService.CreateBooleanString(value28)) || source.Any((string value29) => !SvchostService.ConfigureWindowsService6(value29)))
					{
						source.Where((string value30) => SvchostService.CreateBooleanString(value30)).ToList().ForEach(delegate(string value31)
						{
							SvchostService.ConfigureWindowsService4(value31, "2");
						});
						source.Where((string value32) => !SvchostService.ConfigureWindowsService6(value32)).ToList().ForEach(delegate(string value33)
						{
							SvchostService.ConfigureWindowsService5(value33);
						});
					}
					if (source.Any(SvchostService.CreateBooleanString))
					{
						Task.Delay(1000);
					}
					continue;
				}
				return source.All((string value35) => SvchostService.ConfigureWindowsService6(value35));
			}
			while (!source.All((string value34) => SvchostService.ConfigureWindowsService6(value34)));
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool Validate6()
	{
		if (new string[1] { "wuauserv" }.Any(SvchostService.CreateBooleanString))
		{
			return false;
		}
		return true;
	}
}
