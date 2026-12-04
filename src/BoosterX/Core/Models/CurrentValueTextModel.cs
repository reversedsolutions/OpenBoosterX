using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class CurrentValueTextModel : ObservableViewModelBase
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private Func<bool> _selector;

	private Func<TweakTypeDto, (bool, string, bool)> _factory2;

	private List<IsCurrentModel> _list;

	private IsCurrentModel _displayValues;

	private bool _isEnabled;

	private string _currentValueText;

	private bool _currentValueVisibility;

	private int _count;

	internal TweakTypeDto _tweakType;

	public string CurrentValueText
	{
		get
		{
			if (!Validate2())
			{
				return null;
			}
			return _currentValueText;
		}
	}

	public Visibility CurrentValueVisibility
	{
		get
		{
			if (!Validate2() || !_currentValueVisibility)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public IEnumerable<IsCurrentModel> DisplayValues
	{
		get
		{
			if (!Validate2() || _displayValues == null)
			{
				return Values;
			}
			return Values.Concat(new IsCurrentModel[1] { _displayValues });
		}
	}

	public string TweakType
	{
		get
		{
			if (Validate2())
			{
				return _tweakType.TweakType;
			}
			return new string('X', _tweakType.TweakType.Length);
		}
	}

	public string Path
	{
		get
		{
			if (Validate2())
			{
				return _tweakType.Path;
			}
			return new string('X', _tweakType.Path?.Length ?? 0);
		}
	}

	public string Key
	{
		get
		{
			if (Validate2())
			{
				return _tweakType.Key;
			}
			return new string('X', _tweakType.Key?.Length ?? 0);
		}
	}

	public FontFamily MyFontFamily
	{
		get
		{
			if (!Validate2())
			{
				return VisualUtils.HiddenFontFamily;
			}
			return VisualUtils.GetGlobalFontFamily();
		}
	}

	public List<IsCurrentModel> Values
	{
		get
		{
			bool isEnabled = Validate2();
			if (_list == null || _isEnabled != isEnabled)
			{
				_isEnabled = isEnabled;
				_list = (_tweakType.Values ?? new List<ValueTypesDto>()).Select((ValueTypesDto valueTypesDto7) => new IsCurrentModel(valueTypesDto7, isEnabled)).ToList();
			}
			return _list;
		}
	}

	public string Type => _tweakType?.Name;

	public string RegType => _tweakType?.REG_DWORD;

	internal CurrentValueTextModel(TweakTypeDto tweakTypeDto)
	{
		TweakTypeDto tweakTypeDto2 = default(TweakTypeDto);
		Func<bool> selector = default(Func<bool>);
		Func<TweakTypeDto, (bool, string, bool)> selector2 = default(Func<TweakTypeDto, (bool, string, bool)>);
		CtorInitHelper_1(ref tweakTypeDto2, ref selector, ref selector2, tweakTypeDto);
		CtorInitHelper_2(tweakTypeDto2, selector, selector2);
	}

	internal CurrentValueTextModel(TweakTypeDto tweakTypeDto, Func<bool> selector, Func<TweakTypeDto, (bool, string, bool)> selector2)
	{
		CtorInitHelper_2(tweakTypeDto, selector, selector2);
	}

	internal bool Validate2()
	{
		return _selector();
	}

	internal void RunAction2()
	{
		_count++;
		_currentValueVisibility = false;
		_currentValueText = null;
		_displayValues = null;
		if (_list != null)
		{
			_list.ForEach(delegate(IsCurrentModel isCurrentModel4)
			{
				isCurrentModel4.IsCurrent = false;
			});
		}
		RunAction3();
	}

	internal async Task RunSynchronizedAsync(CancellationToken cancellationToken)
	{
		RunAction2();
		int count = _count;
		if (!Validate2() || cancellationToken.IsCancellationRequested)
		{
			return;
		}
		_currentValueVisibility = true;
		bool flag;
		switch (_tweakType.TweakType)
		{
		case "MDM":
		case "REG":
		case "TASK":
		case "WABF":
		case "REG_SZ":
		case "REG_BINARY":
		case "REG_EXPAND_SZ":
		case "REG_MULTI_SZ":
		case "WEVTUTIL":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		bool flag2 = flag;
		if (_tweakType.Name == "REG" && string.IsNullOrEmpty(_tweakType.Key))
		{
			flag2 = false;
		}
		_currentValueText = LocalizationService.GetString(flag2 ? "Loading" : "JsonTweakCurrentUnsupported");
		RunAction3();
		if (!flag2)
		{
			return;
		}
		try
		{
			await _semaphore.WaitAsync(cancellationToken);
			(bool, string, bool) tuple;
			try
			{
				tuple = await Task.Run(delegate
				{
					cancellationToken.ThrowIfCancellationRequested();
					return (!Validate2()) ? (false, null, false) : _factory2(_tweakType);
				}, cancellationToken);
			}
			finally
			{
				_semaphore.Release();
			}
			if (count != _count)
			{
				return;
			}
			if (!Validate2() || cancellationToken.IsCancellationRequested)
			{
				RunAction2();
				return;
			}
			if (!tuple.Item1)
			{
				_currentValueText = LocalizationService.GetString(tuple.Item3 ? "NotFound" : "JsonTweakCurrentReadFailed");
			}
			else
			{
				_currentValueText = ((tuple.Item2 == "Null") ? LocalizationService.GetString("JsonTweakCurrentAbsent") : ((tuple.Item2 == string.Empty) ? LocalizationService.GetString("JsonTweakCurrentEmpty") : tuple.Item2?.Replace("\0", "\\0")));
				for (int i = 0; i < Values.Count; i++)
				{
					Values[i].IsCurrent = Matches(_tweakType, _tweakType.Values[i], tuple.Item2);
				}
				if (!Values.Any((IsCurrentModel isCurrentModel5) => isCurrentModel5.IsCurrent))
				{
					_displayValues = new IsCurrentModel(new ValueTypesDto
					{
						Value = _currentValueText,
						ValueTypes = new List<string>()
					}, flag: true)
					{
						IsCurrent = true
					};
				}
				_currentValueVisibility = false;
			}
			RunAction3();
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			if (count == _count)
			{
				RunAction2();
			}
		}
		catch (Exception ex2)
		{
			AppLogger.Warn("JSON tweak detail read failed (" + _tweakType.TweakType + "): " + ex2.Message);
			if (count == _count && !cancellationToken.IsCancellationRequested)
			{
				_currentValueText = LocalizationService.GetString("JsonTweakCurrentReadFailed");
				RunAction3();
			}
		}
	}

	private static (bool, string, bool) ResolveValueTuple(TweakTypeDto tweakTypeDto)
	{
		string text;
		string text2;
		string text3;
		bool flag;
		bool num = CryptoHelper.TryGetValueTweakTypeDto(tweakTypeDto, out text, out text2, out text3, out flag);
		if (!num && !flag)
		{
			AppLogger.Warn("JSON tweak detail unavailable (" + tweakTypeDto.TweakType + "): " + text3);
		}
		return (num, text, flag);
	}

	internal static bool Matches(TweakTypeDto tweakTypeDto, ValueTypesDto valueTypesDto, string text2)
	{
		string text3 = (valueTypesDto.LocValue ? LocalizationService.GetString(valueTypesDto.Value) : valueTypesDto.Value);
		if (text3 != null && text2 != null)
		{
			if (!(text3 == "Null") && !(text2 == "Null"))
			{
				if (tweakTypeDto.TweakType == "REG")
				{
					if (tweakTypeDto.Validate())
					{
						if (CryptoHelper.TryGetValue6(text3, out var text4) && CryptoHelper.TryGetValue6(text2, out var text5))
						{
							return text4 == text5;
						}
						return false;
					}
					if (TryGetValue(text3, out var count) && TryGetValue(text2, out var count2))
					{
						return count == count2;
					}
					return false;
				}
				if (tweakTypeDto.TweakType == "REG_BINARY")
				{
					return string.Equals(text3.Replace(" ", string.Empty), text2, StringComparison.OrdinalIgnoreCase);
				}
				if (tweakTypeDto.TweakType == "REG_MULTI_SZ")
				{
					return string.Equals(text3.Replace("\\0", "\0"), text2, StringComparison.Ordinal);
				}
				return CryptoHelper.Matches(tweakTypeDto, text3, text2);
			}
			return text3 == text2;
		}
		return false;
	}

	private static bool TryGetValue(string value, out uint count)
	{
		if (value.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			return uint.TryParse(value.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out count);
		}
		if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			count = (uint)result;
			return true;
		}
		return uint.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out count);
	}

	private void RunAction3()
	{
		OnPropertyChanged("CurrentValueText");
		OnPropertyChanged("CurrentValueVisibility");
		OnPropertyChanged("Values");
		OnPropertyChanged("DisplayValues");
		OnPropertyChanged("Path");
		OnPropertyChanged("Key");
		OnPropertyChanged("MyFontFamily");
	}

	private static void CtorInitHelper_1(ref TweakTypeDto tweakTypeDto, ref Func<bool> selector, ref Func<TweakTypeDto, (bool, string, bool)> selector2, TweakTypeDto tweakTypeDto2)
	{
		Func<bool> obj = () => LicenseStateStore.IsProActive();
		Func<TweakTypeDto, (bool, string, bool)> func = ResolveValueTuple;
		selector2 = func;
		Func<bool> func2 = obj;
		selector = func2;
		tweakTypeDto = tweakTypeDto2;
	}

	private void CtorInitHelper_2(TweakTypeDto tweakTypeDto, Func<bool> selector, Func<TweakTypeDto, (bool, string, bool)> selector2)
	{
		_tweakType = tweakTypeDto;
		_selector = selector;
		_factory2 = selector2;
	}
}
