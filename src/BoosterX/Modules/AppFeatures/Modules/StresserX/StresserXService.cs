using System;
using System.Diagnostics;
using System.Threading;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.StresserX;

internal sealed class StresserXService
{
	private sealed class DisposableScope : IDisposable
	{
		private ExceptionHandler _exceptionHandler;

		private StresserXService _stresserXService;

		public DisposableScope(StresserXService stresserXService, ExceptionHandler exceptionHandler)
		{
			_exceptionHandler = exceptionHandler;
			_stresserXService = stresserXService;
		}

		public void Dispose()
		{
			Interlocked.Exchange(ref _stresserXService, null)?.ApplyExceptionHandler(_exceptionHandler);
		}

		void IDisposable.Dispose()
		{

			this.Dispose();
		}
	}

	private readonly object _syncRoot = new object();

	private readonly Func<ProcessPriorityClass> _factory;

	private readonly Action<ProcessPriorityClass> _callback;

	private ProcessPriorityClass _processPriorityClass;

	private int _count;

	internal StresserXService(Func<ProcessPriorityClass> selector, Action<ProcessPriorityClass> callback)
	{
		_factory = selector;
		_callback = callback;
	}

	internal IDisposable ResolveDisposable(ExceptionHandler exceptionHandler)
	{
		lock (_syncRoot)
		{
			if (_count == 0)
			{
				try
				{
					_processPriorityClass = _factory();
					_callback(ProcessPriorityClass.AboveNormal);
				}
				catch (Exception exception)
				{
					exceptionHandler.RunActionString("[StresserX] Could not set host priority to AboveNormal.", exception);
					return null;
				}
			}
			_count++;
			return new DisposableScope(this, exceptionHandler);
		}
	}

	private void ApplyExceptionHandler(ExceptionHandler exceptionHandler)
	{
		lock (_syncRoot)
		{
			if (--_count != 0)
			{
				return;
			}
			try
			{
				if (_factory() == ProcessPriorityClass.AboveNormal)
				{
					_callback(_processPriorityClass);
				}
			}
			catch (Exception exception)
			{
				exceptionHandler.RunActionString("[StresserX] Could not restore host process priority.", exception);
			}
		}
	}
}
