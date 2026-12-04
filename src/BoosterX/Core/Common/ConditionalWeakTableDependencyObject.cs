using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace BoosterX.Core;

public sealed class ConditionalWeakTableDependencyObject : DependencyObject
{
	private sealed class SubEntry : IComparer
	{
		private readonly string _name;

		private readonly string _name2;

		private readonly Dictionary<object, int> _cache = new Dictionary<object, int>();

		public SubEntry(string value, string text)
		{
			_name = value;
			_name2 = text ?? string.Empty;
		}

		public int Compare(object value, object target)
		{
			int num = CalculateValue(value);
			int value2 = CalculateValue(target);
			int num2 = num.CompareTo(value2);
			if (num2 != 0)
			{
				return num2;
			}
			return string.Compare(FormatText(value, _name), FormatText(target, _name), StringComparison.CurrentCultureIgnoreCase);
		}

		int IComparer.Compare(object value, object target)
		{

			return this.Compare(value, target);
		}

		public static bool Validate(string value, string text)
		{
			return CalculateValueString(value, text) < 1073741823;
		}

		private int CalculateValue(object value)
		{
			if (value == null)
			{
				return int.MaxValue;
			}
			if (_cache.TryGetValue(value, out var value2))
			{
				return value2;
			}
			value2 = CalculateValueString(FormatText(value, _name), _name2);
			_cache[value] = value2;
			return value2;
		}

