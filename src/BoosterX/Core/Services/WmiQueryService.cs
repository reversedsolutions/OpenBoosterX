using System;
using System.Management;

namespace BoosterX.Core;

internal sealed class WmiQueryService
{
	public static bool QueryWmi()
	{
		bool result = false;
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					object obj = item["Name"];
					string text2;
					if (obj != null)
					{
						string text = obj.ToString();
						if (text != null)
						{
							text2 = text.ToLowerInvariant();
							if (text2 != null)
							{
								goto IL_0054;
							}
						}
					}
					text2 = string.Empty;
					goto IL_0054;
					IL_0054:
					if (text2.Contains("nvidia"))
					{
						result = true;
						break;
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (ManagementException exception)
		{
			AppLogger.LogError(exception);
		}
		return result;
	}
}
