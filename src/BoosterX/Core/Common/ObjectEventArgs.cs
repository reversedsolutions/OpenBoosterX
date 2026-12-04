using System;

namespace BoosterX.Core;

public sealed class ObjectEventArgs : EventArgs
{
	private readonly ErrorModel _errorModel;

	public object Value { get; }

	public ObjectEventArgs(object value, ErrorModel errorModel)
	{
		Value = value;
		_errorModel = errorModel;
	}

	public ErrorModel GetErrorModel()
	{
		return _errorModel;
	}
}
