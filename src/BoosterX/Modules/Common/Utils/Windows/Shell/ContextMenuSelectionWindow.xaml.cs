using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BoosterX.Core;

namespace BoosterX.Modules.Common.Utils.Windows.Shell;

public partial class ContextMenuSelectionWindow : Window
{
	internal sealed class NameItem
	{
		private readonly CoreController9 _coreController9;

		private readonly Border _border;

		private readonly Border _border2;

		private readonly Border _border3;

		internal TextBlock Name { get; }

		public NameItem(CoreController9 coreController9, Border border, Border border2, Border border3, TextBlock textBlock)
		{
			_coreController9 = coreController9;
			_border = border;
			_border2 = border2;
			_border3 = border3;
			Name = textBlock;
		}

		internal CoreController9 GetCoreController9()
		{
			return _coreController9;
		}

		internal Border GetBorder()
		{
			return _border;
		}

		internal Border GetBorder2()
		{
			return _border2;
		}

		internal Border GetBorder3()
		{
			return _border3;
		}
	}

	private static readonly Brush _brush = CreateBrush("#0D93B7FF");

	private static readonly Brush _brush2 = CreateBrush("#3393B7FF");

	private static readonly Brush _brush3 = CreateBrush("#332E5CFF");

	private static readonly Brush _brush4 = CreateBrush("#FF2E5CFF");

	private static readonly Brush _brush5 = CreateBrush("#8093B7FF");

	private static readonly Brush _brush6 = CreateBrush("#26508BFF");

	private static readonly Brush _brush7 = CreateBrush("#FF93B7FF");

	private readonly List<NameItem> _list = new List<NameItem>();

	private CoreController9 _coreController9;

	private bool _isEnabled;

	private Action<CoreController9> _callback;

	private bool _isEnabled2;

	internal ContextMenuSelectionWindow(string value, string text, string text2, string text3)
	{
		InitializeComponent();
		base.FontFamily = new FontFamily(new Uri("pack://application:,,,/BoosterX;component/"), "./Resources/Assets/Fonts/#Jost");
		base.Title = value;
		PromptText.Text = text;
		PrimaryButton.Content = text2;
		CancelButton.Content = text3;
		ResetStateString(value);
	}

