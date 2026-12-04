using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BoosterX.Core;

internal sealed class LocalizationService
{
	private static Dictionary<string, string> _cache;

	public static void ClearCache()
	{
		_cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (Application.Current?.Resources == null)
		{
			return;
		}
		foreach (System.Collections.DictionaryEntry resource in Application.Current.Resources)
		{
			if (resource.Key is string key && resource.Value is string value)
			{
				_cache[key] = value;
			}
		}
	}

	public static void BindText(TextBlock textBlock, string text)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			try
			{
				string text2;
				if (text.IsNullOrEmptyOrLiteralNull())
				{
					textBlock.Text = string.Empty;
				}
				else if (ClientConfigManifestService.GetInstance().TryGetValue(text, out text2))
				{
					textBlock.Text = text2;
				}
				else
				{
					textBlock.SetResourceReference(TextBlock.TextProperty, text);
				}
			}
			catch
			{
			}
		});
	}

	public static string GetString(string value)
	{
		try
		{
			if (ClientConfigManifestService.GetInstance().TryGetValue(value, out var text))
			{
				return text;
			}
			string text2 = Application.Current.TryFindResource(value) as string;
			if (text2.IsNullOrEmptyOrLiteralNull())
			{
				return value;
			}
			return text2;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static Style GetStyle(string value)
	{
		Style style = new Style();
		Application.Current.Dispatcher.Invoke(delegate
		{
			style = Application.Current.FindResource(value) as Style;
		});
		return style;
	}

	public static DrawingImage GetDrawingImage(string value)
	{
		DrawingImage drawingImage = new DrawingImage();
		Application.Current.Dispatcher.Invoke(delegate
		{
			drawingImage = Application.Current.FindResource(value) as DrawingImage;
		});
		return drawingImage;
	}

	public static object GetResource(string value)
	{
		object state = new object();
		Application.Current.Dispatcher.Invoke(delegate
		{
			state = Application.Current.FindResource(value);
		});
		return state;
	}
}
