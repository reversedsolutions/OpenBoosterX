using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class CancellationTokenSourceEntry : IDisposable
{
	internal sealed class SubEntry
	{
		public CancellationTokenSourceEntry _value;

		public bool[] BooleanArray;

		public CountdownEvent CountdownEvent;
	}

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Task[] _taskArray;

	private readonly bool _flag;

	public CancellationTokenSourceEntry(IReadOnlyList<IdModel3> items)
	{
		SubEntry subEntry2 = new SubEntry();
		subEntry2._value = this;
		int count2 = Math.Max(1, Math.Min(8, (Environment.ProcessorCount + 3) / 4));
		IdModel3[] array = ResolveIdModel3(items, count2).ToArray();
		subEntry2.BooleanArray = new bool[array.Length];
		subEntry2.CountdownEvent = new CountdownEvent(array.Length);
		try
		{
			_taskArray = new Task[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				SubEntry subEntry = subEntry2;
				int count = i;
				IdModel3 idModel3 = array[i];
				_taskArray[i] = Task.Factory.StartNew(delegate
				{
					ApplyCancellationToken(subEntry._value._cts.Token, idModel3, delegate(bool enabled12)
					{
						subEntry.BooleanArray[count] = enabled12;
						subEntry.CountdownEvent.Signal();
					});
				}, _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
			}
			bool flag = subEntry2.CountdownEvent.Wait(TimeSpan.FromSeconds(1.0));
			_flag = flag && subEntry2.BooleanArray.All((bool enabled3) => enabled3);
		}
		finally
		{
			if (subEntry2.CountdownEvent != null)
			{
				((IDisposable)subEntry2.CountdownEvent).Dispose();
			}
		}
	}

	public bool GetFlag()
	{
		return _flag;
	}

	internal static IReadOnlyList<IdModel3> ResolveIdModel3(IReadOnlyList<IdModel3> items, int count)
	{
		List<Queue<IdModel3>> list = items.GroupBy((IdModel3 idModel34) => idModel34.GetByte3()).OrderBy((IGrouping<byte, IdModel3> grouping5) => grouping5.Key).Select((IGrouping<byte, IdModel3> grouping6) => new Queue<IdModel3>(grouping6.OrderBy((IdModel3 idModel37) => idModel37.GetUInt16()).ThenBy((IdModel3 idModel38) => idModel38.GetByte2())))
			.ToList();
		List<IdModel3> list2 = new List<IdModel3>();
		while (list2.Count < count && list.Any((Queue<IdModel3> queue9) => queue9.Count > 0))
		{
			foreach (Queue<IdModel3> item in list)
			{
				if (item.Count > 0 && list2.Count < count)
				{
					list2.Add(item.Dequeue());
				}
			}
		}
		if (list2.Count != 0)
		{
			return list2;
		}
		return items.Take(Math.Min(count, items.Count)).ToArray();
	}

	public void Dispose()
	{
		_cts.Cancel();
		Task.WaitAll(_taskArray, TimeSpan.FromSeconds(1.0));
		_cts.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private static void ApplyCancellationToken(CancellationToken cancellationToken, IdModel3 idModel3, Action<bool> callback)
	{
		BoosterXWin32.GroupAffinity groupAffinity;
		bool flag = SystemManagerHelper6.TryGetValue(idModel3, out groupAffinity);
		callback(flag);
		double num = 1.000001;
		try
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				long num2 = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 50L;
				while (!cancellationToken.IsCancellationRequested && Stopwatch.GetTimestamp() < num2)
				{
					num = Math.Sqrt(num + 1.000001);
				}
				cancellationToken.WaitHandle.WaitOne(20);
			}
		}
		finally
		{
			if (flag)
			{
				SystemManagerHelper6.ApplyGroupAffinity(groupAffinity);
			}
			GC.KeepAlive(num);
		}
	}
}
