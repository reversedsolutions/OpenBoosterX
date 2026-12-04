using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Modules.Common.Utils.Windows.Shell;

namespace BoosterX.Core;

internal sealed class PowerSchemeScriptTitleService : ContextMenuSelectionWindow
{
	internal PowerSchemeScriptTitleService()
		: base(LocalizationService.GetString("PowerSchemeScriptTitle"), LocalizationService.GetString("PowerSchemeScriptPrompt"), LocalizationService.GetString("PowerSchemeScriptApply"), LocalizationService.GetString("PowerSchemeScriptCancel"))
	{
		base.Loaded += OnRoutedEvent;
		Subscribe(ApplyCoreController9);
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		base.Loaded -= OnRoutedEvent;
		try
		{
			IReadOnlyList<CoreController9> readOnlyList = await Task.Run((Func<IReadOnlyList<CoreController9>>)SystemManagerHelper4.GetCoreController9);
			if (base.IsLoaded)
			{
				if (readOnlyList.Count == 0)
				{
					ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("PowerSchemeScriptNoSchemes"), base.Title);
					Close();
				}
				else
				{
					ResetState(readOnlyList, LocalizationService.GetString("PowerSchemeScriptActiveSuffix"));
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("Failed to enumerate power schemes.", exception);
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("PowerSchemeScriptEnumerationError"), base.Title);
			Close();
		}
	}

	private void ApplyCoreController9(CoreController9 coreController9)
	{
		if (coreController9.GetFlag())
		{
			Close();
			return;
		}
		RunActionBoolean(enabled: true);
		try
		{
			SystemManagerHelper4.ApplyGuid(Guid.Parse(coreController9.GetText()));
			Close();
		}
		catch (Exception exception)
		{
			AppLogger.Error("Failed to activate power scheme " + coreController9.GetText() + ".", exception);
			ContextMenuSelectionWindow.RunAction(LocalizationService.GetString("PowerSchemeScriptApplyError"), base.Title);
			RunActionBoolean(enabled: false);
		}
	}
}
