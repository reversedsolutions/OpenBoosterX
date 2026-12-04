using System;
using System.Threading;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.GameModeX;

internal sealed class IsAddedModelHandler
{
	public delegate void EventCallback();

	private static EventCallback _eventCallback;

	public static void Subscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Combine(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public static void Unsubscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Remove(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public static void RunAction()
	{
		_eventCallback?.Invoke();
	}

	public static void ApplyIsAddedModel2(IsAddedModel2 isAddedModel2)
	{
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + isAddedModel2.Name + "\" /v \"ExeName\" /t REG_SZ /d \"" + isAddedModel2.ExeName + "\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + isAddedModel2.Name + "\" /v \"GamePath\" /t REG_SZ /d \"" + isAddedModel2.ExeDir + "\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + isAddedModel2.Name + "\" /v \"FoundIn\" /t REG_SZ /d \"" + isAddedModel2.FoundIn + "\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + isAddedModel2.Name + "\" /v \"Affinity\" /t REG_SZ /d \"\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + isAddedModel2.Name + "\" /v \"DisableDWM\" /t REG_SZ /d \"False\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + isAddedModel2.Name + "\" /v \"DisableExplorer\" /t REG_SZ /d \"False\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + isAddedModel2.Name + "\" /v \"UseGlobalProfile\" /t REG_SZ /d \"True\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + isAddedModel2.Name + "\" /v \"ThreadCompatibility\" /t REG_SZ /d \"False\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + isAddedModel2.Name + "\" /v \"LaunchDelay\" /t REG_SZ /d \"0\" /f");
	}

	public static void ApplyDisableCore0Model(DisableCore0Model disableCore0Model)
	{
		ProcessUtilsHelper.LaunchProcess3("Reg.exe delete \"HKCU\\SOFTWARE\\GameModeX\\Games\\" + disableCore0Model.Name + "\" /f");
	}

	public static void ApplyIsAddedModel(IsAddedModel isAddedModel)
	{
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Apps\\" + isAddedModel.Name + "\" /v \"ExeName\" /t REG_SZ /d \"" + isAddedModel.ExeName + "\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCU\\SOFTWARE\\GameModeX\\Apps\\" + isAddedModel.Name + "\" /v \"ExeDir\" /t REG_SZ /d \"" + isAddedModel.ExeDir + "\" /f");
	}

	public static void ApplyDeleteCommandModel(DeleteCommandModel deleteCommandModel)
	{
		ProcessUtilsHelper.LaunchProcess3("Reg.exe delete \"HKCU\\SOFTWARE\\GameModeX\\Apps\\" + deleteCommandModel.Name + "\" /f");
	}
}
