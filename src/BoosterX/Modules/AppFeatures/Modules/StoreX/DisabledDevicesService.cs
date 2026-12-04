using System;
using System.Collections.Generic;
using System.IO;
using BoosterX.Core;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

internal sealed class DisabledDevicesService
{
	public static string Text = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

	public static string Text2 = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

	public static string Text3 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

	public static string Text4 = Path.Combine(Text3, "BoosterX");

	public static string Text5 = Path.Combine(Text4, "UserData");

	public static string Text6 = Path.Combine(Text4, "MachineData");

	public static string Text7 = Path.Combine(Text4, "Backups");

	public static string Text8 = Path.Combine(Text4, "Cache");

	public static string Text9 = Path.Combine(Text4, "Runtime");

	public static string Text10 = Path.Combine(Text4, "Logs");

	public static string Text11 = Path.Combine(Text4, "Temp");

	public static string Text12 = Path.Combine(Text4, "Benchmarks");

	public static string Text13 = Path.Combine(Text5, "TweaX");

	public static string Text14 = Path.Combine(Text5, "MyTweaks");

	public static string Text15 = Path.Combine(Text5, "TestResults");

	public static string Text16 = Path.Combine(Text15, "Internet");

	public static string Text17 = Path.Combine(Text6, "Devices");

	public static string Text18 = Path.Combine(Text17, "DisabledDevices.json");

	public static string Text19 = Path.Combine(Text6, "BackgroundActivity");

	public static string Text20 = Path.Combine(Text7, "Profiles");

	public static string Text21 = Path.Combine(Text7, "MSI");

	public static string Text22 = Path.Combine(Text8, "News");

	public static string Text23 = Path.Combine(Text8, "StoreX");

	public static string Text24 = Path.Combine(Text8, "94cfe7a12b6840d5");

	public static string Text25 = Path.Combine(Text23, "Downloads");

	public static string Text26 = Path.Combine(Text8, "GameLogos");

	public static string Text27 = Path.Combine(Text10, "MSI");

	public static string Text28 = Path.Combine(Text6, "BIOS");

	public static string Text29 = Path.Combine(Text9, "BIOS");

	public static string Text30 = Path.Combine(Text29, "Tools");

	public static string Text31 = Path.Combine(Text29, "Sessions");

	public static string Text32 = Path.Combine(Text7, "BIOS");

	public static string Text33 = Path.Combine(Text8, "BIOS");

	public static string Text34 = Path.Combine(Text10, "BIOS");

	public static string Text35 = Path.Combine(Text6, "ContextMenuEditor");

	public static string Text36 = Path.Combine(Text7, "ContextMenuEditor");

	public static string Text37 = Path.Combine(Text8, "ContextMenuEditor");

	public static string Text38 = Path.Combine(Text10, "ContextMenuEditor");

	public static string Text39 = Path.Combine(Text9, "ContextMenu");

	public static string Text40 = Path.Combine(Text39, "Scripts");

	public static string Text41 = Path.Combine(Text39, "Assets");

	public static string Text42 = Path.Combine(Text10, "ContextMenu");

	public static string Text43 = Path.Combine(Text40, "DualBoot.ps1");

	public static string Text44 = Path.Combine(Text40, "ClearRamCache.ps1");

	public static string Text45 = Path.Combine(Text40, "ClearJunk.ps1");

	public static string Text46 = Path.Combine(Text40, "SelectPowerScheme.ps1");

	public static string Text47 = Path.Combine(Text41, "BoosterX.ico");

	public static string Text48 = Path.Combine(Text41, "Jost-VariableFont_wght.ttf");

	public static string Text49 = Path.Combine(Text9, "ShellExtension");

	public static string Text50 = Path.Combine(Text9, "Pnp");

	public static string Text51 = Path.Combine(Text50, "en-US");

	public static string Text52 = Path.Combine(Text9, "ProcessX");

	public static string Text53 = Path.Combine(Text9, "Updater");

	public static string Text54 = Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\system32\\drivers\\etc\\hosts";

	public static List<RegistryKey> List = new List<RegistryKey>
	{
		Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run"),
		Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run\\AutorunsDisabled"),
		Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run"),
		Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run\\AutorunsDisabled"),
		Registry.LocalMachine.OpenSubKey("SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Run"),
		Registry.LocalMachine.OpenSubKey("SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Run\\AutorunsDisabled")
	};

	internal static void RunAction()
	{
		TryCreateFolder(Text4);
		StorageMigrationHelper.RunAction(Text4, Path.Combine(Text2, "BoosterX"));
		TryCreateFolder(Text5);
		TryCreateFolder(Text6);
		TryCreateFolder(Text7);
		TryCreateFolder(Text8);
		TryCreateFolder(Text9);
		TryCreateFolder(Text10);
		TryCreateFolder(Text11);
		TryCreateFolder(Text12);
		TryCreateFolder(Text20);
		TryCreateFolder(Text26);
		TryCreateFolder(Text24);
	}

	private static void TryCreateFolder(string value)
	{
		try
		{
			if (!Directory.Exists(value))
			{
				Directory.CreateDirectory(value);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("TryCreateFolder failed for path: " + value, exception);
		}
	}
}
