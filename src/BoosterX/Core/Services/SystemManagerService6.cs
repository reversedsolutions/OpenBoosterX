using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class SystemManagerService6
{
	public delegate void EventCallback();

	public static float Amount = 0f;

	public static float Amount2 = 0f;

	public static float Amount3 = 0f;

	public static float Amount4 = 0f;

	public static float Amount5 = 0f;

	private static EventCallback _eventCallback;

	private static readonly object _syncRoot = new object();

	private static CancellationTokenSource _cts;

	private static bool _isEnabled;

	public static void Subscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Combine(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public static void Unsubscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Remove(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public static void RunAction()
	{
		Amount = 0f;
		Amount2 = 0f;
		Amount3 = 0f;
		Amount4 = 0f;
		Amount5 = 0f;
	}

	internal static bool Validate()
	{
		return Volatile.Read(ref _cts) != null;
	}

	public static void RunAction2()
	{
		lock (_syncRoot)
		{
			if (_cts != null)
			{
				if (_cts.IsCancellationRequested)
				{
					_isEnabled = true;
				}
				return;
			}
			_cts = new CancellationTokenSource();
			CancellationToken cancellationToken = _cts.Token;
			Task.Run(() => CleanupResourcesAsync(cancellationToken));
		}
	}

	public static void CancelOperation()
	{
		CancellationTokenSource cts;
		lock (_syncRoot)
		{
			cts = _cts;
		}
		cts?.Cancel();
	}

	private static async Task CleanupResourcesAsync(CancellationToken cancellationToken)
	{
		try
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				Amount5 = CalculateValue2();
				Amount3 = CalculateValue();
				Amount = Amount5 - Amount3;
				Amount2 = CalculateValue3();
				float num = Amount5 - Amount - Amount2;
				Amount4 = ((num < 0f) ? 0f : num);
				_eventCallback?.Invoke();
				await Task.Delay(1000, cancellationToken);
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
		finally
		{
			bool flag;
			lock (_syncRoot)
			{
				flag = false;
				CancellationTokenSource cts = _cts;
				if (cts != null && cts.Token == cancellationToken)
				{
					_cts.Dispose();
					_cts = null;
					flag = _isEnabled;
					_isEnabled = false;
				}
			}
			if (flag)
			{
				RunAction2();
			}
		}
	}

	public static long CalculateValue()
	{
		PManagerX.PerformanceInformation PerformanceInformation = default(PManagerX.PerformanceInformation);
		if (PManagerX.GetPerformanceInfo(out PerformanceInformation, Marshal.SizeOf(PerformanceInformation)))
		{
			return Convert.ToInt64(PerformanceInformation.PhysicalAvailable.ToInt64() * PerformanceInformation.PageSize.ToInt64() / 1048576L);
		}
		return -1L;
	}

	public static long CalculateValue2()
	{
		PManagerX.PerformanceInformation PerformanceInformation = default(PManagerX.PerformanceInformation);
		if (PManagerX.GetPerformanceInfo(out PerformanceInformation, Marshal.SizeOf(PerformanceInformation)))
		{
			return Convert.ToInt64(PerformanceInformation.PhysicalTotal.ToInt64() * PerformanceInformation.PageSize.ToInt64() / 1048576L);
		}
		return -1L;
	}

	public static long CalculateValue3()
	{
		PManagerX.PerformanceInformation PerformanceInformation = default(PManagerX.PerformanceInformation);
		if (PManagerX.GetPerformanceInfo(out PerformanceInformation, Marshal.SizeOf(PerformanceInformation)))
		{
			return Convert.ToInt64(PerformanceInformation.SystemCache.ToInt64() * PerformanceInformation.PageSize.ToInt64() / 1048576L);
		}
		return -1L;
	}
}
