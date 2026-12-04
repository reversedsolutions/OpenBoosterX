namespace BoosterX.Core;

internal sealed class VersionModelManager3
{
	private VersionModel20 _versionModel20;

	private bool _flag;

	private string _text;

	public VersionModel20 GetVersionModel20()
	{
		return _versionModel20;
	}

	public void SetVersionModel20(VersionModel20 versionModel20)
	{
		_versionModel20 = versionModel20;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
