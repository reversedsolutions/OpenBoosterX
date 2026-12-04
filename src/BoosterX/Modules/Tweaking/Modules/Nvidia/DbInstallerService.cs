using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Core;
using BoosterX.UI;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class DbInstallerService : DrsSettingsServiceBaseService
{
	private readonly List<uint> _list;

	public DbInstallerService(SourceModelManager sourceModelManager, NvidiaDrsService3 nvidiaDrsService3)
		: base(sourceModelManager, nvidiaDrsService3)
	{
		_list = CreateUInt32();
	}

	private List<uint> CreateUInt32()
	{
		return Compute(ResolveUInt32IntPtr, flag: false);
	}

	private string GetText()
	{
		foreach (string item in Directory.EnumerateDirectories(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "NVIDIA Corporation\\Installer2"), "Display.Driver.*"))
		{
			FileInfo fileInfo = new FileInfo(Path.Combine(item, "dbInstaller.exe"));
			if (fileInfo.Exists)
			{
				string text = FileVersionInfo.GetVersionInfo(fileInfo.FullName).FileVersion.Replace(".", string.Empty);
				string value = Amount.ToString().Replace(",", string.Empty).Replace(".", string.Empty);
				if (text.EndsWith(value))
				{
					return fileInfo.DirectoryName;
				}
			}
		}
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "NVIDIA Corporation\\Drs");
	}

	private void LaunchProcess()
	{
		string text = GetText();
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			UseShellExecute = true,
			WorkingDirectory = text,
			Arguments = "-init",
			FileName = Path.Combine(text, "dbInstaller.exe")
		};
		if (!CoreItem40.GetBoolean())
		{
			processStartInfo.Verb = "runas";
		}
		Process.Start(processStartInfo).WaitForExit();
	}

	public void WriteFile()
	{
		string text = CoreItem33.GetText();
		try
		{
			File.WriteAllText(text, "BaseProfile \"Base Profile\"\r\nSelectedGlobalProfile \"Base Profile\"\r\nProfile \"Base Profile\"\r\nShowOn All\r\nProfileType Global\r\nEndProfile\r\n");
			ApplyIntPtr(delegate(IntPtr handle14)
			{
				ApplyIntPtr10(handle14, text);
				ApplyIntPtr9(handle14);
			}, flag: true, flag2: true);
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	public void DeletePath(string value)
	{
		string text2 = CoreItem33.GetText();
		try
		{
			string text = string.Empty;
			ApplyIntPtr(delegate(IntPtr handle36)
			{
				ApplyIntPtr11(handle36, text2);
				text = File.ReadAllText(text2);
				string pattern = "(?<rpl>\nProfile\\s\"" + Regex.Escape(value) + "\".*?EndProfile.*?\n)";
				text = Regex.Replace(text, pattern, string.Empty, RegexOptions.Singleline);
				File.WriteAllText(text2, text);
			}, flag: false, flag2: false);
			if (text != string.Empty)
			{
				ApplyIntPtr(delegate(IntPtr handle30)
				{
					ApplyIntPtr10(handle30, text2);
					ApplyIntPtr9(handle30);
				}, flag: false, flag2: false);
			}
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}

	public void RunAction(string value)
	{
		ApplyIntPtr(delegate(IntPtr handle28)
		{
			IntPtr intPtr = ResolveIntPtr(handle28, value);
			if (intPtr != IntPtr.Zero)
			{
				NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_DeleteProfile(handle28, intPtr);
				if (nVAPI_STATUS != 0)
				{
					throw new NvidiaException("DRS_DeleteProfile", nVAPI_STATUS);
				}
				ApplyIntPtr9(handle28);
			}
		}, flag: false, flag2: false);
	}

	public string FormatText(string value)
	{
		string text2 = string.Empty;
		ApplyIntPtr(delegate(IntPtr handle16)
		{
			IntPtr intPtr = ResolveIntPtr4(handle16, value);
			if (intPtr != IntPtr.Zero)
			{
				NVDRS_PROFILE nVDRS_PROFILE = ResolveNVDRS_PROFILE(handle16, intPtr);
				if (nVDRS_PROFILE.isPredefined == 0 || nVDRS_PROFILE.numOfApps != 0)
				{
					text2 = nVDRS_PROFILE.profileName;
				}
			}
		}, flag: false, flag2: false);
		return text2;
	}

	public List<string> ResolveString(ref string value)
	{
		List<string> list = new List<string>();
		string text = value;
		ApplyIntPtr(delegate(IntPtr handle32)
		{
			IntPtr handle33 = ResolveIntPtr(handle32, null);
			text = ResolveNVDRS_PROFILE(handle32, handle33).profileName;
			foreach (IntPtr item in ResolveIntPtr3(handle32))
			{
				NVDRS_PROFILE nVDRS_PROFILE = ResolveNVDRS_PROFILE(handle32, item);
				if (nVDRS_PROFILE.isPredefined == 0 || nVDRS_PROFILE.numOfApps != 0)
				{
					list.Add(nVDRS_PROFILE.profileName);
				}
			}
		}, flag: false, flag2: false);
		list.Sort(StringComparer.OrdinalIgnoreCase);
		list.Insert(0, "_GLOBAL_DRIVER_PROFILE (" + text + ")");
		value = text;
		return list;
	}

	public List<VersionModel> ResolveVersionModel(ref VersionModel versionModel)
	{
		List<VersionModel> list = new List<VersionModel>();
		VersionModel versionModel2 = null;
		ApplyIntPtr(delegate(IntPtr handle12)
		{
			IntPtr handle13 = ResolveIntPtr(handle12, null);
			NVDRS_PROFILE nVDRS_PROFILE = ResolveNVDRS_PROFILE(handle12, handle13);
			versionModel2 = new VersionModel(nVDRS_PROFILE);
			list.Add(versionModel2);
			foreach (IntPtr item in ResolveIntPtr3(handle12))
			{
				NVDRS_PROFILE nVDRS_PROFILE2 = ResolveNVDRS_PROFILE(handle12, item);
				if (nVDRS_PROFILE2.isPredefined == 0 || nVDRS_PROFILE2.numOfApps != 0)
				{
					list.Add(new VersionModel(nVDRS_PROFILE2));
				}
			}
		}, flag: false, flag2: false);
		versionModel = versionModel2;
		return list;
	}

	public void RunActionString(string value, string text)
	{
		ApplyIntPtr(delegate(IntPtr handle40)
		{
			IntPtr handle41 = ResolveIntPtr2(handle40, value);
			if (text != null)
			{
				ApplyIntPtr7(handle40, handle41, text);
			}
			ApplyIntPtr9(handle40);
		}, flag: false, flag2: false);
	}

	public void RunAction2()
	{
		ApplyIntPtr(ApplyIntPtr12, flag: false, flag2: false);
	}

	public void TryResolve(string value, out bool flag)
	{
		bool isEnabled = false;
		ApplyIntPtr(delegate(IntPtr handle2)
		{
			IntPtr intPtr = ResolveIntPtr(handle2, value);
			NVDRS_PROFILE nVDRS_PROFILE = ResolveNVDRS_PROFILE(handle2, intPtr);
			if (nVDRS_PROFILE.isPredefined == 1)
			{
				NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_RestoreProfileDefault(handle2, intPtr);
				if (nVAPI_STATUS != 0)
				{
					throw new NvidiaException("DRS_RestoreProfileDefault", nVAPI_STATUS);
				}
				ApplyIntPtr9(handle2);
				isEnabled = true;
			}
			else if (nVDRS_PROFILE.numOfSettings != 0)
			{
				int num = 0;
				foreach (NVDRS_SETTING item in ResolveNVDRS_SETTINGIntPtr(handle2, intPtr))
				{
					if (item.settingLocation == NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION && NVAPIDrsWrapper.DRS_DeleteProfileSetting(handle2, intPtr, item.settingId) == NVAPI_STATUS.NVAPI_OK)
					{
						num++;
					}
				}
				if (num > 0)
				{
					ApplyIntPtr9(handle2);
				}
			}
		}, flag: false, flag2: false);
		flag = isEnabled;
	}

	public void TryResolveString(string value, uint count, out bool flag2)
	{
		bool isEnabled = false;
		ApplyIntPtr(delegate(IntPtr handle6)
		{
			IntPtr intPtr = ResolveIntPtr(handle6, value);
			if (intPtr != IntPtr.Zero)
			{
				NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_RestoreProfileDefaultSetting(handle6, intPtr, count);
				if (nVAPI_STATUS != 0)
				{
					throw new NvidiaException("DRS_RestoreProfileDefaultSetting", nVAPI_STATUS);
				}
				ApplyIntPtr9(handle6);
				int num = 0;
				foreach (NVDRS_SETTING item in ResolveNVDRS_SETTINGIntPtr(handle6, intPtr))
				{
					if (item.isCurrentPredefined == 0 && item.settingLocation == NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION)
					{
						num++;
					}
				}
				isEnabled = num == 0;
			}
		}, flag: false, flag2: false);
		flag2 = isEnabled;
	}

	public void TryResolve2(string value, uint count, out bool flag2)
	{
		bool isEnabled = false;
		ApplyIntPtr(delegate(IntPtr handle8)
		{
			IntPtr intPtr = ResolveIntPtr(handle8, value);
			if (intPtr != IntPtr.Zero)
			{
				int num = 0;
				foreach (NVDRS_SETTING item in ResolveNVDRS_SETTINGIntPtr(handle8, intPtr))
				{
					if (item.settingId == count && item.settingLocation == NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION && NVAPIDrsWrapper.DRS_DeleteProfileSetting(handle8, intPtr, item.settingId) == NVAPI_STATUS.NVAPI_OK)
					{
						num++;
						break;
					}
				}
				isEnabled = num == 0;
				ApplyIntPtr9(handle8);
			}
		}, flag: false, flag2: false);
		flag2 = isEnabled;
	}

	public uint CalculateValue(string value, uint count, bool flag2, bool flag3)
	{
		return Compute(delegate(IntPtr handle10)
		{
			IntPtr handle11 = ResolveIntPtr(handle10, value);
			uint? num = ResolveUInt32(handle10, handle11, count);
			if (num.HasValue)
			{
				return num.Value;
			}
			if (!flag2)
			{
				throw new NvidiaException("DRS_GetSetting", NVAPI_STATUS.NVAPI_SETTING_NOT_FOUND);
			}
			return _sourceModelManager.ResolveDescriptionModel2(count, (NVIDIAPageVMOption)0).GetUInt32();
		}, flag: false);
	}

	public void RunAction3(string value, uint count, uint count2)
	{
		ApplyIntPtr(delegate(IntPtr handle34)
		{
			IntPtr handle35 = ResolveIntPtr(handle34, value);
			ApplyIntPtr3(handle34, handle35, count, count2);
			ApplyIntPtr9(handle34);
		}, flag: false, flag2: false);
	}

	public int CalculateValueVersionModel(VersionModel versionModel, IEnumerable<SettingTextLocModel> items)
	{
		ApplyIntPtr(delegate(IntPtr handle38)
		{
			IntPtr handle39 = ResolveIntPtr(handle38, versionModel.ProfileName);
			foreach (SettingTextLocModel item in items)
			{
				DescriptionModel descriptionModel = _sourceModelManager.ResolveDescriptionModel2(item.GetUInt32(), (NVIDIAPageVMOption)0);
				NVDRS_SETTING_TYPE? nullable = descriptionModel.GetNullable();
				NVDRS_SETTING_TYPE? nVDRS_SETTING_TYPE = nullable;
				if ((nVDRS_SETTING_TYPE.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE) & nVDRS_SETTING_TYPE.HasValue)
				{
					uint count = UInt32Handler4.CalculateValueDescriptionModel(descriptionModel, item.GetText2());
					ApplyIntPtr3(handle38, handle39, item.GetUInt32(), count);
				}
				else if (nullable.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE)
				{
					ulong count2 = UInt32Handler4.CalculateValue(descriptionModel, item.GetText2());
					ApplyIntPtr5(handle38, handle39, item.GetUInt32(), count2);
				}
				else if (nullable.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE)
				{
					string text = UInt32Handler4.FormatText3(descriptionModel, item.GetText2());
					ApplyIntPtr4(handle38, handle39, item.GetUInt32(), text);
				}
				else if (nullable.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE)
				{
					byte[] bytes = UInt32Handler4.ResolveByte(descriptionModel, item.GetText2());
					ApplyIntPtr6(handle38, handle39, item.GetUInt32(), bytes);
				}
			}
			ApplyIntPtr9(handle38);
		}, flag: false, flag2: false);
		return 0;
	}

	private SettingTextLocModel ResolveSettingTextLocModel(NVDRS_SETTING nVDRS_SETTING, bool flag)
	{
		DescriptionModel descriptionModel = _sourceModelManager.ResolveDescriptionModel2(nVDRS_SETTING.settingId, (NVIDIAPageVMOption)0);
		descriptionModel.SetNullable(nVDRS_SETTING.settingType);
		if (descriptionModel.GetList2() == null)
		{
			descriptionModel.SetListValueModel2(new List<BoosterX.Core.ValueModel2<uint>>());
		}
		if (descriptionModel.GetList3() == null)
		{
			descriptionModel.SetList2(new List<BoosterX.Core.ValueModel2<ulong>>());
		}
		if (descriptionModel.GetList() == null)
		{
			descriptionModel.SetList(new List<BoosterX.Core.ValueModel2<string>>());
		}
		if (descriptionModel.GetList4() == null)
		{
			descriptionModel.SetList3(new List<BoosterX.Core.ValueModel2<byte[]>>());
		}
		NotAssigedMode state = NotAssigedMode.NotAssiged;
		string text = string.Empty;
		string textString = string.Empty;
		object value = null;
		NVDRS_SETTING_TYPE? nullable = descriptionModel.GetNullable();
		if ((nullable.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE) & nullable.HasValue)
		{
			if (flag)
			{
				text = UInt32Handler4.FormatText(descriptionModel.GetUInt32());
				textString = UInt32Handler4.FormatText2(descriptionModel, descriptionModel.GetUInt32());
				value = descriptionModel.GetUInt32();
			}
			else if (nVDRS_SETTING.isCurrentPredefined == 1 && nVDRS_SETTING.isPredefinedValid == 1)
			{
				text = UInt32Handler4.FormatText(nVDRS_SETTING.predefinedValue.dwordValue);
				textString = UInt32Handler4.FormatText2(descriptionModel, nVDRS_SETTING.predefinedValue.dwordValue);
				value = nVDRS_SETTING.predefinedValue.dwordValue;
				state = ((nVDRS_SETTING.settingLocation != 0) ? NotAssigedMode.GlobalSetting : NotAssigedMode.NvidiaSetting);
			}
			else
			{
				text = UInt32Handler4.FormatText(nVDRS_SETTING.currentValue.dwordValue);
				textString = UInt32Handler4.FormatText2(descriptionModel, nVDRS_SETTING.currentValue.dwordValue);
				value = nVDRS_SETTING.currentValue.dwordValue;
				state = ((nVDRS_SETTING.settingLocation != 0) ? NotAssigedMode.GlobalSetting : NotAssigedMode.UserdefinedSetting);
			}
		}
		if (descriptionModel.GetNullable().GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE)
		{
			if (flag)
			{
				text = UInt32Handler4.FormatTextUInt64(descriptionModel.GetUInt64());
				textString = UInt32Handler4.FormatTextDescriptionModel(descriptionModel, descriptionModel.GetUInt64());
				value = descriptionModel.GetUInt64();
			}
			else if (nVDRS_SETTING.isCurrentPredefined == 1 && nVDRS_SETTING.isPredefinedValid == 1)
			{
				text = UInt32Handler4.FormatTextUInt64(nVDRS_SETTING.predefinedValue.qwordValue);
				textString = UInt32Handler4.FormatTextDescriptionModel(descriptionModel, nVDRS_SETTING.predefinedValue.qwordValue);
				value = nVDRS_SETTING.predefinedValue.qwordValue;
				state = ((nVDRS_SETTING.settingLocation != 0) ? NotAssigedMode.GlobalSetting : NotAssigedMode.NvidiaSetting);
			}
			else
			{
				text = UInt32Handler4.FormatTextUInt64(nVDRS_SETTING.currentValue.qwordValue);
				textString = UInt32Handler4.FormatTextDescriptionModel(descriptionModel, nVDRS_SETTING.currentValue.qwordValue);
				value = nVDRS_SETTING.currentValue.qwordValue;
				state = ((nVDRS_SETTING.settingLocation != 0) ? NotAssigedMode.GlobalSetting : NotAssigedMode.UserdefinedSetting);
			}
		}
		if (descriptionModel.GetNullable().GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE)
		{
			if (flag)
			{
				text = descriptionModel.GetText4();
				textString = UInt32Handler4.FormatText4(descriptionModel, descriptionModel.GetText4());
				value = descriptionModel.GetText4();
			}
			else if (nVDRS_SETTING.isCurrentPredefined == 1 && nVDRS_SETTING.isPredefinedValid == 1)
			{
				text = nVDRS_SETTING.predefinedValue.stringValue;
				textString = UInt32Handler4.FormatText4(descriptionModel, nVDRS_SETTING.predefinedValue.stringValue);
				value = nVDRS_SETTING.predefinedValue.stringValue;
				state = NotAssigedMode.NvidiaSetting;
			}
			else
			{
				text = nVDRS_SETTING.currentValue.stringValue;
				textString = UInt32Handler4.FormatText4(descriptionModel, nVDRS_SETTING.currentValue.stringValue);
				value = nVDRS_SETTING.currentValue.stringValue;
				state = ((nVDRS_SETTING.settingLocation != 0) ? NotAssigedMode.GlobalSetting : NotAssigedMode.UserdefinedSetting);
			}
		}
		if (descriptionModel.GetNullable().GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE)
		{
			if (flag)
			{
				text = UInt32Handler4.FormatTextByte(descriptionModel.GetByte());
				textString = UInt32Handler4.FormatText5(descriptionModel, descriptionModel.GetByte());
				value = descriptionModel.GetByte();
			}
			else if (nVDRS_SETTING.isCurrentPredefined == 1 && nVDRS_SETTING.isPredefinedValid == 1)
			{
				text = UInt32Handler4.FormatTextByte(nVDRS_SETTING.predefinedValue.binaryValue);
				textString = UInt32Handler4.FormatText5(descriptionModel, nVDRS_SETTING.predefinedValue.binaryValue);
				value = nVDRS_SETTING.predefinedValue.binaryValue;
				state = NotAssigedMode.NvidiaSetting;
			}
			else
			{
				text = UInt32Handler4.FormatTextByte(nVDRS_SETTING.currentValue.binaryValue);
				textString = UInt32Handler4.FormatText5(descriptionModel, nVDRS_SETTING.currentValue.binaryValue);
				value = nVDRS_SETTING.currentValue.binaryValue;
				state = ((nVDRS_SETTING.settingLocation != 0) ? NotAssigedMode.GlobalSetting : NotAssigedMode.UserdefinedSetting);
			}
		}
		SettingTextLocModel settingTextLocModel = new SettingTextLocModel();
		settingTextLocModel.SetUInt32(nVDRS_SETTING.settingId);
		settingTextLocModel.SetText(descriptionModel.GetText3());
		settingTextLocModel.SetText3(descriptionModel.GetText());
		settingTextLocModel.SetText4(descriptionModel.GetText2());
		settingTextLocModel.Value = value;
		settingTextLocModel.SetText2(text);
		settingTextLocModel.SetTextString(textString);
		settingTextLocModel.State = state;
		settingTextLocModel.SetFlag(descriptionModel.GetNullable().GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE);
		settingTextLocModel.SetFlagBoolean(descriptionModel.GetFlag());
		settingTextLocModel.SetFlag2(descriptionModel.GetFlag2());
		return settingTextLocModel;
	}

	public List<SettingTextLocModel> ResolveSettingTextLocModelString(string value, NVIDIAPageVMOption nVIDIAPageVMOption, ref Dictionary<string, string> map)
	{
		List<SettingTextLocModel> list = new List<SettingTextLocModel>();
		List<uint> list2 = _sourceModelManager.ResolveUInt32(nVIDIAPageVMOption);
		list2.AddRange(_list);
		list2 = list2.Distinct().ToList();
		map = Compute(delegate(IntPtr handle18)
		{
			IntPtr handle19 = ResolveIntPtr(handle18, value);
			foreach (NVDRS_SETTING item in ResolveNVDRS_SETTINGIntPtr(handle18, handle19))
			{
				list.Add(ResolveSettingTextLocModel(item, flag: false));
				if (list2.Contains(item.settingId))
				{
					list2.Remove(item.settingId);
				}
			}
			foreach (uint item2 in list2)
			{
				if (item2 != 0)
				{
					NVDRS_SETTING? nVDRS_SETTING = ResolveNVDRS_SETTING(handle18, handle19, item2);
					if (nVDRS_SETTING.HasValue)
					{
						list.Add(ResolveSettingTextLocModel(nVDRS_SETTING.Value, flag: false));
					}
					else
					{
						NVDRS_SETTING nVDRS_SETTING2 = default(NVDRS_SETTING);
						nVDRS_SETTING2.settingId = item2;
						NVDRS_SETTING nVDRS_SETTING3 = nVDRS_SETTING2;
						list.Add(ResolveSettingTextLocModel(nVDRS_SETTING3, flag: true));
					}
				}
			}
			return ResolveNVDRS_APPLICATION_V4(handle18, handle19).Select((NVDRS_APPLICATION_V4 nVDRS_APPLICAT19) => Tuple.Create(nVDRS_APPLICAT19.appName, FormatTextNVDRS_APPLICATION_V4(nVDRS_APPLICAT19))).ToDictionary((Tuple<string, string> tuple23) => tuple23.Item2, (Tuple<string, string> tuple24) => tuple24.Item1);
		}, flag: false);
		return list.OrderBy((SettingTextLocModel settingTextLoc25) => settingTextLoc25.GetText()).ThenBy((SettingTextLocModel settingTextLoc26) => settingTextLoc26.GetText4()).ToList();
	}

	public void RunAction4(string value, string text)
	{
		ApplyIntPtr(delegate(IntPtr handle42)
		{
			IntPtr handle43 = ResolveIntPtr(handle42, value);
			ApplyIntPtr7(handle42, handle43, text);
			ApplyIntPtr9(handle42);
		}, flag: false, flag2: false);
	}

	public void RunAction5(string value, string text)
	{
		ApplyIntPtr(delegate(IntPtr handle4)
		{
			IntPtr handle5 = ResolveIntPtr(handle4, value);
			foreach (NVDRS_APPLICATION_V4 item in ResolveNVDRS_APPLICATION_V4(handle4, handle5))
			{
				if (!(FormatTextNVDRS_APPLICATION_V4(item) != text))
				{
					ApplyIntPtr8(handle4, handle5, item);
					break;
				}
			}
			ApplyIntPtr9(handle4);
		}, flag: false, flag2: false);
	}

	private string FormatTextNVDRS_APPLICATION_V4(NVDRS_APPLICATION_V4 nVDRS_APPLICATION_V4)
	{
		return nVDRS_APPLICATION_V4.appName + "|" + nVDRS_APPLICATION_V4.fileInFolder + "|" + nVDRS_APPLICATION_V4.userFriendlyName + "|" + nVDRS_APPLICATION_V4.launcher;
	}

	private List<uint> ResolveUInt32IntPtr(IntPtr handle)
	{
		IntPtr handle2 = ResolveIntPtr(handle, string.Empty);
		return ResolveNVDRS_SETTINGIntPtr(handle, handle2).Select((NVDRS_SETTING nVDRS_SETTING22) => nVDRS_SETTING22.settingId).ToList();
	}

	private void ApplyIntPtr12(IntPtr handle)
	{
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_RestoreAllDefaults(handle);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_RestoreAllDefaults", nVAPI_STATUS);
		}
		ApplyIntPtr9(handle);
	}
}
