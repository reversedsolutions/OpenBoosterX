namespace BoosterX.Core;

internal sealed class CoreItem44
{
	public static void RunAction(string value)
	{
		ProcessUtilsHelper.LaunchProcess3("dism /online /disable-feature /featurename:" + value + " /NoRestart");
	}

	public static void RunActionString(string value)
	{
		ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:" + value + " /NoRestart");
	}

	public static void RunAction2(string value)
	{
		ProcessUtilsHelper.LaunchProcess3("dism /online /Remove-Package /PackageName:" + value + " /NoRestart");
	}
}
