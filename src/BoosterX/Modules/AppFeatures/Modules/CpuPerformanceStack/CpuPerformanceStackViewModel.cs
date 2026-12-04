using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Modules.AppFeatures.Modules.CpuPerformanceStack;

internal sealed class CpuPerformanceStackViewModel : ObservableViewModelBase
{
	private readonly BoosterX.Core.CpuPerformanceStackService _cpuPerformanceStackService;

	private readonly BoosterX.Modules.Common.Utils.Hardware.SystemManagerService _systemManagerService;

	private CancellationTokenSource _cts;

	private CancellationTokenSource _cts2;

	private int _count;

	private IReadOnlyList<TitleModel6> _sections = Array.Empty<TitleModel6>();

	private PowerPlanTitleModel2 _summary;

	private bool _isBusy;

	private string _errorMessage;

	private string _capturedAt;

	private bool _isAnalyzing;

	private bool _startAnalysisButtonText;

	private double _analysisProgress;

	private string _analysisStatus;

	private bool _showForcedDriverSettings;

	private SourcesModel3 _sourcesModel3;

	private SourcesModel2 _sourcesModel2 = new SourcesModel2();

	public RelayCommand RefreshCommand { get; }

	public RelayCommand StartAnalysisCommand { get; }

	public RelayCommand CancelAnalysisCommand { get; }

	public IReadOnlyList<TitleModel6> Sections
	{
		get
		{
			return _sections;
		}
		private set
		{
			SetProperty(ref _sections, value, "Sections", null, new string[2] { "HasData", "IsContentVisible" });
		}
	}

