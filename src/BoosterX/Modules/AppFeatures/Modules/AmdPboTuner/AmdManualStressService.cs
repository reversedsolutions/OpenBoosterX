using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StresserX;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdManualStressService : ObservableViewModelBase
{
	internal sealed class SubEntry
	{
		public Stopwatch Stopwatch;

		public CpuSetTopologyService CpuSetTopologyService;

		public LocalClosure LocalClosure;
	}

	[CompilerGenerated]
	internal sealed class LocalClosure
	{
		public AmdManualStressService AmdManualStressService;

		public CancellationToken CancellationToken;

		public int Count;

		public Action<SingleManager5> Callback;

		public TimeSpan Duration;

		public KindModel7[] KindModel7Array;

		public IntegerMode IntegerMode;

		public CanRunSmokeModel CanRunSmokeModel;

		public Action<DateTimeManager5> Callback2;

		internal void ApplyDateTimeManager5(DateTimeManager5 dateTimeManage18)
		{
			if (AmdManualStressService.IsRunning && !CancellationToken.IsCancellationRequested && Count == AmdManualStressService._count)
			{
				AmdManualStressService.Metrics[9].Value = FormatTextSingle(dateTimeManage18?.GetNullable(), "MHz");
			}
		}
	}

	private CancellationTokenSource _cts;

	private Task _task;

	private bool _isRunning;

	private bool _canStart;

	private int _targetMode;

	private int _workloadIndex;

	private string _durationMinutes = "5";

	private bool _useSmt;

	private LabelModel4 _selectedCore;

	private float? _amount;

	private string _status = LocalizationService.GetString("AmdPboManualReady");

	private string _elapsedText = "00:00";

	private double _progress;

	private int _count;

	private bool _isPreparing;

	private bool _hasResult;

	private string _errors = "—";

	private string _whea = "—";

	public ObservableCollection<LabelModel4> Cores { get; } = new ObservableCollection<LabelModel4>();


	public ObservableCollection<LabelModel2> Metrics { get; } = new ObservableCollection<LabelModel2>
	{
		new LabelModel2("AmdPboTemperature"),
		new LabelModel2("AmdPboMonitorMaximum"),
		new LabelModel2("AmdPboMonitorLoad"),
		new LabelModel2("AmdPboEffectiveClock"),
		new LabelModel2("AmdPboMonitorClock"),
		new LabelModel2("AmdPboMonitorPpt"),
		new LabelModel2("AmdPboMonitorTdc"),
		new LabelModel2("AmdPboMonitorEdc"),
		new LabelModel2("AmdPboMonitorPackage"),
		new LabelModel2("AmdPboMonitorTargetClock", flag: false)
	};


	public bool IsRunning
	{
		get
		{
			return _isRunning;
		}
		private set
		{
			SetProperty(ref _isRunning, value, "IsRunning", null, new string[6] { "CanStart", "CanEdit", "IsActive", "CanClear", "CanInvokePrimary", "PrimaryActionText" });
		}
	}

	public bool IsPreparing
	{
		get
		{
			return _isPreparing;
		}
		internal set
		{
			SetProperty(ref _isPreparing, value, "IsPreparing", null, new string[6] { "CanStart", "CanEdit", "IsActive", "CanClear", "CanInvokePrimary", "PrimaryActionText" });
		}
	}

	public bool IsActive
	{
		get
		{
			if (!IsRunning)
			{
				return IsPreparing;
			}
			return true;
		}
	}

	public bool CanEdit => !IsActive;

	public bool HasResult
	{
		get
		{
			return _hasResult;
		}
		private set
		{
			SetProperty(ref _hasResult, value, "HasResult", null, new string[1] { "CanClear" });
		}
	}

	public bool CanClear
	{
		get
		{
			if (HasResult)
			{
				return !IsActive;
			}
			return false;
		}
	}

	public bool CanInvokePrimary
	{
		get
		{
			if (!IsActive)
			{
				return CanStart;
			}
			return true;
		}
	}

	public string PrimaryActionText => LocalizationService.GetString(IsActive ? "AmdPboManualStop" : "AmdPboManualStart");

	public bool CanStart
	{
		get
		{
			if (_canStart && !IsActive)
			{
				return GetText() == null;
			}
			return false;
		}
	}

	public string InputError
	{
		get
		{
			string text = GetText();
			if (text == null)
			{
				return null;
			}
			return LocalizationService.GetString(text);
		}
	}

	public bool HasInputError => GetText() != null;

	public string PlannedDurationText
	{
		get
		{
			if (GetText() == null && (TargetMode != 2 || Cores.Count > 0) && TryGetValue(DurationMinutes, out var timeout))
			{
				return string.Format(LocalizationService.GetString("AmdPboManualPlanDuration"), (TargetMode != 2) ? 1 : Cores.Count, (int)timeout.TotalMinutes * ((TargetMode != 2) ? 1 : Cores.Count));
			}
			return null;
		}
	}

	public bool IsCoreSelectionVisible => TargetMode == 1;

	public bool CanSelectSmt => WorkloadIndex != 2;

	public int TargetMode
	{
		get
		{
			return _targetMode;
		}
		set
		{
			SetProperty(ref _targetMode, value, "TargetMode", RunAction2, new string[1] { "IsCoreSelectionVisible" });
		}
	}

	public int WorkloadIndex
	{
		get
		{
			return _workloadIndex;
		}
		set
		{
			if (!SetProperty(ref _workloadIndex, value, "WorkloadIndex", null, Array.Empty<string>()))
			{
				return;
			}
			if (value == 2)
			{
				UseSmt = false;
				if (TargetMode == 0)
				{
					TargetMode = 2;
				}
			}
			OnPropertyChanged("CanSelectSmt");
			RunAction2();
		}
	}

	public bool UseSmt
	{
		get
		{
			return _useSmt;
		}
		set
		{
			SetProperty(ref _useSmt, value, "UseSmt", RunAction2, Array.Empty<string>());
		}
	}

	public string DurationMinutes
	{
		get
		{
			return _durationMinutes;
		}
		set
		{
			SetProperty(ref _durationMinutes, value, "DurationMinutes", RunAction2, Array.Empty<string>());
		}
	}

	public LabelModel4 SelectedCore
	{
		get
		{
			return _selectedCore;
		}
		set
		{
			SetProperty(ref _selectedCore, value, "SelectedCore", RunAction2, Array.Empty<string>());
		}
	}

	public string Status
	{
		get
		{
			return _status;
		}
		private set
		{
			SetProperty(ref _status, value, "Status", null, Array.Empty<string>());
		}
	}

	public string ElapsedText
	{
		get
		{
			return _elapsedText;
		}
		private set
		{
			SetProperty(ref _elapsedText, value, "ElapsedText", null, Array.Empty<string>());
		}
	}

	public double Progress
	{
		get
		{
			return _progress;
		}
		private set
		{
			SetProperty(ref _progress, value, "Progress", null, Array.Empty<string>());
		}
	}

	public string Errors
	{
		get
		{
			return _errors;
		}
		private set
		{
			SetProperty(ref _errors, value, "Errors", null, Array.Empty<string>());
		}
	}

	public string Whea
	{
		get
		{
			return _whea;
		}
		private set
		{
			SetProperty(ref _whea, value, "Whea", null, Array.Empty<string>());
		}
	}

	private string GetText()
	{
		if (!TryGetValue(DurationMinutes, out var _))
		{
			return "AmdPboManualInvalidDuration";
		}
		int workloadIndex = WorkloadIndex;
		string result;
		if ((workloadIndex < 0 || workloadIndex > 6) ? true : false)
		{
			result = "AmdPboManualInvalidWorkload";
		}
		else
		{
			int targetMode = TargetMode;
			bool flag = ((targetMode < 0 || targetMode > 2) ? true : false);
			result = ((flag || (TargetMode == 1 && !Cores.Contains(SelectedCore))) ? "AmdPboManualInvalidTarget" : ((WorkloadIndex != 2 || (TargetMode != 0 && !UseSmt)) ? null : "AmdPboManualHighBoostConstraint"));
		}
		return result;
	}

	private void RunAction2()
	{
		RunActionString(new string[5] { "CanStart", "CanInvokePrimary", "InputError", "HasInputError", "PlannedDurationText" });
	}

	internal static bool TryGetValue(string value, out TimeSpan timeout)
	{
		int result;
		bool flag = int.TryParse(value, out result) && result >= 1 && result <= 60;
		timeout = (flag ? TimeSpan.FromMinutes(result) : TimeSpan.Zero);
		return flag;
	}

	internal void RunActionBoolean(bool enabled)
	{
		if (_canStart != enabled)
		{
			_canStart = enabled;
			OnPropertyChanged("CanStart");
			OnPropertyChanged("CanInvokePrimary");
		}
	}

	internal void RunAction3()
	{
		RunAction6();
		IsPreparing = true;
		Status = LocalizationService.GetString("AmdPboManualPreparing");
	}

	internal void RunAction4()
	{
		HasResult = true;
		Status = LocalizationService.GetString("AmdPboManualUnavailable");
	}

	internal void RunAction5()
	{
		HasResult = true;
		Status = LocalizationService.GetString("AmdPboManualResultCancelled");
	}

	internal void RunAction6()
	{
		if (!IsActive)
		{
			_count++;
			HasResult = false;
			Status = LocalizationService.GetString("AmdPboManualReady");
			ElapsedText = "00:00";
			Progress = 0.0;
			string errors = (Whea = "—");
			Errors = errors;
			Metrics[9].Value = "—";
		}
	}

	internal void SetSelectedCore(NormalizedCoreIndexModelManager input)
	{
		int? count = SelectedCore?.GetNumber();
		Cores.Clear();
		foreach (NormalizedCoreIndexModel readOnly in input.GetReadOnlyList())
		{
			ObservableCollection<LabelModel4> cores = Cores;
			LabelModel4 labelModel411 = new LabelModel4();
			labelModel411.SetNumber(readOnly.NormalizedCoreIndex);
			labelModel411.Label = ((!readOnly.CcdIndex.HasValue || !readOnly.CoreIndexWithinCcd.HasValue) ? $"Core {readOnly.NormalizedCoreIndex}" : $"CCD {readOnly.CcdIndex} · Core {readOnly.CoreIndexWithinCcd}");
			cores.Add(labelModel411);
		}
		SelectedCore = Cores.FirstOrDefault((LabelModel4 labelModel410) => labelModel410.GetNumber() == count) ?? Cores.FirstOrDefault();
		RunAction2();
	}

	internal void ApplySingleManager5(SingleManager5 singleManager5)
	{
		if (singleManager5 != null)
		{
			if (singleManager5.GetNullable9().HasValue)
			{
				_amount = Math.Max(_amount ?? singleManager5.GetNullable9().Value, singleManager5.GetNullable9().Value);
			}
			Metrics[0].Value = FormatTextSingle(singleManager5.GetNullable9(), "°C");
			Metrics[1].Value = FormatTextSingle(_amount, "°C");
			Metrics[2].Value = FormatTextSingle(singleManager5.GetNullable4(), "%");
			Metrics[3].Value = FormatTextSingle(singleManager5.GetNullable10(), "MHz");
			Metrics[5].Value = FormatText(singleManager5.GetNullable5(), singleManager5.GetNullable(), "W");
			Metrics[6].Value = FormatText(singleManager5.GetNullable6(), singleManager5.GetNullable2(), "A");
			Metrics[7].Value = FormatText(singleManager5.GetNullable7(), singleManager5.GetNullable3(), "A");
			Metrics[8].Value = FormatTextSingle(singleManager5.GetNullable8(), "W");
			Metrics[4].Value = FormatTextSingle(singleManager5.GetNullable11(), "MHz");
		}
	}

	internal static string FormatText(float? value, float? amount, string text2)
	{
		if (value.HasValue && amount > 0f)
		{
			return $"{value:F1} / {amount:F0} {text2} · {value / amount * 100f:F0}%";
		}
		return FormatTextSingle(value, text2);
	}

	private static string FormatTextSingle(float? value, string text)
	{
		if (value.HasValue && !float.IsNaN(value.Value) && !float.IsInfinity(value.Value))
		{
			return $"{value:F1} {text}";
		}
		return "—";
	}

	internal Task ApplyCanRunSmokeModelAsync(CanRunSmokeModel canRunSmokeModel, Func<Task<bool>> selector, Func<CancellationToken, Task> selector2, Action callback, Action<SingleManager5> callback2, CancellationToken cancellationToken)
	{
		if (IsRunning)
		{
			return _task ?? Task.CompletedTask;
		}
		if (CanStart && canRunSmokeModel != null && canRunSmokeModel.CanRunSmoke)
		{
			TryGetValue(DurationMinutes, out var timeout);
			IntegerMode integerMode = ResolveIntegerMode(WorkloadIndex);
			KindModel7[] kindModel7Array = ResolveKindModel7(canRunSmokeModel.GetNormalizedCoreIndexModelManager(), TargetMode, SelectedCore?.GetNumber(), UseSmt, integerMode);
			RunAction6();
			int count = ++_count;
			_cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			IsRunning = true;
			HasResult = true;
			_amount = null;
			Progress = 0.0;
			Errors = "—";
			Whea = "—";
			Metrics[9].Value = "—";
			Status = LocalizationService.GetString("AmdPboManualPreparing");
			_task = CleanupResourcesAsync(canRunSmokeModel, kindModel7Array, timeout, integerMode, selector, selector2, callback, callback2, _cts.Token, count);
			return _task;
		}
		RunAction4();
		return Task.CompletedTask;
	}

	internal static IntegerMode ResolveIntegerMode(int value)
	{
		return value switch
		{
			0 => IntegerMode.Mixed, 
			1 => IntegerMode.Heavy, 
			2 => IntegerMode.HighBoost, 
			3 => IntegerMode.Burst, 
			4 => IntegerMode.IdleWake, 
			5 => IntegerMode.CalculationVerified, 
			6 => IntegerMode.CalculationVerifiedB, 
			_ => throw new ArgumentOutOfRangeException("index"), 
		};
	}

	internal static KindModel7[] ResolveKindModel7(NormalizedCoreIndexModelManager input, int count, int? count2, bool flag3, IntegerMode integerMode)
	{
		if (count >= 0 && count <= 2)
		{
			int? num = input?.GetReadOnlyList().Count;
			if (num.HasValue && num.GetValueOrDefault() > 0)
			{
				if (integerMode == IntegerMode.HighBoost && (count == 0 || flag3))
				{
					throw new ArgumentException("HighBoost requires one thread per physical core.");
				}
				ThreadMode threadMode = (flag3 ? ((ThreadMode)1) : ((ThreadMode)0));
				switch (count)
				{
				case 0:
					return new KindModel7[1] { flag3 ? KindModel7.GetInstance() : KindModel7.GetInstance2() };
				case 1:
					if (!input.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore15) => normalizedCore15.NormalizedCoreIndex == count2))
					{
						throw new ArgumentException("Selected core is unavailable.");
					}
					return new KindModel7[1] { KindModel7.Create(count2.Value, threadMode) };
				default:
					return input.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore16) => KindModel7.Create(normalizedCore16.NormalizedCoreIndex, threadMode)).ToArray();
				}
			}
		}
		throw new ArgumentException("Invalid manual stress target.");
	}

	private async Task CleanupResourcesAsync(CanRunSmokeModel canRunSmokeModel, KindModel7[] kindModel7Array, TimeSpan timeout, IntegerMode integerMode, Func<Task<bool>> selector, Func<CancellationToken, Task> selector2, Action callback, Action<SingleManager5> callback2, CancellationToken cancellationToken, int count9)
	{
		LocalClosure localClosure = new LocalClosure();
		localClosure.AmdManualStressService = this;
		localClosure.CancellationToken = cancellationToken;
		localClosure.Count = count9;
		localClosure.Callback = callback2;
		localClosure.Duration = timeout;
		localClosure.KindModel7Array = kindModel7Array;
		localClosure.IntegerMode = integerMode;
		localClosure.CanRunSmokeModel = canRunSmokeModel;
		bool flag = false;
		try
		{
			SubEntry subEntry2 = new SubEntry
			{
				LocalClosure = localClosure
			};
			flag = await selector();
			if (!flag)
			{
				Status = LocalizationService.GetString("AmdPboManualBusy");
				return;
			}
			using IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdPboManualTitle", null);
			if (disposable == null)
			{
				Status = LocalizationService.GetString("AmdPboManualBusy");
				return;
			}
			await selector2(subEntry2.LocalClosure.CancellationToken);
			BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel = BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel.Create(null);
			if (await Task.Run((Func<string>)nameModel.GetText, subEntry2.LocalClosure.CancellationToken) != null)
			{
				Status = LocalizationService.GetString("AmdPboManualWorkerUnavailable");
				return;
			}
			ActiveSessionService activeSessionService = new ActiveSessionService();
			if (await Task.Run((Func<VersionModel8>)activeSessionService.GetVersionModel8, subEntry2.LocalClosure.CancellationToken) != null)
			{
				Status = LocalizationService.GetString("AmdPboManualRecovery");
				return;
			}
			XmlService3 xmlService = new XmlService3();
			if (!(await Task.Run((Func<BaselineModel>)xmlService.GetBaselineModel, subEntry2.LocalClosure.CancellationToken)).Validate())
			{
				Status = LocalizationService.GetString("AmdPboManualUnavailable");
				return;
			}
			subEntry2.CpuSetTopologyService = await Task.Run(() => CpuSetTopologyService.Create(null), subEntry2.LocalClosure.CancellationToken);
			try
			{
				subEntry2.Stopwatch = Stopwatch.StartNew();
				int num = 0;
				int num2 = 0;
				for (int i = 0; i < subEntry2.LocalClosure.KindModel7Array.Length; i++)
				{
					SubEntry subEntry = subEntry2;
					subEntry.LocalClosure.CancellationToken.ThrowIfCancellationRequested();
					DateTimeManager2 dateTimeManager = WorkerStopTimeoutService.ResolveDateTimeManager2(TimeSpanManager._duration, null);
					if (dateTimeManager != null && dateTimeManager.GetNullable2().HasValue && !dateTimeManager.GetFlag() && !(dateTimeManager.GetNullable2() >= subEntry.LocalClosure.CanRunSmokeModel.GetSingleManager3().GetSingle2()))
					{
						KindModel7 kindModel7 = subEntry.LocalClosure.KindModel7Array[i];
						string text = (kindModel7.PhysicalCoreIndex.HasValue ? Cores.First((LabelModel4 labelModel42) => labelModel42.GetNumber() == kindModel7.PhysicalCoreIndex).Label : LocalizationService.GetString("AmdPboManualWholeCpu"));
						Status = string.Format(LocalizationService.GetString("AmdPboManualRunning"), text, i + 1, subEntry.LocalClosure.KindModel7Array.Length);
						Stopwatch stopwatch = Stopwatch.StartNew();
						int count10 = i;
						Progress<SingleManager5> progress = new Progress<SingleManager5>(delegate(SingleManager5 singleManager53)
						{
							if (subEntry.LocalClosure.AmdManualStressService.IsRunning && !subEntry.LocalClosure.CancellationToken.IsCancellationRequested && subEntry.LocalClosure.Count == subEntry.LocalClosure.AmdManualStressService._count)
							{
								subEntry.LocalClosure.Callback(singleManager53);
								subEntry.LocalClosure.AmdManualStressService.ElapsedText = subEntry.Stopwatch.Elapsed.ToString("hh\\:mm\\:ss");
								subEntry.LocalClosure.AmdManualStressService.Progress = Math.Min(99.0, ((double)count10 + Math.Min(1.0, stopwatch.Elapsed.TotalSeconds / subEntry.LocalClosure.Duration.TotalSeconds)) / (double)subEntry.LocalClosure.KindModel7Array.Length * 100.0);
							}
						});
						Progress<DateTimeManager5> progress2 = new Progress<DateTimeManager5>(delegate(DateTimeManager5 dateTimeManage18)
						{
							if (subEntry.LocalClosure.AmdManualStressService.IsRunning && !subEntry.LocalClosure.CancellationToken.IsCancellationRequested && subEntry.LocalClosure.Count == subEntry.LocalClosure.AmdManualStressService._count)
							{
								subEntry.LocalClosure.AmdManualStressService.Metrics[9].Value = FormatTextSingle(dateTimeManage18?.GetNullable(), "MHz");
							}
						});
						WorkerStopTimeoutService workerStopTimeoutService = new WorkerStopTimeoutService(subEntry.LocalClosure.CanRunSmokeModel.GetNormalizedCoreIndexModelManager(), xmlService, delegate
						{
							((IProgress<SingleManager5>)progress).Report(AmdPboRuntimeHelper.ResolveSingleManager52(enabled: true));
							return WorkerStopTimeoutService.ResolveDateTimeManager2(null, null);
						}, nameModel.GetFunc(), null, activeSessionService, null, (kindModel7.Kind == WholeCpuMode.PhysicalCore) ? ((Func<GroupModel, DateTimeManager5>)delegate(GroupModel groupModel5)
						{
							DateTimeManager5 dateTimeManager2 = subEntry.CpuSetTopologyService.ResolveDateTimeManager5(groupModel5);
							((IProgress<DateTimeManager5>)progress2).Report(dateTimeManager2);
							return dateTimeManager2;
						}) : null);
						WorkloadPerformanceModel workloadPerformanceModel = await Task.Run(delegate
						{
							WorkerStopTimeoutService workerStopTimeoutService2 = workerStopTimeoutService;
							KindModel7 kindModel8 = kindModel7;
							TimeSpanManager timeSpanManager = new TimeSpanManager();
							timeSpanManager.SetTimeSpan(subEntry.LocalClosure.Duration);
							timeSpanManager.SetIntegerMode(subEntry.LocalClosure.IntegerMode);
							timeSpanManager.SetText("Manual:" + subEntry.LocalClosure.IntegerMode);
							timeSpanManager.SetSingle(subEntry.LocalClosure.CanRunSmokeModel.GetSingleManager3().GetSingle());
							timeSpanManager.SetSingle2(subEntry.LocalClosure.CanRunSmokeModel.GetSingleManager3().GetSingle2());
							return workerStopTimeoutService2.RunSynchronizedAsync(kindModel8, timeSpanManager, subEntry.LocalClosure.CancellationToken, null);
						}, subEntry.LocalClosure.CancellationToken);
						num += workloadPerformanceModel.CalculationErrorCount;
						num2 += workloadPerformanceModel.WheaEvents.Count;
						Errors = num.ToString();
						Whea = (workloadPerformanceModel.WheaMonitoringAvailable ? num2.ToString() : "—");
						AppLogger.InfoInternal($"[AmdManualStress] status={workloadPerformanceModel.Status}; target={text}; duration={workloadPerformanceModel.Duration}; errors={num}; whea={num2}; reason={workloadPerformanceModel.Failure}; hardware_writes=0");
						if (workloadPerformanceModel.Status != 0)
						{
							Status = LocalizationService.GetString("AmdPboManualResult" + workloadPerformanceModel.Status);
							return;
						}
						continue;
					}
					Status = LocalizationService.GetString("AmdPboManualTelemetryBlocked");
					return;
				}
				subEntry2.LocalClosure.CancellationToken.ThrowIfCancellationRequested();
				Progress = 100.0;
				Status = LocalizationService.GetString("AmdPboManualResultPassed");
			}
			finally
			{
				if (subEntry2.CpuSetTopologyService != null)
				{
					((IDisposable)subEntry2.CpuSetTopologyService).Dispose();
				}
			}
		}
		catch (OperationCanceledException)
		{
			Status = LocalizationService.GetString("AmdPboManualResultCancelled");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdManualStress] Manual test failed", exception);
			Status = LocalizationService.GetString("AmdPboManualResultWorkerFailure");
		}
		finally
		{
			_cts?.Dispose();
			_cts = null;
			IsRunning = false;
			if (flag)
			{
				callback();
			}
		}
	}

	internal async Task UpdateAsync3()
	{
		CancelOperation();
		if (_task != null)
		{
			await _task;
		}
	}

	internal void CancelOperation()
	{
		_cts?.Cancel();
	}
}
