using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class NvidiaDrsService : DrsSettingsServiceBaseService
{
	public List<UInt32Entry> List = new List<UInt32Entry>();

	public List<VersionModel> List2;

	public HashSet<VersionModel> _set = new HashSet<VersionModel>();

	private readonly uint[] _values = new uint[18]
	{
		278257400u, 271834322u, 271830721u, 278073158u, 10512710u, 283958146u, 552327096u, 9821945u, 13983613u, 271834323u,
		271830722u, 544403510u, 6701881u, 2916165u, 546784961u, 7790948u, 553612435u, 541917051u
	};

	public NvidiaDrsService(SourceModelManager sourceModelManager, NvidiaDrsService3 nvidiaDrsService3)
		: base(sourceModelManager, nvidiaDrsService3)
	{
	}

	private bool IsValidIntPtr(IntPtr handle, IntPtr handle2, NVDRS_PROFILE nVDRS_PROFILE, ref int count3, uint count4, bool flag5, ref List<uint> items)
	{
		if (count3 >= nVDRS_PROFILE.numOfSettings)
		{
			return false;
		}
		NVDRS_SETTING nVDRS_SETTING = default(NVDRS_SETTING);
		nVDRS_SETTING.version = NVAPIDrsWrapper.NVDRS_SETTING_VER;
		NVDRS_SETTING pSetting = nVDRS_SETTING;
		if (NVAPIDrsWrapper.DRS_GetSetting(handle, handle2, count4, ref pSetting) != 0)
		{
			return false;
		}
		if (pSetting.settingLocation != 0)
		{
			return false;
		}
		if (!flag5 && pSetting.isCurrentPredefined == 1)
		{
			count3++;
		}
		else
		{
			if (flag5)
			{
				if (_nvidiaDrsService3 != null)
				{
					_nvidiaDrsService3.RunAction(nVDRS_PROFILE.profileName, ref pSetting);
				}
				count3++;
				AddEntry(nVDRS_PROFILE, pSetting);
				items.Add(pSetting.settingId);
				return pSetting.isCurrentPredefined != 1;
			}
			if (pSetting.isCurrentPredefined != 1)
			{
				return true;
			}
		}
		return false;
	}

	private int CalculateValue(int value, int count)
	{
		if (value <= 0)
		{
			return 0;
		}
		return (int)Math.Round((float)value * 100f / (float)count);
	}

	public async Task UpdateAsync(bool enabled, IProgress<int> progress, CancellationToken cancellationToken)
	{
		await Task.Run(delegate
		{
			List2 = new List<VersionModel>();
			_set = new HashSet<VersionModel>();
			List<uint> list = new List<uint>(_values);
			ApplyIntPtr(delegate(IntPtr handle4)
			{
				ResolveIntPtr(handle4, string.Empty);
				List<IntPtr> list2 = ResolveIntPtr3(handle4);
				int count = list2.Count;
				int num = 0;
				foreach (IntPtr item in list2)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						break;
					}
					progress?.Report(CalculateValue(num++, count));
					NVDRS_PROFILE nVDRS_PROFILE = ResolveNVDRS_PROFILE(handle4, item);
					int count2 = 0;
					List<uint> items = new List<uint>();
					bool flag = false;
					if (nVDRS_PROFILE.isPredefined == 0)
					{
						List2.Add(new VersionModel(nVDRS_PROFILE));
						_set.Add(new VersionModel(nVDRS_PROFILE));
						flag = true;
						if (enabled)
						{
							continue;
						}
					}
					foreach (uint item2 in list)
					{
						if (IsValidIntPtr(handle4, item, nVDRS_PROFILE, ref count2, item2, !enabled, ref items) && !flag)
						{
							flag = true;
							List2.Add(new VersionModel(nVDRS_PROFILE));
							if (enabled)
							{
								break;
							}
						}
					}
					if (!(flag && enabled) && count2 < nVDRS_PROFILE.numOfSettings)
					{
						foreach (NVDRS_SETTING item3 in ResolveNVDRS_SETTINGIntPtr(handle4, item))
						{
							if (list.IndexOf(item3.settingId) < 0)
							{
								list.Add(item3.settingId);
							}
							if (!enabled && items.IndexOf(item3.settingId) < 0)
							{
								AddEntry(nVDRS_PROFILE, item3);
							}
							if (item3.isCurrentPredefined != 1 && !flag)
							{
								flag = true;
								List2.Add(new VersionModel(nVDRS_PROFILE));
								if (enabled)
								{
									break;
								}
							}
						}
					}
				}
			}, flag: false, flag2: false);
		});
	}

	private void AddEntry(NVDRS_PROFILE nVDRS_PROFILE, NVDRS_SETTING nVDRS_SETTING)
	{
		bool flag = (nVDRS_SETTING.settingId & 0x70000000) != 1879048192;
		UInt32Entry uInt32Entry7 = List.FirstOrDefault((UInt32Entry uInt32Entry6) => uInt32Entry6.Count.Equals(nVDRS_SETTING.settingId));
		bool flag2 = true;
		if (uInt32Entry7 == null)
		{
			flag2 = false;
			uInt32Entry7 = new UInt32Entry(nVDRS_SETTING.settingId, nVDRS_SETTING.settingType);
		}
		if (nVDRS_SETTING.isPredefinedValid != 1)
		{
			return;
		}
		if (flag)
		{
			if (nVDRS_SETTING.settingType == NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE)
			{
				uInt32Entry7.BuildTextString(nVDRS_SETTING.predefinedValue.stringValue, nVDRS_PROFILE.profileName);
			}
			else if (nVDRS_SETTING.settingType == NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE)
			{
				uInt32Entry7.BuildText(nVDRS_SETTING.predefinedValue.dwordValue, nVDRS_PROFILE.profileName);
			}
			else if (nVDRS_SETTING.settingType == NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE)
			{
				uInt32Entry7.BuildTextUInt64(nVDRS_SETTING.predefinedValue.qwordValue, nVDRS_PROFILE.profileName);
			}
			else if (nVDRS_SETTING.settingType == NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE)
			{
				uInt32Entry7.BuildTextByte(nVDRS_SETTING.predefinedValue.binaryValue, nVDRS_PROFILE.profileName);
			}
		}
		else
		{
			uInt32Entry7.Count2++;
		}
		if (!flag2)
		{
			List.Add(uInt32Entry7);
		}
	}

	public string ReadFile(string value)
	{
		string text2 = value.ToLowerInvariant();
		string text = CoreItem33.GetText();
		try
		{
			List<string> list = new List<string>();
			ApplyIntPtr(delegate(IntPtr handle10)
			{
				ApplyIntPtr11(handle10, text);
			}, flag: false, flag2: false);
			if (File.Exists(text))
			{
				foreach (Match item in Regex.Matches(File.ReadAllText(text), "\\sProfile\\s\\\"(?<profile>.*?)\\\"(?<scope>.*?Executable.*?)EndProfile", RegexOptions.Singleline))
				{
					foreach (Match item2 in Regex.Matches(item.Result("${scope}"), "Executable\\s\\\"(?<app>.*?)\\\"", RegexOptions.Singleline))
					{
						if (item2.Result("${app}").ToLowerInvariant() == text2)
						{
							list.Add(item.Result("${profile}"));
						}
					}
				}
			}
			return string.Join(";", list);
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}
}
