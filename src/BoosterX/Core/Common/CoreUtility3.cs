using System.IO;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

public static class CoreUtility3
{
	public static string GetString()
	{
		return DisabledDevicesService.Text35;
	}

	public static string GetString2()
	{
		return DisabledDevicesService.Text36;
	}

	public static string GetString3()
	{
		return DisabledDevicesService.Text37;
	}

	public static string GetString4()
	{
		return DisabledDevicesService.Text38;
	}

	public static string GetText()
	{
		return Path.Combine(GetString4(), "ContextMenuEditor.log");
	}

	public static void EnsureDirectory()
	{
		Directory.CreateDirectory(GetString());
		Directory.CreateDirectory(GetString2());
		Directory.CreateDirectory(GetString3());
		Directory.CreateDirectory(GetString4());
	}
}
