namespace BoosterX.Core;

internal sealed class UInt64Entry
{
	public readonly bool IsEnabled;

	public readonly ulong[] UInt64Array;

	public readonly string[] Entries;

	public readonly string[] Entries2;

	public UInt64Entry(bool enabled, ulong[] uInt64Array, string[] values, string[] values2)
	{
		IsEnabled = enabled;
		UInt64Array = uInt64Array;
		Entries = values;
		Entries2 = values2;
	}
}
