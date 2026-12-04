using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using BoosterX.UI;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Core;

public sealed class NvidiaDrsService2 : DrsSettingsServiceBaseService
{
	private readonly DbInstallerService _dbInstallerService;

	private readonly BoosterX.Modules.Tweaking.Modules.Nvidia.NvidiaDrsService _nvidiaDrsService;

	private new readonly NvidiaDrsService3 _nvidiaDrsService3;

	public NvidiaDrsService2(BoosterX.Modules.Tweaking.Modules.Nvidia.SourceModelManager sourceModelManager, DbInstallerService dbInstallerService, BoosterX.Modules.Tweaking.Modules.Nvidia.NvidiaDrsService nvidiaDrsService, NvidiaDrsService3 nvidiaDrsService3)
		: base(sourceModelManager)
	{
		_dbInstallerService = dbInstallerService;
		_nvidiaDrsService = nvidiaDrsService;
		_nvidiaDrsService3 = nvidiaDrsService3;
	}

	public void RunAction(string value)
	{
		ApplyIntPtr(delegate(IntPtr handle19)
		{
			ApplyIntPtr11(handle19, value);
		}, flag: false, flag2: false);
	}

	public void RunActionString(string value)
	{
		ApplyIntPtr(delegate(IntPtr handle8)
		{
			ApplyIntPtr10(handle8, value);
			ApplyIntPtr9(handle8);
		}, flag: true, flag2: true);
	}

	public void WriteFile(IEnumerable<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> items, string text, bool flag2)
	{
		SNIDtoManagerEntry sNIDtoManagerEntry = new SNIDtoManagerEntry();
		ApplyIntPtr(delegate(IntPtr handle17)
		{
			foreach (BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel item2 in items)
			{
				SNIDtoManager item = ResolveSNIDtoManager(handle17, item2.ProfileName, flag2);
				sNIDtoManagerEntry.Items.Add(item);
			}
		}, flag: false, flag2: false);
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		foreach (SNIDtoManager item3 in sNIDtoManagerEntry.Items)
		{
			binaryWriter.Write(item3.Name);
			binaryWriter.Write(item3.EX.Count);
			foreach (string item4 in item3.EX)
			{
				binaryWriter.Write(item4);
			}
			binaryWriter.Write(item3.Items.Count);
			foreach (SNIDto item5 in item3.Items)
			{
				binaryWriter.Write(item5.SNI);
				binaryWriter.Write(item5.SID);
				binaryWriter.Write(item5.SV);
				binaryWriter.Write((byte)item5.NvidiaDrsResult);
			}
		}
		byte[] bytes = ByteHelper3.ResolveByte(memoryStream.ToArray()).ResolveByte(2);
		File.WriteAllBytes(text, bytes);
	}

	public byte[] ResolveByte(IEnumerable<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> items, bool flag)
	{
		SNIDtoManagerEntry sNIDtoManagerEntry = new SNIDtoManagerEntry();
		ApplyIntPtr(delegate(IntPtr handle15)
		{
			foreach (BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel item2 in items)
			{
				SNIDtoManager item = ResolveSNIDtoManager(handle15, item2.ProfileName, flag);
				sNIDtoManagerEntry.Items.Add(item);
			}
		}, flag: false, flag2: false);
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		foreach (SNIDtoManager item3 in sNIDtoManagerEntry.Items)
		{
			binaryWriter.Write(item3.Name);
			binaryWriter.Write(item3.EX.Count);
			foreach (string item4 in item3.EX)
			{
				binaryWriter.Write(item4);
			}
			binaryWriter.Write(item3.Items.Count);
			foreach (SNIDto item5 in item3.Items)
			{
				binaryWriter.Write(item5.SNI);
				binaryWriter.Write(item5.SID);
				binaryWriter.Write(item5.SV);
				binaryWriter.Write((byte)item5.NvidiaDrsResult);
			}
		}
		return ByteHelper3.ResolveByte(memoryStream.ToArray()).ResolveByte(2);
	}

	internal static bool IsValidByte(byte[] bytes, byte[] bytes2)
	{
		if (bytes != null && bytes2 != null)
		{
			SNIDtoManagerEntry sNIDtoManagerEntry = ResolveSNIDtoManagerEntry(bytes);
			Dictionary<string, SNIDtoManager> cache = ResolveSNIDtoManagerEntry(bytes2).Items.ToDictionary((SNIDtoManager sNIDtoManager13) => sNIDtoManager13.Name, StringComparer.OrdinalIgnoreCase);
			SNIDtoManager value;
			return sNIDtoManagerEntry.Items.All((SNIDtoManager sNIDtoManager10) => cache.TryGetValue(sNIDtoManager10.Name, out value) && ResolveString(sNIDtoManager10).SequenceEqual(ResolveString(value), StringComparer.OrdinalIgnoreCase));
		}
		return false;
	}

