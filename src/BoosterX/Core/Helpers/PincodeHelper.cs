using System.IO;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

public static class PincodeHelper
{
	private static bool? _isEnabled;

	public static bool DeletePath()
	{
		try
		{
			if (_isEnabled.HasValue)
			{
				return _isEnabled.Value;
			}
			FileUtilsService.CleanupResources("BoosterX", DisabledDevicesService.Text11, "Resources.Embedded.Checkers", "pincode.bat", flag4: false);
			ProcessHelper3.Validate("cmd.exe /c " + Path.Combine(DisabledDevicesService.Text11, "pincode.bat"), flag: false);
			File.Delete(Path.Combine(DisabledDevicesService.Text11, "pincode.bat"));
			if (AppSettings.Stored.GetIsPasswordProtected().GetValueOrDefault())
			{
				_isEnabled = true;
				return true;
			}
			string text = RegistryService3.FormatTextString("HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Authentication\\LogonUI", "LastLoggedOnProvider");
			if (text != "Null" && text != "{60B78E88-EAD8-445C-9CFD-0B87F74EA6CD}")
			{
				_isEnabled = true;
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}
}
