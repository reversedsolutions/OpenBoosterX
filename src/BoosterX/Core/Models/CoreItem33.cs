using System;
using System.IO;

namespace BoosterX.Core;

public sealed class CoreItem33
{
	public static string GetText()
	{
		string text;
		do
		{
			text = GetText2();
		}
		while (File.Exists(text));
		return text;
	}

	private static string GetText2()
	{
		return Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString().Replace("-", string.Empty));
	}
}
