using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using BoosterX.UI;

namespace BoosterX.Core;

public static class VersionModelExtensions
{
	private static DbInstallerService _dbInstallerService = UserfriendlyNameDtoEntryHandler.DbInstallerService;

	private static BoosterX.Modules.Tweaking.Modules.Nvidia.NvidiaDrsService _nvidiaDrsService = UserfriendlyNameDtoEntryHandler.NvidiaDrsService;

	private static BoosterX.Modules.Tweaking.Modules.Nvidia.SourceModelManager _sourceModelManager = UserfriendlyNameDtoEntryHandler.SourceModelManager;

	private static NvidiaDrsService2 _nvidiaDrsService2 = UserfriendlyNameDtoEntryHandler.NvidiaDrsService2;

	private static bool _boolean = false;

	public static bool GetBoolean()
	{
		return _boolean;
	}

	private static void SetBoolean(bool enabled)
	{
		_boolean = enabled;
	}

	public static async Task<ProfilesRecord> GetProfilesRecordAsync()
	{
		return await ResolveProfilesRecordAsyncCancellationToken(default(CancellationToken), flag: false);
	}

	public static async Task<ProfilesRecord> ResolveProfilesRecordAsync(CancellationToken cancellationToken)
	{
		return await ResolveProfilesRecordAsyncCancellationToken(cancellationToken, flag: false);
	}

	public static async Task<ProfilesRecord> ResolveProfilesRecordAsyncCancellationToken(CancellationToken cancellationToken, bool flag)
	{
		List<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> list = null;
		BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel = null;
		await Task.Run(delegate
		{
			list = _dbInstallerService.ResolveVersionModel(ref versionModel);
			if (flag)
			{
				list.Remove(versionModel);
				list.Sort();
				list.Insert(0, versionModel);
			}
		}, cancellationToken);
		return new ProfilesRecord(list, versionModel);
	}

	public static async Task<(List<SettingItemRecord>, Dictionary<string, string>)> ResolveValueTupleAsync(this BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel)
	{
		return await versionModel.ResolveValueTupleAsync3((NVIDIAPageVMOption)0, flag2: false, default(CancellationToken));
	}

	public static async Task<(List<SettingItemRecord>, Dictionary<string, string>)> ResolveValueTupleAsyncVersionModel(this BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel, NVIDIAPageVMOption nVIDIAPageVMOption)
	{
		return await versionModel.ResolveValueTupleAsync3(nVIDIAPageVMOption, flag2: false, default(CancellationToken));
	}

	public static async Task<(List<SettingItemRecord>, Dictionary<string, string>)> ResolveValueTupleAsync2(this BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel, NVIDIAPageVMOption nVIDIAPageVMOption, bool flag2)
	{
		return await versionModel.ResolveValueTupleAsync3(nVIDIAPageVMOption, flag2, default(CancellationToken));
	}

	public static async Task<(List<SettingItemRecord>, Dictionary<string, string>)> ResolveValueTupleAsync3(this BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel, NVIDIAPageVMOption nVIDIAPageVMOption, bool flag2, CancellationToken cancellationToken)
	{
		if (nVIDIAPageVMOption == (NVIDIAPageVMOption)1 && !GetBoolean())
		{
			throw new InvalidOperationException("ProfilesScanned");
		}
		List<SettingItemRecord> list = new List<SettingItemRecord>();
		Dictionary<string, string> cache = new Dictionary<string, string>();
		await Task.Run(delegate
		{
			foreach (SettingTextLocModel item2 in _dbInstallerService.ResolveSettingTextLocModelString(versionModel.ProfileName, nVIDIAPageVMOption, ref cache).Where((SettingTextLocModel settingTextLoc9) => settingTextLoc9.GetFlag3() == flag2))
			{
				BoosterX.Modules.Tweaking.Modules.Nvidia.DescriptionModel descriptionModel = _sourceModelManager.ResolveDescriptionModel2(item2.GetUInt32(), nVIDIAPageVMOption);
				if (descriptionModel == null || descriptionModel.Values.Count() >= 1)
				{
					List<SettingItemRecord> list2 = list;
					SettingItemRecord item = default(SettingItemRecord);
					item.SettingItem = item2;
					item.SetDescriptionModel(descriptionModel);
					list2.Add(item);
				}
			}
		}, cancellationToken);
		return (list, cache);
	}

