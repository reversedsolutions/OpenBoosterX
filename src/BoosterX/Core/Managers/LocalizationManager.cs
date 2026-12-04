using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media;

namespace BoosterX.Core;

internal sealed class LocalizationManager
{
	public delegate void CultureInfoHandler(CultureInfo formatProvider);

	private CultureInfoHandler _cultureInfoHandler;

	private static LocalizationManager _localizationManager;

	private static readonly Dictionary<string, string> _cache = new Dictionary<string, string>
	{
		{ "kk", "ru-RU" },
		{ "be", "ru-RU" },
		{ "uz", "ru-RU" },
		{ "ky", "ru-RU" },
		{ "tg", "ru-RU" },
		{ "et", "ru-RU" },
		{ "lv", "ru-RU" },
		{ "lt", "ru-RU" },
		{ "te", "hi-IN" },
		{ "ta", "hi-IN" },
		{ "mr", "hi-IN" },
		{ "kn", "hi-IN" },
		{ "gu", "hi-IN" },
		{ "pa", "hi-IN" },
		{ "ml", "hi-IN" },
		{ "or", "hi-IN" },
		{ "as", "hi-IN" },
		{ "no", "sv-SE" },
		{ "da", "sv-SE" },
		{ "fi", "sv-SE" },
		{ "fa", "ar-SA" },
		{ "ar", "ar-SA" }
	};

	private LocalizationManager()
	{
	}

	public void Subscribe(CultureInfoHandler cultureInfoHandler)
	{
		CultureInfoHandler cultureInfoHandler2 = _cultureInfoHandler;
		CultureInfoHandler cultureInfoHandler3;
		do
		{
			cultureInfoHandler3 = cultureInfoHandler2;
			CultureInfoHandler value = (CultureInfoHandler)Delegate.Combine(cultureInfoHandler3, cultureInfoHandler);
			cultureInfoHandler2 = Interlocked.CompareExchange(ref _cultureInfoHandler, value, cultureInfoHandler3);
		}
		while ((object)cultureInfoHandler2 != cultureInfoHandler3);
	}

	public void Unsubscribe(CultureInfoHandler cultureInfoHandler)
	{
		CultureInfoHandler cultureInfoHandler2 = _cultureInfoHandler;
		CultureInfoHandler cultureInfoHandler3;
		do
		{
			cultureInfoHandler3 = cultureInfoHandler2;
			CultureInfoHandler value = (CultureInfoHandler)Delegate.Remove(cultureInfoHandler3, cultureInfoHandler);
			cultureInfoHandler2 = Interlocked.CompareExchange(ref _cultureInfoHandler, value, cultureInfoHandler3);
		}
		while ((object)cultureInfoHandler2 != cultureInfoHandler3);
	}

	public static LocalizationManager GetInstance()
	{
		if (_localizationManager == null)
		{
			_localizationManager = new LocalizationManager();
		}
		return _localizationManager;
	}

	public FlowDirection GetFlowDirection()
	{
		switch (LocalizationService.GetString("CurrentLocalization"))
		{
		default:
			return FlowDirection.LeftToRight;
		case "ar-SA":
		case "he-IL":
		case "ur-PK":
			return FlowDirection.RightToLeft;
		}
	}

	public void RunAction()
	{
		if (AppSettings.Stored.GetLanguage() != null && !(AppSettings.Stored.GetLanguage() == string.Empty))
		{
			RunAction2(AppSettings.Stored.GetLanguage());
		}
		else
		{
			RunAction2(CultureInfo.CurrentCulture.Name);
		}
	}

