using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class RecommendedValueModel
{
	private bool _flag;

	private bool _flag2;

	private int? _nullable;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	private string _text;

	private int? _nullable2;

	private CandidateMode2 _candidateMode2;

	private int _number;

	private int? _nullable3;

	private int? _nullable4;

	private int? _nullable5;

	private int? _nullable6;

	private int? _nullable7;

	private int? _nullable8;

	private int? _nullable9;

	private bool _flag6;

	private string _text2 = "None";

	private List<CandidateModeManager> _items = new List<CandidateModeManager>();

	public NotStartedMode2 State { get; set; } = NotStartedMode2.BaselineRequired;


	public int? RecommendedValue { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool Validate()
	{
		if (GetNullable8().HasValue && GetNullable7().HasValue)
		{
			return !GetFlag6();
		}
		return false;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(int? value)
	{
		_nullable = value;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	public bool GetFlag5()
	{
		return _flag5;
	}

	public void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetNullableInt32(int? value)
	{
		_nullable2 = value;
	}

	public CandidateMode2 GetCandidateMode2()
	{
		return _candidateMode2;
	}

	public void SetCandidateMode2(CandidateMode2 candidateMode2)
	{
		_candidateMode2 = candidateMode2;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int? GetNullable3()
	{
		return _nullable3;
	}

	public void SetInt32(int? value)
	{
		_nullable3 = value;
	}

	public int? GetNullable4()
	{
		return _nullable4;
	}

	public void SetInt322(int? value)
	{
		_nullable4 = value;
	}

	public int? GetNullable5()
	{
		return _nullable5;
	}

	public void SetInt323(int? value)
	{
		_nullable5 = value;
	}

	public int? GetNullable6()
	{
		return _nullable6;
	}

	public void SetNullable2(int? value)
	{
		_nullable6 = value;
	}

	public int? GetNullable7()
	{
		return _nullable7;
	}

	public void SetNullable3(int? value)
	{
		_nullable7 = value;
	}

	public int? GetNullable8()
	{
		return _nullable8;
	}

	public void SetNullable4(int? value)
	{
		_nullable8 = value;
	}

	public int? GetNullable9()
	{
		return _nullable9;
	}

	public void SetNullable5(int? value)
	{
		_nullable9 = value;
	}

	public bool GetFlag6()
	{
		return _flag6;
	}

	public void SetFlag5(bool enabled)
	{
		_flag6 = enabled;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public List<CandidateModeManager> GetList()
	{
		return _items;
	}

	public void SetCandidateModeManager(List<CandidateModeManager> items)
	{
		_items = items;
	}
}
