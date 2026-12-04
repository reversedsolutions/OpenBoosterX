using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class SteamService
{
	public static string[] Entries = new string[4] { "0.0.0.0 0.0.0.0", "0.0.0.0 192.0.78.179", "0.0.0.0 192.0.78.231", "0.0.0.0 blog.counter-strike.net" };

	public static bool Validate()
	{
		BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().SetTextString(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().ReadRegistryValue());
		if (BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText2() == null)
		{
			return false;
		}
		BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().SetText2(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().ReadRegistryValue2());
		BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().SetList(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetString());
		BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().SetText3(BoosterX.Modules.Common.Utils.GameFinder.RegistryService2.GetInstance().GetText3() + "\\steam.exe");
		return true;
	}
}
