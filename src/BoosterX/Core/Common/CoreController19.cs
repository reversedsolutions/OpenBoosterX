namespace BoosterX.Core;

internal sealed class CoreController19
{
	private CatalogIdModelManager _catalogIdModelManager;

	private BoosterXOptionKind21 _boosterXOptionKind21;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	public CatalogIdModelManager GetCatalogIdModelManager()
	{
		return _catalogIdModelManager;
	}

	public void SetCatalogIdModelManager(CatalogIdModelManager catalogIdModelManager)
	{
		_catalogIdModelManager = catalogIdModelManager;
	}

	public BoosterXOptionKind21 GetBoosterXOptionKind21()
	{
		return _boosterXOptionKind21;
	}

	public void SetBoosterXOptionKind21(BoosterXOptionKind21 boosterXOptionKind21)
	{
		_boosterXOptionKind21 = boosterXOptionKind21;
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
}
