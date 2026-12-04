using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Media.Imaging;
using FamFamFam.Flags.Wpf;

namespace BoosterX.Core;

internal sealed class LanguageCatalog
{
	public sealed class CodeItem : ObservableViewModelBase
	{
		private string _code;

		private BitmapSource _code2;

		public string Code
		{
			get
			{
				return _code;
			}
			set
			{
				_code = value;
				OnPropertyChanged("Code");
				if (_code2 == null)
				{
					if (_code2 == null)
					{
						_code2 = new CountryIdToFlagImageSourceConverter().Convert(value.Split('-').Last().ToLower(), null, null, null) as BitmapImage;
					}
					OnPropertyChanged("Icon");
				}
			}
		}

		public BitmapSource Icon => _code2;

		public string Name { get; set; }

		public CodeItem(string value, string text)
		{
			Name = value;
			Code = text;
		}
	}

	private static ObservableCollection<CodeItem> _items;

	public static ObservableCollection<CodeItem> GetSupportedLanguages()
	{
		if (_items != null)
		{
			return _items;
		}
		_items = new ObservableCollection<CodeItem>
		{
			new CodeItem("English", "en-US"),
			new CodeItem("Русский", "ru-RU"),
			new CodeItem("Українська", "uk-UA"),
			new CodeItem("Deutsch", "de-DE"),
			new CodeItem("Español", "es-ES"),
			new CodeItem("Français", "fr-FR"),
			new CodeItem("日本語", "ja-JP"),
			new CodeItem("한국어", "ko-KR"),
			new CodeItem("ह\u093fन\u094dद\u0940", "hi-IN"),
			new CodeItem("Türkçe", "tr-TR"),
			new CodeItem("العربية", "ar-SA"),
			new CodeItem("中文 (简体)", "zh-CN"),
			new CodeItem("繁體中文", "zh-TW"),
			new CodeItem("Português (Brasil)", "pt-BR"),
			new CodeItem("Português (Portugal)", "pt-PT"),
			new CodeItem("Polski", "pl-PL"),
			new CodeItem("Latviešu", "lv-LV"),
			new CodeItem("Svenska", "sv-SE"),
			new CodeItem("Italiano", "it-IT"),
			new CodeItem("Nederlands", "nl-NL"),
			new CodeItem("Čeština", "cs-CZ"),
			new CodeItem("ไทย", "th-TH"),
			new CodeItem("Tiếng Việt", "vi-VN"),
			new CodeItem("Bahasa Indonesia", "id-ID"),
			new CodeItem("עברית", "he-IL"),
			new CodeItem("ব\u09be\u0982ল\u09be", "bn-BD"),
			new CodeItem("Kiswahili", "sw-KE"),
			new CodeItem("اردو", "ur-PK")
		};
		return _items;
	}
}
