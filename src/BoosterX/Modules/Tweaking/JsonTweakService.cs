using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.EventX;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Modules.Tweaking;

internal sealed class JsonTweakService : NameModel16
{
	private IsEditableDto _isEditableDto;

	private bool? _nullable;

	private string _text2;

	public JsonTweakService(IsEditableDto isEditableDto)
	{
		_isEditableDto = isEditableDto;
	}

	public IsEditableDto GetIsEditableDto()
	{
		return _isEditableDto;
	}

	internal bool? GetNullable()
	{
		return _nullable;
	}

	internal void SetNullable(bool? enabled)
	{
		_nullable = enabled;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal new void SetText(string value)
	{
		_text2 = value;
	}

	internal bool Validate()
	{
		List<TweakTypeDto> tweaks = GetIsEditableDto().Tweaks;
		if (tweaks != null && tweaks.Count > 0 && GetIsEditableDto().Tweaks.All(delegate(TweakTypeDto tweakTypeDto5)
		{
			string tweakType = tweakTypeDto5.TweakType;
			return (tweakType == "DISM" || tweakType == "CHECK") ? true : false;
		}))
		{
			return GetIsEditableDto().Tweaks.Any((TweakTypeDto tweakTypeDto6) => tweakTypeDto6.TweakType == "DISM");
		}
		return false;
	}

	internal bool Matches(CustomValueModel2 customValueModel2)
	{
		if (customValueModel2 != null && GetIsEditableDto().Tweaks != null)
		{
			if (customValueModel2.GetByte() != null && !CryptoHelper.TryGetValue2(GetIsEditableDto(), customValueModel2.GetByte(), customValueModel2.CustomValue, out var _))
			{
				return false;
			}
			IReadOnlyDictionary<int, string> readOnlyDictionary;
			if (customValueModel2.GetByte() != null)
			{
				readOnlyDictionary = CryptoHelper.CreateReadOnlyDictionary(customValueModel2.CustomValue);
			}
			else
			{
				IReadOnlyDictionary<int, string> readOnlyDictionary2 = new Dictionary<int, string>();
				readOnlyDictionary = readOnlyDictionary2;
			}
			IReadOnlyDictionary<int, string> readOnlyDictionary3 = readOnlyDictionary;
			int num = 0;
			while (true)
			{
				ValueTypesDto valueTypesDto3;
				object obj;
				if (num < GetIsEditableDto().Tweaks.Count)
				{
					TweakTypeDto tweakTypeDto = GetIsEditableDto().Tweaks[num];
					if (tweakTypeDto.TweakType != "EMBEDDED_FILE" || !string.Equals(tweakTypeDto.Path, "Resources.Embedded.Tweaks.Updates", StringComparison.OrdinalIgnoreCase))
					{
						goto IL_01d7;
					}
					valueTypesDto3 = ((customValueModel2.GetByte() != null) ? CryptoHelper.ResolveValueTypesDto(GetIsEditableDto(), customValueModel2.GetByte(), num) : tweakTypeDto.Values?.FirstOrDefault((ValueTypesDto valueTypesDto2) => customValueModel2.GetText() != null && valueTypesDto2.ValueTypes.Contains(customValueModel2.GetText())));
					if (customValueModel2.GetByte() == null)
					{
						obj = ((customValueModel2.GetText() == "CUSTOM") ? customValueModel2.CustomValue : valueTypesDto3?.Value);
					}
					else
					{
						if (valueTypesDto3 != null)
						{
							obj = valueTypesDto3.Value;
							if (obj != null)
							{
								goto IL_018e;
							}
						}
						obj = (readOnlyDictionary3.TryGetValue(num, out var value) ? value : customValueModel2.CustomValue);
					}
					goto IL_018e;
				}
				return false;
				IL_018e:
				string text2 = (string)obj;
				if (valueTypesDto3 != null && valueTypesDto3.LocValue && (customValueModel2.GetByte() != null || customValueModel2.GetText() != "CUSTOM"))
				{
					text2 = LocalizationService.GetString(text2);
				}
				if (string.Equals(text2, "disable.bat", StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
				goto IL_01d7;
				IL_01d7:
				num++;
			}
			return true;
		}
		return false;
	}

	internal List<EnableModel> ResolveEnableModel(CustomValueModel2 customValueModel2)
	{
		if (!Validate())
		{
			throw new InvalidOperationException("Mixed tweaks cannot be batched.");
		}
		if (customValueModel2.GetByte() != null && !CryptoHelper.TryGetValue2(GetIsEditableDto(), customValueModel2.GetByte(), customValueModel2.CustomValue, out var text))
		{
			throw new InvalidDataException(text);
		}
		IReadOnlyDictionary<int, string> readOnlyDictionary;
		if (customValueModel2.GetByte() != null)
		{
			readOnlyDictionary = CryptoHelper.CreateReadOnlyDictionary(customValueModel2.CustomValue);
		}
		else
		{
			IReadOnlyDictionary<int, string> readOnlyDictionary2 = new Dictionary<int, string>();
			readOnlyDictionary = readOnlyDictionary2;
		}
		IReadOnlyDictionary<int, string> readOnlyDictionary3 = readOnlyDictionary;
		List<EnableModel> list = new List<EnableModel>();
		for (int i = 0; i < GetIsEditableDto().Tweaks.Count; i++)
		{
			TweakTypeDto tweakTypeDto = GetIsEditableDto().Tweaks[i];
			if (tweakTypeDto.TweakType != "DISM")
			{
				continue;
			}
			string text2;
			if (customValueModel2.GetByte() != null)
			{
				if (CryptoHelper.ContainsItem(GetIsEditableDto(), customValueModel2.GetByte(), readOnlyDictionary3, i))
				{
					continue;
				}
				ValueTypesDto valueTypesDto11 = CryptoHelper.ResolveValueTypesDto(GetIsEditableDto(), customValueModel2.GetByte(), i);
				text2 = ((valueTypesDto11 != null) ? valueTypesDto11.Value : (readOnlyDictionary3.TryGetValue(i, out var value) ? value : customValueModel2.CustomValue));
				if (valueTypesDto11 != null && valueTypesDto11.LocValue)
				{
					text2 = LocalizationService.GetString(text2);
				}
			}
			else if (customValueModel2.GetText() == "CUSTOM")
			{
				text2 = customValueModel2.CustomValue;
			}
			else
			{
				ValueTypesDto valueTypesDto12 = tweakTypeDto.Values.FirstOrDefault((ValueTypesDto valueTypesDto10) => customValueModel2.GetText() != null && valueTypesDto10.ValueTypes.Contains(customValueModel2.GetText()));
				if (valueTypesDto12 == null)
				{
					continue;
				}
				text2 = (valueTypesDto12.LocValue ? LocalizationService.GetString(valueTypesDto12.Value) : valueTypesDto12.Value);
			}
			if ((text2 == "Enable" || text2 == "Disable") ? true : false)
			{
				list.Add(new EnableModel
				{
					Name = tweakTypeDto.Path,
					Enable = (text2 == "Enable")
				});
				continue;
			}
			throw new InvalidDataException("Invalid feature target: " + tweakTypeDto.Path);
		}
		return list;
	}

	protected override void DeletePath(object value)
	{
		SetText(null);
		if (GetIsEditableDto().Tweaks.Any((TweakTypeDto tweakTypeDto7) => tweakTypeDto7.TweakType == "DISM"))
		{
			SetNullable(false);
		}
		if (WinFeaturesService2.Validate() && BackEndService.ContainsItem(this, value))
		{
			RunAction2("FeaturesServicingBusy");
			throw new InvalidOperationException("FeaturesServicingBusy");
		}
		CustomValueModel2 customValueModel2 = (CustomValueModel2)value;
		if (customValueModel2.GetByte() != null && !CryptoHelper.TryGetValue2(_isEditableDto, customValueModel2.GetByte(), customValueModel2.CustomValue, out var text))
		{
			throw new InvalidDataException("Invalid JSON profile state for " + _isEditableDto.Name + ": " + text);
		}
		IReadOnlyDictionary<int, string> readOnlyDictionary;
		if (customValueModel2.GetByte() != null)
		{
			readOnlyDictionary = CryptoHelper.CreateReadOnlyDictionary(customValueModel2.CustomValue);
		}
		else
		{
			IReadOnlyDictionary<int, string> readOnlyDictionary2 = new Dictionary<int, string>();
			readOnlyDictionary = readOnlyDictionary2;
		}
		IReadOnlyDictionary<int, string> readOnlyDictionary3 = readOnlyDictionary;
		RunAction2(LocalizationService.GetString("Changing") + " \"" + LocalizationService.GetString(_isEditableDto.Name) + "\"", (ProcessOption)0);
		bool flag = _isEditableDto.Arguments.Contains("TRUSTED");
		bool flag2 = false;
		List<Exception> list = new List<Exception>();
		for (int i = 0; i < _isEditableDto.Tweaks.Count; i++)
		{
			TweakTypeDto tweakTypeDto8 = _isEditableDto.Tweaks[i];
			try
			{
				using (AppLogger.LogErrorString($"JsonTweak.Step; tweak={_isEditableDto.Name}; index={i}; type={tweakTypeDto8.TweakType}; path={tweakTypeDto8.Path}; key={tweakTypeDto8.Key}"))
				{
					if (customValueModel2.GetByte() == null && TweakCheckerService.IsValidTweakTypeDto(tweakTypeDto8))
					{
						continue;
					}
					ValueTypesDto valueTypesDto13 = ((customValueModel2.GetByte() == null) ? null : CryptoHelper.ResolveValueTypesDto(_isEditableDto, customValueModel2.GetByte(), i));
					string text2 = ((customValueModel2.GetByte() == null) ? null : CryptoHelper.FormatText(customValueModel2.GetByte(), i));
					if ((customValueModel2.GetByte() != null && CryptoHelper.ContainsItem(_isEditableDto, customValueModel2.GetByte(), readOnlyDictionary3, i)) || tweakTypeDto8.TweakType == "CHECK")
					{
						continue;
					}
					if (tweakTypeDto8.TweakType == "EMBEDDEDTWEAK")
					{
						JsonTweakCustomRunService.RunAction(tweakTypeDto8.Path, text2 ?? customValueModel2.GetText());
						continue;
					}
					string text3 = string.Empty;
					string empty = string.Empty;
					bool flag3 = false;
					if (customValueModel2.GetByte() != null)
					{
						empty = ((valueTypesDto13 != null) ? valueTypesDto13.Value : (readOnlyDictionary3.TryGetValue(i, out var value9) ? value9 : customValueModel2.CustomValue));
						if (valueTypesDto13 != null && valueTypesDto13.LocValue)
						{
							empty = LocalizationService.GetString(empty);
						}
						goto IL_03c6;
					}
					if (customValueModel2.GetText() == "CUSTOM")
					{
						empty = customValueModel2.CustomValue;
						goto IL_03c6;
					}
					if (tweakTypeDto8.TweakType == "POWER")
					{
						empty = tweakTypeDto8.Values.First().Value;
						goto IL_03c6;
					}
					if (tweakTypeDto8.TweakType == "SCRIPT")
					{
						empty = tweakTypeDto8.Values[0].Value;
						goto IL_03c6;
					}
					ValueTypesDto valueTypesDto14 = tweakTypeDto8.Values.FirstOrDefault((ValueTypesDto valueTypesDto12) => customValueModel2.GetText() != null && valueTypesDto12.ValueTypes.Contains(customValueModel2.GetText()));
					if (valueTypesDto14 == null)
					{
						continue;
					}
					empty = valueTypesDto14.Value;
					if (valueTypesDto14.LocValue)
					{
						empty = LocalizationService.GetString(empty);
					}
					goto IL_03c6;
					IL_03c6:
					if (tweakTypeDto8.TweakType == "MDM")
					{
						if (empty == "Null")
						{
							WmiQueryHelper4.RunActionString(tweakTypeDto8.Path, tweakTypeDto8.Key);
							continue;
						}
						if (int.TryParse(empty, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
						{
							WmiQueryHelper4.RunAction(tweakTypeDto8.Path, tweakTypeDto8.Key, result);
							continue;
						}
						throw new InvalidDataException("Invalid integer MDM value for " + _isEditableDto.Name + ".");
					}
					if (tweakTypeDto8.TweakType == "DEVICE")
					{
						RegistryService2.GetInstance().RunAction(tweakTypeDto8.Path, empty != "Enable");
						continue;
					}
					if (tweakTypeDto8.TweakType == "BCDEDIT")
					{
						BcdeditService.LaunchProcessString(tweakTypeDto8.Path, empty);
						continue;
					}
					if (tweakTypeDto8.TweakType == "TASK")
					{
						if (empty == "Enable")
						{
							TaskManagerService.RunAction(tweakTypeDto8.Path);
						}
						else
						{
							TaskManagerService.RunActionString(tweakTypeDto8.Path);
						}
						continue;
					}
					if (tweakTypeDto8.TweakType == "WEVTUTIL")
					{
						if (empty == "Enable")
						{
							WevtutilService.RunActionString(tweakTypeDto8.Path);
						}
						else
						{
							WevtutilService.RunAction(tweakTypeDto8.Path);
						}
						continue;
					}
					if (tweakTypeDto8.TweakType == "DISM")
					{
						if (WinFeaturesService2.GetBoolean())
						{
							SetText("FeaturesSkippedTimeout");
							RunAction2(GetText2());
							continue;
						}
						try
						{
							if (empty == "Enable")
							{
								WinFeaturesService2.RunActionString(tweakTypeDto8.Path);
							}
							else
							{
								WinFeaturesService2.RunAction2(tweakTypeDto8.Path);
							}
						}
						catch (InvalidOperationException) when (WinFeaturesService2.GetBoolean())
						{
							SetText("FeaturesSkippedTimeout");
							RunAction2(GetText2());
						}
						continue;
					}
					if (tweakTypeDto8.TweakType == "WABF")
					{
						if (uint.TryParse(tweakTypeDto8.Path, out var result2))
						{
							bool flag4 = empty.Equals("Enable", StringComparison.OrdinalIgnoreCase) || empty.Equals("On", StringComparison.OrdinalIgnoreCase) || empty.Equals("1") || empty.Equals("True", StringComparison.OrdinalIgnoreCase);
							if (!flag4 && (empty.Equals("Disable", StringComparison.OrdinalIgnoreCase) || empty.Equals("Off", StringComparison.OrdinalIgnoreCase) || empty.Equals("0") || empty.Equals("False", StringComparison.OrdinalIgnoreCase)))
							{
								flag4 = false;
							}
							else if (!empty.Equals("Enable", StringComparison.OrdinalIgnoreCase) && !empty.Equals("Disable", StringComparison.OrdinalIgnoreCase) && !empty.Equals("On", StringComparison.OrdinalIgnoreCase) && !empty.Equals("Off", StringComparison.OrdinalIgnoreCase) && !empty.Equals("1") && !empty.Equals("0") && !empty.Equals("True", StringComparison.OrdinalIgnoreCase) && !empty.Equals("False", StringComparison.OrdinalIgnoreCase))
							{
								bool flag5 = tweakTypeDto8.CreateBoolean();
								flag4 = (text2 ?? customValueModel2.GetText()) switch
								{
									"BEST" => flag5, 
									"OPTIMAL" => flag5, 
									"DEFAULT" => !flag5, 
									"ON" => true, 
									"OFF" => false, 
									_ => flag5, 
								};
							}
							if (flag4)
							{
								WinABFeatureService.ApplyUInt32(result2);
							}
							else
							{
								WinABFeatureService.ApplyUInt322(result2);
							}
						}
						continue;
					}
					if (tweakTypeDto8.TweakType == "EMBEDDED_FILE")
					{
						FileUtilsService.CleanupResources("BoosterX", DisabledDevicesService.Text11, tweakTypeDto8.Path, empty, flag4: false);
						text3 = DisabledDevicesService.Text11 + "\\" + empty;
						ProcessHelper3.Validate("cmd.exe /c \"" + text3 + "\"", flag: false);
						File.Delete(text3);
						continue;
					}
					if (tweakTypeDto8.TweakType == "POWER")
					{
						PowerSchemeHelper.LaunchProcess(tweakTypeDto8.Path, tweakTypeDto8.Key);
						if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
						{
							TweaksResourceLoader.RunAction();
						}
						continue;
					}
					if (!(tweakTypeDto8.TweakType == "REG") && !(tweakTypeDto8.TweakType == "REG_SZ") && !(tweakTypeDto8.TweakType == "REG_BINARY") && !(tweakTypeDto8.TweakType == "REG_EXPAND_SZ") && !(tweakTypeDto8.TweakType == "REG_MULTI_SZ"))
					{
						goto IL_0c4d;
					}
					if (tweakTypeDto8.TweakType == "REG" && ToastEnabledHelper.Matches(_isEditableDto.Id, tweakTypeDto8.Path, tweakTypeDto8.Key, empty, RegistryService3.FormatTextString, delegate(string value8, string text8P1)
					{
						RegistryService3.WriteRegistryValue(value8, text8P1, "Null", RegistryValueKind.DWord, flag4: true);
					}))
					{
						AppLogger.Info("[JsonTweak] Removed the legacy Windows 11 notification-disable values.");
					}
					flag3 = ValidateString(tweakTypeDto8.Path);
					flag2 = flag2 || flag3;
					string text4 = ((empty == "Null") ? "reg delete" : "reg add");
					if (empty != "Null" && tweakTypeDto8.TweakType == "REG" && tweakTypeDto8.Validate())
					{
						empty = empty.PadLeft(8, '0');
						empty = "0x" + empty;
					}
					string text5 = tweakTypeDto8.TweakType switch
					{
						"REG" => "reg_dword", 
						"REG_SZ" => "reg_sz", 
						"REG_BINARY" => "reg_binary", 
						"REG_EXPAND_SZ" => "reg_expand_sz", 
						"REG_MULTI_SZ" => "reg_multi_sz", 
						_ => throw new NotImplementedException("Invalid tweak type."), 
					};
					string text6 = FormatText(empty);
					if (flag || RegistryService3.Validate(tweakTypeDto8.Path) || empty.Contains("%"))
					{
						text3 = ((tweakTypeDto8.Key == "/ve") ? ((!(text4 == "reg delete")) ? (text4 + " \"" + tweakTypeDto8.Path + "\" /ve /t " + text5 + " /d \"" + text6 + "\" /f") : (text4 + " \"" + tweakTypeDto8.Path + "\" /ve /f")) : ((tweakTypeDto8.Key == string.Empty && text4 == "reg delete") ? (text4 + " \"" + tweakTypeDto8.Path + "\" /f") : ((!(text4 == "reg delete")) ? (text4 + " \"" + tweakTypeDto8.Path + "\" /v \"" + tweakTypeDto8.Key + "\" /t " + text5 + " /d \"" + text6 + "\" /f") : (text4 + " \"" + tweakTypeDto8.Path + "\" /v \"" + tweakTypeDto8.Key + "\" /f"))));
						goto IL_0c4d;
					}
					RegistryValueKind registryValueKind = tweakTypeDto8.TweakType switch
					{
						"REG" => RegistryValueKind.DWord, 
						"REG_BINARY" => RegistryValueKind.Binary, 
						"REG_EXPAND_SZ" => RegistryValueKind.ExpandString, 
						"REG_MULTI_SZ" => RegistryValueKind.MultiString, 
						_ => RegistryValueKind.String, 
					};
					RegistryService3.WriteRegistryValue(tweakTypeDto8.Path, tweakTypeDto8.Key, empty, registryValueKind, flag4: true);
					goto end_IL_01ba;
					IL_0c4d:
					if (tweakTypeDto8.TweakType == "BAT")
					{
						if (tweakTypeDto8.Path == "cmd64")
						{
							ProcessUtilsHelper.LaunchProcess8(empty);
						}
						else
						{
							text3 = empty;
						}
					}
					if (tweakTypeDto8.TweakType == "SCRIPT")
					{
						TweakScriptHelper.LaunchProcess(empty, flag, BackEndService.IsEnabled24, null);
					}
					else
					{
						if (!(text3 != string.Empty))
						{
							continue;
						}
						if (!RegistryService3.Validate(tweakTypeDto8.Path) && tweakTypeDto8.TweakType == "BAT")
						{
							TweakScriptHelper.LaunchProcess(text3, flag, BackEndService.IsEnabled24, null);
						}
						else if (BackEndService.IsEnabled24 && !flag3)
						{
							if (flag)
							{
								ProcessHelper3.FormatText(text3, flag: false);
							}
							else
							{
								ProcessUtilsHelper.LaunchProcess6(text3);
							}
						}
						else if (flag)
						{
							ProcessHelper3.Validate(text3, flag: false);
						}
						else
						{
							ProcessUtilsHelper.LaunchProcess3(text3);
						}
						continue;
					}
					end_IL_01ba:;
				}
			}
			catch (Exception ex2) when (!(ex2 is OperationCanceledException))
			{
				string text7 = $"JSON tweak {_isEditableDto.Name}; step={i}; type={tweakTypeDto8?.TweakType}; path={tweakTypeDto8?.Path}; key={tweakTypeDto8?.Key}";
				AppLogger.WarnString("[JsonTweak] Step failed; continuing remaining steps. " + text7, ex2);
				list.Add(new InvalidOperationException(text7, ex2));
			}
		}
		if (flag2)
		{
			PManagerX.SHChangeNotify(134217728u, 0u, IntPtr.Zero, IntPtr.Zero);
		}
		if (list.Count > 0)
		{
			SetText(null);
			throw new AggregateException($"JSON tweak {_isEditableDto.Name} completed with {list.Count} failed step(s).", list);
		}
		if (GetNullable().HasValue)
		{
			SetNullable(GetText2() == null);
		}
	}

	internal static string FormatText(string value)
	{
		return value.Replace("\"", "\\\"");
	}

	internal static bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (!value.StartsWith("HKCR\\", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("HKEY_CLASSES_ROOT\\", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("HKCU\\Software\\Classes\\", StringComparison.OrdinalIgnoreCase))
		{
			return value.StartsWith("HKEY_CURRENT_USER\\Software\\Classes\\", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
