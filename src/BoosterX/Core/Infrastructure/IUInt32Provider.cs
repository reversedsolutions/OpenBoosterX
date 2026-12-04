namespace BoosterX.Core;

internal interface IUInt32Provider
{
	uint? ResolveUInt32(uint value);

	ulong? ResolveUInt64(uint value);
}
