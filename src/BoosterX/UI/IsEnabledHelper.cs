using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using BoosterX.Core;

namespace BoosterX.UI;

internal static class IsEnabledHelper
{
	private sealed class DisposableScope : IDisposable
	{
		private readonly FrameworkElement _frameworkElement;

		private Rect _rect = Rect.Empty;

		private Rect _rect2 = Rect.Empty;

		private double _amount = double.NaN;

		private double _amount2 = double.NaN;

		private double _amount3 = double.NaN;

		private bool _isEnabled;

		private bool _isEnabled2;

		public DisposableScope(FrameworkElement element)
		{
			_frameworkElement = element;
			_frameworkElement.Loaded += OnRoutedEvent;
			_frameworkElement.Unloaded += OnRoutedEvent2;
			if (_frameworkElement.IsLoaded)
			{
				RunAction2();
			}
		}

		public void RunAction()
		{
			_amount = double.NaN;
			if (_frameworkElement.IsLoaded)
			{
				RunAction6();
			}
		}

		public void AnimateLayout(bool enabled, bool flag)
		{
			double num = (enabled ? 1.0 : 0.0);
			double connectionProgress = GetConnectionProgress(_frameworkElement);
			_frameworkElement.BeginAnimation(DependencyProperty10, null);
			_frameworkElement.SetValue(DependencyProperty10, num);
			double transitionDuration = GetTransitionDuration(_frameworkElement);
			if (!flag || !_frameworkElement.IsLoaded || AppSettings.Stored.GetSlowPCMode().GetValueOrDefault() || !(transitionDuration > 0.01) || !(Math.Abs(connectionProgress - num) > 0.0001))
			{
				RunAction5();
				return;
			}
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = connectionProgress,
				To = num,
				Duration = TimeSpan.FromMilliseconds(transitionDuration),
				FillBehavior = FillBehavior.Stop,
				EasingFunction = new PowerEase
				{
					EasingMode = EasingMode.EaseInOut,
					Power = 2.0
				}
			};
			Timeline.SetDesiredFrameRate(doubleAnimation, 60);
			doubleAnimation.Completed += OnCompleted;
			RunAction4();
			_frameworkElement.BeginAnimation(DependencyProperty10, doubleAnimation, HandoffBehavior.SnapshotAndReplace);
		}

		public void Dispose()
		{
			RunAction3();
			RunAction5();
			_frameworkElement.Loaded -= OnRoutedEvent;
			_frameworkElement.Unloaded -= OnRoutedEvent2;
			_frameworkElement.BeginAnimation(DependencyProperty10, null);
		}

		void IDisposable.Dispose()
		{

			this.Dispose();
		}

		private void OnRoutedEvent(object sender, RoutedEventArgs e)
		{
			AnimateLayout(GetIsConnected(_frameworkElement), flag: false);
			RunAction2();
			RunAction6();
		}

		private void OnRoutedEvent2(object sender, RoutedEventArgs e)
		{
			AnimateLayout(GetIsConnected(_frameworkElement), flag: false);
			RunAction3();
			RunAction5();
		}

		private void OnCompleted(object sender, EventArgs e)
		{
			RunAction5();
			RunAction6();
		}

		private void RunAction2()
		{
			if (!_isEnabled)
			{
				_frameworkElement.LayoutUpdated += OnLayoutUpdated;
				_isEnabled = true;
			}
		}

		private void RunAction3()
		{
			if (_isEnabled)
			{
				_frameworkElement.LayoutUpdated -= OnLayoutUpdated;
				_isEnabled = false;
			}
		}

		private void RunAction4()
		{
			if (!_isEnabled2)
			{
				CompositionTarget.Rendering += OnRendering;
				_isEnabled2 = true;
			}
		}

		private void RunAction5()
		{
			if (_isEnabled2)
			{
				CompositionTarget.Rendering -= OnRendering;
				_isEnabled2 = false;
			}
		}

		private void OnLayoutUpdated(object sender, EventArgs e)
		{
			RunAction6();
		}

		private void OnRendering(object sender, EventArgs e)
		{
			RunAction6();
		}

