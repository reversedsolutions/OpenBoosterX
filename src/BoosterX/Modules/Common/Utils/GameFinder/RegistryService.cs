using BoosterX.Core;
using Microsoft.Win32;

namespace BoosterX.Modules.Common.Utils.GameFinder;

public sealed class RegistryService : IRegistry2
{
	private IDiscordRpcLogger _discordRpcLogger;

	public RegistryService(IDiscordRpcLogger discordRpcLogger)
	{
		_discordRpcLogger = discordRpcLogger;
	}

	public bool WriteFile(ExecutablePathRecord executablePathRecord)
	{
		string executablePath = executablePathRecord.ExecutablePath;
		if (executablePath == null)
		{
			_discordRpcLogger.RunAction4("Failed to register application because the location was null.");
			return false;
		}
		string value = "discord-" + executablePathRecord.GetText();
		string text = "Run game " + executablePathRecord.GetText() + " protocol";
		string text2 = executablePath;
		string text3 = executablePath;
		if (executablePathRecord.Validate())
		{
			string text4 = ReadRegistryValue();
			if (text4 != null)
			{
				text3 = $"\"{text4}\" steam://rungameid/{executablePathRecord.GetText2()}";
			}
		}
		WriteRegistryValue(value, text, text2, text3);
		return true;
	}

	bool IRegistry2.WriteFile(ExecutablePathRecord executablePathRecord)
	{

		return this.WriteFile(executablePathRecord);
	}

	private void WriteRegistryValue(string value, string text, string text2, string text3)
	{
		using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\Classes\\" + value))
		{
			registryKey.SetValue(string.Empty, "URL:" + text);
			registryKey.SetValue("URL Protocol", string.Empty);
			using (RegistryKey registryKey2 = registryKey.CreateSubKey("DefaultIcon"))
			{
				registryKey2.SetValue(string.Empty, text2);
			}
			using RegistryKey registryKey3 = registryKey.CreateSubKey("shell\\open\\command");
			registryKey3.SetValue(string.Empty, text3);
		}
		_discordRpcLogger.RunAction("Registered {0}, {1}, {2}", value, text, text3);
	}

	public string ReadRegistryValue()
	{
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Valve\\Steam");
		if (registryKey == null)
		{
			return null;
		}
		return registryKey.GetValue("SteamExe") as string;
	}
}
