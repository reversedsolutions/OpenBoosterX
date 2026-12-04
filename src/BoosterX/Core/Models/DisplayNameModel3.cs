using System;

namespace BoosterX.Core;

internal sealed class DisplayNameModel3
{
	private string _text;

	private bool _flag;

	private bool _flag2;

	public string Name { get; set; }

	public string DisplayName { get; set; }

	public string InstallLocation { get; set; }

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
		if (GetFlag())
		{
			return false;
		}
		if (GetFlag2())
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(GetText()))
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(InstallLocation))
		{
			return false;
		}
		string name = Name;
		if (name == null)
		{
			return false;
		}
		return name.IndexOf("healthui", StringComparison.OrdinalIgnoreCase) < 0;
	}

	public bool Validate2()
	{
		if (GetFlag())
		{
			return false;
		}
		if (!GetFlag2())
		{
			return false;
		}
		return !string.IsNullOrWhiteSpace(GetText());
	}
}
