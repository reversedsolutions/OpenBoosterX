using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules.Networkadapter;
using BoosterX.UI;
using Material.Icons;

namespace BoosterX.Core;

public sealed class IsSelectedDefaultModel : ObservableViewModelBase
{
	private WmiQueryService3 _wmiQueryService3;

	private IsEnabledModel2 _isEnabledModel2;

	private bool _canReset;

	private string _textBoxToolTip;

	public KeyModel3 Min2;

	private MaterialIconKind _icon = MaterialIconKind.Cog;

	private string _text = string.Empty;

	private string _selectedLabel = string.Empty;

	private readonly Dictionary<string, string> _selectedRaw = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private string _customValue = string.Empty;

	private string _text2 = string.Empty;

	private EnumMode _enumMode;

	public bool? ShowFullDescription2;

	private string _status = string.Empty;

	private SolidColorBrush _statusForeground = VisualUtils.mainColor;

	private double _statusOpacity;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	public bool IsSelectedDefault
	{
		get
		{
			if (!(SelectedLabel == DefaultLabel))
			{
				return CustomValue == _textBoxToolTip;
			}
			return true;
		}
	}

	public string DefaultLabel { get; set; }

	public string Name { get; }

	public string NameClean => Name.Replace("*", string.Empty);

	public string DisplayName { get; }

	public MaterialIconKind Icon
	{
		get
		{
			return _icon;
		}
		private set
		{
			SetProperty(ref _icon, value, "Icon", null, Array.Empty<string>());
		}
	}

	public IEnumerable<string> Values { get; }

	public string SelectedLabel
	{
		get
		{
			return _selectedLabel;
		}
		set
		{
			SetProperty(ref _selectedLabel, value, "SelectedLabel", null, Array.Empty<string>());
			RunAction2();
		}
	}

	public long? Min => Min2.GetNullable();

	public long? Max => Min2.GetNullable2();

	public long? Step => Min2.Step;

	public long? LimitText => Min2.GetNullable3();

	public string TextBoxToolTip
	{
		get
		{
			string text = (_textBoxToolTip.IsNullOrEmptyOrLiteralNull() ? LocalizationService.GetString("EmptyValue") : _textBoxToolTip);
			if (GetEnumMode() == EnumMode.Int)
			{
				return LocalizationService.GetString("MinimumShort") + " " + Min + "\n" + LocalizationService.GetString("MaximumShort") + " " + Max + "\n" + LocalizationService.GetString("StepAsNumberStep") + " " + Step + "\n" + LocalizationService.GetString("default") + " " + text;
			}
			if (GetEnumMode() == EnumMode.Edit)
			{
				return LocalizationService.GetString("SymbolsLimit") + " " + LimitText + "\n" + LocalizationService.GetString("default") + " " + text + "\n\n" + LocalizationService.GetString("PossiblyMacAddress");
			}
			return string.Empty;
		}
	}

	public string SelectedRaw
	{
		get
		{
			if (!_selectedRaw.TryGetValue(SelectedLabel, out var value))
			{
				return SelectedLabel;
			}
			return value;
		}
	}

