using System.IO;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class ParsedProfileDebugHelper
{
	public static string GetString()
	{
		return DisabledDevicesService.Text28;
	}

	public static string GetString2()
	{
		return DisabledDevicesService.Text29;
	}

	public static string GetString3()
	{
		return DisabledDevicesService.Text30;
	}

	public static string GetString4()
	{
		return DisabledDevicesService.Text31;
	}

	public static string GetString5()
	{
		return DisabledDevicesService.Text32;
	}

	public static string GetString6()
	{
		return DisabledDevicesService.Text33;
	}

	public static string GetString7()
	{
		return DisabledDevicesService.Text34;
	}

	public static string GetText()
	{
		return Path.Combine(GetString7(), "BiosModule.log");
	}

	public static string GetText2()
	{
		return Path.Combine(GetString6(), "profile-source-nvram.txt");
	}

	public static string GetText3()
	{
		return Path.Combine(GetString6(), "last-import-nvram.txt");
	}

	public static string GetText4()
	{
		return Path.Combine(GetString6(), "last-validation-nvram.txt");
	}

	public static string GetText5()
	{
		return Path.Combine(GetString6(), "parsed-profile-debug.json");
	}

	public static string GetText6()
	{
		return Path.Combine(GetString6(), "context-hints.json");
	}

	public static void EnsureDirectory()
	{
		Directory.CreateDirectory(GetString());
		Directory.CreateDirectory(GetString2());
		Directory.CreateDirectory(GetString3());
		Directory.CreateDirectory(GetString4());
		Directory.CreateDirectory(GetString5());
		Directory.CreateDirectory(GetString6());
		Directory.CreateDirectory(GetString7());
	}
}
