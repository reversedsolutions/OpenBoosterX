using BoosterX.UI;

namespace BoosterX.Core;

internal abstract class TypeModel5
{
	private TypeModel5 _typeModel5;

	private int _number;

	public abstract NumberMode Type { get; }

	protected internal TypeModel5()
	{
	}

	public TypeModel5 GetTypeModel5()
	{
		return _typeModel5;
	}

	public void SetTypeModel5(TypeModel5 typeModel5)
	{
		_typeModel5 = typeModel5;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}
}
