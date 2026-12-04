using System;

namespace BoosterX.Core;

internal sealed class TypeModel2
{
	private readonly EmptyMode _emptyMode;

	public Type Type { get; }

	public TypeModel2(Type type, EmptyMode emptyMode)
	{
		Type = type;
		_emptyMode = emptyMode;
	}

	public EmptyMode GetEmptyMode()
	{
		return _emptyMode;
	}
}
