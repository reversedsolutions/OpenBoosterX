using BoosterX.Modules.AppFeatures.Modules.GameModeX;
using BoosterX.Modules.AppFeatures.Modules.ProcessX;

namespace BoosterX.Core;

internal sealed class AppSettings
{
	public static StoredSettingsService Stored = new StoredSettingsService();

	public static OnOffShortcutModel GameModeX = new OnOffShortcutModel();

	public static ProcessXRegistryStorageService ProcessX = new ProcessXRegistryStorageService();
}
