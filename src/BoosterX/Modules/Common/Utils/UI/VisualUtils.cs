using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BoosterX.Core;
using BoosterX.Modules.Common.UserControls.CustomProgressBar;
using BoosterX.Modules.MainPage;
using Microsoft.Expression.Shapes;
using OxyPlot;

namespace BoosterX.Modules.Common.Utils.UI;

public class VisualUtils
{
	public static readonly Color mainColorAsColor = (Color)ColorConverter.ConvertFromString("#2E5CFF");

	public static readonly Color mainColor2AsColor = (Color)ColorConverter.ConvertFromString("#508BFF");

	public static readonly Color mainColor3AsColor = (Color)ColorConverter.ConvertFromString("#93B7FF");

	public static readonly Color mainDarkColorAsColor = (Color)ColorConverter.ConvertFromString("#05070F");

	public static readonly Color grayColorAsColor = (Color)ColorConverter.ConvertFromString("#6A6A6A");

	public static readonly Color redColorAsColor = (Color)ColorConverter.ConvertFromString("#D93B3B");

	public static readonly Color greenColorAsColor = (Color)ColorConverter.ConvertFromString("#31FF83");

	public static readonly Color greenColor2AsColor = (Color)ColorConverter.ConvertFromString("#3DDB60");

	public static readonly Color greenColor3AsColor = (Color)ColorConverter.ConvertFromString("#15DB96");

	public static readonly Color orangeColorAsColor = (Color)ColorConverter.ConvertFromString("#F25E09");

	public static readonly Color grayTextColorAsColor = (Color)ColorConverter.ConvertFromString("#A9A9A9");

	public static readonly Color grayColor2AsColor = (Color)ColorConverter.ConvertFromString("#808080");

	public static readonly Color yellowColorAsColor = (Color)ColorConverter.ConvertFromString("#FFC93F");

	public static readonly Color darkComboColorAsColor = (Color)ColorConverter.ConvertFromString("#20263B");

	public static readonly Color darkComboColor2AsColor = (Color)ColorConverter.ConvertFromString("#222E57");

	public static readonly Color whiteColorAsColor = (Color)ColorConverter.ConvertFromString("#FFFFFF");

	public static readonly Color viloeColorAsColor = (Color)ColorConverter.ConvertFromString("#7D2EFF");

	public static readonly Color darkestGrayColorAsColor = (Color)ColorConverter.ConvertFromString("#1E1E1E");

	public static readonly Color purpleColorAsColor = (Color)ColorConverter.ConvertFromString("#3A36E0");

	public static readonly Color lilWhiteColorAsColor = (Color)ColorConverter.ConvertFromString("#DDDDDD");

	public static readonly Color darkFor100ColorAsColor = (Color)ColorConverter.ConvertFromString("#0D101F");

	public static readonly Color inactiveColorAsColor = (Color)ColorConverter.ConvertFromString("#607296");

	public static readonly Color inactiveColor2AsColor = (Color)ColorConverter.ConvertFromString("#2C3750");

	public static readonly Color inactiveColorOFAsColor = (Color)ColorConverter.ConvertFromString("#4D608D");

	public static readonly Color textBoxColorAsColor = (Color)ColorConverter.ConvertFromString("#14192B");

	public static readonly SolidColorBrush inactiveColor2 = new SolidColorBrush(inactiveColor2AsColor);

	public static readonly SolidColorBrush mainColor = new SolidColorBrush(mainColorAsColor);

	public static readonly SolidColorBrush mainColor2 = new SolidColorBrush(mainColor2AsColor);

	public static readonly SolidColorBrush mainColor3 = new SolidColorBrush(mainColor3AsColor);

	public static readonly SolidColorBrush mainDarkColor = new SolidColorBrush(mainDarkColorAsColor);

	public static readonly SolidColorBrush grayColor = new SolidColorBrush(grayColorAsColor);

	public static readonly SolidColorBrush redColor = new SolidColorBrush(redColorAsColor);

