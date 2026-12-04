using System;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

public sealed class RawNameModel : ObservableViewModelBase
{
	private readonly ValueTypesDto _valueTypesDto;

	private string _text;

	private string _text2;

	private SolidColorBrush _solidColorBrush;

	public string RawName => Compute2(ref _text, GetText2, "RawName");

	public string Name => Compute2(ref _text2, GetText3, "Name");

	public SolidColorBrush Foreground => Compute2(ref _solidColorBrush, GetSolidColorBrush, "Foreground");

	internal RawNameModel(ValueTypesDto valueTypesDto)
	{
		_valueTypesDto = valueTypesDto;
	}

	private T Compute2<T>(ref T item, Func<T> selector, string text2) where T : class
	{
		if (item == null)
		{
			item = selector();
			OnPropertyChanged(text2);
		}
		return item;
	}

	private string FormatText(bool enabled)
	{
		if (!_valueTypesDto.ValueName.IsNullOrEmptyOrLiteralNull())
		{
			if (!enabled)
			{
				return _valueTypesDto.ValueName;
			}
			return LocalizationService.GetString(_valueTypesDto.ValueName);
		}
		if (_valueTypesDto.ValueTypes.Contains("OWNVALUE"))
		{
			if (!enabled)
			{
				return "OWNVALUE";
			}
			return LocalizationService.GetString("OwnValue");
		}
		if (_valueTypesDto.ValueTypes.Contains("DEFAULT"))
		{
			if (!enabled)
			{
				return "DEFAULT";
			}
			return LocalizationService.GetString("default");
		}
		if (_valueTypesDto.ValueTypes.Contains("OPTIMAL"))
		{
			if (!enabled)
			{
				return "OPTIMAL";
			}
			return LocalizationService.GetString("optimal");
		}
		if (_valueTypesDto.ValueTypes.Contains("BEST"))
		{
			if (!enabled)
			{
				return "BEST";
			}
			return LocalizationService.GetString("bestest");
		}
		return _valueTypesDto.Value;
	}

	private SolidColorBrush GetSolidColorBrush()
	{
		if (_valueTypesDto.ValueTypes.Contains("OWNVALUE"))
		{
			return VisualUtils.mainColor3;
		}
		if (_valueTypesDto.ValueTypes.Contains("BEST"))
		{
			return VisualUtils.mainColor;
		}
		if (_valueTypesDto.ValueTypes.Contains("OPTIMAL"))
		{
			return VisualUtils.mainColor2;
		}
		if (_valueTypesDto.ValueTypes.Contains("OCOLORED"))
		{
			return VisualUtils.mainColor2;
		}
		if (_valueTypesDto.ValueTypes.Contains("DEFAULT"))
		{
			return VisualUtils.redColor;
		}
		return VisualUtils.mainColor2;
	}

	public bool Validate2()
	{
		return _valueTypesDto.IsEnabled5;
	}

	public bool Validate3()
	{
		return _valueTypesDto.IsEnabled4;
	}

	public bool Validate4()
	{
		return _valueTypesDto.ContainsItem2();
	}

	public string GetText()
	{
		if (Validate3())
		{
			return "BEST";
		}
		if (Validate4())
		{
			return "OPTIMAL";
		}
		return "DEFAULT";
	}

	internal void RunAction2()
	{
		_text2 = FormatText(enabled: true);
		OnPropertyChanged("Name");
	}

	private string GetText2()
	{
		return FormatText(enabled: false);
	}

	private string GetText3()
	{
		return FormatText(enabled: true);
	}
}
