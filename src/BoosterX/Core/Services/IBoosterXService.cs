using GFinder.RegistryUtils;

namespace BoosterX.Core;

internal interface IBoosterXService
{
	IRegistry3 ResolveIRegistry3(RegistryHive registryHive, Registry64Mode registry64Mode);
}
