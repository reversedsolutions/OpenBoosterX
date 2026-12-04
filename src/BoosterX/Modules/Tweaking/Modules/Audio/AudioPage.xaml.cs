using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Tweaking.Modules.Audio;

public sealed partial class AudioPage : Page
{
	private readonly AudioService2 _audioService2 = new AudioService2();

	private bool _isEnabled;

	private readonly HashSet<TextBlock> __set = new HashSet<TextBlock>();




	private bool _isEnabled2;

	public AudioPage()
	{
		InitializeComponent();
		base.DataContext = _audioService2;
		base.Loaded += OnRoutedEvent;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			await _audioService2.UpdateAsync3();
		}
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		ApplyTextBlock((TextBlock)sender);
	}

	private static void ApplyTextBlock(TextBlock textBlock)
	{
		textBlock.Text = (textBlock.Tag as string) ?? string.Empty;
		if (textBlock.DataContext is FriendlyNameModel friendlyNameModel)
		{
			textBlock.Foreground = friendlyNameModel.StatusForeground;
		}
		else if (textBlock.DataContext is AudioService2 audioService)
		{
			textBlock.Foreground = audioService.HideUnavailableStatusColor;
		}
	}

	private async void OnTargetUpdated(object sender, DataTransferEventArgs e)
	{
		if (!(sender is TextBlock textBlock) || e.Property != FrameworkElement.TagProperty)
		{
			return;
		}
		if (!textBlock.IsLoaded)
		{
			ApplyTextBlock(textBlock);
		}
		else
		{
			if (!__set.Add(textBlock))
			{
				return;
			}
			try
			{
				while (textBlock.Text != ((textBlock.Tag as string) ?? string.Empty))
				{
					await VisualUtils.GoDark(textBlock);
					ApplyTextBlock(textBlock);
					await VisualUtils.GoVisible(textBlock);
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[Audio] Status text animation failed.", exception);
			}
			finally
			{
				__set.Remove(textBlock);
			}
		}
	}

}
