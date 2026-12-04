using System.Windows.Media.Imaging;

namespace BoosterX.Core;

public sealed class VersionModel19
{
	private string _text;

	private string _text2;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	public string Name { get; set; }

	public string Version { get; set; }

	public string IconUrl { get; set; }

	public BitmapSource Icon { get; set; }

	public BitmapSource IconBlur { get; set; }

	public string AverageRating { get; set; }

	public string Information { get; set; }

	public bool IsSelected { get; set; }

	public string StatusText { get; set; }

	public object StatusColor { get; set; }

	public double StatusOpacity { get; set; } = 0.8;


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

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}
}
