using Microsoft.Win32;

namespace BoosterX.Core;

public sealed class IsDisabledModel
{
	private RegistryHive _registryHive;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private bool _flag;

	public bool IsDisabled { get; set; }

	public RegistryHive GetRegistryHive()
	{
		return _registryHive;
	}

	public void SetRegistryHive(RegistryHive hive)
	{
		_registryHive = hive;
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

	public bool Validate()
	{
		if (GetRegistryHive() != RegistryHive.LocalMachine)
		{
			return GetRegistryHive() == RegistryHive.ClassesRoot;
		}
		return true;
	}

	public string GetText4()
	{
		return $"{GetRegistryHive()}\\{GetText()}";
	}
}
