using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.AppFeatures.UserControls;
using Material.Icons;
using Material.Icons.WPF;

namespace BoosterX.Modules.MainPage.UserControls;

public sealed partial class Appsshowcase : UserControl
{
	private List<BigNiceButton> _list = new List<BigNiceButton>();

	private int _count;

	private int _count2 = 1;

	private SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private bool _isEnabled;

	private bool _isEnabled2;







	private bool _isEnabled3;

	public Appsshowcase()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.DataContext = InternetTestService.GetAppFeatureVMsItem();
		LocalizationManager.GetInstance().Subscribe(ApplyCultureInfo);
		base.MouseWheel += OnMouseWheel;
		AddEntry();
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		InternetTestService.RunAction2();
	}

	private void ApplyCultureInfo(CultureInfo formatProvider)
	{
		MatIcon.Kind = ((LocalizationManager.GetInstance().GetFlowDirection() == FlowDirection.LeftToRight) ? MaterialIconKind.ChevronRight : MaterialIconKind.ChevronLeft);
	}

	private void AddEntry()
	{
		if (!(base.DataContext is InternetTestService.AppFeatureVMsItem appFeatureVMsItem))
		{
			return;
		}
		int num = ((appFeatureVMsItem.AppFeatureVMs.Count() >= 6) ? 1 : 2);
		for (int i = 0; i < num; i++)
		{
			foreach (IsPolicyEnabledModel appFeatureVM in appFeatureVMsItem.AppFeatureVMs)
			{
				BigNiceButton bigNiceButton = new BigNiceButton
				{
					DataContext = appFeatureVM
				};
				_list.Add(bigNiceButton);
				CarouselCanvas.Children.Add(bigNiceButton);
			}
		}
		try
		{
			if (!AppSettings.Stored.GetLastOpenedApp().IsNullOrEmptyOrLiteralNull())
			{
				BigNiceButton bigNiceButton2 = null;
				foreach (BigNiceButton item in _list)
				{
					if ((item.DataContext as IsPolicyEnabledModel).Text == AppSettings.Stored.GetLastOpenedApp())
					{
						bigNiceButton2 = item;
						break;
					}
				}
				if (bigNiceButton2 != null)
				{
					_count = _list.IndexOf(bigNiceButton2);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to restore last opened app in carousel", exception);
		}
		RunAction(_count);
	}

	private async void RunAction(int value)
	{
		await _semaphore.WaitAsync();
		try
		{
			int num = 0;
			while (CarouselCanvas.ActualWidth == 0.0 && CarouselCanvas.ActualHeight == 0.0)
			{
				await Task.Delay(200);
				if (num++ > 10)
				{
					break;
				}
			}
			double num2 = CarouselCanvas.ActualWidth;
			double num3 = CarouselCanvas.ActualHeight;
			if (CarouselCanvas.ActualWidth == 0.0 || CarouselCanvas.ActualHeight == 0.0)
			{
				num2 = 476.0;
				num3 = 180.0;
			}
			double num4 = 306.0;
			double num5 = num2 / 2.0 - 153.0;
			double toValue = num3 / 2.0 - 95.5;
			int count = _list.Count;
			int num6 = count / 2;
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(250.0 / ((double)_count2-- * 1.5));
			Duration duration = new Duration(timeSpan);
			for (int i = 0; i < count; i++)
			{
				int num7 = (i - value + count) % count;
				if (count % 2 == 0)
				{
					if (num7 == num6)
					{
						num7 = -num6;
					}
					else if (num7 > num6)
					{
						num7 -= count;
					}
				}
				else if (num7 > num6)
				{
					num7 -= count;
				}
				double num8 = 1.0;
				double toValue2;
				int value2;
				if (num7 == 0)
				{
					num8 = 0.8;
					toValue2 = num5;
					value2 = 10;
				}
				else if (Math.Abs(num7) == 1)
				{
					num8 = 0.6;
					double num9 = num4 * num8 * 1.2;
					toValue2 = ((num7 < 0) ? (num5 - num9) : (num5 + num9));
					value2 = 8;
				}
				else if (Math.Abs(num7) == 2)
				{
					num8 = 0.6;
					double num10 = num4 * num8 * 2.4;
					toValue2 = ((num7 < 0) ? (num5 - num10) : (num5 + num10));
					value2 = 6;
				}
				else
				{
					double num11 = num4 * num8 * 4.0;
					toValue2 = ((num7 < 0) ? (num5 - num11) : (num5 + num11));
					num8 = 0.6;
					value2 = 0;
				}
				_list[i].Visibility = ((num7 > 2 || num7 < -2) ? Visibility.Collapsed : Visibility.Visible);
				Panel.SetZIndex(_list[i], value2);
				ScaleTransform scaleTransform;
				TranslateTransform translateTransform;
				if (!(_list[i].RenderTransform is TransformGroup transformGroup))
				{
					scaleTransform = new ScaleTransform(1.0, 1.0);
					translateTransform = new TranslateTransform(0.0, 0.0);
					TransformGroup renderTransform = new TransformGroup
					{
						Children = 
						{
							(Transform)scaleTransform,
							(Transform)translateTransform
						}
					};
					_list[i].RenderTransform = renderTransform;
				}
				else
				{
					scaleTransform = transformGroup.Children.OfType<ScaleTransform>().FirstOrDefault() ?? new ScaleTransform(1.0, 1.0);
					translateTransform = transformGroup.Children.OfType<TranslateTransform>().FirstOrDefault() ?? new TranslateTransform(0.0, 0.0);
				}
				DoubleAnimation animation = new DoubleAnimation(num8, duration);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
				translateTransform.BeginAnimation(animation: new DoubleAnimation(toValue2, duration), dp: TranslateTransform.XProperty);
				DoubleAnimation animation3 = new DoubleAnimation(toValue, duration);
				translateTransform.BeginAnimation(TranslateTransform.YProperty, animation3);
			}
			await Task.Delay(timeSpan);
		}
		catch
		{
		}
		finally
		{
			_isEnabled2 = true;
			_semaphore.Release();
		}
	}

	private void OnMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta > 0)
		{
			OnClick(null, null);
		}
		else
		{
			OnClick_2(null, null);
		}
	}

	public void OnClick(object sender, RoutedEventArgs e)
	{
		_count2++;
		_count = (_count - 1 + _list.Count) % _list.Count;
		RunAction(_count);
	}

	public void OnClick_2(object sender, RoutedEventArgs e)
	{
		_count2++;
		_count = (_count + 1) % _list.Count;
		RunAction(_count);
	}

	private async void CarouselCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (!_isEnabled && _isEnabled2)
		{
			_isEnabled = true;
			await Task.Delay(201);
			_count2++;
			RunAction(_count);
			_isEnabled = false;
		}
	}

	private void OnClick_3(object sender, RoutedEventArgs e)
	{
		NavigationService.GetInstance().UpdateUi2().AppsButton.IsChecked = true;
	}

}
