namespace BoosterX.Core;

public sealed class USModeManager2
{
	private string _text;

	private USMode _uSMode;

	private ivMode _ivMode;

	private StoreXWARNKind _storeXWARNKind;

	private StoreXWARNOption _storeXWARNOption;

	private DesktopMode _desktopMode;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public USMode GetUSMode()
	{
		return _uSMode;
	}

	public void SetUSMode(USMode uSMode)
	{
		_uSMode = uSMode;
	}

	public ivMode GetivMode()
	{
		return _ivMode;
	}

	public void SetivMode(ivMode ivMode)
	{
		_ivMode = ivMode;
	}

	public StoreXWARNKind GetStoreXWARNKind()
	{
		return _storeXWARNKind;
	}

	public void SetStoreXWARNKind(StoreXWARNKind storeXWARNKind)
	{
		_storeXWARNKind = storeXWARNKind;
	}

	public StoreXWARNOption GetStoreXWARNOption()
	{
		return _storeXWARNOption;
	}

	public void SetStoreXWARNOption(StoreXWARNOption storeXWARNOption)
	{
		_storeXWARNOption = storeXWARNOption;
	}

	public DesktopMode GetDesktopMode()
	{
		return _desktopMode;
	}

	public void SetDesktopMode(DesktopMode desktopMode)
	{
		_desktopMode = desktopMode;
	}
}
