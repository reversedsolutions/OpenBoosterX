namespace BoosterX.Core;

internal static class CoreUtility29
{
	private static readonly object _syncRoot = new object();

	private static string _text;

	internal static void RunAction(string value)
	{
		lock (_syncRoot)
		{
			_text = value;
		}
	}

	internal static string GetText()
	{
		lock (_syncRoot)
		{
			string text = _text;
			_text = null;
			return text;
		}
	}
}
