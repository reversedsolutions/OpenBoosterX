using System.Text;
using BoosterX.Modules.Tweaking.Modules.Nvidia;

namespace BoosterX.Core;

public sealed class UserfriendlyNameDtoEntryHandler
{
	private static readonly UserfriendlyNameDtoEntry _userfriendlyNameDtoEntry;

	public static readonly UserfriendlyNameDtoEntry UserfriendlyNameDtoEntry;

	public static readonly BoosterX.Modules.Tweaking.Modules.Nvidia.SourceModelManager SourceModelManager;

	public static readonly DbInstallerService DbInstallerService;

	public static readonly NvidiaDrsService2 NvidiaDrsService2;

	public static readonly BoosterX.Modules.Tweaking.Modules.Nvidia.NvidiaDrsService NvidiaDrsService;

	public static readonly NvidiaDrsService3 NvidiaDrsService3;

	static UserfriendlyNameDtoEntryHandler()
	{
		_userfriendlyNameDtoEntry = GetUserfriendlyNameDtoEntry();
		UserfriendlyNameDtoEntry = GetUserfriendlyNameDtoEntry2();
		SourceModelManager = new BoosterX.Modules.Tweaking.Modules.Nvidia.SourceModelManager(_userfriendlyNameDtoEntry, UserfriendlyNameDtoEntry);
		NvidiaDrsService3 = new NvidiaDrsService3(SourceModelManager);
		NvidiaDrsService = new BoosterX.Modules.Tweaking.Modules.Nvidia.NvidiaDrsService(SourceModelManager, NvidiaDrsService3);
		DbInstallerService = new DbInstallerService(SourceModelManager, NvidiaDrsService3);
		NvidiaDrsService2 = new NvidiaDrsService2(SourceModelManager, DbInstallerService, NvidiaDrsService, NvidiaDrsService3);
	}

	private static UserfriendlyNameDtoEntry GetUserfriendlyNameDtoEntry()
	{
		return UserfriendlyNameDtoEntry.Create(Encoding.UTF8.GetString(CustomSettingNamesService.GetByte()));
	}

	private static UserfriendlyNameDtoEntry GetUserfriendlyNameDtoEntry2()
	{
		return null;
	}
}
