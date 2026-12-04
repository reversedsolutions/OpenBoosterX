using GFinder.RegistryUtils;

namespace BoosterX.Core;

internal sealed class RegistryHiveHandler2 : IBoosterXService
{
	public static readonly IBoosterXService BoosterXService = new RegistryHiveHandler2();

	public IRegistry3 ResolveIRegistry3(RegistryHive registryHive, Registry64Mode registry64Mode = Registry64Mode.Default)
	{
		return new RegistryService4(registryHive, registry64Mode);
	}

	IRegistry3 IBoosterXService.ResolveIRegistry3(RegistryHive registryHive, Registry64Mode registry64Mode = Registry64Mode.Default)
	{

		return this.ResolveIRegistry3(registryHive, registry64Mode);
	}
}
