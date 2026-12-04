using System;
using System.Threading;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class SystemManagerService7 : IDisposable
{
	private readonly PPowerManager.EffectivePowerModeCallback _effectivePowerModeCallback;

	private readonly ManualResetEventSlim _manualResetEventSlim = new ManualResetEventSlim(initialState: false);

	private IntPtr _handle;

	private int _count = -1;

	private SystemManagerService7()
	{
		_effectivePowerModeCallback = RunAction;
	}

	public static bool TryGetValue(out SystemManagerService7 systemManagerService7, out string text)
	{
		systemManagerService7 = null;
		if (!PPowerManager.IsEffectivePowerModeNotificationAvailable)
		{
			text = "Официальный Effective Power Mode notification API недоступен.";
			return false;
		}
		SystemManagerService7 systemManagerService8 = new SystemManagerService7();
		int num = PPowerManager.RegisterEffectivePowerModeNotifications(1u, systemManagerService8._effectivePowerModeCallback, IntPtr.Zero, out systemManagerService8._handle);
		if (num == 0 && !(systemManagerService8._handle == IntPtr.Zero))
		{
			if (!systemManagerService8._manualResetEventSlim.Wait(TimeSpan.FromSeconds(1.0)))
			{
				systemManagerService8.Dispose();
				text = "Effective Power Mode callback не вернул initial state.";
				return false;
			}
			systemManagerService7 = systemManagerService8;
			text = null;
			return true;
		}
		systemManagerService8.Dispose();
		text = $"PowerRegisterForEffectivePowerModeNotifications вернул 0x{num:X8}.";
		return false;
	}

	public bool TryGetValueGuid(out Guid id)
	{
		switch (Volatile.Read(ref _count))
		{
		default:
			id = Guid.Empty;
			return false;
		case 0:
		case 1:
			id = CpuPerformanceStackService4._id;
			return true;
		case 2:
			id = Guid.Empty;
			return true;
		case 3:
		case 4:
			id = CpuPerformanceStackService4._id2;
			return true;
		}
	}

	public void Dispose()
	{
		IntPtr intPtr = Interlocked.Exchange(ref _handle, IntPtr.Zero);
		if (intPtr != IntPtr.Zero)
		{
			PPowerManager.UnregisterEffectivePowerModeNotifications(intPtr);
		}
		_manualResetEventSlim.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private void RunAction(int value, IntPtr handle)
	{
		Volatile.Write(ref _count, value);
		_manualResetEventSlim.Set();
	}
}
