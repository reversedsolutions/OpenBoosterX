using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using BoosterX.Core;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class NvidiaDrsService3 : DrsSettingsServiceBaseService
{
	private static readonly byte[] _buffer = new byte[256]
	{
		47, 124, 79, 139, 32, 36, 82, 141, 38, 60,
		148, 119, 243, 124, 152, 165, 250, 113, 182, 128,
		221, 53, 132, 186, 253, 182, 166, 27, 57, 196,
		204, 176, 126, 149, 217, 238, 24, 75, 156, 245,
		45, 78, 208, 193, 85, 23, 223, 24, 30, 11,
		24, 139, 136, 88, 134, 90, 30, 3, 237, 86,
		251, 22, 254, 138, 1, 50, 156, 141, 242, 232,
		74, 230, 144, 142, 21, 104, 232, 45, 244, 64,
		55, 154, 114, 199, 2, 12, 209, 211, 88, 234,
		98, 209, 152, 54, 43, 178, 22, 213, 222, 147,
		241, 186, 116, 227, 50, 196, 159, 246, 18, 254,
		24, 192, 187, 53, 121, 156, 107, 122, 35, 127,
		43, 21, 155, 66, 7, 26, 255, 105, 251, 156,
		189, 35, 151, 168, 34, 99, 143, 50, 200, 233,
		155, 99, 28, 238, 44, 217, 237, 141, 58, 53,
		156, 177, 96, 174, 94, 245, 151, 107, 159, 32,
		140, 247, 152, 44, 67, 121, 149, 29, 205, 70,
		54, 108, 217, 103, 32, 171, 65, 34, 33, 229,
		85, 130, 245, 39, 32, 245, 8, 7, 63, 109,
		105, 217, 28, 75, 248, 38, 3, 110, 178, 63,
		30, 230, 202, 61, 97, 68, 176, 146, 175, 240,
		136, 202, 224, 95, 93, 244, 223, 198, 76, 164,
		224, 202, 176, 32, 93, 192, 250, 221, 154, 52,
		143, 80, 121, 90, 95, 124, 25, 158, 64, 112,
		113, 181, 69, 25, 184, 83, 252, 223, 36, 190,
		34, 28, 121, 191, 66, 137
	};

	private HashSet<string> __set = new HashSet<string>();

	public NvidiaDrsService3(SourceModelManager sourceModelManager)
		: base(sourceModelManager)
	{
		try
		{
			MatchPattern();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("CreateInternalSettingMap failed during construction", exception);
		}
	}

	private uint CalculateValue(uint value)
	{
		return BitConverter.ToUInt32(new byte[4]
		{
			_buffer[value & 0xFF],
			_buffer[(value + 1) & 0xFF],
			_buffer[(value + 2) & 0xFF],
			_buffer[(value + 3) & 0xFF]
		}, 0);
	}

	public uint CalculateValueUInt32(uint value, uint count)
	{
		uint value2 = count << 1;
		uint num = CalculateValue(value2);
		return value ^ num;
	}

	public string FormatText(byte[] bytes, uint count)
	{
		uint num = count << 1;
		for (uint num2 = 0u; num2 < (uint)bytes.Length; num2++)
		{
			bytes[num2] ^= _buffer[(num + num2) & 0xFF];
		}
		return Encoding.Unicode.GetString(bytes).Trim(default(char));
	}

	public void RunAction(string value, ref NVDRS_SETTING nVDRS_SETTING)
	{
		if (nVDRS_SETTING.isPredefinedValid != 1 || !ContainsItem(value, nVDRS_SETTING.settingId))
		{
			return;
		}
		if (nVDRS_SETTING.settingType == NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE)
		{
			nVDRS_SETTING.predefinedValue.stringValue = FormatText(nVDRS_SETTING.predefinedValue.rawData, nVDRS_SETTING.settingId);
			if (nVDRS_SETTING.isCurrentPredefined == 1)
			{
				nVDRS_SETTING.currentValue.stringValue = FormatText(nVDRS_SETTING.currentValue.rawData, nVDRS_SETTING.settingId);
			}
		}
		else if (nVDRS_SETTING.settingType == NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE)
		{
			nVDRS_SETTING.predefinedValue.dwordValue = CalculateValueUInt32(nVDRS_SETTING.predefinedValue.dwordValue, nVDRS_SETTING.settingId);
			if (nVDRS_SETTING.isCurrentPredefined == 1)
			{
				nVDRS_SETTING.currentValue.dwordValue = CalculateValueUInt32(nVDRS_SETTING.currentValue.dwordValue, nVDRS_SETTING.settingId);
			}
		}
	}

	private string FormatTextString(string value, uint count)
	{
		return value + count.ToString("X8").ToLowerInvariant();
	}

	public bool ContainsItem(string value, uint count)
	{
		return __set.Contains(FormatTextString(value, count));
	}

	private void MatchPattern()
	{
		string text = CoreItem33.GetText();
		try
		{
			ApplyIntPtr(delegate(IntPtr handle2)
			{
				ApplyIntPtr11(handle2, text);
			}, flag: false, flag2: false);
			if (!File.Exists(text))
			{
				return;
			}
			string[] array = File.ReadAllLines(text);
			__set = new HashSet<string>();
			Regex regex = new Regex("Profile\\s\\\"(?<profileName>.*?)\\\"", RegexOptions.Compiled);
			Regex regex2 = new Regex("ID_0x(?<sid>[0-9a-fA-F]+)\\s\\=.*?InternalSettingFlag\\=V0", RegexOptions.Compiled);
			string text2 = string.Empty;
			for (int i = 0; i < array.Length; i++)
			{
				foreach (Match item in regex.Matches(array[i]))
				{
					text2 = item.Result("${profileName}");
				}
				foreach (Match item2 in regex2.Matches(array[i]))
				{
					__set.Add(text2 + item2.Result("${sid}"));
				}
			}
		}
		catch
		{
			DeletePath(text);
		}
		finally
		{
			DeletePath(text);
		}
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
		catch (IOException exception)
		{
			AppLogger.WarnString("Failed to delete temporary NVIDIA DRS file", exception);
		}
		catch (UnauthorizedAccessException exception2)
		{
			AppLogger.WarnString("Access denied while deleting temporary NVIDIA DRS file", exception2);
		}
	}
}