	private static SNIDtoManagerEntry ResolveSNIDtoManagerEntry(byte[] bytes)
	{
		byte[] buffer = ByteHelper3.ResolveByte2(bytes.ResolveByte(2));
		SNIDtoManagerEntry sNIDtoManagerEntry = new SNIDtoManagerEntry();
		MemoryStream memoryStream = new MemoryStream(buffer);
		try
		{
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			try
			{
				while (memoryStream.Position < memoryStream.Length)
				{
					SNIDtoManager sNIDtoManager = new SNIDtoManager
					{
						Name = binaryReader.ReadString()
					};
					int num = binaryReader.ReadInt32();
					for (int i = 0; i < num; i++)
					{
						sNIDtoManager.EX.Add(binaryReader.ReadString());
					}
					int num2 = binaryReader.ReadInt32();
					for (int j = 0; j < num2; j++)
					{
						sNIDtoManager.Items.Add(new SNIDto
						{
							SNI = binaryReader.ReadString(),
							SID = binaryReader.ReadUInt32(),
							SV = binaryReader.ReadString(),
							NvidiaDrsResult = (NvidiaDrsResult)binaryReader.ReadByte()
						});
					}
					sNIDtoManagerEntry.Items.Add(sNIDtoManager);
				}
				return sNIDtoManagerEntry;
			}
			finally
			{
				((IDisposable)binaryReader).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	private static List<string> ResolveString(SNIDtoManager sNIDtoManager)
	{
		List<string> list = new List<string>();
		foreach (string item in sNIDtoManager.EX)
		{
			list.Add("E\u001f" + item);
		}
		foreach (SNIDto item2 in sNIDtoManager.Items)
		{
			list.Add($"S\u001f{item2.SID:X8}\u001f{(byte)item2.NvidiaDrsResult}\u001f{item2.SV}");
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	private SNIDtoManager ResolveSNIDtoManager(IntPtr handle, string text, bool flag2)
	{
		SNIDtoManager sNIDtoManager = new SNIDtoManager();
		IntPtr intPtr = ResolveIntPtr(handle, text);
		if (intPtr != IntPtr.Zero)
		{
			sNIDtoManager.Name = text;
			foreach (NVDRS_APPLICATION_V4 item2 in ResolveNVDRS_APPLICATION_V4(handle, intPtr))
			{
				sNIDtoManager.EX.Add(item2.appName);
			}
			foreach (NVDRS_SETTING item3 in ResolveNVDRS_SETTINGIntPtr(handle, intPtr))
			{
				bool flag3 = item3.isCurrentPredefined == 1;
				if (item3.settingLocation == NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION && (!flag3 || flag2))
				{
					NVDRS_SETTING nVDRS_SETTING = item3;
					_nvidiaDrsService3.RunAction(text, ref nVDRS_SETTING);
					SNIDto item = BoosterX.Modules.Tweaking.Modules.Nvidia.NvidiaDrsService2.ResolveSNIDto(nVDRS_SETTING);
					sNIDtoManager.Items.Add(item);
				}
			}
		}
		return sNIDtoManager;
	}

	internal SNIDtoManagerEntry ReadFile(string value)
	{
		SNIDtoManagerEntry sNIDtoManagerEntry = new SNIDtoManagerEntry();
		if (Path.GetExtension(value).Equals(".nip", StringComparison.OrdinalIgnoreCase))
		{
			return XmlService4.ResolveSNIDtoManagerEntry(File.ReadAllText(value));
		}
		return ResolveSNIDtoManagerEntry(File.ReadAllBytes(value));
	}

	public string BuildText(string value)
	{
		StringBuilder builder = new StringBuilder();
		bool isEnabled = false;
		SNIDtoManagerEntry sNIDtoManagerEntry = ReadFile(value);
		ApplyIntPtr(delegate(IntPtr handle2)
		{
			foreach (SNIDtoManager item in sNIDtoManagerEntry.Items)
			{
				bool flag = false;
				IntPtr intPtr = ResolveIntPtr(handle2, item.Name);
				if (intPtr == IntPtr.Zero)
				{
					intPtr = ResolveIntPtr2(handle2, item.Name);
					NVAPIDrsWrapper.DRS_SaveSettings(handle2);
					flag = true;
				}
				if (intPtr != IntPtr.Zero)
				{
					bool flag2 = false;
					_dbInstallerService.TryResolve(item.Name, out flag2);
					try
					{
						AddEntry(handle2, intPtr, item);
						AddEntryIntPtr(handle2, intPtr, item, item.Name);
					}
					catch (NvidiaException ex)
					{
						if (flag)
						{
							NVAPIDrsWrapper.DRS_DeleteProfile(handle2, intPtr);
						}
						builder.AppendLine($"Failed to import profile '{item.Name}'");
						if (ex is CustomNvidiaException ex2)
						{
							string arg = _nvidiaDrsService.ReadFile(ex2.Name);
							builder.AppendLine($"- application '{ex2.Name}' is already in use by profile '{arg}'");
							isEnabled = true;
						}
						else
						{
							builder.AppendLine($"- {ex.Message}");
						}
						builder.AppendLine();
					}
					NVAPIDrsWrapper.DRS_SaveSettings(handle2);
				}
			}
		}, flag: false, flag2: false);
		if (isEnabled)
		{
			builder.AppendLine("Hint: If just the profile name has been changed by nvidia, consider to manually modify the profile name inside the import file using a text editor.");
		}
		return builder.ToString();
	}

	private bool CreateBoolean(string value, SNIDtoManager sNIDtoManager)
	{
		return sNIDtoManager.EX.Any((string value4) => value4.Equals(value));
	}

	private void AddEntry(IntPtr handle, IntPtr handle2, SNIDtoManager sNIDtoManager)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (NVDRS_APPLICATION_V4 item in ResolveNVDRS_APPLICATION_V4(handle, handle2))
		{
			if (CreateBoolean(item.appName, sNIDtoManager) && !hashSet.Contains(item.appName))
			{
				hashSet.Add(item.appName);
			}
			else
			{
				NVAPIDrsWrapper.DRS_DeleteApplication(handle, handle2, new StringBuilder(item.appName));
			}
		}
		foreach (string item2 in sNIDtoManager.EX)
		{
			if (!hashSet.Contains(item2))
			{
				try
				{
					ApplyIntPtr7(handle, handle2, item2);
				}
				catch (NvidiaException)
				{
					throw new CustomNvidiaException(item2);
				}
			}
		}
	}

	private uint CalculateValue(uint value, SNIDtoManager sNIDtoManager)
	{
		SNIDto sNIDto7 = sNIDtoManager.Items.FirstOrDefault((SNIDto sNIDto6) => sNIDto6.SID.Equals(value));
		if (sNIDto7 != null)
		{
			return uint.Parse(sNIDto7.SV);
		}
		return 0u;
	}

	private SNIDto CreateSNIDto(uint value, SNIDtoManager sNIDtoManager)
	{
		return sNIDtoManager.Items.FirstOrDefault((SNIDto sNIDto21) => sNIDto21.SID.Equals(value));
	}

	private bool CreateBooleanUInt32(uint value, SNIDtoManager sNIDtoManager)
	{
		return sNIDtoManager.Items.Any((SNIDto sNIDto23) => sNIDto23.SID.Equals(value));
	}

	private void AddEntryIntPtr(IntPtr handle, IntPtr handle2, SNIDtoManager sNIDtoManager, string text3)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (NVDRS_SETTING item in ResolveNVDRS_SETTINGIntPtr(handle, handle2))
		{
			bool num = item.settingLocation == NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION;
			bool flag = item.isCurrentPredefined == 1;
			if (num)
			{
				bool flag2 = CreateBooleanUInt32(item.settingId, sNIDtoManager);
				SNIDto sNIDto = CreateSNIDto(item.settingId, sNIDtoManager);
				NVDRS_SETTING nVDRS_SETTING = item;
				_nvidiaDrsService3.RunAction(text3, ref nVDRS_SETTING);
				if (flag && flag2 && BoosterX.Modules.Tweaking.Modules.Nvidia.NvidiaDrsService2.Matches(nVDRS_SETTING, sNIDto))
				{
					hashSet.Add(item.settingId);
				}
				else if (flag2)
				{
					NVDRS_SETTING nVDRS_SETTING2 = BoosterX.Modules.Tweaking.Modules.Nvidia.NvidiaDrsService2.ResolveNVDRS_SETTING(sNIDto);
					ApplyIntPtr2(handle, handle2, nVDRS_SETTING2);
					hashSet.Add(item.settingId);
				}
				else if (!flag)
				{
					NVAPIDrsWrapper.DRS_DeleteProfileSetting(handle, handle2, item.settingId);
				}
			}
		}
		foreach (SNIDto item2 in sNIDtoManager.Items)
		{
			if (hashSet.Contains(item2.SID))
			{
				continue;
			}
			NVDRS_SETTING nVDRS_SETTING3 = BoosterX.Modules.Tweaking.Modules.Nvidia.NvidiaDrsService2.ResolveNVDRS_SETTING(item2);
			try
			{
				ApplyIntPtr2(handle, handle2, nVDRS_SETTING3);
			}
			catch (NvidiaException ex)
			{
				if (ex.NVAPI_STATUS != NVAPI_STATUS.NVAPI_SETTING_NOT_FOUND)
				{
					throw;
				}
			}
		}
	}
}