		private void RunAction6()
		{
			FrameworkElement mainElement = GetMainElement(_frameworkElement);
			FrameworkElement topElement = GetTopElement(_frameworkElement);
			if (mainElement != null && topElement != null)
			{
				Rect rect = ResolveRect(mainElement, GetMainPadding(_frameworkElement));
				Rect rect2 = ResolveRect(topElement, GetTopPadding(_frameworkElement));
				double cornerRadius = GetCornerRadius(_frameworkElement);
				double invertedRadius = GetInvertedRadius(_frameworkElement);
				double connectionProgress = GetConnectionProgress(_frameworkElement);
				if (!(rect == _rect) || !(rect2 == _rect2) || !(Math.Abs(cornerRadius - _amount) < 0.01) || !(Math.Abs(invertedRadius - _amount2) < 0.01) || !(Math.Abs(connectionProgress - _amount3) < 0.0001))
				{
					_rect = rect;
					_rect2 = rect2;
					_amount = cornerRadius;
					_amount2 = invertedRadius;
					_amount3 = connectionProgress;
					Geometry geometry = ResolveGeometry(rect, rect2, cornerRadius, invertedRadius, connectionProgress);
					ApplyFrameworkElement2(_frameworkElement, geometry);
				}
			}
			else
			{
				ApplyFrameworkElement(_frameworkElement);
			}
		}