	public PowerPlanTitleModel2 Summary
	{
		get
		{
			return _summary;
		}
		private set
		{
			SetProperty(ref _summary, value, "Summary", null, Array.Empty<string>());
		}
	}

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		private set
		{
			if (SetProperty(ref _isBusy, value, "IsBusy", null, new string[1] { "IsContentVisible" }))
			{
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public string ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		private set
		{
			SetProperty(ref _errorMessage, value, "ErrorMessage", null, new string[1] { "HasError" });
		}
	}

	public string CapturedAt
	{
		get
		{
			return _capturedAt;
		}
		private set
		{
			SetProperty(ref _capturedAt, value, "CapturedAt", null, Array.Empty<string>());
		}
	}

	public bool IsAnalyzing
	{
		get
		{
			return _isAnalyzing;
		}
		private set
		{
			if (SetProperty(ref _isAnalyzing, value, "IsAnalyzing", null, new string[1] { "IsAnalysisIdle" }))
			{
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public double AnalysisProgress
	{
		get
		{
			return _analysisProgress;
		}
		private set
		{
			SetProperty(ref _analysisProgress, value, "AnalysisProgress", null, Array.Empty<string>());
		}
	}

	public string AnalysisStatus
	{
		get
		{
			return _analysisStatus;
		}
		private set
		{
			SetProperty(ref _analysisStatus, value, "AnalysisStatus", null, Array.Empty<string>());
		}
	}

	public bool ShowForcedDriverSettings
	{
		get
		{
			return _showForcedDriverSettings;
		}
		private set
		{
			SetProperty(ref _showForcedDriverSettings, value, "ShowForcedDriverSettings", null, Array.Empty<string>());
		}
	}

	public string StartAnalysisButtonText => LocalizedText.Create(_startAnalysisButtonText ? "CpuStackRepeatAnalysis" : "CpuStackStartAnalysis", Array.Empty<object>()).GetText3();

	public bool IsAnalysisIdle => !IsAnalyzing;

	public bool HasData => Sections.Count > 0;

	public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

	public bool IsContentVisible
	{
		get
		{
			if (!IsBusy)
			{
				return HasData;
			}
			return false;
		}
	}

	public CpuPerformanceStackViewModel()
		: this(new BoosterX.Core.CpuPerformanceStackService(), new BoosterX.Modules.Common.Utils.Hardware.SystemManagerService())
	{
	}

	internal CpuPerformanceStackViewModel(BoosterX.Core.CpuPerformanceStackService cpuPerformanceStackService, BoosterX.Modules.Common.Utils.Hardware.SystemManagerService systemManagerService = null)
	{
		_cpuPerformanceStackService = cpuPerformanceStackService;
		_systemManagerService = systemManagerService ?? new BoosterX.Modules.Common.Utils.Hardware.SystemManagerService();
		RefreshCommand = new RelayCommand(ExecuteRefresh, CanExecuteRefresh);
		StartAnalysisCommand = new RelayCommand(ExecuteStartAnalysis, CanExecuteStartAnalysis);
		CancelAnalysisCommand = new RelayCommand(ExecuteCancelAnalysis, CanExecuteCancelAnalysis);
		AnalysisStatus = LocalizedText.Create("CpuStackAnalysisDescription", Array.Empty<object>()).GetText3();
		Summary = PowerPlanTitleModel2.GetInstance();
	}

	internal SourcesModel3 GetSourcesModel3()
	{
		return _sourcesModel3;
	}

	public async Task RefreshAsync()
	{
		int num = Interlocked.Increment(ref _count);
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		Interlocked.Exchange(ref _cts, cancellationTokenSource)?.Cancel();
		IsBusy = true;
		ErrorMessage = null;
		try
		{
			SectionsModel sectionsModel = await _cpuPerformanceStackService.ResolveSectionsModelAsyncCancellationToken(cancellationTokenSource.Token, _sourcesModel2);
			if (num == _count && !cancellationTokenSource.IsCancellationRequested)
			{
				Sections = ResolveTitleModel6(sectionsModel.Sections);
				Summary = new PowerPlanTitleModel2(sectionsModel.Summary);
				CapturedAt = LocalizedText.Create("CpuStackCapturedAtFormat", new object[1] { sectionsModel.GetDateTime().ToString("G") }).GetText3();
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[CpuPerformanceStack] Snapshot collection failed", exception);
			if (num == _count)
			{
				ErrorMessage = LocalizedText.Create("CpuStackCollectionFailed", Array.Empty<object>()).GetText3();
			}
		}
		finally
		{
			Interlocked.CompareExchange(ref _cts, null, cancellationTokenSource);
			cancellationTokenSource.Dispose();
			if (num == _count)
			{
				IsBusy = false;
			}
		}
	}

	public async Task StartAnalysisAsync()
	{
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		Interlocked.Exchange(ref _cts2, cancellationTokenSource)?.Cancel();
		IsAnalyzing = true;
		ShowForcedDriverSettings = false;
		AnalysisProgress = 0.0;
		AnalysisStatus = LocalizedText.Create("CpuStackAnalysisStarting", Array.Empty<object>()).GetText3();
		Progress<TimeSpanManager2> progress = new Progress<TimeSpanManager2>(ApplyTimeSpanManager2);
		try
		{
			LibreHardwareService.Open();
			if (!LibreHardwareService.GetBoolean())
			{
				ShowForcedDriverSettings = !AppSettings.Stored.GetForceEnableDrivers().GetValueOrDefault();
			}
			SourcesModel3 sourcesModel = await _systemManagerService.ResolveSourcesModel3Async(progress, cancellationTokenSource.Token);
			if (!cancellationTokenSource.IsCancellationRequested && _cts2 == cancellationTokenSource)
			{
				_sourcesModel3 = sourcesModel;
				_sourcesModel2 = CpuTelemetryReaderHelper.ResolveSourcesModel2(sourcesModel);
				_startAnalysisButtonText = true;
				RunActionString(new string[1] { "StartAnalysisButtonText" });
				AnalysisProgress = 100.0;
				AnalysisStatus = LocalizedText.Create("CpuStackAnalysisCompleted", Array.Empty<object>()).GetText3();
				IsAnalyzing = false;
				await RefreshAsync();
			}
		}
		catch (OperationCanceledException)
		{
			if (_cts2 == cancellationTokenSource)
			{
				AnalysisStatus = LocalizedText.Create("CpuStackAnalysisCancelled", Array.Empty<object>()).GetText3();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[CpuPerformanceStack] Observed behavior analysis failed", exception);
			if (_cts2 == cancellationTokenSource)
			{
				AnalysisStatus = LocalizedText.Create("CpuStackAnalysisFailed", Array.Empty<object>()).GetText3();
			}
		}
		finally
		{
			Interlocked.CompareExchange(ref _cts2, null, cancellationTokenSource);
			cancellationTokenSource.Dispose();
			if (_cts2 == null)
			{
				IsAnalyzing = false;
			}
		}
	}

	public void CancelAnalysis()
	{
		Volatile.Read(ref _cts2)?.Cancel();
		AnalysisStatus = LocalizedText.Create("CpuStackAnalysisRestoring", Array.Empty<object>()).GetText3();
	}

	public void CancelOperation()
	{
		Interlocked.Increment(ref _count);
		Interlocked.Exchange(ref _cts, null)?.Cancel();
		IsBusy = false;
	}

	public void RunAction2()
	{
		CancelAnalysis();
		CancelOperation();
	}

	private static string FormatText(CpuPerformanceStackOption cpuPerformanceStackOption)
	{
		switch (cpuPerformanceStackOption)
		{
		default:
			return "CpuStackAnalysisObserving";
		case (CpuPerformanceStackOption)1:
			return "CpuStackAnalysisLoad";
		case (CpuPerformanceStackOption)2:
		case (CpuPerformanceStackOption)3:
		case (CpuPerformanceStackOption)4:
		case (CpuPerformanceStackOption)5:
			return "CpuStackAnalysisPowerMode";
		case (CpuPerformanceStackOption)6:
			return "CpuStackAnalysisRestoring";
		case (CpuPerformanceStackOption)7:
			return "CpuStackAnalysisFinalizing";
		}
	}

	internal static IReadOnlyList<TitleModel6> ResolveTitleModel6(IReadOnlyList<TitleModel8> items)
	{
		if (items == null)
		{
			items = Array.Empty<TitleModel8>();
		}
		string text2 = string.Join(" ", items.Where(delegate(TitleModel8 titleModel810)
		{
			string id = titleModel810.Id;
			return (id == "cpu-topology" || id == "cpu-capabilities") ? true : false;
		}).SelectMany((TitleModel8 titleModel811) => titleModel811.Findings).Where(delegate(TitleModel15 titleModel1512)
		{
			switch (titleModel1512.Id)
			{
			default:
				return false;
			case "cpu.model":
			case "cpu.vendor":
			case "capability.cpu-signature":
				return true;
			}
		})
			.Select((TitleModel15 titleModel1513) => titleModel1513.Value.GetText3()));
		bool isEnabled2 = text2.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("GenuineIntel", StringComparison.OrdinalIgnoreCase) >= 0;
		bool isEnabled = text2.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("AuthenticAMD", StringComparison.OrdinalIgnoreCase) >= 0;
		TitleModel8[] source = items.Where((TitleModel8 titleModel82) => titleModel82.Id != "intel-stack" || !isEnabled).Where((TitleModel8 titleModel83) => titleModel83.Id != "amd-stack" || !isEnabled2).ToArray();
		List<TitleModel6> list = new List<TitleModel6>();
		string[] array = new string[3] { "control-verdict", "diagnostics-recommendations", "observed-behavior" };
		foreach (string text in array)
		{
			TitleModel8 titleModel1514 = source.FirstOrDefault((TitleModel8 titleModel817) => titleModel817.Id == text);
			if (titleModel1514 != null)
			{
				list.Add(new TitleModel6(titleModel1514));
			}
		}
		list.AddRange(source.Where(delegate(TitleModel8 titleModel814)
		{
			bool flag;
			switch (titleModel814.Id)
			{
			default:
				flag = false;
				break;
			case "control-verdict":
			case "diagnostics-recommendations":
			case "observed-behavior":
				flag = true;
				break;
			}
			return !flag;
		}).Select((TitleModel8 titleModel815) => new TitleModel6(titleModel815)));
		return list;
	}

	private void ExecuteRefresh(object value)
	{
		RefreshAsync();
	}

	private bool CanExecuteRefresh(object value)
	{
		if (!IsBusy)
		{
			return !IsAnalyzing;
		}
		return false;
	}

	private void ExecuteStartAnalysis(object value)
	{
		StartAnalysisAsync();
	}

	private bool CanExecuteStartAnalysis(object value)
	{
		if (!IsBusy)
		{
			return !IsAnalyzing;
		}
		return false;
	}

	private void ExecuteCancelAnalysis(object value)
	{
		CancelAnalysis();
	}

	private bool CanExecuteCancelAnalysis(object value)
	{
		return IsAnalyzing;
	}

	private void ApplyTimeSpanManager2(TimeSpanManager2 timeSpanManager2)
	{
		AnalysisProgress = Math.Min(100.0, 100.0 * timeSpanManager2.GetTimeSpan().TotalMilliseconds / BoosterX.Modules.Common.Utils.Hardware.SystemManagerService.Duration.TotalMilliseconds);
		AnalysisStatus = LocalizedText.Create(FormatText(timeSpanManager2.GetCpuPerformanceStackOption()), Array.Empty<object>()).GetText3();
	}
}
