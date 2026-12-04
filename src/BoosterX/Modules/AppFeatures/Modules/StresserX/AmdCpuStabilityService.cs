using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.StresserX;

internal sealed class AmdCpuStabilityService : ObservableViewModelBase
{
	private readonly BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.AmdCpuStabilityService _amdCpuStabilityService = new BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.AmdCpuStabilityService();

	private CancellationTokenSource _canCancel;

	private Task _task;

	private CanRunSmokeModel _canRunSmokeModel;

	private bool _isBusy;

	private string _resultText;

	private string _text;

	private BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel _cpuNameModel;

	private string _text2;

	private readonly Func<CanRunSmokeModel> _selector;

	public string TopologyAvailabilityText => GetText() ?? LocalizationService.GetString("AmdActionTopologyReady");

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		private set
		{
			SetProperty(ref _isBusy, value, "IsBusy", null, new string[5] { "CanCheckTopology", "CanRunSmoke", "CanRunAllCore", "CanCancel", "SmokeAvailabilityText" });
		}
	}

	public bool CanCheckTopology => GetText() == null;

	public bool CanRunSmoke => GetText2() == null;

	public bool CanRunAllCore => GetText2() == null;

	public bool CanCancel
	{
		get
		{
			if (IsBusy)
			{
				return _canCancel != null;
			}
			return false;
		}
	}

	public bool HasResult => !string.IsNullOrWhiteSpace(ResultText);

	public string SmokeAvailabilityText => GetText2() ?? LocalizationService.GetString("AmdCpuStabilitySmokeReady");

	public string ResultText
	{
		get
		{
			return _resultText;
		}
		private set
		{
			SetProperty(ref _resultText, value, "ResultText", null, new string[1] { "HasResult" });
		}
	}

	public bool CanRunStresserX => GetText() == null;

	public string StresserXAvailabilityText => GetText() ?? LocalizationService.GetString("AmdStresserXReady");

	internal AmdCpuStabilityService(Func<CanRunSmokeModel> selector = null)
	{
		_selector = selector;
	}

	internal void RunActionString(string value, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		_cpuNameModel = cpuNameModel;
		if (!(_text == value))
		{
			_text = value;
			_canRunSmokeModel = null;
			RunAction2();
		}
	}

	internal Task<CanRunSmokeModel> ResolveCanRunSmokeModelAsync(CancellationToken cancellationToken)
	{
		return ResolveCanRunSmokeModelAsyncCancellationToken(cancellationToken, flag: false);
	}

	internal async Task<CanRunSmokeModel> ResolveCanRunSmokeModelAsyncCancellationToken(CancellationToken cancellationToken, bool flag)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (!flag && (_canRunSmokeModel?.CanRunSmoke ?? false))
		{
			return _canRunSmokeModel;
		}
		string text = _text;
		BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel = _cpuNameModel;
		CanRunSmokeModel canRunSmokeModel = await Task.Run(_selector ?? ((Func<CanRunSmokeModel>)(() => _amdCpuStabilityService.ResolveCanRunSmokeModel(cpuNameModel))), cancellationToken);
		cancellationToken.ThrowIfCancellationRequested();
		if (text != _text)
		{
			throw new InvalidOperationException("TopologyContextChanged");
		}
		_canRunSmokeModel = canRunSmokeModel;
		RunAction2();
		return canRunSmokeModel;
	}

	internal void RunAction2()
	{
		string text = TopologyAvailabilityText + "; " + SmokeAvailabilityText;
		if (_text2 != text)
		{
			_text2 = text;
			AppLogger.Info("[AmdCpuStability] availability=" + text);
		}
		OnPropertyChanged("CanCheckTopology");
		OnPropertyChanged("CanRunStresserX");
		OnPropertyChanged("StresserXAvailabilityText");
		OnPropertyChanged("CanRunSmoke");
		OnPropertyChanged("CanRunAllCore");
		OnPropertyChanged("TopologyAvailabilityText");
		OnPropertyChanged("SmokeAvailabilityText");
	}

	private string GetText()
	{
		string text = AmdOperationHelper.GetText();
		if (text == null)
		{
			if (!IsBusy)
			{
				if (Validate2())
				{
					return null;
				}
				return LocalizationService.GetString("AmdActionDeveloperOnly");
			}
			return LocalizationService.GetString("AmdActionBusyLocal");
		}
		return string.Format(LocalizationService.GetString("AmdActionBusy"), LocalizationService.GetString(text));
	}

	private string GetText2()
	{
		string text = GetText();
		string @string;
		string text2;
		if (text == null)
		{
			if (_canRunSmokeModel != null)
			{
				if (_canRunSmokeModel.CanRunSmoke)
				{
					return null;
				}
				@string = LocalizationService.GetString("AmdCpuStabilitySmokeBlocked");
				text2 = _canRunSmokeModel.GetText();
				if (text2 == null)
				{
					BaselineModel baselineModel = _canRunSmokeModel.GetBaselineModel();
					if (baselineModel != null)
					{
						text2 = baselineModel.GetText();
						if (text2 != null)
						{
							goto IL_006f;
						}
					}
					text2 = _canRunSmokeModel.Status.ToString();
				}
				goto IL_006f;
			}
			text = LocalizationService.GetString("AmdCpuStabilityRunTopologyFirst");
		}
		return text;
		IL_006f:
		return string.Format(@string, text2);
	}

	internal async Task CleanupResourcesAsync()
	{
		if (!CanCheckTopology)
		{
			return;
		}
		using IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdActionTopology", null);
		if (disposable == null)
		{
			return;
		}
		IsBusy = true;
		ResultText = LocalizationService.GetString("AmdCpuStabilityTopologyRunning");
		Task<CanRunSmokeModel> task = (Task<CanRunSmokeModel>)(_task = ResolveCanRunSmokeModelAsync(CancellationToken.None));
		try
		{
			_canRunSmokeModel = await task;
			AmdCpuStabilityService amdCpuStabilityService = this;
			string @string = LocalizationService.GetString("AmdCpuStabilityTopologyResult");
			object[] obj = new object[7]
			{
				_canRunSmokeModel.Status,
				_canRunSmokeModel.GetNormalizedCoreIndexModelManager()?.GetReadOnlyList().Count ?? 0,
				_canRunSmokeModel.GetNormalizedCoreIndexModelManager()?.CreateGroupModel().Count ?? 0,
				_canRunSmokeModel.CalculateValue2(),
				(_canRunSmokeModel.GetNormalizedCoreIndexModelManager()?.GetFlag() ?? false) ? "Validated" : "Rejected",
				_canRunSmokeModel.CalculateValue3(),
				null
			};
			BaselineModel baselineModel = _canRunSmokeModel.GetBaselineModel();
			object obj2;
			if (baselineModel != null)
			{
				obj2 = baselineModel.Status.ToString();
				if (obj2 != null)
				{
					goto IL_01c4;
				}
			}
			obj2 = "Unavailable";
			goto IL_01c4;
			IL_01c4:
			obj[6] = obj2;
			amdCpuStabilityService.ResultText = string.Format(@string, obj);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdCpuTopology] Unexpected diagnostics failure", exception);
			ResultText = LocalizationService.GetString("AmdCpuStabilityUnexpectedFailure");
		}
		finally
		{
			if (_task == task)
			{
				_task = null;
			}
			IsBusy = false;
			OnPropertyChanged("CanRunSmoke");
			OnPropertyChanged("CanRunAllCore");
			OnPropertyChanged("SmokeAvailabilityText");
		}
	}

	internal async Task CleanupResourcesAsync2()
	{
		if (!CanRunSmoke)
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource = (_canCancel = new CancellationTokenSource());
		IsBusy = true;
		ResultText = LocalizationService.GetString("AmdCpuStabilitySmokeRunning");
		Task<StatusModel3> task = (Task<StatusModel3>)(_task = _amdCpuStabilityService.ResolveStatusModel3Async(_canRunSmokeModel, cancellationTokenSource.Token, "UI:StabilitySmoke_Click"));
		try
		{
			StatusModel3 statusModel = await task;
			AmdCpuStabilityService amdCpuStabilityService = this;
			string @string = LocalizationService.GetString("AmdCpuStabilitySmokeResult");
			object[] obj = new object[8]
			{
				statusModel.Status,
				statusModel.GetReadOnlyList().Count,
				null,
				null,
				null,
				null,
				null,
				null
			};
			float? single = statusModel.GetSingle();
			object obj2;
			if (single.HasValue)
			{
				obj2 = single.GetValueOrDefault().ToString("F1");
				if (obj2 != null)
				{
					goto IL_0145;
				}
			}
			obj2 = "-";
			goto IL_0145;
			IL_01a4:
			object obj3;
			obj[6] = obj3;
			obj[7] = statusModel.GetFlag();
			amdCpuStabilityService.ResultText = string.Format(@string, obj);
			return;
			IL_0145:
			obj[2] = obj2;
			obj[3] = statusModel.CreateInt64();
			obj[4] = statusModel.CreateInt32();
			obj[5] = statusModel.CreateInt322();
			double? @double = statusModel.GetDouble();
			if (@double.HasValue)
			{
				obj3 = @double.GetValueOrDefault().ToString("F0");
				if (obj3 != null)
				{
					goto IL_01a4;
				}
			}
			obj3 = "-";
			goto IL_01a4;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdCpuStability] Unexpected smoke failure", exception);
			ResultText = LocalizationService.GetString("AmdCpuStabilityUnexpectedFailure");
		}
		finally
		{
			if (_task == task)
			{
				_task = null;
			}
			if (_canCancel == cancellationTokenSource)
			{
				_canCancel = null;
			}
			cancellationTokenSource.Dispose();
			IsBusy = false;
		}
	}

	internal async Task CleanupResourcesAsync3()
	{
		if (!CanRunAllCore)
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource = (_canCancel = new CancellationTokenSource());
		IsBusy = true;
		ResultText = LocalizationService.GetString("AmdCpuStabilityAllCoreRunning");
		Task<CoresModel2> task = (Task<CoresModel2>)(_task = _amdCpuStabilityService.ResolveCoresModel2Async(_canRunSmokeModel, cancellationTokenSource.Token, "UI:StabilityAllCore_Click"));
		try
		{
			CoresModel2 coresModel = await task;
			AmdCpuStabilityService amdCpuStabilityService = this;
			string @string = LocalizationService.GetString("AmdCpuStabilityAllCoreResult");
			object[] obj = new object[12]
			{
				coresModel.Status,
				coresModel.CreateInt32(),
				coresModel.Cores.Count,
				coresModel.CalculateValue2(),
				coresModel.CreateInt322(),
				coresModel.GetTimeSpan().TotalSeconds.ToString("F0"),
				null,
				null,
				null,
				null,
				null,
				null
			};
			float? single = coresModel.GetSingle();
			object obj2;
			if (single.HasValue)
			{
				obj2 = single.GetValueOrDefault().ToString("F1");
				if (obj2 != null)
				{
					goto IL_0190;
				}
			}
			obj2 = "-";
			goto IL_0190;
			IL_0190:
			obj[6] = obj2;
			obj[7] = coresModel.CreateInt64();
			obj[8] = coresModel.CreateInt323();
			obj[9] = coresModel.GetReadOnlyList().Count;
			obj[10] = coresModel.GetFlag();
			obj[11] = coresModel.GetFlag2();
			amdCpuStabilityService.ResultText = string.Format(@string, obj);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdCpuStability] Unexpected all-core validation failure", exception);
			ResultText = LocalizationService.GetString("AmdCpuStabilityUnexpectedFailure");
		}
		finally
		{
			if (_task == task)
			{
				_task = null;
			}
			if (_canCancel == cancellationTokenSource)
			{
				_canCancel = null;
			}
			cancellationTokenSource.Dispose();
			IsBusy = false;
		}
	}

	internal void CancelOperation()
	{
		_canCancel?.Cancel();
	}

	internal async Task CleanupResourcesAsync4()
	{
		if (!CanRunStresserX)
		{
			return;
		}
		CancellationTokenSource cts = new CancellationTokenSource();
		try
		{
			_canCancel = cts;
			IsBusy = true;
			string text2 = Path.Combine(DisabledDevicesService.Text10, "StresserX-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + ".jsonl");
			string text = null;
			Progress<string> progress = new Progress<string>(delegate(string value8)
			{
				text = value8;
				ResultText = value8;
			});
			Task<bool> task = (Task<bool>)(_task = Task.Run(() => StresserXHelper.ValidateAsync(text2, cts.Token, progress, flag3: false, flag4: false), cts.Token));
			try
			{
				bool flag = await task;
				ResultText = string.Format(LocalizationService.GetString("AmdStresserXResult"), flag, text2) + Environment.NewLine + text;
			}
			catch (Exception ex)
			{
				AppLogger.WarnString("[StresserX] Diagnostic could not start", ex);
				ResultText = ex.Message;
			}
			finally
			{
				_task = null;
				_canCancel = null;
				IsBusy = false;
				RunAction2();
			}
		}
		finally
		{
			if (cts != null)
			{
				((IDisposable)cts).Dispose();
			}
		}
	}

	internal async Task CancelOperationAsync()
	{
		_canCancel?.Cancel();
		Task task = _task;
		if (task != null)
		{
			await task;
		}
	}

	private static bool Validate2()
	{
		return false;
	}
}
