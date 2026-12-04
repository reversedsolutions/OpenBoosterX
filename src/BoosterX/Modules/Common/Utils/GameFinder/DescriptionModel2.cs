using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using Material.Icons;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal sealed class DescriptionModel2 : ObservableViewModelBase
{
	private readonly Action _callback;

	private Int64Handler2 _isPolicyEnabled;

	private bool? _isEnabled = false;

	private NameModel11 _selectedOption;

	private double _statusOpacity = 1.0;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly MaterialIconKindManager2 _materialIconKindManager2;

	public string Name => LocalizationService.GetString(GetMaterialIconKindManager2().GetText2());

	public string Description
	{
		get
		{
			string @string;
			object obj;
			if (GetMaterialIconKindManager2().GetBoosterXOptionKind13() == (BoosterXOptionKind13)1 && !GetMaterialIconKindManager2().IsValidInt64(_isPolicyEnabled?.GetNullable()))
			{
				@string = LocalizationService.GetString("SteamLauncherBuildUnverified");
				Int64Handler2 isPolicyEnabled = _isPolicyEnabled;
				if (isPolicyEnabled != null)
				{
					long? nullable = isPolicyEnabled.GetNullable();
					if (nullable.HasValue)
					{
						obj = nullable.GetValueOrDefault().ToString(CultureInfo.InvariantCulture);
						if (obj != null)
						{
							goto IL_0080;
						}
					}
				}
				obj = "?";
				goto IL_0080;
			}
			return LocalizationService.GetString(GetMaterialIconKindManager2().GetText2() + "Desc");
			IL_0080:
			return string.Format(@string, obj, GetMaterialIconKindManager2().GetNumber2());
		}
	}

	public MaterialIconKind Icon => GetMaterialIconKindManager2().GetMaterialIconKind();

	public Visibility ProVisibility => Visibility.Collapsed;

	public Visibility ToggleVisibility
	{
		get
		{
			if (!GetMaterialIconKindManager2().Validate())
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility SelectionVisibility
	{
		get
		{
			if (!GetMaterialIconKindManager2().Validate())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ActionVisibility => Visibility.Collapsed;

	public RelayCommand ActionCommand => null;

	public string ActionText => string.Empty;

	public MaterialIconKind ActionIcon => MaterialIconKind.Cog;

	public bool IsActionEnabled => false;

	public bool IsPolicyEnabled
	{
		get
		{
			if (GetMaterialIconKindManager2().IsValidInt642(_isPolicyEnabled?.GetNullable()))
			{
				return GetMaterialIconKindManager2().IsValidInt643(_isPolicyEnabled?.GetNullable());
			}
			return false;
		}
	}

	public ObservableCollection<NameModel11> Options { get; }

	public NameModel11 SelectedOption
	{
		get
		{
			return _selectedOption;
		}
		set
		{
			if (GetMaterialIconKindManager2().Validate() && IsPolicyEnabled && value != null && SetProperty(ref _selectedOption, value, "SelectedOption", null, Array.Empty<string>()))
			{
				CancelOperationAsync().ApplyTask(flag: false);
				_callback();
			}
		}
	}

	public bool? IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (!GetMaterialIconKindManager2().Validate() && IsPolicyEnabled && value.HasValue && SetProperty(ref _isEnabled, value, "IsEnabled", null, Array.Empty<string>()))
			{
				RunActionString(new string[2] { "IsToggleChecked", "ToggleText" });
				CancelOperationAsync().ApplyTask(flag: false);
				_callback();
			}
		}
	}

	public bool? IsToggleChecked
	{
		get
		{
			return IsEnabled;
		}
		set
		{
			IsEnabled = value;
		}
	}

	public Style CheckBoxStyle => LocalizationService.GetStyle("OutlinedStateToggleStyle");

	public string ToggleText
	{
		get
		{
			if (!IsEnabled.GetValueOrDefault())
			{
				return LocalizationService.GetString("add");
			}
			return LocalizationService.GetString("cancel");
		}
	}

	public string StatusText
	{
		get
		{
			if (IsPolicyEnabled)
			{
				if (string.IsNullOrWhiteSpace(GetText()))
				{
					return string.Empty;
				}
				return LocalizationService.GetString("SteamLauncherWillAdd");
			}
			if (!string.IsNullOrWhiteSpace(GetMaterialIconKindManager2().FormatText(_isPolicyEnabled?.GetNullable())))
			{
				return GetMaterialIconKindManager2().FormatText(_isPolicyEnabled?.GetNullable());
			}
			return LocalizationService.GetString("Unavailable");
		}
	}

	public Brush StatusForeground => VisualUtils.mainColor;

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		private set
		{
			SetProperty(ref _statusOpacity, value, "StatusOpacity", null, Array.Empty<string>());
		}
	}

	internal DescriptionModel2(MaterialIconKindManager2 materialIconKindManager2, Action callback)
	{
		_materialIconKindManager2 = materialIconKindManager2;
		_callback = callback;
		Options = new ObservableCollection<NameModel11>(materialIconKindManager2.GetReadOnlyList().Select((CoreItem13 coreItem133) => new NameModel11(coreItem133)));
		_selectedOption = Options.FirstOrDefault();
	}

	internal MaterialIconKindManager2 GetMaterialIconKindManager2()
	{
		return _materialIconKindManager2;
	}

	internal string GetText()
	{
		if (!IsPolicyEnabled)
		{
			return null;
		}
		if (!GetMaterialIconKindManager2().Validate())
		{
			if (!IsEnabled.GetValueOrDefault())
			{
				return null;
			}
			return GetMaterialIconKindManager2().GetText4();
		}
		return SelectedOption?.GetText();
	}

	internal void RunActionBoolean(bool enabled)
	{
		if (GetMaterialIconKindManager2().ValidateBoolean(enabled))
		{
			if (GetMaterialIconKindManager2().Validate())
			{
				SelectedOption = Options.FirstOrDefault();
			}
			else
			{
				IsEnabled = (enabled ? GetMaterialIconKindManager2().GetFlag2() : GetMaterialIconKindManager2().GetFlag());
			}
		}
	}

	internal void RunAction2()
	{
		if (GetMaterialIconKindManager2().Validate())
		{
			SelectedOption = Options.FirstOrDefault();
		}
		else
		{
			IsEnabled = false;
		}
	}

	internal void ApplyInt64Handler2(Int64Handler2 int64Handler2)
	{
		_isPolicyEnabled = int64Handler2;
		if (!IsPolicyEnabled)
		{
			_isEnabled = false;
			_selectedOption = Options.FirstOrDefault();
		}
		RunActionString(new string[8] { "Description", "IsPolicyEnabled", "IsEnabled", "IsToggleChecked", "ToggleText", "SelectedOption", "SelectedArgument", "StatusText" });
	}

	private async Task CancelOperationAsync()
	{
		_cts.Cancel();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		try
		{
			await DoubleHelper3.ApplyDoubleAsyncDouble(CalculateValue, SetStatusOpacity, RunAction3, token);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
	}

	private double CalculateValue()
	{
		return StatusOpacity;
	}

	private void SetStatusOpacity(double value)
	{
		StatusOpacity = value;
	}

	private void RunAction3()
	{
		RunActionString(new string[2] { "StatusText", "StatusForeground" });
	}
}