	public void ApplyCultureInfo(CultureInfo formatProvider)
	{
		string text2 = formatProvider.Name;
		List<string> list = LanguageCatalog.GetSupportedLanguages().Select((LanguageCatalog.CodeItem codeItem5) => codeItem5.Code).ToList();
		if (!list.Contains(text2))
		{
			try
			{
				string text = formatProvider.TwoLetterISOLanguageName;
				List<string> list2 = list.Where((string value2) => value2.StartsWith(text + "-")).ToList();
				text2 = (ByteHelper.CreateBoolean(list2) ? list2.First() : ((!_cache.TryGetValue(text, out var value3)) ? "en-US" : value3));
			}
			catch
			{
				text2 = "en-US";
			}
		}
		RunActionString(text2);
		try
		{
			AppSettings.Stored.SetLanguage(text2);
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(text2);
			AddEntry(new CultureInfo(text2));
		}
		catch
		{
			text2 = "en-US";
			AppSettings.Stored.SetLanguage(text2);
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(text2);
			AddEntry(new CultureInfo(text2));
		}
	}

	private void RunActionString(string value)
	{
		List<string> list = new InstalledFontCollection().Families.Select((System.Drawing.FontFamily fontFamily6) => fontFamily6.Name).ToList();
		System.Windows.Media.FontFamily fontFamily7 = new System.Windows.Media.FontFamily(new Uri("pack://application:,,,/BoosterX;component/"), "./Resources/Assets/Fonts/#Jost");
		System.Windows.Media.FontFamily fontFamily8 = new System.Windows.Media.FontFamily("Segoe UI");
		System.Windows.Media.FontFamily value2 = value switch
		{
			"bn-BD" => list.Contains("Vrinda") ? new System.Windows.Media.FontFamily("Vrinda") : fontFamily8,
			"ar-SA" => list.Contains("Segoe UI") ? new System.Windows.Media.FontFamily("Segoe UI") : fontFamily8,
			"zh-TW" => list.Contains("Microsoft JhengHei") ? new System.Windows.Media.FontFamily("Microsoft JhengHei") : fontFamily8,
			"th-TH" => list.Contains("Leelawadee UI") ? new System.Windows.Media.FontFamily("Leelawadee UI") : fontFamily8,
			"ur-PK" => list.Contains("Segoe UI") ? new System.Windows.Media.FontFamily("Segoe UI") : fontFamily8,
			"he-IL" => list.Contains("Segoe UI") ? new System.Windows.Media.FontFamily("Segoe UI") : fontFamily8,
			"hi-IN" => list.Contains("Nirmala UI") ? new System.Windows.Media.FontFamily("Nirmala UI") : fontFamily8,
			"zh-CN" => list.Contains("Microsoft YaHei UI") ? new System.Windows.Media.FontFamily("Microsoft YaHei UI") : fontFamily8,
			"ja-JP" => list.Contains("Meiryo UI") ? new System.Windows.Media.FontFamily("Meiryo UI") : fontFamily8,
			"ko-KR" => list.Contains("Malgun Gothic") ? new System.Windows.Media.FontFamily("Malgun Gothic") : fontFamily8,
			_ => fontFamily7,
		};
		Application.Current.Resources["GlobalFontFamily"] = value2;
	}

	public void RunAction2(string value)
	{
		ApplyCultureInfo(new CultureInfo(value));
	}

	private void AddEntry(CultureInfo formatProvider)
	{
		ResourceDictionary[] array = Application.Current.Resources.MergedDictionaries.Where((ResourceDictionary resourceDictio7) => resourceDictio7.Source?.OriginalString.StartsWith("pack://application:,,,/BoosterX;component/Resources/Dictionaries/Localization/", StringComparison.OrdinalIgnoreCase) ?? false).ToArray();
		foreach (ResourceDictionary item in array)
		{
			Application.Current.Resources.MergedDictionaries.Remove(item);
		}
		Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
		{
			Source = new Uri("pack://application:,,,/BoosterX;component/Resources/Dictionaries/Localization/ru-RU.xaml")
		});
		if (!string.Equals(formatProvider.Name, "ru-RU", StringComparison.OrdinalIgnoreCase))
		{
			Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
			{
				Source = new Uri("pack://application:,,,/BoosterX;component/Resources/Dictionaries/Localization/" + formatProvider.Name + ".xaml")
			});
		}
		_cultureInfoHandler?.Invoke(formatProvider);
	}
}
