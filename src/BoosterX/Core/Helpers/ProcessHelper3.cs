using System;
using System.Diagnostics;
using ElevRightsX;

namespace BoosterX.Core;

public static class ProcessHelper3
{
	public static bool Validate(string value, bool flag)
	{
		string text = FormatText(value, flag);
		if (text == string.Empty)
		{
			return false;
		}
		try
		{
			Process.GetProcessById(Convert.ToInt16(text))?.WaitForExit();
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static string FormatText(string value, bool flag)
	{
		try
		{
			return TrustedBypass.TrustedCrack(value, flag);
		}
		catch
		{
			return string.Empty;
		}
	}

	public static bool ValidateString(string value, bool flag)
	{
		string text = FormatTextString(value, flag);
		if (text == string.Empty)
		{
			return false;
		}
		try
		{
			Process.GetProcessById(Convert.ToInt16(text))?.WaitForExit();
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static string FormatTextString(string value, bool flag)
	{
		try
		{
			return TrustedBypass.RunAsUser(value, flag);
		}
		catch
		{
			return string.Empty;
		}
	}
}
