using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal static class TweakApplySchedulerHelper
{
	internal static async Task UpdateAsync<T>(IEnumerable<T> items, Func<T, IReadOnlyCollection<string>> selector, Action<T> callback, int count3)
	{
		if (count3 < 1)
		{
			throw new ArgumentOutOfRangeException("concurrency");
		}
		using SemaphoreSlim semaphoreSlim = new SemaphoreSlim(count3, count3);
		List<(IReadOnlyCollection<string>, Task)> list = new List<(IReadOnlyCollection<string>, Task)>();
		foreach (T item2 in items)
		{
			IReadOnlyCollection<string> readOnlyCollection = selector(item2);
			Task[] taskArray = list.Where(((IReadOnlyCollection<string>, Task) valueTuple14) => ContainsItem(readOnlyCollection, valueTuple14.Item1)).Select(((IReadOnlyCollection<string>, Task) valueTuple5) => valueTuple5.Item2).ToArray();
			Task item = UpdateAsync2(item2, taskArray, semaphoreSlim, callback);
			list.Add((readOnlyCollection, item));
		}
		await Task.WhenAll(list.Select(((IReadOnlyCollection<string>, Task) valueTuple6) => valueTuple6.Item2)).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task UpdateAsync2<T>(T item, Task[] taskArray, SemaphoreSlim semaphoreSlim, Action<T> callback)
	{
		try
		{
			await Task.WhenAll(taskArray).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (!(ex is OperationCanceledException))
		{
			AppLogger.WarnString("[TweakApplyScheduler] Predecessor failed; continuing queued tweak.", ex);
		}
		await semaphoreSlim.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await Task.Run(delegate
			{
				callback(item);
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			semaphoreSlim.Release();
		}
	}

	internal static bool ContainsItem(IReadOnlyCollection<string> items, IReadOnlyCollection<string> items2)
	{
		if (!items.Contains("exclusive") && !items2.Contains("exclusive"))
		{
			if ((items.Contains("pnp") && items2.Any(Validate)) || (items2.Contains("pnp") && items.Any(Validate)))
			{
				return true;
			}
			return items.Any((string value10) => items2.Any((string value12) => string.Equals(value10, value12, StringComparison.OrdinalIgnoreCase) || (value10.StartsWith("registry:", StringComparison.Ordinal) && value12.StartsWith("registry:", StringComparison.Ordinal) && (value10.StartsWith(value12 + "\\", StringComparison.OrdinalIgnoreCase) || value12.StartsWith(value10 + "\\", StringComparison.OrdinalIgnoreCase)))));
		}
		return true;
	}

	private static bool Validate(string value)
	{
		if (!value.StartsWith("device:", StringComparison.OrdinalIgnoreCase))
		{
			return value.StartsWith("registry:HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Enum", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
