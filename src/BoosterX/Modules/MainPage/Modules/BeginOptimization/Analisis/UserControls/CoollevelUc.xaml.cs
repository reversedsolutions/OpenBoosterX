using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.MainPage.Modules.BeginOptimization.Analisis.UserControls;

public sealed partial class CoollevelUc : UserControl
{
	public static readonly DependencyProperty DependencyProperty = DependencyProperty.Register("PercentLevel", typeof(double), typeof(CoollevelUc), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, ApplyDependencyObject));

	public static readonly DependencyProperty DependencyProperty2 = DependencyProperty.Register("LevelName", typeof(string), typeof(CoollevelUc), new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender, ApplyDependencyObject2));

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);












	private bool _isEnabled;

	public double PercentLevel
	{
		get
		{
			return (double)GetValue(DependencyProperty);
		}
		set
		{
			SetValue(DependencyProperty, value);
		}
	}

	public string LevelName
	{
		get
		{
			return (string)GetValue(DependencyProperty2);
		}
		set
		{
			SetValue(DependencyProperty2, value);
		}
	}

	public CoollevelUc()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	private static void ApplyDependencyObject(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		((CoollevelUc)dependencyObject).ApplyDouble((double)e.NewValue);
	}

	private static void ApplyDependencyObject2(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		((CoollevelUc)dependencyObject).RunAction((string)e.NewValue);
	}

	private void RunAction(string value)
	{
		try
		{
			LevelNameTB.Text = LocalizationService.GetString(value);
			LevelNameTBTip.ToolTip = LocalizationService.GetString(value + "Desc");
		}
		catch
		{
			LevelNameTB.Text = "Loading";
			LevelNameTBTip.ToolTip = string.Empty;
		}
	}

	private async void ApplyDouble(double value)
	{
		await _semaphore.WaitAsync();
		try
		{
			VisualUtils.AnimatePercentage(PercentTextBlock, value);
			ApplyUIElement(Level1, BlurLevel1, TimeSpan.FromSeconds(0.3), VisualUtils.inactiveColorAsColor, 8.0);
			ApplyUIElement(Level2, BlurLevel2, TimeSpan.FromSeconds(0.3), VisualUtils.inactiveColorAsColor, 8.0);
			ApplyUIElement(Level3, BlurLevel3, TimeSpan.FromSeconds(0.3), VisualUtils.inactiveColorAsColor, 8.0);
			await Task.Delay(400);
			ApplyUIElement(Level1, BlurLevel1, TimeSpan.FromSeconds(0.3), VisualUtils.inactiveColorAsColor, 5.0);
			ApplyUIElement(Level2, BlurLevel2, TimeSpan.FromSeconds(0.3), VisualUtils.inactiveColorAsColor, 5.0);
			ApplyUIElement(Level3, BlurLevel3, TimeSpan.FromSeconds(0.3), VisualUtils.inactiveColorAsColor, 5.0);
			await Task.Delay(400);
			if (value < 40.0)
			{
				ApplyUIElement(Level1, BlurLevel1, TimeSpan.FromSeconds(0.3), VisualUtils.redColorAsColor, 8.0);
			}
			else if (value < 80.0)
			{
				ApplyUIElement(Level1, BlurLevel1, TimeSpan.FromSeconds(0.3), VisualUtils.redColorAsColor, 8.0);
				await Task.Delay(400);
				ApplyUIElement(Level1, BlurLevel1, TimeSpan.FromSeconds(0.3), VisualUtils.inactiveColorAsColor, 5.0);
				await Task.Delay(400);
				ApplyUIElement(Level2, BlurLevel2, TimeSpan.FromSeconds(0.3), VisualUtils.yellowColorAsColor, 8.0);
			}
			else
			{
				ApplyUIElement(Level1, BlurLevel1, TimeSpan.FromSeconds(0.3), VisualUtils.redColorAsColor, 8.0);
				await Task.Delay(400);
				ApplyUIElement(Level1, BlurLevel1, TimeSpan.FromSeconds(0.3), VisualUtils.inactiveColorAsColor, 5.0);
				await Task.Delay(400);
				ApplyUIElement(Level2, BlurLevel2, TimeSpan.FromSeconds(0.3), VisualUtils.yellowColorAsColor, 8.0);
				await Task.Delay(400);
				ApplyUIElement(Level2, BlurLevel2, TimeSpan.FromSeconds(0.3), VisualUtils.inactiveColorAsColor, 5.0);
				await Task.Delay(400);
				ApplyUIElement(Level3, BlurLevel3, TimeSpan.FromSeconds(0.3), VisualUtils.mainColorAsColor, 8.0);
			}
			VisualUtils.SetOptimizationTextColorFromCircle(LevelTextTB, value);
		}
		catch
		{
		}
		finally
		{
			await Task.Delay(400);
			_semaphore.Release();
		}
	}

	private async void ApplyUIElement(UIElement element, UIElement element2, TimeSpan timeout, Color color, double amount4)
	{
		DoubleAnimation animation = new DoubleAnimation
		{
			To = amount4,
			Duration = timeout,
			EasingFunction = new QuadraticEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		element.BeginAnimation(FrameworkElement.HeightProperty, animation);
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			To = 1.0,
			Duration = timeout,
			EasingFunction = new QuadraticEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		if (color == VisualUtils.inactiveColorAsColor)
		{
			((Storyboard)FindResource("AnimateLevelBackgroundInactive")).Begin(element as Border);
			doubleAnimation.To = 0.0;
		}
		else if (color == VisualUtils.redColorAsColor)
		{
			((Storyboard)FindResource("AnimateLevelBackgroundRed")).Begin(element as Border);
		}
		else if (color == VisualUtils.yellowColorAsColor)
		{
			((Storyboard)FindResource("AnimateLevelBackgroundYellow")).Begin(element as Border);
		}
		else
		{
			((Storyboard)FindResource("AnimateLevelBackgroundMain")).Begin(element as Border);
		}
		element2.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		Border border = element as Border;
		double topLeft = border.CornerRadius.TopLeft;
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.Elapsed < timeout)
		{
			double num = stopwatch.Elapsed.TotalMilliseconds / timeout.TotalMilliseconds;
			double uniformRadius = topLeft + (amount4 / 2.0 - topLeft) * num;
			border.CornerRadius = new CornerRadius(uniformRadius);
			await Task.Delay(16);
		}
		border.CornerRadius = new CornerRadius(amount4 / 2.0);
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		RunAction(LevelName);
	}
}