		private static int CalculateValueString(string value, string text)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return 0;
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				return int.MaxValue;
			}
			string text3 = value.Trim();
			string text2 = text.Trim();
			if (text3.StartsWith(text2, StringComparison.CurrentCultureIgnoreCase))
			{
				return 0;
			}
			if (Regex.Split(text3, "\\s+").Any((string value4) => value4.StartsWith(text2, StringComparison.CurrentCultureIgnoreCase)))
			{
				return 10;
			}
			int num = text3.IndexOf(text2, StringComparison.CurrentCultureIgnoreCase);
			if (num >= 0)
			{
				return 20 + num;
			}
			string text4 = NormalizeText(text3);
			string text5 = NormalizeText(text2);
			if (text5.Length == 0)
			{
				return 0;
			}
			int num2 = text4.IndexOf(text5, StringComparison.OrdinalIgnoreCase);
			if (num2 >= 0)
			{
				return 60 + num2;
			}
			int num3 = CalculateValue2(text4, text5);
			if (num3 < 1073741823)
			{
				return 100 + num3;
			}
			return int.MaxValue;
		}

		private static int CalculateValue2(string value, string text)
		{
			if (text.Length < 2)
			{
				return 1073741823;
			}
			IEnumerable<string> enumerable = Regex.Split(value, "[^0-9a-z]+").Where((string value7) => value7.Length > 0);
			int num = Math.Max(1, text.Length / 3);
			int num2 = int.MaxValue;
			foreach (string item in enumerable)
			{
				int num3 = CalculateValue3(item, text);
				if (num3 < num2)
				{
					num2 = num3;
				}
			}
			if (num2 > num)
			{
				return 1073741823;
			}
			return num2;
		}

		private static string NormalizeText(string value)
		{
			return Regex.Replace(value.ToLowerInvariant(), "[^0-9a-z]+", " ");
		}

		private static int CalculateValue3(string value, string text)
		{
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(text))
				{
					return text.Length;
				}
				return 0;
			}
			if (string.IsNullOrEmpty(text))
			{
				return value.Length;
			}
			int[,] array = new int[value.Length + 1, text.Length + 1];
			for (int i = 0; i <= value.Length; i++)
			{
				array[i, 0] = i;
			}
			for (int j = 0; j <= text.Length; j++)
			{
				array[0, j] = j;
			}
			for (int k = 1; k <= value.Length; k++)
			{
				for (int l = 1; l <= text.Length; l++)
				{
					int num = ((value[k - 1] != text[l - 1]) ? 1 : 0);
					int val = array[k - 1, l] + 1;
					int val2 = array[k, l - 1] + 1;
					int val3 = array[k - 1, l - 1] + num;
					array[k, l] = Math.Min(val, Math.Min(val2, val3));
					if (k > 1 && l > 1 && value[k - 1] == text[l - 2] && value[k - 2] == text[l - 1])
					{
						array[k, l] = Math.Min(array[k, l], array[k - 2, l - 2] + num);
					}
				}
			}
			return array[value.Length, text.Length];
		}
	}

	private sealed class SubEntry2
	{
		private readonly List<SortDescription> _list = new List<SortDescription>();

		private IComparer _comparer;

		private bool _flag;

		private bool _flag2;

		private bool _flag3;

		private bool _flag4;

		private object __value;

		private string _text;

		private TextBox _textBox;

		public List<SortDescription> GetList()
		{
			return _list;
		}

		public IComparer GetComparer()
		{
			return _comparer;
		}

		public void SetComparer(IComparer comparer)
		{
			_comparer = comparer;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public bool GetFlag2()
		{
			return _flag2;
		}

		public void SetFlagBoolean(bool enabled)
		{
			_flag2 = enabled;
		}

		public bool GetFlag3()
		{
			return _flag3;
		}

		public void SetFlag2(bool enabled)
		{
			_flag3 = enabled;
		}

		public bool GetFlag4()
		{
			return _flag4;
		}

		public void SetFlag3(bool enabled)
		{
			_flag4 = enabled;
		}

		public object GetValue()
		{
			return __value;
		}

		public void SetValue(object value)
		{
			__value = value;
		}

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public TextBox GetTextBox()
		{
			return _textBox;
		}

		public void SetTextBox(TextBox textBox)
		{
			_textBox = textBox;
		}
	}

	private static readonly ConditionalWeakTable<ComboBox, SubEntry2> _conditionalWeakTable = new ConditionalWeakTable<ComboBox, SubEntry2>();

	public static void UpdateUi(DependencyObject dependencyObject, string text)
	{
		ComboBox comboBox = dependencyObject as ComboBox;
		if (comboBox == null)
		{
			return;
		}
		SubEntry2 orCreateValue = _conditionalWeakTable.GetOrCreateValue(comboBox);
		orCreateValue.SetText(text);
		comboBox.IsTextSearchEnabled = false;
		if (orCreateValue.GetFlag2())
		{
			return;
		}
		orCreateValue.SetFlagBoolean(enabled: true);
		comboBox.Loaded += delegate(object value16, RoutedEventArgs e16P1)
		{
			if (value16 is ComboBox comboBox8)
			{
				ApplyComboBox(comboBox8);
			}
		};
		comboBox.DropDownOpened += delegate(object value17, EventArgs e17P1)
		{
			if (value17 is ComboBox comboBox7)
			{
				SubEntry2 orCreateValue4 = _conditionalWeakTable.GetOrCreateValue(comboBox7);
				if (comboBox7.SelectedItem != null)
				{
					orCreateValue4.SetValue(comboBox7.SelectedItem);
				}
				ApplyComboBox(comboBox7);
				ResetState(comboBox7);
			}
		};
		comboBox.DropDownClosed += delegate(object value18, EventArgs e18P1)
		{
			ComboBox comboBox6 = value18 as ComboBox;
			if (comboBox6 != null)
			{
				SubEntry2 orCreateValue3 = _conditionalWeakTable.GetOrCreateValue(comboBox6);
				orCreateValue3.SetFlag2(enabled: false);
				if (comboBox6.SelectedItem == null && orCreateValue3.GetValue() != null)
				{
					comboBox6.SelectedItem = orCreateValue3.GetValue();
				}
				else if (comboBox6.SelectedItem != null)
				{
					orCreateValue3.SetValue(comboBox6.SelectedItem);
				}
				ApplyComboBox3(comboBox6);
				comboBox6.Dispatcher.BeginInvoke((Action)delegate
				{
					ResetState2(comboBox6);
				}, DispatcherPriority.ContextIdle);
			}
		};
		comboBox.GotKeyboardFocus += delegate(object value19, KeyboardFocusChangedEventArgs e19P1)
		{
			if (value19 is ComboBox comboBox5)
			{
				UpdateUi2(comboBox5, flag: true);
			}
		};
		comboBox.PreviewMouseLeftButtonDown += delegate(object value20, MouseButtonEventArgs e20P1)
		{
			if (value20 is ComboBox comboBox4 && !comboBox4.IsKeyboardFocusWithin && Validate(e20P1.OriginalSource))
			{
				comboBox4.Focus();
				UpdateUi2(comboBox4, flag: true);
				e20P1.Handled = true;
			}
		};
		comboBox.PreviewKeyDown += delegate(object value21, KeyEventArgs e21P1)
		{
			if (value21 is ComboBox comboBox3)
			{
				if (e21P1.Key == Key.Escape)
				{
					ResetState2(comboBox3);
					ApplyComboBox3(comboBox3);
					comboBox3.IsDropDownOpen = false;
					e21P1.Handled = true;
				}
				else if (e21P1.Key == Key.Down && !comboBox3.IsDropDownOpen)
				{
					comboBox3.IsDropDownOpen = true;
					e21P1.Handled = true;
				}
			}
		};
		comboBox.SelectionChanged += delegate(object value22, SelectionChangedEventArgs e22P1)
		{
			if (value22 is ComboBox comboBox2 && comboBox2.SelectedItem != null)
			{
				SubEntry2 orCreateValue2 = _conditionalWeakTable.GetOrCreateValue(comboBox2);
				if (!orCreateValue2.GetFlag3() || !comboBox2.IsDropDownOpen)
				{
					orCreateValue2.SetValue(comboBox2.SelectedItem);
					ApplyComboBox3(comboBox2);
				}
			}
		};
		comboBox.Dispatcher.BeginInvoke((Action)delegate
		{
			ApplyComboBox(comboBox);
		}, DispatcherPriority.Loaded);
	}

	private static void ApplyComboBox(ComboBox comboBox)
	{
		comboBox.ApplyTemplate();
		if (!(comboBox.Template.FindName("PART_EditableTextBox", comboBox) is TextBox textBox))
		{
			return;
		}
		SubEntry2 orCreateValue = _conditionalWeakTable.GetOrCreateValue(comboBox);
		if (orCreateValue.GetTextBox() != textBox)
		{
			orCreateValue.SetTextBox(textBox);
			textBox.TextChanged += delegate
			{
				ApplyComboBox2(comboBox);
			};
		}
	}

	private static void ApplyComboBox2(ComboBox comboBox)
	{
		SubEntry2 orCreateValue = _conditionalWeakTable.GetOrCreateValue(comboBox);
		if (orCreateValue.GetFlag4() || string.IsNullOrWhiteSpace(orCreateValue.GetText()))
		{
			return;
		}
		ApplyComboBox(comboBox);
		if (orCreateValue.GetTextBox() != null)
		{
			string text = orCreateValue.GetTextBox().Text ?? string.Empty;
			if (!orCreateValue.GetFlag3() && comboBox.SelectedItem != null)
			{
				orCreateValue.SetValue(comboBox.SelectedItem);
			}
			orCreateValue.SetFlag2(enabled: true);
			ResetState(comboBox);
			ResetStateComboBox(comboBox, text);
			if (!comboBox.IsDropDownOpen)
			{
				comboBox.IsDropDownOpen = true;
			}
			UpdateUi3(comboBox, text);
			UpdateUiComboBox(comboBox);
		}
	}

	private static void ResetState(ComboBox comboBox)
	{
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(comboBox.ItemsSource);
		if (defaultView == null)
		{
			return;
		}
		SubEntry2 orCreateValue = _conditionalWeakTable.GetOrCreateValue(comboBox);
		if (orCreateValue.GetFlag())
		{
			return;
		}
		orCreateValue.GetList().Clear();
		foreach (SortDescription sortDescription in defaultView.SortDescriptions)
		{
			orCreateValue.GetList().Add(sortDescription);
		}
		if (defaultView is ListCollectionView listCollectionView)
		{
			orCreateValue.SetComparer(listCollectionView.CustomSort);
		}
		orCreateValue.SetFlag(enabled: true);
	}

	private static void ResetStateComboBox(ComboBox comboBox, string text)
	{
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(comboBox.ItemsSource);
		if (defaultView == null)
		{
			return;
		}
		SubEntry2 orCreateValue = _conditionalWeakTable.GetOrCreateValue(comboBox);
		string text2 = orCreateValue.GetText();
		using (defaultView.DeferRefresh())
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				ResetStateCollectionView(defaultView, orCreateValue);
			}
			else if (defaultView is ListCollectionView listCollectionView)
			{
				listCollectionView.CustomSort = null;
				defaultView.SortDescriptions.Clear();
				listCollectionView.CustomSort = new SubEntry(text2, text);
			}
			else
			{
				defaultView.SortDescriptions.Clear();
				defaultView.SortDescriptions.Add(new SortDescription(text2, ListSortDirection.Ascending));
			}
		}
	}

	private static void ResetState2(ComboBox comboBox)
	{
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(comboBox.ItemsSource);
		if (defaultView == null)
		{
			return;
		}
		_conditionalWeakTable.TryGetValue(comboBox, out var value);
		using (defaultView.DeferRefresh())
		{
			defaultView.Filter = null;
			if (value != null)
			{
				ResetStateCollectionView(defaultView, value);
			}
			else
			{
				defaultView.SortDescriptions.Clear();
			}
		}
	}

	private static void UpdateUiComboBox(ComboBox comboBox)
	{
		comboBox.Dispatcher.BeginInvoke((Action)delegate
		{
			if (comboBox.Template.FindName("Popup", comboBox) is Popup popup && popup.Child != null)
			{
				Compute<ScrollViewer>(popup.Child)?.ScrollToTop();
			}
		}, DispatcherPriority.ContextIdle);
	}

	private static void ResetStateCollectionView(ICollectionView collectionView, SubEntry2 subEntry2)
	{
		ListCollectionView listCollectionView = null;
		if (collectionView is ListCollectionView listCollectionView2)
		{
			listCollectionView = listCollectionView2;
			listCollectionView.CustomSort = null;
		}
		collectionView.SortDescriptions.Clear();
		if (listCollectionView != null)
		{
			listCollectionView.CustomSort = subEntry2.GetComparer();
			if (subEntry2.GetComparer() != null)
			{
				return;
			}
		}
		if (subEntry2.GetList().Count == 0)
		{
			return;
		}
		foreach (SortDescription item in subEntry2.GetList())
		{
			collectionView.SortDescriptions.Add(item);
		}
	}

	private static void UpdateUi2(ComboBox comboBox, bool flag)
	{
		ApplyComboBox(comboBox);
		if (flag)
		{
			ResetState(comboBox);
			comboBox.IsDropDownOpen = true;
		}
		comboBox.Dispatcher.BeginInvoke((Action)delegate
		{
			ApplyComboBox(comboBox);
			TextBox textBox = _conditionalWeakTable.GetOrCreateValue(comboBox).GetTextBox();
			if (textBox != null)
			{
				Keyboard.Focus(textBox);
				textBox.SelectAll();
			}
		}, DispatcherPriority.Input);
	}

	private static void UpdateUi3(ComboBox comboBox, string text)
	{
		SubEntry2 orCreateValue = _conditionalWeakTable.GetOrCreateValue(comboBox);
		TextBox textBox = orCreateValue.GetTextBox();
		if (textBox == null)
		{
			return;
		}
		ApplySubEntry2(orCreateValue, textBox, text);
		comboBox.Dispatcher.BeginInvoke((Action)delegate
		{
			ApplyComboBox(comboBox);
			TextBox textBox2 = _conditionalWeakTable.GetOrCreateValue(comboBox).GetTextBox();
			if (textBox2 != null)
			{
				ApplySubEntry2(_conditionalWeakTable.GetOrCreateValue(comboBox), textBox2, text);
			}
		}, DispatcherPriority.Input);
	}

	private static void ApplySubEntry2(SubEntry2 subEntry2, TextBox textBox, string text2)
	{
		subEntry2.SetFlag3(enabled: true);
		try
		{
			if (textBox.Text != text2)
			{
				textBox.Text = text2;
			}
			textBox.Select(text2.Length, 0);
			textBox.CaretIndex = text2.Length;
		}
		finally
		{
			subEntry2.SetFlag3(enabled: false);
		}
	}

	private static void ApplyComboBox3(ComboBox comboBox)
	{
		SubEntry2 orCreateValue = _conditionalWeakTable.GetOrCreateValue(comboBox);
		if (comboBox.SelectedItem != null && !string.IsNullOrWhiteSpace(orCreateValue.GetText()))
		{
			ApplyComboBox(comboBox);
			string text = FormatText(comboBox.SelectedItem, orCreateValue.GetText());
			if (orCreateValue.GetTextBox() != null && !string.IsNullOrEmpty(text))
			{
				ApplySubEntry2(orCreateValue, orCreateValue.GetTextBox(), text);
			}
		}
	}

	private static bool Validate(object value)
	{
		DependencyObject dependencyObject = value as DependencyObject;
		if (dependencyObject == null)
		{
			return false;
		}
		while (true)
		{
			if (dependencyObject != null)
			{
				if (dependencyObject is TextBox textBox && textBox.Name == "PART_EditableTextBox")
				{
					break;
				}
				dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
				continue;
			}
			return false;
		}
		return true;
	}

	private static T Compute<T>(DependencyObject dependencyObject) where T : DependencyObject
	{
		if (dependencyObject == null)
		{
			return null;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(dependencyObject);
		int num = 0;
		T val;
		while (true)
		{
			if (num < childrenCount)
			{
				DependencyObject child = VisualTreeHelper.GetChild(dependencyObject, num);
				if (!(child is T result))
				{
					val = Compute<T>(child);
					if (val != null)
					{
						break;
					}
					num++;
					continue;
				}
				return result;
			}
			return null;
		}
		return val;
	}

	private static string FormatText(object value, string text)
	{
		string text2;
		if (value != null && !string.IsNullOrEmpty(text))
		{
			PropertyInfo property = value.GetType().GetProperty(text, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
			if ((object)property != null)
			{
				object value2 = property.GetValue(value, null);
				if (value2 != null)
				{
					text2 = value2.ToString();
					if (text2 != null)
					{
						goto IL_003c;
					}
				}
			}
			text2 = string.Empty;
			goto IL_003c;
		}
		return string.Empty;
		IL_003c:
		return text2;
	}
}
