using System;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class CoreItem38
{
	private int _count;

	public bool Validate()
	{
		return Volatile.Read(ref _count) == 1;
	}

	public Task ApplyTaskAsync(Func<Task> selector)
	{
		if (selector == null)
		{
			throw new ArgumentNullException("selector");
		}
		if (Interlocked.CompareExchange(ref _count, 1, 0) != 0)
		{
			return Task.CompletedTask;
		}
		return ApplyTaskAsyncTask(selector);
	}

	private async Task ApplyTaskAsyncTask(Func<Task> selector)
	{
		try
		{
			await selector();
		}
		finally
		{
			Volatile.Write(ref _count, 0);
		}
	}
}
