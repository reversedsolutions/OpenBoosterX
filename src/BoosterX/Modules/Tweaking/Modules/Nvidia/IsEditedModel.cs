using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BoosterX.Core;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class IsEditedModel : ObservableViewModelBase
{
	private static readonly uint[] _values = new uint[2] { 277041154u, 277041157u };

	private readonly List<uint> _allowedNumericValues = new List<uint>();

	private bool _isEdited;

	private string _numericInputText = string.Empty;

	private IValueModel2 _currentValue;

	public IValueModel2 CurrentValue2;

	public bool IsEdited
	{
		get
		{
			return _isEdited;
		}
		set
		{
			_isEdited = value;
			OnPropertyChanged("IsEdited");
		}
	}

	public string GroupName { get; set; }

	public string Description { get; set; } = "No description..";


	public List<IValueModel2> Values { get; set; }

	public bool IsNumericInputSetting { get; private set; }

	public Visibility NumericTextBoxVisibility
	{
		get
		{
			if (!IsNumericInputSetting)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility NumericComboBoxVisibility
	{
		get
		{
			if (!IsNumericInputSetting)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public IReadOnlyList<uint> AllowedNumericValues => _allowedNumericValues;

	public uint? NumericMin { get; private set; }

	public uint? NumericMax { get; private set; }

	public string NumericToolTip
	{
		get
		{
			if (IsNumericInputSetting && NumericMin.HasValue && NumericMax.HasValue)
			{
				return LocalizationService.GetString("MinimumShort") + " " + NumericMin.Value + "\n" + LocalizationService.GetString("MaximumShort") + " " + NumericMax.Value;
			}
			return string.Empty;
		}
	}

	public string NumericInputText
	{
		get
		{
			return _numericInputText;
		}
		set
		{
			_numericInputText = value ?? string.Empty;
			OnPropertyChanged("NumericInputText");
		}
	}

	public IValueModel2 CurrentValue
	{
		get
		{
			return _currentValue;
		}
		set
		{
			if (CurrentValue2 == null)
			{
				CurrentValue2 = value;
			}
			_currentValue = value;
			SetNumericInputText(value);
			OnPropertyChanged("CurrentValue");
		}
	}

	public IValueModel2 DefaultValue { get; set; }

	public SettingTextLocModel SettingItem { get; set; }

	public DescriptionModel SettingMeta { get; set; }

	public IsEditedModel(SettingItemRecord settingItemRecord, bool flag)
	{
		IsEdited = false;
		GroupName = LocalizationService.GetString(settingItemRecord.GetText());
		SettingItem = settingItemRecord.SettingItem;
		SettingMeta = settingItemRecord.GetDescriptionModel();
		Values = (flag ? settingItemRecord.Values : settingItemRecord.Values.Where((IValueModel2 valueModel23) => !valueModel23.GetText().StartsWith("0x")).ToList());
		DefaultValue = (CurrentValue = settingItemRecord.CurrentValue);
		RunAction3();
		if (!string.IsNullOrEmpty(SettingMeta.Description))
		{
			Description = SettingMeta.Description;
		}
	}

	public string FormatText(IValueModel2 valueModel2)
	{
		if (valueModel2 == null)
		{
			return string.Empty;
		}
		string text = valueModel2.GetText() ?? string.Empty;
		if (!Matches())
		{
			return LocalizationService.GetString(text);
		}
		if (TryGetValue(valueModel2, text, out var text2))
		{
			return text2;
		}
		string value = FormatTextString(text);
		if (string.IsNullOrWhiteSpace(value))
		{
			return LocalizationService.GetString(text);
		}
		return LocalizationService.GetString(value);
	}

	public void RunAction2()
	{
		SetNumericInputText(CurrentValue);
	}

	private void RunAction3()
	{
		DescriptionModel settingMeta = SettingMeta;
		if (settingMeta == null)
		{
			return;
		}
		NVDRS_SETTING_TYPE? nullable = settingMeta.GetNullable();
		if (((nullable.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE) & nullable.HasValue) && ContainsItem())
		{
			List<uint> list = Values.Select((IValueModel2 valueModel24) => valueModel24.Compute()).OfType<uint>().Distinct()
				.OrderBy((uint value5) => value5)
				.ToList();
			if (list.Count >= 2)
			{
				_allowedNumericValues.AddRange(list);
				IsNumericInputSetting = true;
				NumericMin = list.First();
				NumericMax = list.Last();
				RunAction2();
			}
		}
	}

	private bool ContainsItem()
	{
		if (SettingItem != null && _values.Contains(SettingItem.GetUInt32()))
		{
			return true;
		}
		DescriptionModel settingMeta = SettingMeta;
		object obj;
		if (settingMeta != null)
		{
			obj = settingMeta.GetText3();
			if (obj != null)
			{
				goto IL_0049;
			}
		}
		obj = SettingItem?.GetText();
		goto IL_0049;
		IL_0049:
		string text = (string)obj;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		return text.IndexOf("Frame Rate Limiter", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private bool Matches()
	{
		if (SettingItem != null && SettingItem.GetUInt32() == 284810369)
		{
			return true;
		}
		DescriptionModel settingMeta = SettingMeta;
		object obj;
		if (settingMeta != null)
		{
			obj = settingMeta.GetText3();
			if (obj != null)
			{
				goto IL_0044;
			}
		}
		obj = SettingItem?.GetText();
		goto IL_0044;
		IL_0044:
		string text = (string)obj;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		return text.Equals("Preferred OpenGL GPU", StringComparison.OrdinalIgnoreCase);
	}

	private bool TryGetValue(IValueModel2 valueModel2, string text, out string text2)
	{
		text2 = null;
		string text3 = FormatTextString(text).ToUpperInvariant();
		string text4 = WmiQueryHelper3.FormatText(text);
		if (!string.IsNullOrWhiteSpace(text4))
		{
			text2 = text4;
			return true;
		}
		if (!text3.Contains("AUTO") && !text3.Contains("DEFAULT") && (!(valueModel2.Compute() is uint num) || num != 16))
		{
			if (!text3.Contains("INTEGRATED") && !text3.Contains("IGPU"))
			{
				object obj = valueModel2.Compute();
				if (!(obj is uint) || (uint)obj != 0)
				{
					if (!text3.Contains("ENABLE") && !text3.Contains("DISCRETE") && !text3.Contains("DGPU") && !text3.Contains("NVIDIA") && !text3.Contains("HIGH_PERFORMANCE") && (!(valueModel2.Compute() is uint num2) || num2 != 1))
					{
						if (valueModel2.Compute() is uint num3 && num3 != 0 && num3 != 16)
						{
							text2 = WmiQueryHelper3.GetText();
							if (string.IsNullOrWhiteSpace(text2))
							{
								text2 = FormatText2("NvidiaPreferredGpuFallbackNvidia", "NVIDIA GPU");
							}
							return true;
						}
						return false;
					}
					text2 = WmiQueryHelper3.GetText();
					if (string.IsNullOrWhiteSpace(text2))
					{
						text2 = FormatText2("NvidiaPreferredGpuFallbackNvidia", "NVIDIA GPU");
					}
					return true;
				}
			}
			text2 = FormatText2("NvidiaPreferredGpuIntegrated", "Integrated graphics");
			return true;
		}
		text2 = FormatText2("NvidiaPreferredGpuAutoSelect", "Auto-select");
		return true;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = value.Trim();
		if (!text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		int num = text.IndexOf(' ');
		if (num >= 0 && num + 1 < text.Length)
		{
			return text.Substring(num + 1).Trim();
		}
		return text;
	}

	private static string FormatText2(string value, string text)
	{
		string @string = LocalizationService.GetString(value);
		if (string.Equals(@string, value, StringComparison.Ordinal))
		{
			return text;
		}
		return @string;
	}

	private void SetNumericInputText(IValueModel2 valueModel2)
	{
		if (IsNumericInputSetting)
		{
			object obj = valueModel2?.Compute();
			if (obj is uint)
			{
				NumericInputText = ((uint)obj).ToString();
			}
		}
	}
}
