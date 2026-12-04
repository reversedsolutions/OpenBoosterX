using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Domain.Tweaks;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules.Debloat;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class WinUwpAppsModelsModelHandler
{
	private static WinUwpAppsModelsModel _winUwpAppsModelsModel = new WinUwpAppsModelsModel();

	private static bool _isEnabled = false;

	private static readonly object _syncRoot = new object();

	private static Task _task = Task.CompletedTask;

	private static CancellationTokenSource _cts;

	private static int _count = 0;

	private static bool _isEnabled2;

	private static bool _isEnabled3;

	public static WinUwpAppsModelsModel ResolveWinUwpAppsModelsModel(bool enabled)
	{
		bool flag;
		lock (_syncRoot)
		{
			flag = !_isEnabled || enabled || (!_isEnabled2 && !_isEnabled3);
			_isEnabled = true;
		}
		if (flag)
		{
			TweakQueueManager.GetInstance().RemoveEntry2<AppxService>();
			CancelOperation();
		}
		return _winUwpAppsModelsModel;
	}

	private static void CancelOperation()
	{
		lock (_syncRoot)
		{
			_cts?.Cancel();
			CancellationTokenSource cancellationTokenSource = (_cts = new CancellationTokenSource());
			int count = ++_count;
			_isEnabled2 = true;
			_isEnabled3 = false;
			_task = UpdateUiAsync(cancellationTokenSource, count);
		}
	}

	private static async Task UpdateUiAsync(CancellationTokenSource cancellationTokenSource, int count)
	{
		CancellationToken token = cancellationTokenSource.Token;
		try
		{
			_winUwpAppsModelsModel.RunAction2();
			Task<ObservableCollection<NameBModel>> task = TweaksResourceLoader.UpdateUiAsync(typeof(DebloatPage), flag: true);
			Task<DisplayNameModelEntry> task2 = Task.Run(() => DisplayNameModelEntryHelper.GetDisplayNameModelEntry(), token);
			await Task.WhenAll(task, task2);
			token.ThrowIfCancellationRequested();
			DisplayNameModelEntry displayNameModelEntry = task2.Result ?? new DisplayNameModelEntry();
			List<DebloatService> list = displayNameModelEntry.GetList().Select(DisplayNameModelHelper.ResolveDebloatService).Where((DebloatService debloatService14) => debloatService14 != null)
				.ToList();
			List<DebloatService> list2 = displayNameModelEntry.GetList2().Select(DisplayNameModelHelper.ResolveDebloatService).Where((DebloatService debloatService15) => debloatService15 != null)
				.ToList();
			token.ThrowIfCancellationRequested();
			lock (_syncRoot)
			{
				if (count != _count)
				{
					return;
				}
			}
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				lock (_syncRoot)
				{
					if (count != _count)
					{
						return;
					}
				}
				_winUwpAppsModelsModel.ResetState();
				_winUwpAppsModelsModel.CustomDebloatList = task.Result ?? new ObservableCollection<NameBModel>();
				_winUwpAppsModelsModel.WinUwpAppsModels = new ObservableCollection<DebloatService>(list);
				_winUwpAppsModelsModel.NonRemovableWinUwpAppsModels = new ObservableCollection<DebloatService>(list2);
			});
			token.ThrowIfCancellationRequested();
			lock (_syncRoot)
			{
				if (count == _count)
				{
					_isEnabled3 = true;
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
		}
		finally
		{
			bool flag;
			lock (_syncRoot)
			{
				if (flag = count == _count)
				{
					_isEnabled2 = false;
					_cts = null;
				}
			}
			if (flag)
			{
				_winUwpAppsModelsModel.RunAction3();
			}
			cancellationTokenSource.Dispose();
		}
	}

	public static void CancelOperation2()
	{
		lock (_syncRoot)
		{
			_count++;
			_isEnabled2 = false;
			_isEnabled3 = false;
			_cts?.Cancel();
			_cts = null;
		}
	}

	public static async Task CleanupResourcesAsync()
	{
		if (!_isEnabled)
		{
			ResolveWinUwpAppsModelsModel(enabled: false);
		}
		await UpdateAsync();
		IEnumerable<string> source = ResolveString(TweakingModeControllerService.GetInstance().GetTweakingMode());
		if (_winUwpAppsModelsModel.WinUwpAppsModels.Count != 0)
		{
			foreach (DebloatService debloatService in _winUwpAppsModelsModel.WinUwpAppsModels)
			{
				if (source.Any((string value19) => debloatService.AppxFullName?.StartsWith(value19, StringComparison.OrdinalIgnoreCase) ?? false))
				{
					debloatService.ToDelete = true;
				}
			}
		}
		foreach (NameBModel customDebloat in _winUwpAppsModelsModel.CustomDebloatList)
		{
			customDebloat.RunAction11();
		}
	}

	internal static IEnumerable<string> ResolveString(TweakingMode tweakingMode)
	{
		if (tweakingMode == TweakingMode.Safe)
		{
			return BoosterXService.List11;
		}
		return BoosterXService.List11.Concat(BoosterXService.List12);
	}

	public static async Task CleanupResourcesAsync2()
	{
		if (!_isEnabled)
		{
			ResolveWinUwpAppsModelsModel(enabled: false);
		}
		await UpdateAsync();
		if (_winUwpAppsModelsModel.WinUwpAppsModels.Count != 0)
		{
			foreach (DebloatService winUwpAppsModel in _winUwpAppsModelsModel.WinUwpAppsModels)
			{
				winUwpAppsModel.ToDelete = true;
			}
		}
		foreach (NameBModel customDebloat in _winUwpAppsModelsModel.CustomDebloatList)
		{
			customDebloat.RunAction10();
		}
	}

	public static async Task UpdateAsync()
	{
		Task task;
		lock (_syncRoot)
		{
			task = _task;
		}
		if (await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(20.0))) != task)
		{
			return;
		}
		try
		{
			await task;
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
		}
	}

	public static async Task<List<TypeDto2>> GetListAsync()
	{
		List<TypeDto2> list = new List<TypeDto2>();
		WinUwpAppsModelsModel winUwpAppsModelsModel = ResolveWinUwpAppsModelsModel(enabled: false);
		await UpdateAsync();
		foreach (DebloatService winUwpAppsModel in winUwpAppsModelsModel.WinUwpAppsModels)
		{
			list.Add(new TypeDto2
			{
				Type = AutorunsMode.APPX,
				Name = "APPX",
				State = winUwpAppsModel.AppxFriendlyName
			});
		}
		foreach (DebloatService nonRemovableWinUwpAppsModel in winUwpAppsModelsModel.NonRemovableWinUwpAppsModels)
		{
			list.Add(new TypeDto2
			{
				Type = AutorunsMode.APPX,
				Name = "APPXHard",
				State = nonRemovableWinUwpAppsModel.AppxFriendlyName
			});
		}
		foreach (NameBModel customDebloat in winUwpAppsModelsModel.CustomDebloatList)
		{
			list.Add(new TypeDto2
			{
				Type = AutorunsMode.APPXCustom,
				Name = customDebloat.GetText4(),
				State = ((customDebloat.CurrentValueType != "CUSTOM") ? customDebloat.CurrentValueType : customDebloat.CurrentCustomValue)
			});
		}
		return list;
	}

	public static void UpdateUi(DebloatService debloatService)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			_winUwpAppsModelsModel.WinUwpAppsModels.Remove(debloatService);
			_winUwpAppsModelsModel.NonRemovableWinUwpAppsModels.Remove(debloatService);
		});
	}
}
