namespace BoosterX.Core;

internal static class UInt32Helper3
{
	internal static uint CalculateValue(int value, int count)
	{
		return (uint)((value << 28) | (count << 20));
	}
}
