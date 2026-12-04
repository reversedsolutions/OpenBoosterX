using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class TransitionModelManager
{
	private long _number;

	private string _text;

	private string _text3;

	private string _text4;

	private string _text5;

	private string _text6;

	private string _text7;

	private string _text8;

	private string _text9;

	private string _text10;

	private string _text11;

	private string _text12;

	private string _text13;

	private string _text14;

	private string _text15;

	private string _text16;

	private string _text17;

	private string _text18;

	private string _text19;

	private string _text20;

	private string _text21;

	private string _text22;

	private IReadOnlyList<string> _items = Array.Empty<string>();

	private TransitionModel _transitionModel;

	public long GetNumber()
	{
		return _number;
	}

	public void SetNumber(long value)
	{
		_number = value;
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
		if (GetNumber() <= 0L)
		{
			if (!(GetText12() == "score-model-2.0-candidate-1"))
			{
				return "legacy-v1";
			}
			return "legacy-v2";
		}
		return "mp-" + GetText22()?.ToLowerInvariant();
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetTextString(string value)
	{
		_text3 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText2(string value)
	{
		_text4 = value;
	}

	public string GetText5()
	{
		return _text5;
	}

	public void SetText3(string value)
	{
		_text5 = value;
	}

	public string GetText6()
	{
		return _text6;
	}

	public void SetText4(string value)
	{
		_text6 = value;
	}

	public string GetText7()
	{
		return _text7;
	}

	public void SetText5(string value)
	{
		_text7 = value;
	}

	public string GetText8()
	{
		return _text8;
	}

	public void SetText6(string value)
	{
		_text8 = value;
	}

	public string GetText9()
	{
		return _text9;
	}

	public void SetText7(string value)
	{
		_text9 = value;
	}

	public string GetText10()
	{
		return _text10;
	}

	public void SetText8(string value)
	{
		_text10 = value;
	}

	public string GetText11()
	{
		return _text11;
	}

	public void SetText9(string value)
	{
		_text11 = value;
	}

	public string GetText12()
	{
		return _text12;
	}

	public void SetText10(string value)
	{
		_text12 = value;
	}

	public string GetText13()
	{
		return _text13;
	}

	public void SetText11(string value)
	{
		_text13 = value;
	}

	public string GetText14()
	{
		return _text14;
	}

	public void SetText12(string value)
	{
		_text14 = value;
	}

	public string GetText15()
	{
		return _text15;
	}

	public void SetText13(string value)
	{
		_text15 = value;
	}

	public string GetText16()
	{
		return _text16;
	}

	public void SetText14(string value)
	{
		_text16 = value;
	}

	public string GetText17()
	{
		return _text17;
	}

	public void SetText15(string value)
	{
		_text17 = value;
	}

	public string GetText18()
	{
		return _text18;
	}

	public void SetText16(string value)
	{
		_text18 = value;
	}

	public string GetText19()
	{
		return _text19;
	}

	public void SetText17(string value)
	{
		_text19 = value;
	}

	public string GetText20()
	{
		return _text20;
	}

	public void SetText18(string value)
	{
		_text20 = value;
	}

	public string GetText21()
	{
		return _text21;
	}

	public void SetText19(string value)
	{
		_text21 = value;
	}

	public string GetText22()
	{
		return _text22;
	}

	public void SetText20(string value)
	{
		_text22 = value;
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	public TransitionModel GetTransitionModel()
	{
		return _transitionModel;
	}

	public void SetTransitionModel(TransitionModel transitionModel)
	{
		_transitionModel = transitionModel;
	}
}
