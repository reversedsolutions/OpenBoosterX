using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace BoosterX.Core;

internal sealed class CancellationTokenSourceManager
{
	private static long _length;

	private readonly CancellationTokenSource _cancellationTokenSource;

	private readonly Thread[] _threadArray;

	private readonly Func<bool> _factory;

	private readonly Func<TimeSpan, bool> _factory2;

	private readonly Func<Exception> _factory3;

	private readonly Func<long> _factory4;

	private readonly Func<int> _factory5;

	private readonly Func<WorkerIndexModel> _factory6;

	private readonly Func<int> _factory7;

	private readonly Func<int> _factory8;

	private readonly Func<int> _factory9;

	private readonly Func<bool> _factory10;

	private readonly Func<StageModel2> _factory11;

	private readonly Func<IReadOnlyList<GroupModel>> _factory12;

	private Exception _exception;

	private WorkerIndexModel _workerIndexModel;

	private long _length2;

	private int _count;

	private int _count2;

	private int _count3;

	private int _count4;

	private int _count5;

	private int _number;

	private CancellationTokenSourceManager(CancellationTokenSource cancellationTokenSource, Thread[] threadArray)
	{
		_cancellationTokenSource = cancellationTokenSource;
		_threadArray = threadArray;
	}

	internal CancellationTokenSourceManager(int value, Func<bool> selector, Func<TimeSpan, bool> selector2, Func<Exception> selector3 = null, Func<long> selector4 = null, Func<int> selector5 = null, Func<WorkerIndexModel> selector6 = null, Func<int> selector7 = null, Func<int> selector8 = null, Func<int> selector9 = null, Func<bool> selector10 = null, Func<StageModel2> selector11 = null, Func<IReadOnlyList<GroupModel>> selector12 = null)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException("workerCount");
		}
		SetNumber(value);
		_factory = selector ?? throw new ArgumentNullException("isRunning");
		_factory2 = selector2 ?? throw new ArgumentNullException("stop");
		_factory3 = selector3 ?? ((Func<Exception>)(() => null));
		_factory4 = selector4 ?? ((Func<long>)(() => 0L));
		_factory5 = selector5 ?? ((Func<int>)(() => 0));
		_factory6 = selector6 ?? ((Func<WorkerIndexModel>)(() => null));
		_factory7 = selector7 ?? ((Func<int>)(() => 0));
		_factory8 = selector8 ?? ((Func<int>)(() => 0));
		_factory9 = selector9 ?? ((Func<int>)(() => 0));
		_factory10 = selector10;
		_factory11 = selector11;
		_factory12 = selector12;
	}

	internal int GetNumber()
	{
		return _number;
	}

	private void SetNumber(int value)
	{
		_number = value;
	}

	internal bool Validate()
	{
		return false;
	}

	internal bool Validate2()
	{
		return _factory10 != null;
	}

	internal bool Validate3()
	{
		return _factory10?.Invoke() ?? false;
	}

	internal StageModel2 GetStageModel2()
	{
		return _factory11?.Invoke();
	}

	internal IReadOnlyList<GroupModel> GetGroupModel()
	{
		Func<IReadOnlyList<GroupModel>> factory = _factory12;
		object obj;
		if (factory != null)
		{
			obj = factory();
			if (obj != null)
			{
				goto IL_001b;
			}
		}
		obj = Array.Empty<GroupModel>();
		goto IL_001b;
		IL_001b:
		return (IReadOnlyList<GroupModel>)obj;
	}

	internal bool Validate4()
	{
		return _factory?.Invoke() ?? _threadArray.All((Thread thread12) => thread12.IsAlive);
	}

	internal Exception GetException()
	{
		Func<Exception> factory = _factory3;
		Exception ex;
		if (factory != null)
		{
			ex = factory();
			if (ex != null)
			{
				goto IL_0021;
			}
		}
		ex = Volatile.Read(ref _exception);
		goto IL_0021;
		IL_0021:
		return ex;
	}

	internal long CalculateValue()
	{
		return _factory4?.Invoke() ?? Interlocked.Read(ref _length2);
	}

	internal int CalculateValue2()
	{
		return _factory5?.Invoke() ?? Volatile.Read(ref _count);
	}

	internal WorkerIndexModel GetWorkerIndexModel()
	{
		Func<WorkerIndexModel> factory = _factory6;
		WorkerIndexModel workerIndexModel;
		if (factory != null)
		{
			workerIndexModel = factory();
			if (workerIndexModel != null)
			{
				goto IL_0021;
			}
		}
		workerIndexModel = Volatile.Read(ref _workerIndexModel);
		goto IL_0021;
		IL_0021:
		return workerIndexModel;
	}

	internal int CalculateValue3()
	{
		return _factory7?.Invoke() ?? Volatile.Read(ref _count2);
	}

	internal int CalculateValue4()
	{
		return _factory8?.Invoke() ?? Volatile.Read(ref _count3);
	}

	internal int CalculateValue5()
	{
		return _factory9?.Invoke() ?? Volatile.Read(ref _count4);
	}

	internal static CancellationTokenSourceManager Create(IReadOnlyList<GroupModel> items, TimeSpanManager timeSpanManager, CancellationToken cancellationToken)
	{
		if (items != null && items.Count != 0)
		{
			if (timeSpanManager == null)
			{
				throw new ArgumentNullException("policy");
			}
			CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			CancellationTokenSourceManager _value = null;
			Thread[] array = items.Select((GroupModel groupModel15, int count15P1) => new Thread((ThreadStart)delegate
			{
				try
				{
					using (CpuPerformanceStackService3.Create(groupModel15.Group, groupModel15.Index))
					{
						_value.RunAction(count15P1, timeSpanManager, cts.Token);
					}
				}
				catch (Exception value)
				{
					Interlocked.CompareExchange(ref _value._exception, value, null);
					cts.Cancel();
				}
			})
			{
				IsBackground = true,
				Name = "BoosterX AMD stability " + groupModel15.Label
			}).ToArray();
			CancellationTokenSourceManager cancellationTokenSourceManager = new CancellationTokenSourceManager(cts, array);
			cancellationTokenSourceManager.SetNumber(array.Length);
			_value = cancellationTokenSourceManager;
			Thread[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Start();
			}
			return _value;
		}
		throw new ArgumentException("At least one logical processor is required.", "processors");
	}

	internal bool CancelOperation(TimeSpan timeout)
	{
		if (_factory2 != null)
		{
			return _factory2(timeout);
		}
		if (Interlocked.Exchange(ref _count5, 1) != 0)
		{
			return _threadArray.All((Thread thread13) => !thread13.IsAlive);
		}
		_cancellationTokenSource.Cancel();
		DateTime dateTime = DateTime.UtcNow.Add(timeout);
		bool result = true;
		Thread[] threadArray = _threadArray;
		foreach (Thread thread14 in threadArray)
		{
			TimeSpan timeSpan = dateTime - DateTime.UtcNow;
			if (timeSpan <= TimeSpan.Zero || !thread14.Join(timeSpan))
			{
				result = false;
			}
		}
		_cancellationTokenSource.Dispose();
		return result;
	}

	private void RunAction(int value, TimeSpanManager timeSpanManager, CancellationToken cancellationToken)
	{
		IntegerMode integerMode = timeSpanManager.GetIntegerMode();
		if ((integerMode == IntegerMode.CalculationVerified || integerMode == IntegerMode.HighBoost) ? true : false)
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				CancelOperationInt32(value, flag: false);
			}
			return;
		}
		if (timeSpanManager.GetIntegerMode() == IntegerMode.CalculationVerifiedB)
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				CancelOperationInt32(value, flag: true);
			}
			return;
		}
		if (timeSpanManager.GetIntegerMode() == IntegerMode.Burst)
		{
			RunActionInt32(value, timeSpanManager, cancellationToken);
			return;
		}
		if (timeSpanManager.GetIntegerMode() == IntegerMode.IdleWake)
		{
			RunAction2(value, timeSpanManager, cancellationToken);
			return;
		}
		ulong num = 0x9E3779B97F4A7C15uL ^ (uint)(value + 1);
		double num2 = value + 1;
		while (!cancellationToken.IsCancellationRequested)
		{
			for (int i = 0; i < 4096; i++)
			{
				num ^= num << 13;
				num ^= num >> 7;
				num ^= num << 17;
				num *= 15485907386658061715uL;
				integerMode = timeSpanManager.GetIntegerMode();
				if ((uint)(integerMode - 1) <= 1u)
				{
					num2 = Math.Sqrt(num2 + (double)(num & 0xFFFFuL) + 1.0) * 1.0000001192092896;
				}
			}
			Volatile.Write(ref _length, (long)num ^ BitConverter.DoubleToInt64Bits(num2));
		}
	}

	private void RunActionInt32(int value, TimeSpanManager timeSpanManager, CancellationToken cancellationToken)
	{
		int[] array = UInt32Helper6.ResolveInt32(timeSpanManager.GetSeed(), 16);
		long num = Math.Max(1L, (long)(timeSpanManager.GetTimeSpan4().TotalSeconds * (double)Stopwatch.Frequency));
		int num2 = 0;
		while (!cancellationToken.IsCancellationRequested)
		{
			long num3 = num * array[num2++ % array.Length] / 100L;
			Interlocked.Increment(ref _count3);
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (stopwatch.ElapsedTicks < num3 && !cancellationToken.IsCancellationRequested)
			{
				CancelOperationInt32(value, (num2 & 1) == 0);
			}
			long num4 = num - num3;
			if (num4 > 0L)
			{
				Interlocked.Increment(ref _count2);
				Interlocked.Increment(ref _count4);
				int millisecondsTimeout = Math.Max(1, (int)Math.Ceiling((double)num4 * 1000.0 / (double)Stopwatch.Frequency));
				cancellationToken.WaitHandle.WaitOne(millisecondsTimeout);
				if (!cancellationToken.IsCancellationRequested)
				{
					Interlocked.Increment(ref _count2);
				}
			}
		}
	}

	private void RunAction2(int value, TimeSpanManager timeSpanManager, CancellationToken cancellationToken)
	{
		long num = Math.Max(1L, (long)(timeSpanManager.GetTimeSpan5().TotalSeconds * (double)Stopwatch.Frequency));
		while (!cancellationToken.IsCancellationRequested)
		{
			Interlocked.Increment(ref _count3);
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (stopwatch.ElapsedTicks < num && !cancellationToken.IsCancellationRequested)
			{
				CancelOperationInt32(value, flag: true);
			}
			if (!cancellationToken.IsCancellationRequested)
			{
				Interlocked.Increment(ref _count2);
				Interlocked.Increment(ref _count4);
				cancellationToken.WaitHandle.WaitOne(timeSpanManager.GetTimeSpan6());
				if (!cancellationToken.IsCancellationRequested)
				{
					Interlocked.Increment(ref _count2);
				}
				continue;
			}
			break;
		}
	}

	private void CancelOperationInt32(int value, bool flag)
	{
		uint num = (flag ? UInt32Helper6.CalculateValue2() : UInt32Helper6.CalculateValue());
		uint expected = (flag ? 3402949319u : 2035062881u);
		long blockIndex = Interlocked.Increment(ref _length2);
		if (!UInt32Helper6.Validate(flag, num))
		{
			Interlocked.Increment(ref _count);
			Interlocked.CompareExchange(ref _workerIndexModel, new WorkerIndexModel
			{
				WorkerIndex = value,
				BlockIndex = blockIndex,
				Expected = expected,
				Actual = num,
				Pattern = (flag ? "PatternB" : "PatternA")
			}, null);
			_cancellationTokenSource.Cancel();
		}
	}
}
