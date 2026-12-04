using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.MainPage.UserControls;

public sealed partial class TipsUc : UserControl
{
	private ChatSessionService _chatSessionService;




	private bool _isEnabled;

	public TipsUc()
	{
		InitializeComponent();
		LocalizationManager.GetInstance().Subscribe(ApplyCultureInfo);
		RunAction();
	}

	private void ApplyCultureInfo(CultureInfo formatProvider)
	{
		RunAction();
	}

	private async void RunAction()
	{
		int num = new Random().Next(1, 5);
		try
		{
			TipTextBlock.Text = LocalizationService.GetString($"Tip{num}");
		}
		catch
		{
			TipTextBlock.Text = "ERROR";
		}
		_chatSessionService = null;
		_chatSessionService = await ChatSessionServiceHelper.CreateChatSessionServiceAsync2();
	}

	private async void TipsButton_Click(object sender, RoutedEventArgs e)
	{
		TipTextBlock.Text = LocalizationService.GetString("GeneratingTip");
		TipsButton.IsEnabled = false;
		_chatSessionService.AddEntry(LocalizationService.GetString("ToolTipGPTBase"));
		_chatSessionService.RunActionString(LocalizationService.GetString("ToolTipGPTInput"), Array.Empty<ByteEntry>());
		_chatSessionService.RunAction3(LocalizationService.GetString("ToolTipGPTOutput"));
		_chatSessionService.RunActionString(LocalizationService.GetString("ToolTipGPTInput"), Array.Empty<ByteEntry>());
		if (ListHandler.List.Count == 0)
		{
			await Task.Run((Func<Task<List<string>>>)ListHandler.GetListAsync);
		}
		int index = new Random().Next(84);
		_chatSessionService.RunActionString(ListHandler.List[index], Array.Empty<ByteEntry>());
		StringBuilder builder = new StringBuilder();
		try
		{
			await _chatSessionService.ValidateAsync(delegate(string value8)
			{
				base.Dispatcher.Invoke(delegate
				{
					TipTextBlock.Text = builder.Append(value8).ToString();
				});
			}, default(CancellationToken));
		}
		catch
		{
			RunAction();
			return;
		}
		TipsButton.IsEnabled = true;
	}

}
