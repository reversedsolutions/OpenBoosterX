using BoosterX.Modules.AppFeatures.Modules.Bios;

namespace BoosterX.Core;

internal static class BiosServiceHelper
{
	public static BiosService CreateBiosService()
	{
		BiosServiceEntry bios = new BiosServiceEntry();
		BoosterX.Modules.AppFeatures.Modules.Bios.BiosService bios2 = new BoosterX.Modules.AppFeatures.Modules.Bios.BiosService();
		BiosService4 bios3 = new BiosService4();
		BiosService5 bios4 = new BiosService5();
		return new BiosService(bios, bios2, bios3, bios4);
	}
}
