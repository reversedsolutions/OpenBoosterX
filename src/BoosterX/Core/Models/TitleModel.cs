using System;

namespace BoosterX.Core;

internal sealed class TitleModel
{
	private string _text;

	private bool _flag;

	private TitleKind _titleKind;

	private TitleKind2 _titleKind2;

	private uint? _nullable;

	private uint? _nullable2;

	private uint? _nullable3;

	private uint? _nullable4;

	private bool? _nullable5;

	private bool? _nullable6;

	public Guid Id { get; set; }

	public LocalizedText Title { get; set; }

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

	public TitleKind GetTitleKind()
	{
		return _titleKind;
	}

	public void SetTitleKind(TitleKind titleKind)
	{
		_titleKind = titleKind;
	}

	public TitleKind2 GetTitleKind2()
	{
		return _titleKind2;
	}

	public void SetTitleKind2(TitleKind2 titleKind2)
	{
		_titleKind2 = titleKind2;
	}

	public uint? GetNullable()
	{
		return _nullable;
	}

	public void SetUInt32(uint? value)
	{
		_nullable = value;
	}

	public uint? GetNullable2()
	{
		return _nullable2;
	}

	public void SetUInt322(uint? value)
	{
		_nullable2 = value;
	}

	public uint? GetNullable3()
	{
		return _nullable3;
	}

	public void SetUInt323(uint? value)
	{
		_nullable3 = value;
	}

	public uint? GetNullable4()
	{
		return _nullable4;
	}

	public void SetUInt324(uint? value)
	{
		_nullable4 = value;
	}

	public bool? GetNullable5()
	{
		return _nullable5;
	}

	public void SetBoolean(bool? enabled)
	{
		_nullable5 = enabled;
	}

	public bool? GetNullable6()
	{
		return _nullable6;
	}

	public void SetBoolean2(bool? enabled)
	{
		_nullable6 = enabled;
	}

	public bool Validate()
	{
		if (!GetNullable().HasValue)
		{
			return GetNullable2().HasValue;
		}
		return true;
	}

	public bool Validate2()
	{
		if (!GetNullable3().HasValue)
		{
			return GetNullable4().HasValue;
		}
		return true;
	}

	public bool? GetBoolean()
	{
		if (!GetNullable5().GetValueOrDefault() && !GetNullable6().GetValueOrDefault())
		{
			if (GetNullable5() == false && GetNullable6() == false)
			{
				return false;
			}
			return null;
		}
		return true;
	}

	public bool? GetBoolean2()
	{
		if (GetNullable().HasValue && GetNullable2().HasValue && GetNullable3().HasValue && GetNullable4().HasValue)
		{
			return GetNullable() == GetNullable3() && GetNullable2() == GetNullable4();
		}
		return null;
	}
}