	internal void Subscribe(Action<CoreController9> callback)
	{
		Action<CoreController9> action = _callback;
		Action<CoreController9> action2;
		do
		{
			action2 = action;
			Action<CoreController9> value = (Action<CoreController9>)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	internal void Unsubscribe(Action<CoreController9> callback)
	{
		Action<CoreController9> action = _callback;
		Action<CoreController9> action2;
		do
		{
			action2 = action;
			Action<CoreController9> value = (Action<CoreController9>)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	internal static bool Validate(string value, string text)
	{
		return UpdateUi(value, text, flag2: true);
	}

	internal static void RunAction(string value, string text)
	{
		UpdateUi(value, text, flag2: false);
	}

	private static bool UpdateUi(string value, string text, bool flag2)
	{
		Application current = Application.Current;
		if (current != null && !current.Dispatcher.HasShutdownStarted && !current.Dispatcher.HasShutdownFinished)
		{
			if (!current.Dispatcher.CheckAccess())
			{
				return current.Dispatcher.Invoke(() => UpdateUi(value, text, flag2));
			}
			Window mainWindow = current.MainWindow;
			ShutdownMode shutdownMode = current.ShutdownMode;
			if (mainWindow == null)
			{
				current.ShutdownMode = ShutdownMode.OnExplicitShutdown;
			}
			ContextMenuSelectionWindow contextMenuSelectionWindow = null;
			try
			{
				contextMenuSelectionWindow = new ContextMenuSelectionWindow(text, string.Empty, LocalizationService.GetString(flag2 ? "yes" : "ok"), LocalizationService.GetString("cancel"))
				{
					_isEnabled = true,
					Topmost = false
				};
				if (mainWindow != null && mainWindow.IsVisible)
				{
					contextMenuSelectionWindow.Owner = mainWindow;
					contextMenuSelectionWindow.ShowInTaskbar = false;
					contextMenuSelectionWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
				}
				contextMenuSelectionWindow.PromptText.Visibility = Visibility.Collapsed;
				contextMenuSelectionWindow.ItemsHost.Children.Add(new TextBlock
				{
					Text = value,
					TextWrapping = TextWrapping.Wrap,
					Foreground = Brushes.White,
					FontSize = 14.0
				});
				contextMenuSelectionWindow.PrimaryButton.IsEnabled = true;
				contextMenuSelectionWindow.PrimaryButton.IsDefault = !flag2;
				contextMenuSelectionWindow.CancelButton.IsDefault = flag2;
				contextMenuSelectionWindow.CancelButton.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
				contextMenuSelectionWindow.Loaded += delegate
				{
					(flag2 ? contextMenuSelectionWindow.CancelButton : contextMenuSelectionWindow.PrimaryButton).Focus();
				};
				return contextMenuSelectionWindow.ShowDialog().GetValueOrDefault();
			}
			finally
			{
				if (mainWindow == null)
				{
					if (current.MainWindow == contextMenuSelectionWindow)
					{
						current.MainWindow = null;
					}
					current.ShutdownMode = shutdownMode;
				}
			}
		}
		return false;
	}

	internal void ResetState(IEnumerable<CoreController9> items, string text)
	{
		ItemsHost.Children.Clear();
		_list.Clear();
		_coreController9 = null;
		PrimaryButton.IsEnabled = false;
		foreach (CoreController9 item in items)
		{
			NameItem nameItem = ResolveNameItem(item, text);
			_list.Add(nameItem);
			ItemsHost.Children.Add(nameItem.GetBorder());
			if (item.GetFlag() && _coreController9 == null)
			{
				CleanupResources(nameItem);
			}
		}
	}

	internal void RunActionBoolean(bool enabled)
	{
		PrimaryButton.IsEnabled = !enabled && _coreController9 != null;
		CancelButton.IsEnabled = !enabled;
		CloseButton.IsEnabled = !enabled;
	}

	private static Brush CreateBrush(string value)
	{
		SolidColorBrush obj = (SolidColorBrush)new BrushConverter().ConvertFromString(value);
		obj.Freeze();
		return obj;
	}

	private void ResetStateString(string value)
	{
		WindowTitle.Inlines.Clear();
		if (value.StartsWith("BoosterX", StringComparison.OrdinalIgnoreCase))
		{
			WindowTitle.Inlines.Add(new Run("BoosterX")
			{
				FontWeight = FontWeights.SemiBold
			});
			string text = value.Substring(8);
			if (!string.IsNullOrEmpty(text))
			{
				WindowTitle.Inlines.Add(new Run(text)
				{
					FontWeight = FontWeights.Regular
				});
			}
		}
		else
		{
			WindowTitle.Inlines.Add(new Run(value)
			{
				FontWeight = FontWeights.SemiBold
			});
		}
	}

	private NameItem ResolveNameItem(CoreController9 coreController9, string text)
	{
		Border border = new Border
		{
			Background = _brush,
			BorderBrush = _brush2,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(12.0),
			Cursor = Cursors.Hand,
			Height = 42.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0),
			Padding = new Thickness(10.0, 5.0, 9.0, 5.0)
		};
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(27.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Border border2 = new Border
		{
			BorderBrush = _brush5,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(8.0),
			Height = 16.0,
			VerticalAlignment = VerticalAlignment.Center,
			Width = 16.0
		};
		Border border3 = (Border)(border2.Child = new Border
		{
			Background = _brush4,
			CornerRadius = new CornerRadius(4.0),
			Height = 8.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Visibility = Visibility.Collapsed,
			Width = 8.0
		});
		TextBlock textBlock = new TextBlock
		{
			FontSize = 13.0,
			FontWeight = FontWeights.Medium,
			Foreground = Brushes.White,
			Text = coreController9.GetText2(),
			TextTrimming = TextTrimming.CharacterEllipsis,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(textBlock, 1);
		Border element = new Border
		{
			Background = _brush6,
			CornerRadius = new CornerRadius(15.0),
			Margin = new Thickness(10.0, 0.0, 0.0, 0.0),
			Padding = new Thickness(8.0, 5.0, 8.0, 5.0),
			VerticalAlignment = VerticalAlignment.Center,
			Visibility = ((!coreController9.GetFlag() || string.IsNullOrWhiteSpace(text)) ? Visibility.Collapsed : Visibility.Visible),
			Child = new TextBlock
			{
				FontSize = 10.0,
				FontWeight = FontWeights.Medium,
				Foreground = _brush7,
				Text = text
			}
		};
		Grid.SetColumn(element, 2);
		grid.Children.Add(border2);
		grid.Children.Add(textBlock);
		grid.Children.Add(element);
		border.Child = grid;
		NameItem nameItem = new NameItem(coreController9, border, border2, border3, textBlock);
		border.MouseLeftButtonDown += delegate(object value5, MouseButtonEventArgs e5P1)
		{
			CleanupResources(nameItem);
			e5P1.Handled = true;
		};
		return nameItem;
	}

	private void CleanupResources(NameItem nameItem)
	{
		foreach (NameItem item in _list)
		{
			ApplyNameItem(item, item == nameItem);
		}
		_coreController9 = nameItem.GetCoreController9();
		PrimaryButton.IsEnabled = true;
	}

	private static void ApplyNameItem(NameItem nameItem, bool flag)
	{
		nameItem.GetBorder().Background = (flag ? _brush3 : _brush);
		nameItem.GetBorder().BorderBrush = (flag ? _brush4 : _brush2);
		nameItem.GetBorder2().BorderBrush = (flag ? _brush4 : _brush5);
		nameItem.GetBorder3().Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		nameItem.Name.FontWeight = (flag ? FontWeights.SemiBold : FontWeights.Medium);
	}

	private void WindowHeader_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!CloseButton.IsMouseOver && e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void PrimaryButton_Click(object sender, RoutedEventArgs e)
	{
		if (_isEnabled)
		{
			base.DialogResult = true;
		}
		else if (_coreController9 != null)
		{
			_callback?.Invoke(_coreController9);
		}
	}

}
