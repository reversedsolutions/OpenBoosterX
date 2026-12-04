using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Modules.Common.Utils.Windows.Shell;

namespace BoosterX.Core;

internal sealed class DualBootScriptTitleService : ContextMenuSelectionWindow
{
	internal DualBootScriptTitleService()
		: base(LocalizationService.GetString("DualBootScriptTitle"), LocalizationService.GetString("DualBootScriptPrompt"), LocalizationService.GetString("DualBootScriptRestart"), LocalizationService.GetString("DualBootScriptCancel"))
	{
		base.Loaded += OnRoutedEvent;
		Subscribe(ApplyCoreController9);
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		base.Loaded -= OnRoutedEvent;
		try
		{
			IReadOnlyList<CoreController9> readOnlyList = await Task.Run((Func<IReadOnlyList<CoreController9>>)BcdeditHelper.GetCoreController9);
			if (base.IsLoaded)
			{
				if (readOnlyList.Count == 0)
				{
					ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("DualBootScriptNoAlternatives"), base.Title);
					Close();
				}
				else
				{
					ResetState(readOnlyList, null);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("Failed to enumerate Windows boot entries.", exception);
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("DualBootScriptEnumerationError"), base.Title);
			Close();
		}
	}

	private void ApplyCoreController9(CoreController9 coreController9)
	{
		RunActionBoolean(enabled: true);
		try
		{
			BcdeditHelper.RunAction(coreController9.GetText());
		}
		catch (BoosterXException16 boosterXException)
		{
			AppLogger.Error("Failed to restart after changing the boot sequence.", boosterXException);
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString(boosterXException.GetFlag() ? "DualBootScriptRollbackError" : "DualBootScriptRestartError"), base.Title);
			RunActionBoolean(enabled: false);
		}
		catch (BoosterXException4 exception)
		{
			AppLogger.WarnString("The selected Windows boot entry is no longer available.", exception);
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("DualBootScriptInvalidSelection"), base.Title);
			RunActionBoolean(enabled: false);
		}
		catch (Exception exception2)
		{
			AppLogger.Error("Failed to set one-time boot entry " + coreController9.GetText() + ".", exception2);
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("DualBootScriptApplyError"), base.Title);
			RunActionBoolean(enabled: false);
		}
	}
}
