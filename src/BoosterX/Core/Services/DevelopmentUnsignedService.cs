namespace BoosterX.Core;

internal sealed class DevelopmentUnsignedService
{
	private AvailableMode2 _availableMode2;

	private string _reason;

	private string _text;

	private string _text2;

	private string _sha256;

	private string _text3;

	private string _kernelSet;

	private string _text4;

	private string _text5;

	private string _text6;

	internal AvailableMode2 GetAvailableMode2()
	{
		return _availableMode2;
	}

	internal void SetAvailableMode2(AvailableMode2 availableMode2)
	{
		_availableMode2 = availableMode2;
	}

	internal string GetReason()
	{
		return _reason;
	}

	internal void SetText(string value)
	{
		_reason = value;
	}

	internal string GetText()
	{
		return _text;
	}

	internal void SetTextString(string value)
	{
		_text = value;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal void SetText2(string value)
	{
		_text2 = value;
	}

	internal string GetSha256()
	{
		return _sha256;
	}

	internal void SetText3(string value)
	{
		_sha256 = value;
	}

	internal string GetText3()
	{
		return _text3;
	}

	internal void SetText4(string value)
	{
		_text3 = value;
	}

	internal string GetKernelSet()
	{
		return _kernelSet;
	}

	internal void SetText5(string value)
	{
		_kernelSet = value;
	}

	internal string GetText4()
	{
		return _text4;
	}

	internal void SetText6(string value)
	{
		_text4 = value;
	}

	internal string GetText5()
	{
		return _text5;
	}

	internal void SetText7(string value)
	{
		_text5 = value;
	}

	internal string GetText6()
	{
		return _text6;
	}

	internal void SetText8(string value)
	{
		_text6 = value;
	}

	internal bool Validate()
	{
		if (GetAvailableMode2() != 0)
		{
			return GetAvailableMode2() == AvailableMode2.AvailableDevelopment;
		}
		return true;
	}

	internal bool Validate2()
	{
		return GetAvailableMode2() == AvailableMode2.AvailableDevelopment;
	}

	internal string GetPayload()
	{
		if (!Validate2())
		{
			if (GetAvailableMode2() != 0)
			{
				return "Unavailable:" + GetAvailableMode2();
			}
			return "Signed";
		}
		return "DevelopmentUnsigned";
	}

	internal static DevelopmentUnsignedService Create(AvailableMode2 availableMode2, string text, string text2)
	{
		DevelopmentUnsignedService developmentUnsignedService = new DevelopmentUnsignedService();
		developmentUnsignedService.SetAvailableMode2(availableMode2);
		developmentUnsignedService.SetText(text);
		developmentUnsignedService.SetText2(text2);
		return developmentUnsignedService;
	}
}
