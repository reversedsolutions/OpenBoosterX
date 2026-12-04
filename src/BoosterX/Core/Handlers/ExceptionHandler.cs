using System;

namespace BoosterX.Core;

internal sealed class ExceptionHandler
{
	internal static readonly ExceptionHandler _exceptionHandler = new ExceptionHandler(AppLogger.Info, AppLogger.WarnString, AppLogger.Debug);

	internal static readonly ExceptionHandler _exceptionHandler2 = new ExceptionHandler(delegate
	{
	}, delegate
	{
	}, delegate
	{
	});

	private readonly Action<string> _callback;

	private readonly Action<string, Exception> _callback2;

	private readonly Action<string> _callback3;

	internal ExceptionHandler(Action<string> callback, Action<string, Exception> callback2, Action<string> callback3 = null)
	{
		_callback = callback ?? ((Action<string>)delegate
		{
		});
		_callback2 = callback2 ?? ((Action<string, Exception>)delegate
		{
		});
		_callback3 = callback3 ?? ((Action<string>)delegate
		{
		});
	}

	internal void RunAction(string value)
	{
		_callback(value);
	}

	internal void RunActionString(string value, Exception exception)
	{
		_callback2(value, exception);
	}

	internal void SetIpc(string value)
	{
		_callback3(value);
	}
}
