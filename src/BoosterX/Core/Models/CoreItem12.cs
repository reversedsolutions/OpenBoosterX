using System.IO;

namespace BoosterX.Core;

internal sealed class CoreItem12
{
	internal static readonly string _name;

	static CoreItem12()
	{
		string name = "az0oV";
		_name = name;
	}

	public static string FormatText(string value)
	{
		if (File.Exists("C:\\Windows\\Temp\\" + value))
		{
			return "C:\\Windows\\Temp\\" + value;
		}
		FileUtilsService.CleanupResources("BoosterX", "C:\\Windows\\Temp\\", "Resources.Embedded.Dlls", value, flag4: false);
		return "C:\\Windows\\Temp\\" + value;
	}
}
