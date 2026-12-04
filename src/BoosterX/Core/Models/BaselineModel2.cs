using System.Linq;

namespace BoosterX.Core;

internal sealed class BaselineModel2
{
	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	private bool? _nullable;

	private bool? _nullable2;

	private string _text5;

	public ReasonModel2 Baseline { get; set; }

	public ReasonModel2 Loaded { get; set; }

	public string Path => string.Join(" · ", new string[4]
	{
		GetText3(),
		GetText4()?.Replace('_', ' '),
		Mode?.Replace('_', ' '),
		(!Width.HasValue || !Height.HasValue) ? null : $"{Width}×{Height}"
	}.Where((string value3) => !string.IsNullOrWhiteSpace(value3)));

	public string Mode { get; set; }

	public int? Width { get; set; }

	public int? Height { get; set; }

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

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public bool? GetNullable()
	{
		return _nullable;
	}

	public void SetBoolean(bool? enabled)
	{
		_nullable = enabled;
	}

	public bool? GetNullable2()
	{
		return _nullable2;
	}

	public void SetBoolean2(bool? enabled)
	{
		_nullable2 = enabled;
	}

	public string GetText5()
	{
		return _text5;
	}

	public void SetText4(string value)
	{
		_text5 = value;
	}
}
