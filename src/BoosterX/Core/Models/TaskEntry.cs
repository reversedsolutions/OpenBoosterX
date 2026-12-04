using System;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class TaskEntry
{
	private readonly Func<Task> _factory;

	private int _count;

	internal TaskEntry(Func<Task> selector)
	{
		_factory = selector ?? ((Func<Task>)(() => Task.CompletedTask));
	}

	internal Task UpdateAsync()
	{
		if (Interlocked.Exchange(ref _count, 1) != 0)
		{
			return Task.CompletedTask;
		}
		return _factory();
	}
}
