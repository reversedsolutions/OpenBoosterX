using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BackupService3
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	public static WinFeaturesService WinFeaturesService;

	public static async Task<WinFeaturesService> RunSynchronizedAsync(bool enabled)
	{
		await _semaphore.WaitAsync();
		try
		{
			if (WinFeaturesService == null)
			{
				WinFeaturesService = new WinFeaturesService();
			}
			if (!enabled)
			{
				await WinFeaturesService.LoadTask.ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				await WinFeaturesService.UpdateAsyncBoolean(enabled: true).ConfigureAwait(continueOnCapturedContext: false);
			}
			return WinFeaturesService;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[WinFeatures] Failed to load Windows Features", exception);
			return null;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static async Task CleanupResourcesAsync()
	{
		if (WinFeaturesService == null)
		{
			await RunSynchronizedAsync(enabled: false);
		}
		await UpdateAsync();
		RunAction();
		foreach (NameBModel tweak in WinFeaturesService.Tweaks)
		{
			string value = string.Empty;
			if (NetFx3Service.Cache2.TryGetValue(tweak.GetText4(), out value))
			{
				if (value == "BEST")
				{
					tweak.RunAction10();
				}
				else
				{
					tweak.RunAction12();
				}
			}
		}
	}

	public static async Task CleanupResourcesAsync2()
	{
		if (!LicenseStateStore.IsProActive())
		{
			return;
		}
		if (WinFeaturesService == null)
		{
			await RunSynchronizedAsync(enabled: false);
		}
		await UpdateAsync();
		RunAction();
		foreach (NameBModel tweak in WinFeaturesService.Tweaks)
		{
			tweak.RunAction10();
		}
	}

	public static async Task CleanupResourcesAsync3()
	{
		if (!LicenseStateStore.IsProActive())
		{
			return;
		}
		if (WinFeaturesService == null)
		{
			await RunSynchronizedAsync(enabled: false);
		}
		await UpdateAsync();
		RunAction();
		foreach (NameBModel tweak in WinFeaturesService.Tweaks)
		{
			string value = string.Empty;
			if (NetFx3Service.Cache3.TryGetValue(tweak.GetText4(), out value))
			{
				if (value == "BEST")
				{
					tweak.RunAction10();
				}
				else
				{
					tweak.RunAction12();
				}
			}
		}
	}

	public static async Task UpdateAsync()
	{
		if (WinFeaturesService == null)
		{
			await RunSynchronizedAsync(enabled: false).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await WinFeaturesService.LoadTask.ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static void RunAction()
	{
		if (WinFeaturesService == null)
		{
			throw new InvalidOperationException("Windows Features view model is unavailable.");
		}
		if (WinFeaturesService.Exception != null)
		{
			throw new InvalidOperationException("Windows Features failed to load.", WinFeaturesService.Exception);
		}
		if (!WinFeaturesService.FeaturesLoaded || WinFeaturesService.Tweaks.Count == 0)
		{
			throw new InvalidOperationException("Windows Features did not finish loading.");
		}
	}

	internal static List<string> GetString()
	{
		List<string> list = new List<string>();
		if (WinFeaturesService != null)
		{
			foreach (NameBModel tweak in WinFeaturesService.Tweaks)
			{
				list.Add(tweak.GetText());
			}
		}
		return list;
	}

	public static async Task<List<TypeDto2>> GetListAsync()
	{
		return await ResolveListAsync(enabled: false, flag: false).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static async Task<List<TypeDto2>> GetListAsync2()
	{
		return await ResolveListAsync(enabled: true, flag: true).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<List<TypeDto2>> ResolveListAsync(bool enabled, bool flag)
	{
		List<TypeDto2> list = new List<TypeDto2>();
		try
		{
			WinFeaturesService winFeaturesService = await RunSynchronizedAsync(enabled).ConfigureAwait(continueOnCapturedContext: false);
			object ex;
			if (winFeaturesService == null || winFeaturesService.Exception != null || !winFeaturesService.FeaturesLoaded)
			{
				if (winFeaturesService != null)
				{
					ex = winFeaturesService.Exception;
					if (ex != null)
					{
						goto IL_0273;
					}
				}
				ex = new InvalidOperationException("Windows Features did not finish loading.");
				goto IL_0273;
			}
			List<NameBModel> list2 = winFeaturesService.Tweaks.ToList();
			await Task.WhenAll(list2.Select((NameBModel nameBModel11) => nameBModel11.GetTask())).ConfigureAwait(continueOnCapturedContext: false);
			if (list2.Count == 0)
			{
				throw new InvalidOperationException("Windows Features collection is empty.");
			}
			List<string> list3 = list2.Where((NameBModel nameBModel12) => string.IsNullOrWhiteSpace(nameBModel12.CurrentValueType)).Select((NameBModel nameBModel13) => nameBModel13.GetText4()).ToList();
			if (list3.Count > 0)
			{
				throw new InvalidOperationException($"Windows Features state is incomplete for {list3.Count} component(s): " + string.Join(", ", list3.Take(5)));
			}
			foreach (NameBModel item in list2)
			{
				list.Add(new TypeDto2
				{
					Type = AutorunsMode.Features,
					Name = item.GetText4(),
					State = item.CurrentValueType
				});
			}
			goto end_IL_001e;
			IL_0273:
			throw (Exception)ex;
			end_IL_001e:;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackUp] Failed to capture Windows Features", exception);
			if (flag)
			{
				throw;
			}
		}
		return list;
	}
}
