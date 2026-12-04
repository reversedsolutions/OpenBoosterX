using System.Threading;

namespace BoosterX.Core;

internal sealed class CoreController24
{
	private int _count;

	private string _text;

	private static readonly CoreController24 _coreController24 = new CoreController24();

	internal static CoreController24 GetInstance()
	{
		return _coreController24;
	}

	public bool Validate()
	{
		return Volatile.Read(ref _count) != 0;
	}

	public string GetText()
	{
		return Volatile.Read(ref _text);
	}

	internal bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (Interlocked.CompareExchange(ref _count, 1, 0) != 0)
		{
			return false;
		}
		_text = value;
		return true;
	}

	internal void RunAction()
	{
		_text = null;
		Interlocked.Exchange(ref _count, 0);
	}
}
