using System;
using System.Diagnostics;
using System.IO;

namespace BoosterX.Core;

public sealed class ProcessService4 : IRegistry2
{
	private IDiscordRpcLogger _discordRpcLogger;

	public ProcessService4(IDiscordRpcLogger discordRpcLogger)
	{
		_discordRpcLogger = discordRpcLogger;
	}

	public bool WriteFile(ExecutablePathRecord executablePathRecord)
	{
		string environmentVariable = Environment.GetEnvironmentVariable("HOME");
		if (string.IsNullOrEmpty(environmentVariable))
		{
			_discordRpcLogger.RunAction4("Failed to register because the HOME variable was not set.");
			return false;
		}
		string executablePath = executablePathRecord.ExecutablePath;
		if (string.IsNullOrEmpty(executablePath))
		{
			_discordRpcLogger.RunAction4("Failed to register because the application was not located.");
			return false;
		}
		string text = null;
		text = ((!executablePathRecord.Validate()) ? executablePath : ("xdg-open steam://rungameid/" + executablePathRecord.GetText2()));
		string text2 = $"[Desktop Entry]\r\nName=Game {executablePathRecord.GetText()}\r\nExec={text} %u\r\nType=Application\r\nNoDisplay=true\r\nCategories=Discord;Games;\r\nMimeType=x-scheme-handler/discord-{executablePathRecord.GetText()}";
		string text3 = "/discord-" + executablePathRecord.GetText() + ".desktop";
		string text4 = environmentVariable + "/.local/share/applications";
		if (!Directory.CreateDirectory(text4).Exists)
		{
			_discordRpcLogger.RunAction4("Failed to register because {0} does not exist", text4);
			return false;
		}
		File.WriteAllText(text4 + text3, text2);
		if (!LaunchProcess(executablePathRecord.GetText()))
		{
			_discordRpcLogger.RunAction4("Failed to register because the Mime failed.");
			return false;
		}
		_discordRpcLogger.RunAction("Registered {0}, {1}, {2}", text4 + text3, text2, text);
		return true;
	}

	bool IRegistry2.WriteFile(ExecutablePathRecord executablePathRecord)
	{

		return this.WriteFile(executablePathRecord);
	}

	private bool LaunchProcess(string value)
	{
		string arguments = string.Format("default discord-{0}.desktop x-scheme-handler/discord-{0}", value);
		Process process = Process.Start("xdg-mime", arguments);
		process.WaitForExit();
		return process.ExitCode >= 0;
	}
}