		private Rect ResolveRect(FrameworkElement element, Thickness thickness)
		{
			if (!(element.ActualWidth <= 0.01) && element.ActualHeight > 0.01)
			{
				PresentationSource presentationSource = PresentationSource.FromVisual(_frameworkElement);
				if (presentationSource != null && presentationSource == PresentationSource.FromVisual(element))
				{
					Rect rect = element.TransformToVisual(_frameworkElement).TransformBounds(new Rect(0.0, 0.0, element.ActualWidth, element.ActualHeight));
					return new Rect(rect.Left - thickness.Left, rect.Top - thickness.Top, rect.Width + thickness.Left + thickness.Right, rect.Height + thickness.Top + thickness.Bottom);
				}
				return Rect.Empty;
			}
			return Rect.Empty;
		}
	}

	private static readonly DependencyProperty _dependencyProperty = DependencyProperty.RegisterAttached("State", typeof(DisposableScope), typeof(IsEnabledHelper), new PropertyMetadata(null));

	public static readonly DependencyProperty DependencyProperty = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(IsEnabledHelper), new PropertyMetadata(false, ApplyDependencyObject));

	public static readonly DependencyProperty DependencyProperty2 = DependencyProperty.RegisterAttached("MainElement", typeof(FrameworkElement), typeof(IsEnabledHelper), new PropertyMetadata(null, ApplyDependencyObject));

	public static readonly DependencyProperty DependencyProperty3 = DependencyProperty.RegisterAttached("TopElement", typeof(FrameworkElement), typeof(IsEnabledHelper), new PropertyMetadata(null, ApplyDependencyObject));

	public static readonly DependencyProperty DependencyProperty4 = DependencyProperty.RegisterAttached("MainPadding", typeof(Thickness), typeof(IsEnabledHelper), new PropertyMetadata(default(Thickness), ApplyDependencyObject), Validate4);

	public static readonly DependencyProperty DependencyProperty5 = DependencyProperty.RegisterAttached("TopPadding", typeof(Thickness), typeof(IsEnabledHelper), new PropertyMetadata(default(Thickness), ApplyDependencyObject), Validate4);

	public static readonly DependencyProperty DependencyProperty6 = DependencyProperty.RegisterAttached("CornerRadius", typeof(double), typeof(IsEnabledHelper), new PropertyMetadata(15.0, ApplyDependencyObject), Validate);

	public static readonly DependencyProperty DependencyProperty7 = DependencyProperty.RegisterAttached("InvertedRadius", typeof(double), typeof(IsEnabledHelper), new PropertyMetadata(10.0, ApplyDependencyObject), Validate);

	public static readonly DependencyProperty DependencyProperty8 = DependencyProperty.RegisterAttached("IsConnected", typeof(bool), typeof(IsEnabledHelper), new PropertyMetadata(false, ApplyDependencyObject2));

	public static readonly DependencyProperty DependencyProperty9 = DependencyProperty.RegisterAttached("TransitionDuration", typeof(double), typeof(IsEnabledHelper), new PropertyMetadata(320.0, ApplyDependencyObject), Validate2);

	public static readonly DependencyProperty DependencyProperty10 = DependencyProperty.RegisterAttached("ConnectionProgress", typeof(double), typeof(IsEnabledHelper), new PropertyMetadata(0.0, ApplyDependencyObject), Validate3);

	public static bool GetIsEnabled(DependencyObject dependencyObject)
	{
		return (bool)dependencyObject.GetValue(DependencyProperty);
	}

	public static void SetIsEnabled(DependencyObject dependencyObject, bool flag)
	{
		dependencyObject.SetValue(DependencyProperty, flag);
	}

	public static FrameworkElement GetMainElement(DependencyObject dependencyObject)
	{
		return (FrameworkElement)dependencyObject.GetValue(DependencyProperty2);
	}

	public static void SetMainElement(DependencyObject dependencyObject, FrameworkElement element)
	{
		dependencyObject.SetValue(DependencyProperty2, element);
	}

	public static FrameworkElement GetTopElement(DependencyObject dependencyObject)
	{
		return (FrameworkElement)dependencyObject.GetValue(DependencyProperty3);
	}

	public static void SetTopElement(DependencyObject dependencyObject, FrameworkElement element)
	{
		dependencyObject.SetValue(DependencyProperty3, element);
	}

	public static Thickness GetMainPadding(DependencyObject dependencyObject)
	{
		return (Thickness)dependencyObject.GetValue(DependencyProperty4);
	}

	public static void SetMainPadding(DependencyObject dependencyObject, Thickness thickness)
	{
		dependencyObject.SetValue(DependencyProperty4, thickness);
	}

	public static Thickness GetTopPadding(DependencyObject dependencyObject)
	{
		return (Thickness)dependencyObject.GetValue(DependencyProperty5);
	}

	public static void SetTopPadding(DependencyObject dependencyObject, Thickness thickness)
	{
		dependencyObject.SetValue(DependencyProperty5, thickness);
	}

	public static double GetCornerRadius(DependencyObject dependencyObject)
	{
		return (double)dependencyObject.GetValue(DependencyProperty6);
	}

	public static void SetCornerRadius(DependencyObject dependencyObject, double amount)
	{
		dependencyObject.SetValue(DependencyProperty6, amount);
	}

	public static double GetInvertedRadius(DependencyObject dependencyObject)
	{
		return (double)dependencyObject.GetValue(DependencyProperty7);
	}

	public static void SetInvertedRadius(DependencyObject dependencyObject, double amount)
	{
		dependencyObject.SetValue(DependencyProperty7, amount);
	}

	public static bool GetIsConnected(DependencyObject dependencyObject)
	{
		return (bool)dependencyObject.GetValue(DependencyProperty8);
	}

	public static void SetIsConnected(DependencyObject dependencyObject, bool flag)
	{
		dependencyObject.SetValue(DependencyProperty8, flag);
	}

	public static double GetTransitionDuration(DependencyObject dependencyObject)
	{
		return (double)dependencyObject.GetValue(DependencyProperty9);
	}

	public static void SetTransitionDuration(DependencyObject dependencyObject, double amount)
	{
		dependencyObject.SetValue(DependencyProperty9, amount);
	}

	public static double GetConnectionProgress(DependencyObject dependencyObject)
	{
		return (double)dependencyObject.GetValue(DependencyProperty10);
	}

	public static void SetConnectionProgress(DependencyObject dependencyObject, double amount)
	{
		dependencyObject.SetValue(DependencyProperty10, amount);
	}

	private static bool Validate(object value)
	{
		double num = (double)value;
		if (num >= 0.0 && !double.IsNaN(num))
		{
			return !double.IsInfinity(num);
		}
		return false;
	}

	private static bool Validate2(object value)
	{
		double num = (double)value;
		if (num >= 0.0 && !double.IsNaN(num))
		{
			return !double.IsInfinity(num);
		}
		return false;
	}

	private static bool Validate3(object value)
	{
		double num = (double)value;
		if (num >= 0.0 && num <= 1.0)
		{
			return !double.IsNaN(num);
		}
		return false;
	}

	private static bool Validate4(object value)
	{
		Thickness thickness = (Thickness)value;
		if (IsValidDouble(thickness.Left) && IsValidDouble(thickness.Top) && IsValidDouble(thickness.Right))
		{
			return IsValidDouble(thickness.Bottom);
		}
		return false;
	}

	private static bool IsValidDouble(double value)
	{
		if (value >= 0.0 && !double.IsNaN(value))
		{
			return !double.IsInfinity(value);
		}
		return false;
	}

	private static void ApplyDependencyObject(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is FrameworkElement element)
		{
			ResolveDisposableScope(element)?.RunAction();
		}
	}

	private static void ApplyDependencyObject2(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		if (dependencyObject is FrameworkElement element)
		{
			ResolveDisposableScope(element)?.AnimateLayout((bool)e.NewValue, flag: true);
		}
	}

	private static DisposableScope ResolveDisposableScope(FrameworkElement element)
	{
		DisposableScope disposableScope = (DisposableScope)element.GetValue(_dependencyProperty);
		if (!GetIsEnabled(element))
		{
			if (disposableScope == null)
			{
				return null;
			}
			element.ClearValue(_dependencyProperty);
			disposableScope.Dispose();
			ApplyFrameworkElement(element);
			return null;
		}
		if (disposableScope == null)
		{
			disposableScope = new DisposableScope(element);
			element.SetValue(_dependencyProperty, disposableScope);
			disposableScope.AnimateLayout(GetIsConnected(element), flag: false);
		}
		return disposableScope;
	}

	private static void ApplyFrameworkElement(FrameworkElement element)
	{
		if (element is Path path)
		{
			path.SetCurrentValue(Path.DataProperty, null);
		}
		else
		{
			element.SetCurrentValue(UIElement.ClipProperty, null);
		}
	}

	private static void ApplyFrameworkElement2(FrameworkElement element, Geometry geometry)
	{
		if (element is Path path)
		{
			path.SetCurrentValue(Path.DataProperty, geometry);
		}
		else
		{
			element.SetCurrentValue(UIElement.ClipProperty, geometry);
		}
	}

	private static Geometry ResolveGeometry(Rect rect, Rect rect2, double amount2, double amount3, double amount4)
	{
		bool num = rect.Width > 0.01 && rect.Height > 0.01;
		bool flag = rect2.Width > 0.01 && rect2.Height > 0.01;
		if (!num)
		{
			if (!flag)
			{
				return Geometry.Empty;
			}
			return CreateGeometry(rect2, amount2);
		}
		if (flag && !(rect2.Top >= rect.Top) && !(rect2.Left < rect.Left - 0.01) && rect2.Right < rect.Right)
		{
			if (rect2.Left <= rect.Left + 0.01)
			{
				return ResolveGeometryRect(rect, rect2, amount2, amount3, amount4);
			}
			double num2 = CalculateValue(amount2, rect.Width, rect.Height);
			double num3 = rect.Top - rect2.Top;
			double num4 = CalculateValue(amount2, rect2.Width, num3);
			double val = Math.Min(rect2.Left - rect.Left - num2, Math.Min(rect.Right - num2 - rect2.Right, num3 - num4));
			double num5 = Math.Max(0.0, Math.Min(1.0, amount4));
			double num6 = Math.Max(0.0, Math.Min(amount3, val)) * num5;
			StreamGeometry streamGeometry = new StreamGeometry
			{
				FillRule = FillRule.Nonzero
			};
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(new Point(rect.Left + num2, rect.Top), isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(new Point(rect2.Left - num6, rect.Top), isStroked: true, isSmoothJoin: false);
				ApplyStreamGeometryContext(streamGeometryContext, new Point(rect2.Left, rect.Top - num6), num6, SweepDirection.Counterclockwise);
				streamGeometryContext.LineTo(new Point(rect2.Left, rect2.Top + num4), isStroked: true, isSmoothJoin: false);
				ApplyStreamGeometryContext(streamGeometryContext, new Point(rect2.Left + num4, rect2.Top), num4, SweepDirection.Clockwise);
				streamGeometryContext.LineTo(new Point(rect2.Right - num4, rect2.Top), isStroked: true, isSmoothJoin: false);
				ApplyStreamGeometryContext(streamGeometryContext, new Point(rect2.Right, rect2.Top + num4), num4, SweepDirection.Clockwise);
				streamGeometryContext.LineTo(new Point(rect2.Right, rect.Top - num6), isStroked: true, isSmoothJoin: false);
				ApplyStreamGeometryContext(streamGeometryContext, new Point(rect2.Right + num6, rect.Top), num6, SweepDirection.Counterclockwise);
				streamGeometryContext.LineTo(new Point(rect.Right - num2, rect.Top), isStroked: true, isSmoothJoin: false);
				ApplyStreamGeometryContext(streamGeometryContext, new Point(rect.Right, rect.Top + num2), num2, SweepDirection.Clockwise);
				streamGeometryContext.LineTo(new Point(rect.Right, rect.Bottom - num2), isStroked: true, isSmoothJoin: false);
				ApplyStreamGeometryContext(streamGeometryContext, new Point(rect.Right - num2, rect.Bottom), num2, SweepDirection.Clockwise);
				streamGeometryContext.LineTo(new Point(rect.Left + num2, rect.Bottom), isStroked: true, isSmoothJoin: false);
				ApplyStreamGeometryContext(streamGeometryContext, new Point(rect.Left, rect.Bottom - num2), num2, SweepDirection.Clockwise);
				streamGeometryContext.LineTo(new Point(rect.Left, rect.Top + num2), isStroked: true, isSmoothJoin: false);
				ApplyStreamGeometryContext(streamGeometryContext, new Point(rect.Left + num2, rect.Top), num2, SweepDirection.Clockwise);
			}
			streamGeometry.Freeze();
			return streamGeometry;
		}
		return CreateGeometry(rect, amount2);
	}

	private static Geometry ResolveGeometryRect(Rect rect, Rect rect2, double amount2, double amount3, double amount4)
	{
		double num = CalculateValue(amount2, rect.Width, rect.Height);
		double num2 = rect.Top - rect2.Top;
		double num3 = CalculateValue(amount2, rect2.Width, num2);
		double val = Math.Min(rect.Right - num - rect2.Right, num2 - num3);
		double num4 = Math.Max(0.0, Math.Min(1.0, amount4));
		double num5 = Math.Max(0.0, Math.Min(amount3, val)) * num4;
		double left = rect.Left;
		StreamGeometry streamGeometry = new StreamGeometry
		{
			FillRule = FillRule.Nonzero
		};
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(new Point(left + num3, rect2.Top), isFilled: true, isClosed: true);
			streamGeometryContext.LineTo(new Point(rect2.Right - num3, rect2.Top), isStroked: true, isSmoothJoin: false);
			ApplyStreamGeometryContext(streamGeometryContext, new Point(rect2.Right, rect2.Top + num3), num3, SweepDirection.Clockwise);
			streamGeometryContext.LineTo(new Point(rect2.Right, rect.Top - num5), isStroked: true, isSmoothJoin: false);
			ApplyStreamGeometryContext(streamGeometryContext, new Point(rect2.Right + num5, rect.Top), num5, SweepDirection.Counterclockwise);
			streamGeometryContext.LineTo(new Point(rect.Right - num, rect.Top), isStroked: true, isSmoothJoin: false);
			ApplyStreamGeometryContext(streamGeometryContext, new Point(rect.Right, rect.Top + num), num, SweepDirection.Clockwise);
			streamGeometryContext.LineTo(new Point(rect.Right, rect.Bottom - num), isStroked: true, isSmoothJoin: false);
			ApplyStreamGeometryContext(streamGeometryContext, new Point(rect.Right - num, rect.Bottom), num, SweepDirection.Clockwise);
			streamGeometryContext.LineTo(new Point(left + num, rect.Bottom), isStroked: true, isSmoothJoin: false);
			ApplyStreamGeometryContext(streamGeometryContext, new Point(left, rect.Bottom - num), num, SweepDirection.Clockwise);
			streamGeometryContext.LineTo(new Point(left, rect2.Top + num3), isStroked: true, isSmoothJoin: false);
			ApplyStreamGeometryContext(streamGeometryContext, new Point(left + num3, rect2.Top), num3, SweepDirection.Clockwise);
		}
		streamGeometry.Freeze();
		return streamGeometry;
	}

	private static Geometry CreateGeometry(Rect rect, double amount)
	{
		double num = CalculateValue(amount, rect.Width, rect.Height);
		RectangleGeometry rectangleGeometry = new RectangleGeometry(rect, num, num);
		rectangleGeometry.Freeze();
		return rectangleGeometry;
	}

	private static double CalculateValue(double value, double amount, double amount2)
	{
		return Math.Max(0.0, Math.Min(value, Math.Min(amount / 2.0, amount2 / 2.0)));
	}

	private static void ApplyStreamGeometryContext(StreamGeometryContext streamGeometryContext, Point point, double amount2, SweepDirection sweepDirection)
	{
		if (amount2 <= 0.01)
		{
			streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
		}
		else
		{
			streamGeometryContext.ArcTo(point, new Size(amount2, amount2), 0.0, isLargeArc: false, sweepDirection, isStroked: true, isSmoothJoin: true);
		}
	}
}
