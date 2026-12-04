using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class ProcessService
{
	private static string _text;

	private static string _text2;

	public static IntPtr Handle = Process.GetCurrentProcess().MainWindowHandle;

	public static void RunAction()
	{
		ProcessUtilsHelper.LaunchProcess3("reg delete \"HKEY_CLASSES_ROOT\\BoosterX\" /f");
	}

	public static string GetText()
	{
		if (_text2 != null)
		{
			return _text2;
		}
		string[] array = GetText2().Split('.');
		_text2 = array[0] + "." + array[1];
		return _text2;
	}

	public static string GetText2()
	{
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(Process.GetCurrentProcess().MainModule.FileName);
		return _text ?? (_text = versionInfo.ProductVersion);
	}

	public static bool Validate(string value)
	{
		try
		{
			return Version.Parse(GetText2().Replace(',', '.')).CompareTo(Version.Parse(value)) < 0;
		}
		catch
		{
			return false;
		}
	}

	public static async void RunAction2()
	{
		await Task.Run(delegate
		{
		});
	}
}