	public string CustomValue
	{
		get
		{
			return _customValue;
		}
		set
		{
			if (GetEnumMode() == EnumMode.Edit)
			{
				SetProperty(ref _customValue, value, "CustomValue", null, Array.Empty<string>());
				RunAction2();
			}
			else
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					return;
				}
				if (!long.TryParse(value, out var result))
				{
					SetProperty(ref _customValue, _customValue, "CustomValue", null, Array.Empty<string>());
					return;
				}
				if (Min.HasValue && result < Min.Value)
				{
					result = Min.Value;
				}
				if (Max.HasValue && result > Max.Value)
				{
					result = Max.Value;
				}
				if (Step.HasValue && Step.Value > 0L)
				{
					long valueOrDefault = Min.GetValueOrDefault();
					result = valueOrDefault + (result - valueOrDefault) / Step.Value * Step.Value;
				}
				string item = result.ToString();
				SetProperty(ref _customValue, item, "CustomValue", null, Array.Empty<string>());
				RunAction2();
			}
		}
	}

	public Visibility ComboBoxVisibility
	{
		get
		{
			if (GetEnumMode() != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility TextBoxVisibility
	{
		get
		{
			if (GetEnumMode() == EnumMode.Enum)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool CanReset => _canReset;

	public bool HasChanges
	{
		get
		{
			if (!(SelectedLabel != GetText()))
			{
				return CustomValue != GetText2();
			}
			return true;
		}
	}

	public bool ShowFullDescription
	{
		get
		{
			return ShowFullDescription2 ?? AppSettings.Stored.GetAlwaysShowFullDescription().GetValueOrDefault();
		}
		set
		{
			ShowFullDescription2 = value;
			OnPropertyChanged("ShowFullDescription");
		}
	}

	public string DescriptionShort => LocalizationService.GetString(NameClean + "SimpleDesc");

	public string DescriptionLong => LocalizationService.GetString(NameClean + "DeepDesc");

	public string Recommendation => LocalizationService.GetString(NameClean + "Recommendation");

	public string Consider => LocalizationService.GetString(NameClean + "Nuances");

	public Visibility ConsiderVisibility
	{
		get
		{
			if (!(LocalizationService.GetString(NameClean + "Nuances") != NameClean + "Nuances"))
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
			OnPropertyChanged("Status");
		}
	}

	public SolidColorBrush StatusForeground
	{
		get
		{
			return _statusForeground;
		}
		set
		{
			_statusForeground = value;
			OnPropertyChanged("StatusForeground");
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		set
		{
			_statusOpacity = value;
			OnPropertyChanged("StatusOpacity");
		}
	}

	public IsSelectedDefaultModel(KeyModel3 keyModel3, IsEnabledModel2 isEnabledModel2)
	{
		Min2 = keyModel3;
		Name = keyModel3.GetText();
		DisplayName = keyModel3.DisplayName;
		DefaultLabel = keyModel3.GetText5();
		_isEnabledModel2 = isEnabledModel2;
		_textBoxToolTip = keyModel3.GetText4();
		_canReset = keyModel3.GetFlag();
		SetEnumMode(keyModel3.Type);
		if (keyModel3.GetDictionary().Count > 0)
		{
			List<string> items = (List<string>)(Values = keyModel3.GetDictionary().Values.Distinct().ToList());
			foreach (KeyValuePair<string, string> item in keyModel3.GetDictionary())
			{
				_selectedRaw[item.Value] = item.Key;
			}
			string selectedLabel;
			SetText(selectedLabel = (_selectedRaw.TryGetValue(keyModel3.GetText3(), out var _) ? keyModel3.GetText3() : (ByteHelper.Compute(items) ?? string.Empty)));
			SelectedLabel = selectedLabel;
		}
		else
		{
			Values = null;
			string selectedLabel;
			SetTextString(selectedLabel = keyModel3.GetText2());
			CustomValue = selectedLabel;
		}
		_wmiQueryService3 = new WmiQueryService3(this, isEnabledModel2);
		SetIcon();
	}

	private void SetIcon()
	{
		if (LinkNegotiationProcessHelper.Cache.TryGetValue(NameClean, out var value))
		{
			Icon = value;
		}
	}

	private string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	private string GetText2()
	{
		return _text2;
	}

	private void SetTextString(string value)
	{
		_text2 = value;
	}

	private EnumMode GetEnumMode()
	{
		return _enumMode;
	}

	private void SetEnumMode(EnumMode enumMode)
	{
		_enumMode = enumMode;
	}

	private async void RunAction2()
	{
		await Task.Run((Action)RunAction5);
	}

	private async void RunAction3()
	{
		if (HasChanges)
		{
			if (!_canReset || !IsSelectedDefault)
			{
				await UpdateAsyncString(LocalizationService.GetString("willbechanged"), VisualUtils.mainColor);
			}
			else
			{
				await UpdateAsyncString(LocalizationService.GetString("WillBeDefault"), VisualUtils.mainColor);
			}
		}
		else if (IsSelectedDefault)
		{
			await UpdateAsyncString(LocalizationService.GetString("default"), VisualUtils.grayColor);
		}
		else
		{
			await UpdateAsyncString(LocalizationService.GetString("Changed"), VisualUtils.mainColor3);
		}
	}

	public void RunAction4()
	{
		if (_canReset)
		{
			if (Values != null)
			{
				SelectedLabel = DefaultLabel;
			}
			else
			{
				CustomValue = _textBoxToolTip;
			}
		}
	}

	public async Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		await Task.Run(async delegate
		{
			if (!NavigationService.GetInstance().CreateBoolean(typeof(NetworkAdapterPage)))
			{
				_statusOpacity = 1.0;
				_statusForeground = brush;
				_status = value;
				return;
			}
			_cts.Cancel();
			_cts = new CancellationTokenSource();
			CancellationToken token = _cts.Token;
			try
			{
				while (!(StatusOpacity <= 0.0))
				{
					StatusOpacity = Math.Max(0.0, StatusOpacity - 0.1);
					await Task.Delay(10, token);
				}
				StatusForeground = brush;
				Status = value;
				while (StatusOpacity < 1.0)
				{
					StatusOpacity = Math.Min(1.0, StatusOpacity + 2.0 / 15.0);
					await Task.Delay(10, token);
				}
			}
			catch
			{
			}
		});
	}

	private void RunAction5()
	{
		if (HasChanges)
		{
			TweakQueueManager.GetInstance().ComputeString(_isEnabledModel2?.ToString() + Name, GetWmiQueryService3, null, flag3: false, flag4: true);
		}
		else
		{
			TweakQueueManager.GetInstance().ContainsItemType(typeof(WmiQueryService3), _isEnabledModel2?.ToString() + Name);
		}
		RunAction3();
	}

	private WmiQueryService3 GetWmiQueryService3()
	{
		return _wmiQueryService3;
	}
}
