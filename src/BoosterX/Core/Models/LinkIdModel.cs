using System;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class LinkIdModel : ObservableViewModelBase, NameEngModel
{
	private readonly ServicesModel _linkId;

	private bool? _isEnabled;

	private int _count;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	private CoreItem19.KeyItem _category;

	private Visibility _visibility;

	public bool IsEnabled;

	private RelayCommand _runFix;

	public string LinkId => GuidHelper.FormatText2(_linkId.GetText());

	public bool Possible
	{
		get
		{
			if (!_isEnabled.HasValue)
			{
				RunAction2();
			}
			return _isEnabled.GetValueOrDefault();
		}
	}

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			_statusText = value;
			OnPropertyChanged("StatusText");
		}
	}

	public SolidColorBrush StatusColor
	{
		get
		{
			return _statusColor;
		}
		set
		{
			_statusColor = value;
			OnPropertyChanged("StatusColor");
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

	public string Name => _linkId.Name;

	public string NameEng => _linkId.GetText();

	public string SearchInfo => string.Join(", ", _linkId.Services);

	public CoreItem19.KeyItem Category => _category ?? (_category = CoreItem19.CategoriesItem2.ResolveKeyItemString(NameEng, null));

	public string CategoryKey => Category.Key;

	public MaterialIconKind CategoryIcon => Category.Icon;

	public MaterialIconKind Icon => GetMaterialIconKind();

	public Visibility Visibility
	{
		get
		{
			return _visibility;
		}
		set
		{
			_visibility = value;
			OnPropertyChanged("Visibility");
		}
	}

	public string Description => string.Concat(LocalizationService.GetString("NextServicesWillBeSetToDefault") + "\n", string.Join(", ", _linkId.Services));

	public RelayCommand RunFix => _runFix ?? (_runFix = new RelayCommand(ExecuteRunFix));

	public LinkIdModel(ServicesModel servicesModel)
	{
		_linkId = servicesModel;
	}

	public async void RunAction2()
	{
		if (Interlocked.CompareExchange(ref _count, 1, 0) != 0)
		{
			return;
		}
		try
		{
			await Task.Run((Action)RunAction3);
			OnPropertyChanged("Possible");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to check service repair availability", exception);
		}
		finally
		{
			Interlocked.Exchange(ref _count, 0);
		}
	}

	public async void RunFixString(string value, SolidColorBrush brush)
	{
		_cts.Cancel();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		try
		{
			await DoubleHelper3.ApplyDoubleAsync(CalculateValue, SetStatusOpacity, SetStatusColor, SetStatusText, value, brush, token);
		}
		catch
		{
		}
	}

	private MaterialIconKind GetMaterialIconKind()
	{
		MaterialIconKind materialIconKind = MicrosoftXboxService.ResolveMaterialIconKind(_linkId.GetText());
		if (materialIconKind == MaterialIconKind.Abacus)
		{
			return MaterialIconKind.Cogs;
		}
		return materialIconKind;
	}

	private void RunAction3()
	{
		bool? isEnabled = null;
		_linkId.Services.ForEach(delegate(string value10)
		{
			_linkId.GetObservableCollection().RunAction(delegate(WinServiceWrapperViewModelService input12)
			{
				if (string.Equals(WindowsServiceHelper.FormatTextString(input12.WinServiceViewModel.Service.ServiceName), value10, StringComparison.OrdinalIgnoreCase))
				{
					isEnabled = input12.WinServiceViewModel.Service.CurrentStartMode == ServiceStartMode.Disabled;
				}
			});
		});
		_isEnabled = isEnabled.GetValueOrDefault();
	}

	private double CalculateValue()
	{
		return StatusOpacity;
	}

	private void SetStatusOpacity(double value)
	{
		StatusOpacity = value;
	}

	private void SetStatusColor(SolidColorBrush brush)
	{
		StatusColor = brush;
	}

	private void SetStatusText(string value)
	{
		StatusText = value;
	}

	private void ExecuteRunFix(object value)
	{
		if (!IsEnabled)
		{
			IsEnabled = true;
			RunFixString(LocalizationService.GetString("Fixing"), VisualUtils.mainColor3);
			_linkId.Services.ForEach(RunActionString);
			RunFixString(LocalizationService.GetString("FixedRestartPlease"), VisualUtils.mainColor);
			IsEnabled = false;
		}
	}

	private void RunActionString(string value)
	{
		_linkId.GetObservableCollection().RunAction(async delegate(WinServiceWrapperViewModelService input2)
		{
			if (WindowsServiceHelper.FormatTextString(input2.WinServiceViewModel.Service.ServiceName).ToLower() == value.ToLower())
			{
				await Task.Run(delegate
				{
					WindowsServiceHelper.ApplyServiceModel(input2.WinServiceViewModel);
				});
			}
		});
	}
}
