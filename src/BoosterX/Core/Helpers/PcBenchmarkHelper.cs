using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Core;

internal static class PcBenchmarkHelper
{
	internal sealed class SubEntry
	{
		private readonly Window _window;

		private readonly WindowState _windowState;

		internal SubEntry(Window window, WindowState windowState)
		{
			_window = window;
			_windowState = windowState;
		}

		internal Window GetWindow()
		{
			return _window;
		}

		internal WindowState GetWindowState()
		{
			return _windowState;
		}
	}

	internal static async Task<TaskEntry> ResolveTaskEntryAsync(CancellationToken cancellationToken)
	{
		bool isEnabled = LibreHardwareService.Validate();
		int count = LibreHardwareService.CalculateValue();
		PrimaryMode primaryMode = LibreHardwareService.GetPrimaryMode();
		bool isEnabled2 = SystemManagerService6.Validate();
		IReadOnlyList<SubEntry> list = await CreateReadOnlyListAsync().ConfigureAwait(continueOnCapturedContext: false);
		TaskEntry result = default(TaskEntry);
		try
		{
			if (isEnabled)
			{
				LibreHardwareService.CancelOperation();
			}
			if (isEnabled2)
			{
				SystemManagerService6.CancelOperation();
			}
			await ApplyCancellationTokenAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			AppLogger.InfoInternal("[PCBenchmark] QuietMode entered; libre=" + isEnabled + "; ram=" + isEnabled2 + "; minimized_windows=" + list.Count + ".");
			result = new TaskEntry(() => AddEntryAsync(isEnabled, count, primaryMode, isEnabled2, list));
			return result;
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			try
			{
				await AddEntryAsync(isEnabled, count, primaryMode, isEnabled2, list).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex3)
			{
				throw new AggregateException("PC Benchmark X QuietMode entry and restoration failed.", ex2, ex3);
			}
			ExceptionDispatchInfo.Capture((ex as Exception) ?? throw (Exception)ex).Throw();
		}
		return result;
	}

	private static async Task AddEntryAsync(bool enabled, int count, PrimaryMode primaryMode, bool flag3, IReadOnlyList<SubEntry> items)
	{
		List<Exception> list = new List<Exception>();
		try
		{
			RunAction(enabled, count, primaryMode);
		}
		catch (Exception item)
		{
			list.Add(item);
		}
		try
		{
			if (flag3)
			{
				SystemManagerService6.RunAction2();
			}
		}
		catch (Exception item2)
		{
			list.Add(item2);
		}
		try
		{
			await ApplySubEntryAsync(items).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception item3)
		{
			list.Add(item3);
		}
		if (list.Count != 0)
		{
			throw new AggregateException("PC Benchmark X QuietMode restoration failed.", list);
		}
		AppLogger.InfoInternal("[PCBenchmark] QuietMode restored.");
	}

	internal static void RunAction(bool enabled, int count, PrimaryMode primaryMode)
	{
		if (enabled)
		{
			LibreHardwareService.RunAction4(count, primaryMode);
		}
	}

	private static async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		DateTime dateTime = DateTime.UtcNow.AddSeconds(3.0);
		while ((LibreHardwareService.Validate() || SystemManagerService6.Validate()) && DateTime.UtcNow < dateTime)
		{
			await Task.Delay(20, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!LibreHardwareService.Validate() && !SystemManagerService6.Validate())
		{
			return;
		}
		throw new TimeoutException("BoosterX hardware observers did not stop before benchmark launch.");
	}

	private static Task<IReadOnlyList<SubEntry>> CreateReadOnlyListAsync()
	{
		return UpdateUiAsync((Func<IReadOnlyList<SubEntry>>)delegate
		{
			if (Application.Current == null)
			{
				return Array.Empty<SubEntry>();
			}
			SubEntry[] array = Application.Current.Windows.OfType<Window>().Where((Window window8) => window8.IsVisible).Select((Window window9) => new SubEntry(window9, window9.WindowState))
				.ToArray();
			SubEntry[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].GetWindow().WindowState = WindowState.Minimized;
			}
			return array;
		});
	}

	private static Task ApplySubEntryAsync(IReadOnlyList<SubEntry> items)
	{
		return UpdateUiAsync(delegate
		{
			foreach (SubEntry item in items)
			{
				if (item.GetWindow().IsVisible)
				{
					item.GetWindow().WindowState = item.GetWindowState();
				}
			}
			return true;
		});
	}

	private static Task<T> UpdateUiAsync<T>(Func<T> selector)
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null && !dispatcher.CheckAccess())
		{
			return dispatcher.InvokeAsync(selector).Task;
		}
		return Task.FromResult(selector());
	}
}
