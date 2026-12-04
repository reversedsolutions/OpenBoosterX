using System;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal static class CancellationTokenHelper
{
	internal static async Task<T> LoadAsync<T>(Func<CancellationToken, Task<T>> selector, CancellationToken cancellationToken, TimeSpan timeout, Func<T> selector2, Action<Task<T>> callback)
	{
		if (selector == null)
		{
			throw new ArgumentNullException("operation");
		}
		if (selector2 == null)
		{
			throw new ArgumentNullException("timeoutResult");
		}
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		Task<T> task;
		try
		{
			task = selector(cancellationTokenSource.Token);
		}
		catch
		{
			cancellationTokenSource.Dispose();
			throw;
		}
		Task task2 = Task.Delay(timeout, cancellationToken);
		if (await Task.WhenAny(task, task2).ConfigureAwait(continueOnCapturedContext: false) == task)
		{
			try
			{
				return await task.ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				cancellationTokenSource.Dispose();
			}
		}
		cancellationTokenSource.Cancel();
		RunAction(task, cancellationTokenSource, callback);
		cancellationToken.ThrowIfCancellationRequested();
		return selector2();
	}

	private static void RunAction<T>(Task<T> task, CancellationTokenSource cancellationTokenSource, Action<Task<T>> callback)
	{
		task.ContinueWith(delegate(Task<T> task4)
		{
			try
			{
				if (callback != null)
				{
					callback(task4);
				}
				else if (task4.IsFaulted)
				{
					_ = task4.Exception;
				}
			}
			finally
			{
				cancellationTokenSource.Dispose();
			}
		}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
	}
}
