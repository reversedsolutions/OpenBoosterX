using System;

namespace BoosterX.Core;

public sealed class ErrorModel
{
	private bool _flag;

	private bool _flag2;

	public Exception Error { get; }

	public object Value { get; }

	public object Value2 { get; }

	public string Path { get; }

	internal ErrorModel(object value, object target, string text2, Exception exception)
	{
		Value = value;
		Value2 = target;
		Error = exception;
		Path = text2;
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}
}
