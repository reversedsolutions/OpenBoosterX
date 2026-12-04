using System;
using System.IO;

namespace BoosterX.Core;

internal static class StorageMigrationHelper
{
	internal static void RunAction(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Storage root is required.", "value");
		}
		string text3 = Path.Combine(value, "UserData");
		string text4 = Path.Combine(value, "MachineData");
		string text5 = Path.Combine(value, "Backups");
		string text6 = Path.Combine(value, "Cache");
		string text2 = Path.Combine(value, "Runtime");
		string text7 = Path.Combine(value, "Logs");
		string text8 = Path.Combine(value, "Temp");
		RunActionString(value, "Data\\TweaXHistory", text3, "TweaX");
		RunActionString(value, "Data\\MyTweaks", text3, "MyTweaks");
		RunActionString(value, "Data\\InputLagProfiles", text3, "TestResults\\InputLag");
		RunActionString(value, "Data\\InternetTestFiles", text3, "TestResults\\Internet");
		RunActionString(value, "Data\\BackgroundActivity", text4, "BackgroundActivity");
		RunAction2(value, "Data\\DisabledDevices.json", text4, "Devices\\DisabledDevices.json");
		RunAction3(value, "Data", "News_*.json", text6, "News");
		RunAction2(value, "Data\\News.json", text6, "News\\News.json");
		RunActionString(value, "BackUp\\Profiles", text5, "Profiles");
		RunActionString(value, "BackUp\\MSI", text5, "MSI");
		RunActionString(value, "BackUp\\Services", text5, "Services");
		RunActionString(value, "BIOS\\Backups", text5, "BIOS");
		RunActionString(value, "BIOS\\Cache", text6, "BIOS");
		RunActionString(value, "BIOS\\Runtime", text2, "BIOS");
		RunActionString(value, "BIOS\\Logs", text7, "BIOS");
		RunActionString(value, "ContextMenuEditor\\Backups", text5, "ContextMenuEditor");
		RunActionString(value, "ContextMenuEditor\\Cache", text6, "ContextMenuEditor");
		RunActionString(value, "ContextMenuEditor\\Logs", text7, "ContextMenuEditor");
		RunActionString(value, "ContextMenu\\Scripts", text2, "ContextMenu\\Scripts");
		RunActionString(value, "ContextMenu\\Assets", text2, "ContextMenu\\Assets");
		RunActionString(value, "ContextMenu\\Logs", text7, "ContextMenu");
		RunActionString(value, "GamesLogo", text6, "GameLogos");
		RunActionString(value, "pnp", text2, "Pnp");
		RunActionString(value, "ProcessX", text2, "ProcessX");
		RunActionString(value, "Updater", text2, "Updater");
		RunActionString(value, "Dlls", text2, "Dlls");
		RunActionString(value, "StoreX\\Cache", text6, "StoreX");
		RunAction3(value, "StoreX", "*", text6, "StoreX\\Downloads");
		RunAction2(value, "Logs\\MsiMode.log", text7, "MSI\\MsiMode.log");
		RunAction3(value, string.Empty, "*.bat", text8, string.Empty);
		RunAction3(value, string.Empty, "*.pow", text8, string.Empty);
		RunAction3(value, string.Empty, "*.nvx", text8, string.Empty);
		RunAction2(value, "edge.json", text8, "edge.json");
		if (!string.IsNullOrWhiteSpace(text))
		{
			ApplyAction(delegate
			{
				EnsureDirectory(Path.Combine(text, "ShellExtension"), Path.Combine(text2, "ShellExtension"));
			}, Path.Combine(text, "ShellExtension"));
			ApplyAction(delegate
			{
				DeletePath(text);
			}, text);
		}
		RunAction5(value, new string[11]
		{
			"Data", "BackUp", "BIOS", "ContextMenuEditor", "ContextMenu", "GamesLogo", "pnp", "ProcessX", "Updater", "Dlls",
			"StoreX"
		});
	}

	private static void RunActionString(string value, string text, string text2, string text3)
	{
		string text4 = Path.Combine(value, text);
		string text5 = Path.Combine(text2, text3);
		ApplyAction(delegate
		{
			EnsureDirectory(text4, text5);
		}, text4);
	}

	private static void RunAction2(string value, string text, string text2, string text3)
	{
		string text4 = Path.Combine(value, text);
		string text5 = Path.Combine(text2, text3);
		ApplyAction(delegate
		{
			CopyFile(text4, text5);
		}, text4);
	}

	private static void RunAction3(string value, string text, string text2, string text3, string text4)
	{
		string text5 = Path.Combine(value, text);
		string text6 = Path.Combine(text3, text4);
		ApplyAction(delegate
		{
			RunAction4(text5, text2, text6);
		}, text5);
	}

	private static void EnsureDirectory(string value, string text)
	{
		if (Directory.Exists(value))
		{
			Directory.CreateDirectory(text);
			string[] directories = Directory.GetDirectories(value);
			foreach (string text2 in directories)
			{
				EnsureDirectory(text2, Path.Combine(text, Path.GetFileName(text2)));
			}
			directories = Directory.GetFiles(value);
			foreach (string text3 in directories)
			{
				CopyFile(text3, Path.Combine(text, Path.GetFileName(text3)));
			}
			DeletePath(value);
		}
	}

	private static void RunAction4(string value, string text, string text2)
	{
		if (Directory.Exists(value))
		{
			string[] files = Directory.GetFiles(value, text, SearchOption.TopDirectoryOnly);
			foreach (string text3 in files)
			{
				CopyFile(text3, Path.Combine(text2, Path.GetFileName(text3)));
			}
			DeletePath(value);
		}
	}

	private static void CopyFile(string value, string text)
	{
		if (File.Exists(value) && !File.Exists(text))
		{
			string directoryName = Path.GetDirectoryName(text);
			if (!string.IsNullOrWhiteSpace(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.Move(value, text);
		}
	}

	private static void DeletePath(string value)
	{
		if (Directory.Exists(value) && Directory.GetFileSystemEntries(value).Length == 0)
		{
			Directory.Delete(value, recursive: false);
		}
	}

	private static void RunAction5(string value, string[] values)
	{
		foreach (string path in values)
		{
			string text = Path.Combine(value, path);
			ApplyAction(delegate
			{
				DeletePath(text);
			}, text);
		}
	}

	private static void ApplyAction(Action callback, string text)
	{
		try
		{
			callback();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StorageMigration] Failed to migrate '" + text + "'.", exception);
		}
	}
}
