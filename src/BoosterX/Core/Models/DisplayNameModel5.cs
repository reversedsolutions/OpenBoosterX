using BoosterX.UI;

namespace BoosterX.Core;

public sealed class DisplayNameModel5
{
	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private bool _flag;

	private DisplayNameKind2 _displayNameKind2;

	public string Id { get; set; } = string.Empty;


	public string DisplayName { get; set; } = string.Empty;


	public DesktopBackgroundMode Kind { get; set; }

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

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public DisplayNameKind2 GetDisplayNameKind2()
	{
		return _displayNameKind2;
	}

	public void SetDisplayNameKind2(DisplayNameKind2 displayNameKind2)
	{
		_displayNameKind2 = displayNameKind2;
	}
}
