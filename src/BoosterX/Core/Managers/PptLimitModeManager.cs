namespace BoosterX.Core;

internal sealed class PptLimitModeManager
{
	private PptLimitMode _pptLimitMode;

	private int _number;

	private int? _nullable;

	private BoosterXOptionKind23 _boosterXOptionKind23;

	private string _text;

	private string _text2;

	private CryptoOption _cryptoOption;

	public PptLimitMode GetPptLimitMode()
	{
		return _pptLimitMode;
	}

	public void SetPptLimitMode(PptLimitMode pptLimitMode)
	{
		_pptLimitMode = pptLimitMode;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public BoosterXOptionKind23 GetBoosterXOptionKind23()
	{
		return _boosterXOptionKind23;
	}

	public void SetBoosterXOptionKind23(BoosterXOptionKind23 boosterXOptionKind23)
	{
		_boosterXOptionKind23 = boosterXOptionKind23;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public CryptoOption GetCryptoOption()
	{
		return _cryptoOption;
	}

	public void SetCryptoOption(CryptoOption cryptoOption)
	{
		_cryptoOption = cryptoOption;
	}

	public int? CreateInt32()
	{
		if (GetNumber() % 4 != 0)
		{
			return null;
		}
		return GetNumber() / 4;
	}

	public string GetText3()
	{
		if (!GetNullable().HasValue)
		{
			return $"PM@0x{GetNumber():X}";
		}
		return $"max(PM@0x{GetNumber():X},PM@0x{GetNullable().Value:X})";
	}
}
