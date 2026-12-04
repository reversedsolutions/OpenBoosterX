using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal static class ReadOnlyListHelper
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static ManufacturerModel2[] _manufacturerModel2Array;

	private static ManufacturerModel2[] _manufacturerModel2Array2;

	private static Task<ManufacturerModel2[]> _task;

	private static Task<ManufacturerModel2[]> _task2;

	public static async Task<IReadOnlyList<ManufacturerModel2>> ResolveReadOnlyListAsync(BoosterXOptionKind12 boosterXOptionKind12, bool flag)
	{
		return (boosterXOptionKind12 != (BoosterXOptionKind12)1) ? (await RunSynchronizedAsync(flag).ConfigureAwait(continueOnCapturedContext: false)) : (await RunSynchronizedAsyncBoolean(flag).ConfigureAwait(continueOnCapturedContext: false));
	}

	public static void RunAction()
	{
		_manufacturerModel2Array = null;
		_manufacturerModel2Array2 = null;
		_task = null;
		_task2 = null;
	}

	private static Task<ManufacturerModel2[]> LoadAsync(BoosterXOptionKind12 boosterXOptionKind12)
	{
		return Task.Factory.StartNew(delegate
		{
			List<ManufacturerModel2> list = ((boosterXOptionKind12 == (BoosterXOptionKind12)1) ? PnpUtilsService.ResolveManufacturerModel2(enabled: true) : PnpUtilsService.ResolveManufacturerModel2(enabled: false));
			if (list == null)
			{
				list = new List<ManufacturerModel2>();
			}
			return list.Where((ManufacturerModel2 manufacturerMo5) => manufacturerMo5 != null).ToArray();
		}, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
	}

	private static async Task<IReadOnlyList<ManufacturerModel2>> RunSynchronizedAsync(bool enabled)
	{
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		Task<ManufacturerModel2[]> task;
		try
		{
			if (!enabled && _manufacturerModel2Array != null)
			{
				return _manufacturerModel2Array;
			}
			if (_task == null || _task.IsCompleted || enabled)
			{
				_task = LoadAsync((BoosterXOptionKind12)0);
			}
			task = _task;
		}
		finally
		{
			_semaphore.Release();
		}
		ManufacturerModel2[] array = await task.ConfigureAwait(continueOnCapturedContext: false);
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (task == _task)
			{
				_manufacturerModel2Array = array;
			}
			return _manufacturerModel2Array ?? array;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private static async Task<IReadOnlyList<ManufacturerModel2>> RunSynchronizedAsyncBoolean(bool enabled)
	{
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		Task<ManufacturerModel2[]> task;
		try
		{
			if (!enabled && _manufacturerModel2Array2 != null)
			{
				return _manufacturerModel2Array2;
			}
			if (_task2 == null || _task2.IsCompleted || enabled)
			{
				_task2 = LoadAsync((BoosterXOptionKind12)1);
			}
			task = _task2;
		}
		finally
		{
			_semaphore.Release();
		}
		ManufacturerModel2[] array = await task.ConfigureAwait(continueOnCapturedContext: false);
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (task == _task2)
			{
				_manufacturerModel2Array2 = array;
			}
			return _manufacturerModel2Array2 ?? array;
		}
		finally
		{
			_semaphore.Release();
		}
	}
}
