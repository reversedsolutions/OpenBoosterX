using System.Runtime.CompilerServices;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ReasonModel6<T>
{
	private CurrentMode _currentMode;

	private T __value;

	private int? _count;

	private int _number;

	private string _name;

	public CurrentMode Status
	{
		[CompilerGenerated]
		get
		{
			return _currentMode;
		}
		[CompilerGenerated]
		set
		{
			_currentMode = value;
		}
	}

	public T Value
	{
		[CompilerGenerated]
		get
		{
			return __value;
		}
		[CompilerGenerated]
		set
		{
			__value = value;
		}
	}

	public string Reason
	{
		[CompilerGenerated]
		get
		{
			return _name;
		}
		[CompilerGenerated]
		set
		{
			_name = value;
		}
	}

	public int? GetInt32()
	{
		return _count;
	}

	public void SetInt32(int? value)
	{
		_count = value;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	internal bool Validate()
	{
		CurrentMode status = Status;
		if ((uint)status <= 1u)
		{
			return true;
		}
		return false;
	}

	internal bool Validate2()
	{
		return true;
	}
}
