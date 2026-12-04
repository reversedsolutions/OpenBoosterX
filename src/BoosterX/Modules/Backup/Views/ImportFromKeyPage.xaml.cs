using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Backup.Views;

public sealed partial class ImportFromKeyPage : Page
{






	private bool _isEnabled;

	public ImportFromKeyPage()
	{
		InitializeComponent();
	}

	private void lll_GotFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text == LocalizationService.GetString("EnterKey"))
		{
			lll.Text = string.Empty;
		}
	}

	private void lll_LostFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text == string.Empty)
		{
			lll.Text = LocalizationService.GetString("EnterKey");
		}
		if (lll.Text == LocalizationService.GetString("EnterKey"))
		{
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				Duration = TimeSpan.FromSeconds(0.1),
				To = 0.0,
				AccelerationRatio = 0.5,
				DecelerationRatio = 0.5
			};
			Timeline.SetDesiredFrameRate(doubleAnimation, 60);
			KeyBlur.BeginAnimation(BlurEffect.RadiusProperty, doubleAnimation);
		}
	}

	private void lll_MouseEnter(object sender, MouseEventArgs e)
	{
		if (lll.Text != LocalizationService.GetString("EnterKey"))
		{
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				Duration = TimeSpan.FromSeconds(0.1),
				To = 0.0,
				AccelerationRatio = 0.5,
				DecelerationRatio = 0.5
			};
			Timeline.SetDesiredFrameRate(doubleAnimation, 60);
			KeyBlur.BeginAnimation(BlurEffect.RadiusProperty, doubleAnimation);
		}
	}

	private void lll_MouseLeave(object sender, MouseEventArgs e)
	{
		if (lll.Text != LocalizationService.GetString("EnterKey"))
		{
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				Duration = TimeSpan.FromSeconds(0.1),
				To = 10.0,
				AccelerationRatio = 0.5,
				DecelerationRatio = 0.5
			};
			Timeline.SetDesiredFrameRate(doubleAnimation, 60);
			KeyBlur.BeginAnimation(BlurEffect.RadiusProperty, doubleAnimation);
		}
	}

	private async void ActivateButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (lll.Text == BoosterX.Core.LicenseManager.LicenseKey)
			{
				return;
			}
			ActivateButton.IsEnabled = false;
			if (!(lll.Text == string.Empty) && !(lll.Text == LocalizationService.GetString("EnterKey")) && lll.Text.Length >= 25 && lll.Text.Contains("-"))
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("CheckingKey"), VisualUtils.mainColor3);
				if (!LicenseStateStore.IsProActive())
				{
					return;
				}
				SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("BackUpGetList", lll.Text);
				if (!successModel.Success)
				{
					VisualUtils.TextChange(StatusTextBlock, successModel.Message, VisualUtils.redColor);
					return;
				}
				List<KeyModel19> list = JsonConvert.DeserializeObject<List<KeyModel19>>(successModel.Message);
				Application.Current.Dispatcher.Invoke(ResetState);
				list.ForEach(UpdateUi);
				if (CloudItems.Items.Count == 0)
				{
					VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("ProfilesNotFound"), VisualUtils.redColor);
				}
				else if (CloudItems.Items.Count > 0)
				{
					VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("Found") + " " + CloudItems.Items.Count, VisualUtils.mainColor);
				}
				else
				{
					ActivateButton.IsEnabled = true;
				}
			}
			else
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("incorrectkey"), VisualUtils.redColor);
				await Task.Delay(1000);
				ActivateButton.IsEnabled = true;
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[ImportFromKeyPage] ActivateButton_Click failed during backup key activation", exception);
		}
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			(BoosterX.Core.NavigationService.GetInstance().GetList().FirstOrDefault((Page page8) => page8.GetType() == typeof(BackUpPage))?.DataContext as HistoryService2).RunAction2();
			BoosterX.Core.NavigationService.GetInstance().Navigate<BackUpPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		});
	}

	private void ResetState()
	{
		CloudItems.Items.Clear();
	}

	private void UpdateUi(KeyModel19 keyModel19)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			CloudItems.Items.Add(new DeleteVisibilityModel(keyModel19));
		});
	}
}
