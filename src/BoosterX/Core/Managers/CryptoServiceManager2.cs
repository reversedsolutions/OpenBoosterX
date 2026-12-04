namespace BoosterX.Core;

internal sealed class CryptoServiceManager2
{
	private int _number = 262144;

	private int _number2 = 25;

	private CryptoService _cryptoService;

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public CryptoService GetCryptoService()
	{
		return _cryptoService;
	}

	public void SetCryptoService(CryptoService cryptoService)
	{
		_cryptoService = cryptoService;
	}
}
