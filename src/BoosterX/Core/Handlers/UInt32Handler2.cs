namespace BoosterX.Core;

internal sealed class UInt32Handler2
{
	public readonly bool IsEnabled;

	public readonly bool IsEnabled2;

	public UInt32Handler2(bool enabled = true, bool flag = false)
	{
		IsEnabled = enabled;
		IsEnabled2 = flag;
	}

	internal uint CalculateValue()
	{
		uint num = 0u;
		if (IsEnabled)
		{
			num |= 1u;
		}
		if (IsEnabled2)
		{
			num |= 2u;
		}
		return num;
	}
}
