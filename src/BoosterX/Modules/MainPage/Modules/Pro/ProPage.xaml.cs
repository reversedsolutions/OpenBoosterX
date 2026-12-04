using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.MainPage.Modules.Pro.Modules;
using BoosterX.Modules.Proadvantages;

namespace BoosterX.Modules.MainPage.Modules.Pro;

public sealed partial class ProPage : Page
{

	private bool _isEnabled;

	public ProPage()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		BoosterX.Core.LicenseManager.LicenseChecked += ApplySuccessModel;
		BoosterX.Core.LicenseManager.LicenseCheckStarted += RunAction2;
		RunAction();
	}

	private void RunAction()
	{
		UpdateAsync().ApplyTask(flag: false);
	}

	private async Task UpdateAsync()
	{
		Border activateProBorder = ActivateProBorder;
		activateProBorder.Background = await ChartRendererService.ResolveImageBrushAsync(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/ActivatePage\\ProBorderBack.webp"), 0);
		activateProBorder = ActivateProBorder;
		activateProBorder.BorderBrush = await ChartRendererService.ResolveImageBrushAsync(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/ActivatePage\\ProBorderStroke.webp"), 0);
		activateProBorder = GetFreeOutline1;
		activateProBorder.BorderBrush = await ChartRendererService.ResolveImageBrushAsync(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/ActivatePage\\GetFreeOutline.webp"), 0);
		activateProBorder = GetFreeOutline2;
		activateProBorder.BorderBrush = await ChartRendererService.ResolveImageBrushAsync(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/ActivatePage\\GetFreeOutline.webp"), 0);
		activateProBorder = GetFreeOutline3;
		activateProBorder.BorderBrush = await ChartRendererService.ResolveImageBrushAsync(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Images/ActivatePage\\GetFreeOutline.webp"), 0);
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (!BoosterX.Core.LicenseManager.IsEnabled)
		{
			RunAction2();
		}
		else
		{
			ApplySuccessModel(new SuccessModel(enabled: true, string.Empty, string.Empty));
		}
	}

	private void RunAction2()
	{
		UpdateUiAsync().ApplyTask(flag: false);
	}

	private async Task UpdateUiAsync()
	{
		await base.Dispatcher.InvokeAsync(UpdateStatusText2);
	}

	private void ApplySuccessModel(SuccessModel successModel)
	{
		UpdateUiAsyncSuccessModel(successModel).ApplyTask(flag: false);
	}

	private async Task UpdateUiAsyncSuccessModel(SuccessModel successModel)
	{
		await base.Dispatcher.InvokeAsync(delegate
		{
			if (!successModel.Success)
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString(successModel.Message), VisualUtils.redColor);
			}
			else if (BoosterX.Core.LicenseManager.LicenseKey != string.Empty && LicenseStateStore.IsProActive())
			{
				KeyBlur.Radius = 10.0;
				if (lll.Text != BoosterX.Core.LicenseManager.LicenseKey)
				{
					lll.Text = BoosterX.Core.LicenseManager.LicenseKey;
				}
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("activated"), VisualUtils.mainColor);
				if (!BoosterX.Core.LicenseManager.DiscordNick.IsNullOrEmptyOrLiteralNull())
				{
					DiscordNickBox.Text = BoosterX.Core.LicenseManager.DiscordNick;
					VisualUtils.TextChange(GetRoleStatusTB, LocalizationService.GetString("rolegotbyuser"), VisualUtils.mainColor3);
				}
			}
			else
			{
				VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("notactivated"), VisualUtils.mainColor3);
			}
		});
	}

	private async void ActivateButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			lll.Text = lll.Text.Replace(" ", string.Empty);
			if (lll.Text == BoosterX.Core.LicenseManager.LicenseKey && LicenseStateStore.IsProActive())
			{
				return;
			}
			ActivateButton.IsEnabled = false;
			if (!(lll.Text == LocalizationService.GetString("EnterProKeyOrEmail")) && lll.Text.Length >= 2 && !lll.Text.IsNullOrEmptyOrLiteralNull())
			{
				if (!lll.Text.Contains("@") && !lll.Text.IsValidLicenseKeyFormat())
				{
					VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("incorrectkey"), VisualUtils.redColor);
					await Task.Delay(1000);
					ActivateButton.IsEnabled = true;
				}
				else
				{
					await BoosterX.Core.LicenseManager.ValidateKeyAsync(lll.Text.Replace(" ", string.Empty));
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
			AppLogger.Error("[PROPage] ActivateButton_Click failed during PRO license activation attempt", exception);
		}
	}

	public void LaunchProcess(string value)
	{
		Process.Start(value);
	}

	private void buybtn_Click(object sender, RoutedEventArgs e)
	{
		LaunchProcess("https://boosterx.org/pro/");
	}

	private void lll_GotFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text == LocalizationService.GetString("EnterProKeyOrEmail"))
		{
			lll.Text = string.Empty;
		}
	}

	private void lll_LostFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text == string.Empty)
		{
			lll.Text = LocalizationService.GetString("EnterProKeyOrEmail");
		}
		if (lll.Text == LocalizationService.GetString("EnterProKeyOrEmail"))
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

	private void DiscordNickBox_GotFocus(object sender, RoutedEventArgs e)
	{
		if (DiscordNickBox.Text == LocalizationService.GetString("EnterNickname"))
		{
			DiscordNickBox.Text = string.Empty;
		}
	}

	private void DiscordNickBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (DiscordNickBox.Text == string.Empty)
		{
			DiscordNickBox.Text = LocalizationService.GetString("EnterNickname");
		}
	}

	private async void GetRoleButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			GetRoleButton.IsEnabled = false;
			if (!LicenseStateStore.IsProActive())
			{
				VisualUtils.TextChange(GetRoleStatusTB, LocalizationService.GetString("prorequired"), VisualUtils.redColor);
				GetRoleButton.IsEnabled = true;
			}
			else if (!(DiscordNickBox.Text == string.Empty) && !(DiscordNickBox.Text == LocalizationService.GetString("EnterNickname")))
			{
				VisualUtils.TextChange(GetRoleStatusTB, LocalizationService.GetString("SendingRequest"), VisualUtils.mainColor3);
				var target = new
				{
					DiscordUserName = DiscordNickBox.Text,
					Key = BoosterX.Core.LicenseManager.LicenseKey
				};
				SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("DiscordRole", target);
				if (successModel.Success)
				{
					VisualUtils.TextChange(GetRoleStatusTB, LocalizationService.GetString("storexins7"), VisualUtils.mainColor);
				}
				else
				{
					VisualUtils.TextChange(GetRoleStatusTB, LocalizationService.GetString(successModel.Message), VisualUtils.redColor);
				}
				GetRoleButton.IsEnabled = true;
			}
			else
			{
				VisualUtils.TextChange(GetRoleStatusTB, LocalizationService.GetString("cantbeempty"), VisualUtils.redColor);
				GetRoleButton.IsEnabled = true;
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[PROPage] GetRoleButton_Click failed during Discord PRO role assignment request", exception);
		}
	}

	private void DiscordNickBox_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			GetRoleButton_Click(sender, e);
		}
	}

	private void JoinDiscordButton_Click(object sender, RoutedEventArgs e)
	{
		LaunchProcess("https://discord.gg/boosterx");
	}

	private void GivawayChannelButton_Click(object sender, RoutedEventArgs e)
	{
		LaunchProcess("https://discord.com/channels/1295694283822862348/1295694286494498819");
	}

	private void CoinXInfoButton_Click(object sender, RoutedEventArgs e)
	{
		LaunchProcess("https://discord.gg/boosterx");
	}

	private void UpdateStatusText(string value, SolidColorBrush brush)
	{
		VisualUtils.TextChange(GetTrialStatusTB, LocalizationService.GetString(value), brush);
		DiscordNickBox.IsEnabled = true;
	}

	private void lll_MouseEnter(object sender, MouseEventArgs e)
	{
		if (lll.Text != LocalizationService.GetString("EnterProKeyOrEmail"))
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
		if (lll.Text != LocalizationService.GetString("EnterProKeyOrEmail"))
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

	private void HelpButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<SupportPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void lll_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			ActivateButton_Click(null, null);
		}
	}

	private void AboutProButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<ProadvantagesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void UpdateStatusText2()
	{
		VisualUtils.TextChange(StatusTextBlock, LocalizationService.GetString("Checkingtext"), VisualUtils.mainColor3);
	}
}
