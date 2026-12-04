using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BoosterX.Internal.DiscordRPC;

public static class DiscordIpcClient
{
	private static readonly string[] _entries = new string[3] { "app/com.discordapp.Discord/", "snap.discord/", ".flatpak/dev.vencord.Vesktop/xdg-run" };

	public static IEnumerable<string> ResolveString(int value)
	{
		Validate();
		if (Validate())
		{
			return Enumerable.Range(value, 10).SelectMany(ResolveString2);
		}
		return Enumerable.Range(value, 10).SelectMany(ResolveStringInt32);
	}

	private static IEnumerable<string> ResolveStringInt32(int value)
	{
		yield return string.Format("{0}{1}", "discord-ipc-", value);
	}

	private static IEnumerable<string> ResolveString2(int value)
	{
		foreach (string item in GetString())
		{
			yield return Path.Combine(item, string.Format("{0}{1}", "discord-ipc-", value));
			string[] entries = _entries;
			foreach (string path in entries)
			{
				yield return Path.Combine(item, path, string.Format("{0}{1}", "discord-ipc-", value));
			}
		}
	}

	private static IEnumerable<string> GetString()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");
		if (environmentVariable != null)
		{
			yield return environmentVariable;
		}
		environmentVariable = Environment.GetEnvironmentVariable("TMPDIR");
		if (environmentVariable != null)
		{
			yield return environmentVariable;
		}
		environmentVariable = Environment.GetEnvironmentVariable("TMP");
		if (environmentVariable != null)
		{
			yield return environmentVariable;
		}
		environmentVariable = Environment.GetEnvironmentVariable("TEMP");
		if (environmentVariable != null)
		{
			yield return environmentVariable;
		}
		yield return "/temp";
	}

	private static bool Validate()
	{
		if (Environment.OSVersion.Platform == PlatformID.Unix)
		{
			return true;
		}
		return false;
	}
}
