using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.MainPage.Modules.Pro.Modules;

public sealed partial class SupportPage : Page
{
	private bool _isEnabled;























	private bool _isEnabled2;

	public SupportPage()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		_isEnabled = false;
		UnhwidGrid.Visibility = Visibility.Collapsed;
		ResendGrid.Visibility = Visibility.Collapsed;
		RemoveKeyGrid.Visibility = Visibility.Collapsed;
		UnhwidGrid.Opacity = 0.0;
		ResendGrid.Opacity = 0.0;
		RemoveKeyGrid.Opacity = 0.0;
		VisualUtils.GoVisibleVisNoWait(ProblemsGrid, 100);
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		_isEnabled = false;
		BoosterX.Core.NavigationService.GetInstance().Navigate<ProPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private async void OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			_isEnabled = false;
			await VisualUtils.GoDarkCollapsed(ResendGrid);
			await VisualUtils.GoDarkCollapsed(UnhwidGrid);
			await VisualUtils.GoDarkCollapsed(RemoveKeyGrid);
			VisualUtils.GoVisibleVisNoWait(ProblemsGrid, 100);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SupportPage] BackButton2_Click event handler failed during problems grid navigation", exception);
		}
	}

	private async void UnwhidButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDarkCollapsed(ProblemsGrid);
			VisualUtils.GoVisibleVisNoWait(UnhwidGrid, 100);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SupportPage] UnwhidButton_Click event handler failed during unhwid grid navigation", exception);
		}
	}

	private async void ResendOTGridBtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDarkCollapsed(ProblemsGrid);
			VisualUtils.GoVisibleVisNoWait(ResendGrid, 100);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SupportPage] ResendOTGridBtn_Click failed during resend grid navigation", exception);
		}
	}

	private async void RemoveKeyButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDarkCollapsed(ProblemsGrid);
			VisualUtils.GoVisibleVisNoWait(RemoveKeyGrid, 100);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SupportPage] RemoveKeyButton_Click failed during remove key grid navigation", exception);
		}
	}

	private async void CheckUnhwidBtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDarkCollapsed(SelfUnhwidBtn);
			await VisualUtils.GoDarkCollapsed(StatusGrid);
			VisualUtils.GoDarkNoWait(StatusTextBlock);
			StatusTextBlock.Text = string.Empty;
			UnhwidAvailability.Text = string.Empty;
			UnhwidNuance.Text = string.Empty;
			if (MailTextBox.Text.IsNullOrEmptyOrLiteralNull())
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("EnterEmailRequired"), VisualUtils.redColor);
				return;
			}
			if (KeyTextBox.Text.IsNullOrEmptyOrLiteralNull())
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("EnterKeyRequired"), VisualUtils.redColor);
				return;
			}
			if (!MailTextBox.Text.IsValidEmail())
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("WrongEmail"), VisualUtils.redColor);
				return;
			}
			CheckUnhwidBtn.IsEnabled = false;
			VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("CheckingHwidStatus"), VisualUtils.mainColor3);
			var target = new
			{
				Email = MailTextBox.Text,
				Key = KeyTextBox.Text
			};
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("UnhwidCheck", target);
			if (!successModel.Success)
			{
				CheckUnhwidBtn.IsEnabled = true;
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString(successModel.Message), VisualUtils.redColor);
				return;
			}
			VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("MessageReceived"), VisualUtils.mainColor3);
			KeyExpiryModel keyExpiryModel = JsonConvert.DeserializeObject<KeyExpiryModel>(successModel.Message);
			if (keyExpiryModel.KeyExpiry < TimeSpan.FromDays(200.0))
			{
				CheckUnhwidBtn.IsEnabled = true;
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("unknownerror"), VisualUtils.redColor);
				return;
			}
			VisualUtils.TextChange(StatusTextBlock, string.Empty);
			UnhwidAvailability.Text = (keyExpiryModel.IsAvailable ? LocalizationService.GetString("UnhwidAvailable") : LocalizationService.GetString("UnhwidUnAvailable"));
			UnhwidAvailability.Foreground = (keyExpiryModel.IsAvailable ? VisualUtils.mainColor : VisualUtils.redColor);
			if (keyExpiryModel.IsAvailable)
			{
				if (keyExpiryModel.KeyExpiry < TimeSpan.FromDays(400.0))
				{
					UnhwidNuance.Text = LocalizationService.GetString("UnhwidWillNotBeAvailableAnymore");
				}
				if (keyExpiryModel.KeyExpiry > TimeSpan.FromDays(1000.0))
				{
					UnhwidNuance.Text = LocalizationService.GetString("UnhwidWillBeAvailableIn") + 182 + " " + LocalizationService.GetString("days");
				}
				VisualUtils.GoVisibleVisNoWait(SelfUnhwidBtn);
			}
			else
			{
				UnhwidNuance.Text = LocalizationService.GetString("NextUnhidWillBeAvailableIn") + keyExpiryModel.NextUnhwidDaysCount + " " + LocalizationService.GetString("days");
			}
			VisualUtils.GoVisibleVisNoWait(SelfUnhwidBtn, 100);
			VisualUtils.GoVisibleVisNoWait(StatusGrid, 100);
			CheckUnhwidBtn.IsEnabled = true;
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SupportPage] CheckUnhwidBtn_Click failed during unhwid availability check", exception);
		}
	}

	private async void SelfUnhwidBtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await VisualUtils.GoDarkCollapsed(SelfUnhwidBtn);
			await VisualUtils.GoDarkCollapsed(StatusGrid);
			VisualUtils.GoDarkNoWait(StatusTextBlock);
			StatusTextBlock.Text = string.Empty;
			UnhwidAvailability.Text = string.Empty;
			UnhwidNuance.Text = string.Empty;
			if (MailTextBox.Text.IsNullOrEmptyOrLiteralNull())
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("EnterEmailRequired"), VisualUtils.redColor);
				return;
			}
			if (KeyTextBox.Text.IsNullOrEmptyOrLiteralNull())
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("EnterKeyRequired"), VisualUtils.redColor);
				return;
			}
			if (!MailTextBox.Text.IsValidEmail())
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("WrongEmail"), VisualUtils.redColor);
				return;
			}
			SelfUnhwidBtn.IsEnabled = false;
			VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("Unhwidding"), VisualUtils.mainColor3);
			var target = new
			{
				Email = MailTextBox.Text,
				Key = KeyTextBox.Text
			};
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("SelfUnhwid", target);
			if (!successModel.Success)
			{
				SelfUnhwidBtn.IsEnabled = true;
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString(successModel.Message), VisualUtils.redColor);
				return;
			}
			ProcessUtilsHelper.LaunchProcess3("reg delete \"HKCU\\Software\\BoosterX\" /v \"Key\" /f");
			LicenseStateStore.SetProActive(enabled: false);
			VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("SuccessfulUnhwid"), VisualUtils.mainColor);
			SelfUnhwidBtn.IsEnabled = true;
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SupportPage] SelfUnhwidBtn_Click event handler failed during self unhwid operation", exception);
		}
	}

	private async void ResendDetailsButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			VisualUtils.GoDarkNoWait(StatusTextBlock2);
			StatusTextBlock2.Text = string.Empty;
			if (MailTextBox2.Text.IsNullOrEmptyOrLiteralNull())
			{
				VisualUtils.TextChange(StatusTextBlock2, LocalizationService.GetString("EnterEmailRequired"), VisualUtils.redColor);
				return;
			}
			ResendDetailsButton.IsEnabled = false;
			VisualUtils.TextChange(StatusTextBlock2, LocalizationService.GetString("SendingRequest"), VisualUtils.mainColor3);
			_isEnabled = true;
			RunAction();
			var target = new
			{
				Email = MailTextBox2.Text,
				Lang = LocalizationService.GetString("CurrentLocalization")
			};
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("ResendOD", target);
			_isEnabled = false;
			if (!successModel.Success)
			{
				ResendDetailsButton.IsEnabled = true;
				VisualUtils.TextChange(StatusTextBlock2, LocalizationService.GetString(successModel.Message), VisualUtils.redColor);
			}
			else
			{
				VisualUtils.TextChange(StatusTextBlock2, LocalizationService.GetString("SuccessfullyResendOrders"), VisualUtils.mainColor);
				ResendDetailsButton.IsEnabled = true;
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("Error in ResendDetailsButton_Click", exception);
		}
	}

	private void RunAction()
	{
		UpdateStatusTextAsync().ApplyTask(flag: false);
	}

	private async Task UpdateStatusTextAsync()
	{
		while (_isEnabled)
		{
			await Task.Delay(TimeSpan.FromSeconds(10.0));
			if (_isEnabled)
			{
				VisualUtils.TextChange(StatusTextBlock2, LocalizationService.GetString("ResendKeys1"), VisualUtils.mainColor3);
				await Task.Delay(TimeSpan.FromSeconds(10.0));
				if (_isEnabled)
				{
					VisualUtils.TextChange(StatusTextBlock2, LocalizationService.GetString("ResendKeys2"), VisualUtils.mainColor3);
					await Task.Delay(TimeSpan.FromSeconds(10.0));
					if (_isEnabled)
					{
						VisualUtils.TextChange(StatusTextBlock2, LocalizationService.GetString("ResendKeys3"), VisualUtils.mainColor3);
						await Task.Delay(TimeSpan.FromSeconds(10.0));
						if (_isEnabled)
						{
							VisualUtils.TextChange(StatusTextBlock2, LocalizationService.GetString("SendingRequest"), VisualUtils.mainColor3);
							continue;
						}
						break;
					}
					break;
				}
				break;
			}
			break;
		}
	}

	private void SupportTB_PreviewMouseUp(object sender, MouseButtonEventArgs e)
	{
		SupportTB.SelectAll();
	}

	private void RemoveKeyButton2_Click(object sender, RoutedEventArgs e)
	{
		ProcessUtilsHelper.LaunchProcess3("reg delete \"HKCU\\Software\\BoosterX\" /v \"Key\" /f");
		LicenseStateStore.SetProActive(enabled: false);
		VisualUtils.TextChange(StatusTextBlock3, LocalizationService.GetString("SuccessRemovedKey"), VisualUtils.mainColor);
	}

}
