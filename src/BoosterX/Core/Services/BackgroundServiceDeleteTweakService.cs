namespace BoosterX.Core;

internal sealed class BackgroundServiceDeleteTweakService : NameModel16
{
	protected override void DeletePath(object value)
	{
		if (value is string text && IsAlphanumeric(text))
		{
			BackgroundProcessSafetyHelper.RunAction(text);
			RunAction2(LocalizationService.GetString("Deleting") + " " + text, (ProcessOption)0);
			ProcessUtilsHelper.LaunchProcess3("sc stop \"" + text + "\" & sc delete \"" + text + "\"");
		}
		else
		{
			AppLogger.Warn("[BackgroundServiceDeleteTweak] Refusing to delete a service with an invalid name");
		}
	}

	private static bool IsAlphanumeric(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < value.Length)
			{
				char c = value[num];
				if (!char.IsLetterOrDigit(c) && c != ' ' && c != '_' && c != '-' && c != '.')
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}
}
