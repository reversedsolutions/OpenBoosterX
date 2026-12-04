using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class CancellationTokenSourceManager2 : IDisposable
{
	private readonly CancellationTokenSource _cts;

	private readonly Thread[] _threadArray;

	private readonly string _text;

	private bool _isEnabled;

	internal CancellationTokenSourceManager2(int value, CancellationToken cancellationToken, IReadOnlyList<GroupModel> items = null)
	{
		CancellationTokenSourceManager2 _value = this;
		if (items != null && items.Count != value)
		{
			throw new ArgumentException("Affinity target count must match worker count.", "affinityTargets");
		}
		_text = ((items == null) ? "all-core-dedicated-workers" : string.Join(",", items.Select((GroupModel groupModel5) => groupModel5.Label)));
		_cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		_threadArray = Enumerable.Range(0, value).Select((int value8) => new Thread((ThreadStart)delegate
		{
			CleanupResources(value8, items?[value8], _value._cts.Token);
		})
		{
			IsBackground = true,
			Name = $"BoosterX AMD PBO load {value8 + 1}"
		}).ToArray();
		Thread[] threadArray = _threadArray;
		for (int i = 0; i < threadArray.Length; i++)
		{
			threadArray[i].Start();
		}
	}

	internal int CalculateValue()
	{
		return _threadArray.Length;
	}

	internal string GetText()
	{
		return _text;
	}

	internal bool Validate()
	{
		return false;
	}

	internal bool CreateBoolean()
	{
		return _threadArray.All((Thread thread6) => !thread6.IsAlive);
	}

	public void Dispose()
	{
		if (_isEnabled)
		{
			return;
		}
		_isEnabled = true;
		_cts.Cancel();
		DateTime dateTime = DateTime.UtcNow.AddSeconds(5.0);
		bool flag = true;
		Thread[] threadArray = _threadArray;
		foreach (Thread thread in threadArray)
		{
			TimeSpan timeSpan = dateTime - DateTime.UtcNow;
			if (timeSpan <= TimeSpan.Zero || !thread.Join(timeSpan))
			{
				flag = false;
			}
		}
		_cts.Dispose();
		if (flag)
		{
			return;
		}
		throw new InvalidOperationException("AMD PBO qualification workload did not stop within five seconds.");
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private static void CleanupResources(int value, GroupModel groupModel, CancellationToken cancellationToken)
	{
		using ((groupModel == null) ? null : CpuPerformanceStackService3.Create(groupModel.Group, groupModel.Index))
		{
			ulong num = (ulong)(value + 1);
			while (!cancellationToken.IsCancellationRequested)
			{
				num ^= num << 13;
				num ^= num >> 7;
				num ^= num << 17;
			}
			AmdPboControlQualificationHelper.ApplyUInt64(num);
		}
	}
}
