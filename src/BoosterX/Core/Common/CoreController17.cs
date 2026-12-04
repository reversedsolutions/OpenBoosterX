namespace BoosterX.Core;

internal sealed class CoreController17
{
	private BoosterXOptionKind18 _boosterXOptionKind18;

	private int? _nullable;

	private string _text;

	internal BoosterXOptionKind18 GetBoosterXOptionKind18()
	{
		return _boosterXOptionKind18;
	}

	internal void SetBoosterXOptionKind18(BoosterXOptionKind18 boosterXOptionKind18)
	{
		_boosterXOptionKind18 = boosterXOptionKind18;
	}

	internal int? GetNullable()
	{
		return _nullable;
	}

	internal void SetInt32(int? value)
	{
		_nullable = value;
	}

	internal string GetText()
	{
		return _text;
	}

	internal void SetText(string value)
	{
		_text = value;
	}

	internal bool Validate()
	{
		bool result;
		if (result = GetNullable().HasValue)
		{
			BoosterXOptionKind18 boosterXOptionKind = GetBoosterXOptionKind18();
			bool flag = (uint)boosterXOptionKind <= 1u;
			result = flag;
		}
		return result;
	}
}
