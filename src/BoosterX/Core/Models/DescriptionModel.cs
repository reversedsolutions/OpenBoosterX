using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BoosterX.Modules.Common.Utils.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class DescriptionModel : CleanUpService
{
	public override string Name
	{
		get
		{
			return "RegistryClean";
		}
		set
		{
		}
	}

	public override string Description => LocalizationService.GetString("PrivacyTracesCleanDesc");

	public override bool IsPRO => true;

	public DescriptionModel()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	[SpecialName]
	protected internal override bool Validate()
	{
		return LicenseStateStore.IsProActive();
	}

	protected internal override object Compute()
	{
		return "RegistryClean";
	}

	protected internal override Task UpdateAsync()
	{
		return UpdateAsync3();
	}

	protected override async void RunAction()
	{
		await Task.Run((Func<Task>)UpdateAsync4);
	}

	private new async Task UpdateAsync3()
	{
		await Task.Run((Action)ReadRegistryValue);
	}

	private new async Task UpdateAsync4()
	{
		if (!_toDelete)
		{
			await UpdateAsync3();
			TweakQueueManager.GetInstance().ContainsItemType(typeof(CleanUpService2), Name);
			return;
		}
		if (!LicenseStateStore.IsProActive())
		{
			await UpdateAsyncString(LocalizationService.GetString("prorequired"), VisualUtils.mainColor);
		}
		else
		{
			if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault())
			{
				_isEnabled = true;
				await UpdateAsyncString(LocalizationService.GetString("Cleaning"), VisualUtils.mainColor);
				await base.UpdateAsync4();
				_isEnabled = false;
				base.ToDelete = false;
				return;
			}
			await UpdateAsyncString(LocalizationService.GetString("willbecleaned"), VisualUtils.mainColor);
		}
		TweakQueueManager.GetInstance().ComputeString(Name, GetCleanUpService2, "RegistryClean", flag3: true, LicenseStateStore.IsProActive());
	}

	private CleanUpService2 GetCleanUpService2()
	{
		return _cleanUpService2;
	}

	private void ReadRegistryValue()
	{
		int num = 0;
		string[] entries = CoreItem15.Entries;
		foreach (string name in entries)
		{
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(name);
				if (registryKey != null)
				{
					num += registryKey.ValueCount;
				}
			}
			catch
			{
			}
		}
		entries = CoreItem15.Entries2;
		foreach (string name2 in entries)
		{
			try
			{
				using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(name2);
				if (registryKey2 != null)
				{
					num += registryKey2.ValueCount;
				}
			}
			catch
			{
			}
		}
		UpdateAsyncString(LocalizationService.GetString("canbecleaned") + num, VisualUtils.grayColor);
	}
}