	public static async Task UpdateAsync()
	{
		await ApplyCancellationTokenAsync(default(CancellationToken));
	}

	public static async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		if (GetBoolean())
		{
			await _nvidiaDrsService.UpdateAsync(enabled: true, null, cancellationToken);
			return;
		}
		await _nvidiaDrsService.UpdateAsync(enabled: false, null, cancellationToken);
		RunAction();
		SetBoolean(enabled: true);
	}

	public static void RunAction()
	{
		RunActionBoolean(enabled: false);
	}

	public static void RunActionBoolean(bool enabled)
	{
		_sourceModelManager.AddEntry(enabled);
	}

	public static async Task ApplyVersionModelAsync(this BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel, IEnumerable<SettingTextLocModel> items, CancellationToken cancellationToken)
	{
		await Task.Run(delegate
		{
			if (items.Count() > 0)
			{
				_dbInstallerService.CalculateValueVersionModel(versionModel, items);
			}
		}, cancellationToken);
	}

	public static void RunAction2()
	{
		ApplyCancellationToken(default(CancellationToken));
	}

	public static void ApplyCancellationToken(CancellationToken cancellationToken)
	{
		NvidiaDrsService.RunAction();
		SetBoolean(enabled: false);
	}

	public static void ApplyVersionModel(this BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel, string text)
	{
		versionModel.ApplyVersionModel2(text, flag2: true);
	}

	public static void ApplyVersionModel2(this BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel, string text, bool flag2)
	{
		_nvidiaDrsService2.WriteFile(new BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel[1] { versionModel }, text, flag2);
	}

	public static void ApplyVersionModel3(this IEnumerable<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> items, string text)
	{
		items.ApplyVersionModel4(text, flag2: true);
	}

	public static void ApplyVersionModel4(this IEnumerable<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> items, string text, bool flag2)
	{
		_nvidiaDrsService2.WriteFile(items, text, flag2);
	}

	public static byte[] ResolveByte(this IEnumerable<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> items, bool flag)
	{
		return _nvidiaDrsService2.ResolveByte(items, flag);
	}

	public static void RunActionString(string value)
	{
		_nvidiaDrsService2.RunAction(value);
	}

	public static void RunAction3(string value)
	{
		_nvidiaDrsService2.BuildText(value);
	}

	internal static SNIDtoManagerEntry ResolveSNIDtoManagerEntry(string value)
	{
		return _nvidiaDrsService2.ReadFile(value);
	}

	public static void RunAction4(string value)
	{
		_nvidiaDrsService2.RunActionString(value);
	}

	public static async Task<bool> IsValidVersionModelAsync(this BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel)
	{
		bool isEnabled = false;
		await Task.Run(delegate
		{
			_dbInstallerService.TryResolve(versionModel.ProfileName, out isEnabled);
		});
		return isEnabled;
	}

	public static async Task<bool> ValidateAsync()
	{
		bool result = false;
		await Task.Run(delegate
		{
			_dbInstallerService.RunAction2();
		});
		return result;
	}

	public static List<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> GetVersionModel()
	{
		return _nvidiaDrsService.List2;
	}

	public static BoosterXOptionKind26 ResolveBoosterXOptionKind26(this BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel)
	{
		if (_nvidiaDrsService.List2.Contains(versionModel))
		{
			return (BoosterXOptionKind26)0;
		}
		if (_nvidiaDrsService._set.Contains(versionModel))
		{
			return (BoosterXOptionKind26)1;
		}
		return (BoosterXOptionKind26)2;
	}
}
