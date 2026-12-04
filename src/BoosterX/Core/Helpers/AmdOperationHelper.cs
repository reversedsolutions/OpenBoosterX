using System;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal static class AmdOperationHelper
{
	private sealed class DisposableScope : IDisposable
	{
		private int _count;

		public void Dispose()
		{
			if (Interlocked.Exchange(ref _count, 1) == 0)
			{
				string text = Volatile.Read(ref _text);
				Volatile.Write(ref _text, null);
				_semaphore.Release();
				if (text != null)
				{
					RunAction();
					AppLogger.Info("[AmdOperation] phase=End; operation=" + text);
				}
			}
		}

		void IDisposable.Dispose()
		{

			this.Dispose();
		}
	}

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	internal static readonly AsyncLocal<Guid?> _asyncLocal = new AsyncLocal<Guid?>();

	private static int _count;

	private static string _text;

	private static Action _callback;

	internal static string GetText()
	{
		object obj = Volatile.Read(ref _text);
		if (obj == null)
		{
			if (!CoreController24.GetInstance().Validate())
			{
				return null;
			}
			obj = "AmdActionCoSession";
		}
		return (string)obj;
	}

	internal static void Subscribe(Action callback)
	{
		Action action = _callback;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	internal static void Unsubscribe(Action callback)
	{
		Action action = _callback;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	internal static IDisposable RunSynchronized(string value, string text)
	{
		RunAction2();
		if (CoreController24.GetInstance().Validate() && CoreController24.GetInstance().GetText() != text)
		{
			return null;
		}
		if (!_semaphore.Wait(0))
		{
			return null;
		}
		if (Validate())
		{
			_semaphore.Release();
			RunAction2();
		}
		return CreateDisposable(value);
	}

	private static IDisposable CreateDisposable(string value)
	{
		Volatile.Write(ref _text, value);
		RunAction();
		AppLogger.Info("[AmdOperation] phase=Start; operation=" + value);
		return new DisposableScope();
	}

	internal static bool Validate()
	{
		return Volatile.Read(ref _count) != 0;
	}

	private static void RunAction()
	{
		try
		{
			_callback?.Invoke();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdOperation] Availability notification failed", exception);
		}
	}

	internal static async Task<IDisposable> RunSynchronizedAsync(CancellationToken cancellationToken)
	{
		RunAction2();
		await _semaphore.WaitAsync(cancellationToken);
		if (CoreController24.GetInstance().Validate())
		{
			_semaphore.Release();
			throw new InvalidOperationException("AnotherCoSessionOwnsRuntime");
		}
		if (Volatile.Read(ref _count) != 0)
		{
			_semaphore.Release();
			RunAction2();
		}
		return CreateDisposable("AmdOperation");
	}

	internal static IDisposable RunSynchronizedCancellationToken(CancellationToken cancellationToken)
	{
		RunAction2();
		_semaphore.Wait(cancellationToken);
		if (Volatile.Read(ref _count) != 0)
		{
			_semaphore.Release();
			RunAction2();
		}
		return new DisposableScope();
	}

	internal static IDisposable RunSynchronizedTimeSpan(TimeSpan timeout)
	{
		Interlocked.Exchange(ref _count, 1);
		if (!_semaphore.Wait(timeout))
		{
			throw new TimeoutException("Timed out waiting for the active AMD PBO operation to stop.");
		}
		return new DisposableScope();
	}

	private static void RunAction2()
	{
		if (Volatile.Read(ref _count) != 0)
		{
			throw new OperationCanceledException("AMD PBO operations are stopped for application shutdown.");
		}
	}
}
