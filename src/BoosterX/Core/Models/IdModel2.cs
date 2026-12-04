using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class IdModel2
{
	private string _text;

	private bool _flag;

	private bool _flag2;

	private readonly string _text2;

	private readonly string _text3;

	private readonly bool _flag3;

	private readonly Func<Task> _selector;

	private readonly bool _flag4;

	private readonly IReadOnlyList<CoreItem37> _readOnlyList;

	private readonly string _text4;

	private readonly CoreItem37 _coreItem37;

	private readonly string _text5;

	public string Id { get; }

	public IdModel2(string value, string text, string text2, bool flag3, Func<Task> selector = null, bool flag5 = false, IReadOnlyList<CoreItem37> items = null, string text7 = null, CoreItem37 coreItem37 = null, string text9 = null)
	{
		Id = value;
		_text2 = text;
		_text3 = text2;
		_flag3 = flag3;
		_selector = selector;
		_flag4 = flag5;
		_readOnlyList = items ?? new CoreItem37[1]
		{
			new CoreItem37(text2)
		};
		_text4 = text7 ?? text;
		_coreItem37 = coreItem37 ?? GetReadOnlyList().First();
		_text5 = text9 ?? "SuggestedFixesFix";
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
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

	public bool Validate()
	{
		if (!GetFlag3() && !GetFlag())
		{
			return GetFlag2();
		}
		return true;
	}

	public string GetText2()
	{
		return _text2;
	}

	public string GetText3()
	{
		return _text3;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public Func<Task> GetFunc()
	{
		return _selector;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public IReadOnlyList<CoreItem37> GetReadOnlyList()
	{
		return _readOnlyList;
	}

	public string GetText4()
	{
		return _text4;
	}

	public CoreItem37 GetCoreItem37()
	{
		return _coreItem37;
	}

	public string GetText5()
	{
		return _text5;
	}

	public bool Validate2()
	{
		if (GetFunc() == null)
		{
			return GetFlag4();
		}
		return true;
	}
}
