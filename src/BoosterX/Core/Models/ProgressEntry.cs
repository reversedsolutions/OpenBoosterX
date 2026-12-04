using System;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class ProgressEntry
{
	private readonly object _syncRoot = new object();

	private TaskCompletionSource<bool> _taskCompletionSource;

	private IProgress<bool> _progress;

	internal IProgress<bool> GetProgress()
	{
		return _progress;
	}

	internal void SetProgress(IProgress<bool> progress)
	{
		_progress = progress;
	}

	internal void RunAction()
	{
		lock (_syncRoot)
		{
			if (_taskCompletionSource == null)
			{
				_taskCompletionSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			}
		}
	}

	internal void RunAction2()
	{
		TaskCompletionSource<bool> taskCompletionSource;
		lock (_syncRoot)
		{
			taskCompletionSource = _taskCompletionSource;
			_taskCompletionSource = null;
		}
		taskCompletionSource?.TrySetResult(result: true);
	}

	internal async Task CleanupResourcesAsync(CancellationToken cancellationToken)
	{
		Task task;
		lock (_syncRoot)
		{
			task = _taskCompletionSource?.Task;
		}
		if (task == null)
		{
			return;
		}
		GetProgress()?.Report(value: true);
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		using (cancellationToken.Register(delegate
		{
			taskCompletionSource.TrySetResult(result: true);
		}))
		{
			if (await Task.WhenAny(task, taskCompletionSource.Task) != task)
			{
				cancellationToken.ThrowIfCancellationRequested();
			}
		}
		cancellationToken.ThrowIfCancellationRequested();
	}
}
