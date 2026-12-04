using System;
using System.IO;
using BoosterX.Core;

namespace BoosterX.Modules.Common.Utils.GameFinder;

public sealed class DiscordProcessLocator : IRegistry2
{
	private IDiscordRpcLogger _discordRpcLogger;

	private static readonly string[] _entries = new string[3] { "discord", "discordptb", "discordcanary" };

	public DiscordProcessLocator(IDiscordRpcLogger discordRpcLogger)
	{
		_discordRpcLogger = discordRpcLogger;
	}

	public bool WriteFile(ExecutablePathRecord executablePathRecord)
	{
		string executablePath = executablePathRecord.ExecutablePath;
		if (string.IsNullOrEmpty(executablePath))
		{
			_discordRpcLogger.RunAction4("Failed to register because the application could not be located.");
			return false;
		}
		_discordRpcLogger.RunAction("Registering Steam Command");
		string text = executablePath;
		if (executablePathRecord.Validate())
		{
			text = "steam://rungameid/" + executablePathRecord.GetText2();
		}
		else
		{
			_discordRpcLogger.RunAction3("This library does not fully support MacOS URI Scheme Registration.");
		}
		string[] entries = _entries;
		foreach (string path in entries)
		{
			string text2 = Path.Combine(Environment.GetEnvironmentVariable("HOME"), "Library/Application Support/", path);
			if (Directory.Exists(text2))
			{
				_discordRpcLogger.RunAction("Discord client folder exists: {0}", text2);
				WriteFileString(text2, executablePathRecord.GetText(), text);
			}
			else
			{
				_discordRpcLogger.RunAction("Discord client folder does not exist: {0}", text2);
			}
		}
		return true;
	}

	bool IRegistry2.WriteFile(ExecutablePathRecord executablePathRecord)
	{

		return this.WriteFile(executablePathRecord);
	}

	private void WriteFileString(string value, string text, string text2)
	{
		string path = Path.Combine(value, "games", text + ".json");
		if (!Directory.Exists(Path.GetDirectoryName(path)))
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
		}
		File.WriteAllText(path, "{ \"command\": \"" + text2 + "\" }");
	}
}