	public static readonly SolidColorBrush greenColor = new SolidColorBrush(greenColorAsColor);

	public static readonly SolidColorBrush greenColor2 = new SolidColorBrush(greenColor2AsColor);

	public static readonly SolidColorBrush greenColor3 = new SolidColorBrush(greenColor3AsColor);

	public static readonly SolidColorBrush orangeColor = new SolidColorBrush(orangeColorAsColor);

	public static readonly SolidColorBrush grayTextColor = new SolidColorBrush(grayTextColorAsColor);

	public static readonly SolidColorBrush grayColor2 = new SolidColorBrush(grayColor2AsColor);

	public static readonly SolidColorBrush yellowColor = new SolidColorBrush(yellowColorAsColor);

	public static readonly SolidColorBrush darkComboColor = new SolidColorBrush(darkComboColorAsColor);

	public static readonly SolidColorBrush darkComboColor2 = new SolidColorBrush(darkComboColor2AsColor);

	public static readonly SolidColorBrush whiteComboColor = new SolidColorBrush(whiteColorAsColor);

	public static readonly SolidColorBrush darkestGrayColor = new SolidColorBrush(darkestGrayColorAsColor);

	public static readonly SolidColorBrush purpleColor = new SolidColorBrush(purpleColorAsColor);

	public static readonly SolidColorBrush lilWhiteColor = new SolidColorBrush(lilWhiteColorAsColor);

	public static readonly SolidColorBrush darkFor100Color = new SolidColorBrush(darkFor100ColorAsColor);

	public static readonly SolidColorBrush inactiveColor = new SolidColorBrush(inactiveColorAsColor);

	public static readonly SolidColorBrush inactiveColorOF = new SolidColorBrush(inactiveColorOFAsColor);

	public static readonly SolidColorBrush textBoxColor = new SolidColorBrush(textBoxColorAsColor);

	public static readonly SolidColorBrush transparentFrozenBrush = CreateSolidColorBrush(Colors.Transparent);

	public static readonly SolidColorBrush mainColorFrozenBrush = CreateSolidColorBrush(mainColorAsColor);

	public static readonly SolidColorBrush whiteFrozenBrush = CreateSolidColorBrush(whiteColorAsColor);

	public static TimeSpan Time02 = TimeSpan.FromSeconds(0.2);

	public static TimeSpan Time03 = TimeSpan.FromSeconds(0.3);

	public static FontFamily HiddenFontFamily = new FontFamily(new Uri("pack://application:,,,/BoosterX;component/Resources/Assets/Fonts/"), "./#Flow Circular");

	private static readonly DependencyProperty _dependencyProperty = DependencyProperty.RegisterAttached("PercentageAnimation", typeof(object), typeof(VisualUtils));

	internal static SolidColorBrush CreateSolidColorBrush(Color color)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	public static FontFamily GetGlobalFontFamily()
	{
		try
		{
			return Application.Current.Resources["GlobalFontFamily"] as FontFamily;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to get global font family, using fallback", exception);
			return new FontFamily("Segoe UI");
		}
	}

	public static Color GetColorWithOpacity(Color color, float opacity)
	{
		if (opacity < 0f)
		{
			opacity = 0f;
		}
		if (opacity > 1f)
		{
			opacity = 1f;
		}
		return Color.FromArgb((byte)(opacity * 255f), color.R, color.G, color.B);
	}

	public static OxyColor GetOxyColor(Color color)
	{
		return OxyColor.FromRgb(color.R, color.G, color.B);
	}

