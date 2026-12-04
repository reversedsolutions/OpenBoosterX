using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class WinFeaturesService3
{
	private readonly object _syncRoot = new object();

	private readonly EventWaitHandle _eventWaitHandle = new EventWaitHandle(initialState: false, EventResetMode.ManualReset);

	private readonly Task<List<ChangeModel>> _task;

	private bool _isEnabled;

	private volatile bool _isEnabled2;

	internal WinFeaturesService3(IReadOnlyList<EnableModel> items, Func<WinFeaturesService3, List<ChangeModel>> selector)
	{
		WinFeaturesService3 winFeaturesService3 = this;
		_task = Task.Factory.StartNew(delegate
		{
			try
			{
				return selector(winFeaturesService3);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception exception = ex2;
				AppLogger.WarnString("[WinFeatures] Background feature operation failed", exception);
				return items.Select((EnableModel enableModel2) => new ChangeModel
				{
					Change = enableModel2,
					Error = exception.Message
				}).ToList();
			}
			finally
			{
				lock (winFeaturesService3._syncRoot)
				{
					winFeaturesService3._isEnabled = true;
					winFeaturesService3._eventWaitHandle.Dispose();
				}
			}
		}, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
	}

	internal bool Validate()
	{
		return _task.IsCompleted;
	}

	internal bool Validate2()
	{
		return _isEnabled2;
	}

	internal EventWaitHandle GetEventWaitHandle()
	{
		return _eventWaitHandle;
	}

	internal List<ChangeModel> ResolveChangeModel(int value)
	{
		if (_task.Wait(Math.Max(0, value)))
		{
			return _task.GetAwaiter().GetResult();
		}
		lock (_syncRoot)
		{
			_isEnabled2 = true;
			if (!_isEnabled)
			{
				_eventWaitHandle.Set();
			}
		}
		return null;
	}
}
