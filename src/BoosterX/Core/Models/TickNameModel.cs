using System.Windows.Media.Imaging;

namespace BoosterX.Core;

internal sealed class TickNameModel
{
	private int _number;

	public string Name { get; set; }

	public string TickName => GetNumber() + " tick";

	public BitmapSource Icon { get; set; }

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}
}