	public static async void TextChange(TextBlock textBlock, string message, SolidColorBrush color = null)
	{
		await GoDark(textBlock);
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			textBlock.Text = message;
			if (color != null)
			{
				textBlock.Foreground = color;
			}
		});
		await GoVisible(textBlock);
	}

	public static async void TextChangeTime(TextBlock textBlock, string message, TimeSpan timeSpan)
	{
		await GoDark(textBlock, timeSpan);
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			textBlock.Text = message;
		});
		await GoVisible(textBlock, timeSpan);
	}

	public static async void GoDarkNoWait(UIElement uIElement, TimeSpan timeSpan)
	{
		await GoDark(uIElement, timeSpan.Milliseconds);
	}

	public static async void GoDarkNoWait(UIElement uIElement, int durationInMilli = 100)
	{
		await GoDark(uIElement, durationInMilli);
	}

	public static async Task GoDark(UIElement uIElement, TimeSpan timeSpan)
	{
		await GoDark(uIElement, timeSpan.Milliseconds);
	}

	public static async Task GoDark(UIElement uIElement, int durationInMilli = 100)
	{
		if (uIElement == null)
		{
			return;
		}
		if (AppSettings.Stored.GetSlowPCMode().GetValueOrDefault())
		{
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				uIElement.Opacity = 0.0;
			});
			return;
		}
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			DoubleAnimation animation = new DoubleAnimation
			{
				To = 0.0,
				Duration = TimeSpan.FromMilliseconds(durationInMilli),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				}
			};
			uIElement.BeginAnimation(UIElement.OpacityProperty, animation);
		});
		await Task.Delay(durationInMilli);
	}

	public static async void GoDarkCollapsedNoWait(UIElement uIElement)
	{
		await GoDarkCollapsed(uIElement);
	}

	public static async Task GoDarkCollapsed(UIElement uIElement, int durationMillis = 100)
	{
		await GoDark(uIElement);
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			uIElement.Visibility = Visibility.Collapsed;
		});
	}

	public static async void GoVisibleNoWait(UIElement uIElement, TimeSpan timeSpan)
	{
		await GoVisible(uIElement, (int)timeSpan.TotalMilliseconds);
	}

	public static async void GoVisibleNoWait(UIElement uIElement, int durationInMilli = 100)
	{
		await GoVisible(uIElement, durationInMilli);
	}

	public static async Task GoVisible(UIElement uIElement, int durationInMilli = 100)
	{
		if (AppSettings.Stored.GetSlowPCMode().GetValueOrDefault())
		{
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				UIElement uIElement2 = uIElement;
				double result = 1.0;
				uIElement2.Opacity = 1.0;
				return result;
			});
			return;
		}
		TimeSpan.FromMilliseconds(durationInMilli);
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			DoubleAnimation animation = new DoubleAnimation
			{
				To = 1.0,
				Duration = TimeSpan.FromMilliseconds(durationInMilli),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseIn
				}
			};
			uIElement.BeginAnimation(UIElement.OpacityProperty, animation);
		});
		await Task.Delay(durationInMilli);
	}

	public static async Task GoVisible(UIElement uIElement, TimeSpan timeSpan)
	{
		await GoVisible(uIElement, (int)timeSpan.TotalMilliseconds);
	}

	public static async void GoVisibleVisNoWait(UIElement uIElement)
	{
		await GoVisibleVis(uIElement);
	}

	public static async void GoVisibleVisNoWait(UIElement uIElement, int time)
	{
		await GoVisibleVis(uIElement, time);
	}

	public static async Task GoVisibleVis(UIElement uIElement, int time = 200)
	{
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			uIElement.Visibility = Visibility.Visible;
		});
		await GoVisible(uIElement, time);
	}

	public static void MakeVisible(UIElement textBlock)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			textBlock.Visibility = Visibility.Visible;
		});
	}

	public static void MakeCollapsed(UIElement textBlock)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			textBlock.Visibility = Visibility.Collapsed;
		});
	}

	public static async void MakeCollapsedWithDelay(UIElement textBlock, TimeSpan timeSpan)
	{
		await Task.Run(async delegate
		{
			await Task.Delay(timeSpan + TimeSpan.FromMilliseconds(1.0));
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				textBlock.Visibility = Visibility.Collapsed;
			});
		});
	}

	public static void ChangeRotation(Transform element, Duration duration, double valueTo)
	{
		if (!double.IsNaN(valueTo))
		{
			Duration duration2 = duration;
			if (AppSettings.Stored.GetSlowPCMode().GetValueOrDefault())
			{
				duration2 = TimeSpan.Zero;
			}
			Application.Current.Dispatcher.Invoke(delegate
			{
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
				{
					Duration = duration2
				};
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new SplineDoubleKeyFrame(valueTo, KeyTime.FromTimeSpan(duration2.TimeSpan), new KeySpline(0.25, 0.1, 0.25, 1.0)));
				element.BeginAnimation(RotateTransform.AngleProperty, doubleAnimationUsingKeyFrames);
			});
		}
	}

	public static void AnimateMargin(UIElement element, Duration duration, Thickness targetMargin)
	{
		Duration duration2 = duration;
		if (AppSettings.Stored.GetSlowPCMode().GetValueOrDefault())
		{
			duration2 = TimeSpan.Zero;
		}
		ThicknessAnimation thicknessAnimation = new ThicknessAnimation
		{
			To = targetMargin,
			Duration = duration2,
			AccelerationRatio = 0.5,
			DecelerationRatio = 0.5,
			EasingFunction = new QuadraticEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Application.Current.Dispatcher.Invoke(delegate
		{
			Storyboard.SetTarget(thicknessAnimation, element);
			Storyboard.SetTargetProperty(thicknessAnimation, new PropertyPath("Margin"));
			Storyboard storyboard = new Storyboard();
			storyboard.Children.Add(thicknessAnimation);
			storyboard.Begin();
		});
	}

	public static void AnimateMargin(UIElement element, Duration duration, Thickness originalMargin, Thickness targetMargin)
	{
		if (AppSettings.Stored.GetSlowPCMode().GetValueOrDefault())
		{
			duration = TimeSpan.Zero;
		}
		Application.Current.Dispatcher.Invoke(delegate
		{
			ThicknessAnimation thicknessAnimation = new ThicknessAnimation
			{
				From = originalMargin,
				To = targetMargin,
				Duration = duration,
				AccelerationRatio = 0.5,
				DecelerationRatio = 0.5,
				EasingFunction = new QuadraticEase
				{
					EasingMode = EasingMode.EaseOut
				}
			};
			Storyboard.SetTarget(thicknessAnimation, element);
			Storyboard.SetTargetProperty(thicknessAnimation, new PropertyPath("Margin"));
			Storyboard storyboard = new Storyboard();
			storyboard.Children.Add(thicknessAnimation);
			storyboard.Begin();
		});
	}

	public static void CircleColorAnimation(CircleUc element, float value2)
	{
		try
		{
			if (value2 <= 35f)
			{
				((Storyboard)element.Resources["ColorChangeToRed"]).Begin();
			}
			else if (value2 <= 50f)
			{
				((Storyboard)element.Resources["ColorChangeToYellow"]).Begin();
			}
			else if (value2 <= 75f)
			{
				((Storyboard)element.Resources["ColorChangeToGreen"]).Begin();
			}
			else if (value2 <= 90f)
			{
				((Storyboard)element.Resources["ColorChangeToMainColor"]).Begin();
			}
			else if (value2 <= 100f)
			{
				((Storyboard)element.Resources["ColorChangeToViloe"]).Begin();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[VisualUtils] Failed to animate circle color based on optimization value", exception);
		}
	}

	public static void CircleColorAnimation(Arc arc, float value2)
	{
		try
		{
			BoosterX.Modules.MainPage.MainPage mainPage = NavigationService.GetInstance().GetMainPage();
			if (mainPage != null)
			{
				if (value2 <= 35f)
				{
					((Storyboard)mainPage.FindResource("ColorChangeToRed")).Begin(arc);
				}
				else if (value2 <= 50f)
				{
					((Storyboard)mainPage.FindResource("ColorChangeToYellow")).Begin(arc);
				}
				else if (value2 <= 75f)
				{
					((Storyboard)mainPage.FindResource("ColorChangeToGreen")).Begin(arc);
				}
				else if (value2 <= 90f)
				{
					((Storyboard)mainPage.FindResource("ColorChangeToMainColor")).Begin(arc);
				}
				else if (value2 <= 100f)
				{
					((Storyboard)mainPage.FindResource("ColorChangeToViloe")).Begin(arc);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[VisualUtils] Failed to animate arc color change based on optimization value", exception);
		}
	}

	public static void TextOptColorAnimation(TextBlock arc, float value2)
	{
		try
		{
			BoosterX.Modules.MainPage.MainPage mainPage = NavigationService.GetInstance().GetMainPage();
			if (mainPage != null)
			{
				if (value2 <= 35f)
				{
					((Storyboard)mainPage.FindResource("TextColorChangeToRed")).Begin(arc);
				}
				else if (value2 <= 50f)
				{
					((Storyboard)mainPage.FindResource("TextColorChangeToYellow")).Begin(arc);
				}
				else if (value2 <= 75f)
				{
					((Storyboard)mainPage.FindResource("TextColorChangeToGreen")).Begin(arc);
				}
				else if (value2 <= 90f)
				{
					((Storyboard)mainPage.FindResource("TextColorChangeToMainColor")).Begin(arc);
				}
				else if (value2 <= 100f)
				{
					((Storyboard)mainPage.FindResource("TextColorChangeToViloe")).Begin(arc);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[VisualUtils] Failed to animate text color change based on optimization value", exception);
		}
	}

	public static void SetOptimizationTextColorFromCircle(TextBlock element, double value2)
	{
		if (value2 <= 35.0)
		{
			TextChange(element, LocalizationService.GetString("badlevel"));
		}
		else if (value2 <= 50.0)
		{
			TextChange(element, LocalizationService.GetString("basiclevel"));
		}
		else if (value2 <= 75.0)
		{
			TextChange(element, LocalizationService.GetString("goodlevel"));
		}
		else if (value2 <= 90.0)
		{
			TextChange(element, LocalizationService.GetString("greatlevel"));
		}
		else if (value2 <= 100.0)
		{
			TextChange(element, LocalizationService.GetString("godlike"));
		}
	}

	public static async void AnimatePercentage(TextBlock element, double value2)
	{
		int count = (int)Math.Round(value2);
		object state = new object();
		await element.Dispatcher.InvokeAsync(delegate
		{
			element.SetValue(_dependencyProperty, state);
		});
		if (AppSettings.Stored.GetSlowPCMode().GetValueOrDefault())
		{
			await element.Dispatcher.InvokeAsync(delegate
			{
				if (element.GetValue(_dependencyProperty) == state)
				{
					element.Text = count.ToString();
				}
			});
			return;
		}
		int millisecondsDelay = 2500 / ((count <= 0) ? 1 : count);
		int count2 = 0;
		while (count2 <= count && await element.Dispatcher.InvokeAsync(delegate
		{
			if (element.GetValue(_dependencyProperty) != state)
			{
				return false;
			}
			element.Text = count2.ToString();
			return true;
		}) && count2 != count)
		{
			count2++;
			await Task.Delay(millisecondsDelay);
		}
	}

	public static void ChangeValueAnim(UIElement element, Duration duration, DependencyProperty dependencyProperty, double valueTo)
	{
		if (!double.IsNaN(valueTo))
		{
			Duration duration2 = (AppSettings.Stored.GetSlowPCMode().GetValueOrDefault() ? ((Duration)TimeSpan.Zero) : duration);
			Application.Current.Dispatcher.InvokeAsync(delegate
			{
				DoubleAnimation animation = new DoubleAnimation
				{
					Duration = duration2,
					To = valueTo,
					EasingFunction = new QuadraticEase
					{
						EasingMode = EasingMode.EaseOut
					}
				};
				element.BeginAnimation(dependencyProperty, animation);
			});
		}
	}
}
