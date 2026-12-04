using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;

namespace BoosterX.Core;

internal static class CancellationTokenHelper2
{
	private sealed class SubEntry : Adorner
	{
		private readonly Pen _pen = new Pen(new SolidColorBrush(Color.FromRgb(46, 92, byte.MaxValue)), 3.0);

		internal SubEntry(Border border)
			: base(border)
		{
			base.IsHitTestVisible = false;
			_pen.Freeze();
		}

		protected override void OnRender(DrawingContext drawingContext)
		{
			Size renderSize = base.AdornedElement.RenderSize;
			double num = _pen.Thickness / 2.0;
			double num2 = Math.Max(0.0, Math.Min(((Border)base.AdornedElement).CornerRadius.TopLeft, Math.Min(renderSize.Width, renderSize.Height) / 2.0) - num);
			drawingContext.DrawRoundedRectangle(null, _pen, new Rect(num, num, Math.Max(0.0, renderSize.Width - _pen.Thickness), Math.Max(0.0, renderSize.Height - _pen.Thickness)), num2, num2);
		}
	}

	internal static async Task<bool> ValidateAsync(Func<bool> selector, CancellationToken cancellationToken, int count2)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (!selector())
			{
				if (stopwatch.ElapsedMilliseconds >= count2)
				{
					break;
				}
				await Task.Delay(40, cancellationToken);
				continue;
			}
			return true;
		}
		return false;
	}

	internal static async Task<bool> UpdateUiAsync(FrameworkElement element, object target, CancellationToken cancellationToken)
	{
		bool isEnabled = element.IsLoaded;
		FrameworkElement frameworkElement2 = null;
		Border border7 = null;
		if (!(await ValidateAsync(delegate
		{
			if (isEnabled && !element.IsLoaded)
			{
				throw new OperationCanceledException("The page was unloaded.");
			}
			if (!element.IsLoaded)
			{
				return false;
			}
			isEnabled = true;
			element.UpdateLayout();
			ItemsControl itemsControl6 = Compute<ItemsControl>(element).FirstOrDefault((ItemsControl itemsControl5) => itemsControl5.Items.Contains(target));
			if (itemsControl6 == null)
			{
				return false;
			}
			if (itemsControl6 is ListBox listBox)
			{
				listBox.ScrollIntoView(target);
			}
			else
			{
				Compute<VirtualizingPanel>(itemsControl6).FirstOrDefault((VirtualizingPanel virtualizingPa2) => ItemsControl.GetItemsOwner(virtualizingPa2) == itemsControl6)?.BringIndexIntoViewPublic(itemsControl6.Items.IndexOf(target));
			}
			itemsControl6.UpdateLayout();
			frameworkElement2 = itemsControl6.ItemContainerGenerator.ContainerFromItem(target) as FrameworkElement;
			if (frameworkElement2 != null && frameworkElement2.IsVisible && frameworkElement2.ActualHeight > 0.0)
			{
				border7 = Compute<Border>(frameworkElement2).FirstOrDefault((Border border6) => object.Equals(border6.Tag, "BoosterXLinkHighlight") && border6.DataContext == target && border6.IsVisible && border6.ActualHeight > 0.0);
				if (border7 == null)
				{
					return false;
				}
				border7.BringIntoView();
				return true;
			}
			return false;
		}, cancellationToken, 20000)))
		{
			return false;
		}
		await element.Dispatcher.InvokeAsync(delegate
		{
		}, DispatcherPriority.Loaded);
		cancellationToken.ThrowIfCancellationRequested();
		if (element.IsLoaded && border7.IsLoaded && border7.DataContext == target)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(border7);
			if (adornerLayer != null)
			{
				SubEntry adorner = new SubEntry(border7);
				adornerLayer.Add(adorner);
				CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
				try
				{
					RoutedEventHandler value9 = delegate
					{
						cts.Cancel();
					};
					DependencyPropertyChangedEventHandler value10 = delegate
					{
						cts.Cancel();
					};
					element.Unloaded += value9;
					frameworkElement2.Unloaded += value9;
					frameworkElement2.DataContextChanged += value10;
					border7.Unloaded += value9;
					border7.DataContextChanged += value10;
					try
					{
						await Task.Delay(3000, cts.Token);
					}
					catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
					{
					}
					finally
					{
						element.Unloaded -= value9;
						frameworkElement2.Unloaded -= value9;
						frameworkElement2.DataContextChanged -= value10;
						border7.Unloaded -= value9;
						border7.DataContextChanged -= value10;
						adornerLayer.Remove(adorner);
					}
					return true;
				}
				finally
				{
					if (cts != null)
					{
						((IDisposable)cts).Dispose();
					}
				}
			}
			return false;
		}
		throw new OperationCanceledException("The target was unloaded or recycled.");
	}

	private static IEnumerable<T> Compute<T>(DependencyObject dependencyObject) where T : DependencyObject
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(dependencyObject, i);
			if (child is T val)
			{
				yield return val;
			}
			foreach (T item in Compute<T>(child))
			{
				yield return item;
			}
		}
	}
}
