using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.Modules.Common.Utils.Hardware.MemoryMsrReader;
using BoosterX.Modules.PcBenchmark.Domain;
using BoosterX.UI;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class PcBenchmarkService2 : StateModel12
{
	private static readonly object _syncRoot = new object();

	private static PcBenchmarkService2 _pcBenchmarkService2;

	private static TaskCompletionSource<bool> _taskCompletionSource;

	private readonly object _state = new object();

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly ProcessIdModelHandler _processIdModelHandler;

	private readonly EngineContractService _engineContractService;

	private readonly BenchmarkPolicyService _benchmarkPolicyService;

	private readonly PcBenchmarkService5 _pcBenchmarkService5;

	private readonly PcBenchmarkService3 _pcBenchmarkService3;

	private readonly Func<ActiveMemorySnapshot> _factory;

	private readonly Func<CancellationToken, Task<TaskEntry>> _factory2;

	private CancellationTokenSource _cancellationTokenSource;

	private State10 _state10;

	private Action<State10> _callback;

	public State10 State
	{
		get
		{
			lock (_state)
			{
				return _state10;
			}
		}
	}

	internal PcBenchmarkService2(ProcessIdModelHandler processIdModelHandler = null, EngineContractService engineContractService = null, BenchmarkPolicyService benchmarkPolicyService = null, PcBenchmarkService5 pcBenchmarkService5 = null, PcBenchmarkService3 pcBenchmarkService3 = null, Func<CancellationToken, Task<TaskEntry>> selector = null, Func<ActiveMemorySnapshot> selector2 = null)
	{
		_processIdModelHandler = processIdModelHandler ?? new ProcessIdModelHandler();
		_engineContractService = engineContractService ?? new EngineContractService(null, _processIdModelHandler);
		_benchmarkPolicyService = benchmarkPolicyService ?? new BenchmarkPolicyService(_processIdModelHandler);
		_pcBenchmarkService5 = pcBenchmarkService5 ?? new PcBenchmarkService5();
		_pcBenchmarkService3 = pcBenchmarkService3 ?? new PcBenchmarkService3();
		_factory2 = selector ?? new Func<CancellationToken, Task<TaskEntry>>(BoosterX.Core.PcBenchmarkHelper.ResolveTaskEntryAsync);
		_factory = selector2 ?? new Func<ActiveMemorySnapshot>(MemoryTimingsHelper.GetActiveMemorySnapshot);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Subscribe(Action<State10> callback)
	{
		Action<State10> action = _callback;
		Action<State10> action2;
		do
		{
			action2 = action;
			Action<State10> value = (Action<State10>)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	void StateModel12.Subscribe(Action<State10> callback)
	{

		this.Subscribe(callback);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Unsubscribe(Action<State10> callback)
	{
		Action<State10> action = _callback;
		Action<State10> action2;
		do
		{
			action2 = action;
			Action<State10> value = (Action<State10>)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	void StateModel12.Unsubscribe(Action<State10> callback)
	{

		this.Unsubscribe(callback);
	}

	internal static ActiveMemorySnapshot ResolveActiveMemorySnapshot(Func<ActiveMemorySnapshot> selector)
	{
		try
		{
			return selector() ?? ActiveMemorySnapshot.Unavailable("read-failed");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Memory timing capture failed; continuing without timings.", exception);
			return ActiveMemorySnapshot.Unavailable("read-failed");
		}
	}

	internal static bool Validate()
	{
		lock (_syncRoot)
		{
			return _pcBenchmarkService2 != null;
		}
	}

	internal static bool IsValidTimeSpan(TimeSpan timeout)
	{
		PcBenchmarkService2 pcBenchmarkService;
		Task task;
		lock (_syncRoot)
		{
			pcBenchmarkService = _pcBenchmarkService2;
			task = _taskCompletionSource?.Task;
		}
		if (pcBenchmarkService != null && task != null)
		{
			pcBenchmarkService.CancelOperation();
			try
			{
				return task.Wait(timeout);
			}
			catch (AggregateException exception)
			{
				AppLogger.WarnString("[PCBenchmark] Active run failed while application shutdown was waiting.", exception);
				return true;
			}
		}
		return true;
	}

	public ReasonModel18 GetReasonModel18()
	{
		return _engineContractService.GetReasonModel18();
	}

	ReasonModel18 StateModel12.GetReasonModel18()
	{

		return this.GetReasonModel18();
	}

	public async Task<ReasonModel18> ResolveReasonModel18Async(CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ApplyState10((State10)1);
		AppLogger.InfoInternal("[PCBenchmark] Preflight begin.");
		try
		{
			ReasonModel18 reasonModel = await _engineContractService.ResolveReasonModel18Async(cancellationToken, delegate(int value7)
			{
				AppLogger.InfoInternal("[PCBenchmark] Preflight process PID=" + value7 + ".");
			}).ConfigureAwait(continueOnCapturedContext: false);
			AppLogger.InfoInternal("[PCBenchmark] Preflight end; status=" + reasonModel.Status.ToString() + "; engine=" + (reasonModel.Version?.EngineVersion ?? "unknown") + "; protocol=" + (reasonModel.GetRawSchemaVersionDto()?.ProtocolVersion ?? "unknown") + ".");
			return reasonModel;
		}
		catch (Exception ex) when (IsValidException(ex))
		{
			AppLogger.WarnString("[PCBenchmark] Preflight failed.", ex);
			ReasonModel18 reasonModel2 = new ReasonModel18();
			bool flag = ((ex is InvalidDataException || ex is BoosterXException3) ? true : false);
			reasonModel2.Status = (flag ? SupportedMode.EngineContractUnsupported : SupportedMode.EnvironmentInvalid);
			reasonModel2.Reason = ex.Message;
			return reasonModel2;
		}
		finally
		{
			ApplyState10((State10)0);
			_semaphore.Release();
		}
	}

	Task<ReasonModel18> StateModel12.ResolveReasonModel18Async(CancellationToken cancellationToken)
	{

		return this.ResolveReasonModel18Async(cancellationToken);
	}

	public async Task<ReasonModel15> ResolveReasonModel15Async(CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ApplyState10((State10)1);
		AppLogger.InfoInternal("[PCBenchmark] Self-check begin.");
		try
		{
			ReasonModel15 reasonModel = await _engineContractService.ResolveReasonModel15Async(cancellationToken, delegate(int value8)
			{
				AppLogger.InfoInternal("[PCBenchmark] Self-check process PID=" + value8 + ".");
			}).ConfigureAwait(continueOnCapturedContext: false);
			AppLogger.InfoInternal("[PCBenchmark] Self-check end; status=" + reasonModel.Status.ToString() + "; bundle=" + (reasonModel.GetText() ?? "none") + ".");
			return reasonModel;
		}
		catch (Exception ex) when (IsValidException(ex))
		{
			AppLogger.WarnString("[PCBenchmark] Self-check failed.", ex);
			ReasonModel15 reasonModel2 = new ReasonModel15();
			bool flag = ((ex is InvalidDataException || ex is BoosterXException3) ? true : false);
			reasonModel2.Status = (flag ? SupportedMode.EngineContractUnsupported : SupportedMode.SelfCheckFailed);
			reasonModel2.Reason = ex.Message;
			return reasonModel2;
		}
		finally
		{
			ApplyState10((State10)0);
			_semaphore.Release();
		}
	}

	Task<ReasonModel15> StateModel12.ResolveReasonModel15Async(CancellationToken cancellationToken)
	{

		return this.ResolveReasonModel15Async(cancellationToken);
	}

	public async Task<StateModel2> ResolveStateModel2Async(KindModelManager kindModelManager, CancellationToken cancellationToken)
	{
		if (kindModelManager == null)
		{
			kindModelManager = new KindModelManager();
		}
		if (!_semaphore.Wait(0))
		{
			throw new InvalidOperationException("A PC Benchmark X run is already active.");
		}
		TaskEntry taskEntry = null;
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		bool flag = false;
		StateModel2 result;
		try
		{
			ApplyPcBenchmarkService2(this, taskCompletionSource);
			flag = true;
			using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			lock (_state)
			{
				_cancellationTokenSource = cancellationTokenSource;
			}
			ApplyState10((State10)1);
			AppLogger.InfoInternal("[PCBenchmark] Preflight begin for scored run.");
			ReasonModel18 reasonModel = await _engineContractService.ResolveReasonModel18Async(cancellationTokenSource.Token, delegate(int value9)
			{
				AppLogger.InfoInternal("[PCBenchmark] Preflight process PID=" + value9 + ".");
			}).ConfigureAwait(continueOnCapturedContext: false);
			if (!reasonModel.IsSupported)
			{
				ApplyState10((State10)7);
				result = ResolveStateModel2(ResolveEngineMissingMode(reasonModel.Status), 0, reasonModel.Reason, reasonModel.Error, flag4: false, reasonModel.GetAdapterIndexDto2());
			}
			else
			{
				AppLogger.InfoInternal("[PCBenchmark] Selected engine=" + reasonModel.GetExecutablePathModel().ExecutablePath + "; version=" + reasonModel.Version.EngineVersion + "; protocol=" + reasonModel.GetRawSchemaVersionDto().ProtocolVersion + ".");
				string text = null;
				if (reasonModel.GetExecutablePathModel().GetManifestVersionDto().Identity.Score == "score-model-configurable-v1" && kindModelManager.GetKindModel5().Kind != PcBenchmarkExecutionProfileKind.Custom)
				{
					text = PcBenchmarkService.GetInstance().FormatText(reasonModel.GetExecutablePathModel().GetManifestVersionDto().Identity.Score, kindModelManager.GetKindModel5().Kind);
				}
				string text2 = CryptoHelper9.EnsureDirectory(HistoryHelper.GetText3());
				NameModel nameModel = new NameModel();
				try
				{
					ApplyState10((State10)2);
					taskEntry = await _factory2(cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					ActiveMemorySnapshot activeMemorySnapshot = await Task.Run((Func<ActiveMemorySnapshot>)GetActiveMemorySnapshot, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					cancellationTokenSource.Token.ThrowIfCancellationRequested();
					List<string> list = new List<string> { "--hud", "official", "--output-dir", text2, "--cancel-event", nameModel.Name };
					list.AddRange(kindModelManager.GetKindModel5().GetString());
					if (text != null)
					{
						list.AddRange(new string[2] { "--policy", text });
					}
					if (kindModelManager.GetFlag())
					{
						list.Insert(0, "--automated");
					}
					ApplyState10((State10)3);
					AppLogger.InfoInternal("[PCBenchmark] Run start; cancellation_event=" + nameModel.Name + ".");
					ProcessIdModelHandler processIdModelHandler = _processIdModelHandler;
					TimeSpanManager3 timeSpanManager = new TimeSpanManager3();
					timeSpanManager.SetText(reasonModel.GetExecutablePathModel().ExecutablePath);
					timeSpanManager.SetTextString(reasonModel.GetExecutablePathModel().GetText());
					timeSpanManager.SetString(list);
					timeSpanManager.SetTimeSpan(kindModelManager.GetTimeSpan());
					timeSpanManager.SetAction(delegate
					{
						ApplyState10((State10)4);
						AppLogger.InfoInternal("[PCBenchmark] Cancellation event signaled.");
						nameModel.RunAction();
					});
					timeSpanManager.SetInt32(delegate(int value10)
					{
						AppLogger.InfoInternal("[PCBenchmark] Process PID=" + value10 + ".");
					});
					ProcessIdModel processIdModel = await processIdModelHandler.LaunchProcessAsync(timeSpanManager, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
					AppLogger.InfoInternal("[PCBenchmark] Process exit=" + processIdModel.GetNumber() + "; emergency=" + processIdModel.GetFlag() + ".");
					if (processIdModel.GetFlag())
					{
						ApplyState10((State10)7);
						result = ResolveStateModel2(EngineMissingMode.EmergencyTermination, processIdModel.GetNumber(), "PC Benchmark X did not stop within the cancellation grace period.", EngineContractService.ResolveErrorSchemaVersionDto(processIdModel.GetText()), flag4: true, null);
					}
					else if (processIdModel.GetNumber() != 0)
					{
						ErrorSchemaVersionDto errorSchemaVersionDto = EngineContractService.ResolveErrorSchemaVersionDto(processIdModel.GetText());
						State10 state = ((processIdModel.GetNumber() == 3) ? ((State10)8) : ((State10)7));
						ApplyState10(state);
						result = ResolveStateModel2(EngineMissingModeHelper.ResolveEngineMissingMode(processIdModel.GetNumber(), errorSchemaVersionDto), processIdModel.GetNumber(), errorSchemaVersionDto?.Error?.Message ?? ("PC Benchmark X exited with code " + processIdModel.GetNumber() + "."), errorSchemaVersionDto, flag4: false, null);
					}
					else
					{
						ApplyState10((State10)5);
						StatusDto2 statusDto = JsonConvert.DeserializeObject<StatusDto2>(processIdModel.GetText()) ?? throw new InvalidDataException("PC Benchmark X returned no completion JSON.");
						if (!string.Equals(statusDto.Status, "completed", StringComparison.Ordinal) || string.IsNullOrWhiteSpace(statusDto.RunId) || string.IsNullOrWhiteSpace(statusDto.Bundle))
						{
							throw new InvalidDataException("PC Benchmark X returned an invalid completion envelope.");
						}
						AppLogger.InfoInternal("[PCBenchmark] Finalizing run_id=" + statusDto.RunId + ".");
						ManifestVersionDtoManager manifestVersionDtoManager = await _benchmarkPolicyService.ResolveManifestVersionDtoManagerAsync(text2, statusDto.Bundle, statusDto.RunId, reasonModel.GetExecutablePathModel(), cancellationTokenSource.Token, flag5: true, flag6: false).ConfigureAwait(continueOnCapturedContext: false);
						AppLogger.InfoInternal("[PCBenchmark] Bundle verification passed for " + statusDto.RunId + ".");
						if (manifestVersionDtoManager.GetSummaryModel().GetOperatingSystemModel() != null && manifestVersionDtoManager.GetSummaryModel().GetOperatingSystemModel().RuntimeEnvironment == null)
						{
							manifestVersionDtoManager.GetSummaryModel().GetOperatingSystemModel().RuntimeEnvironment = PcBenchmarkHelper.ReadRegistryValue(manifestVersionDtoManager.GetSummaryModel().GetDebuggerModel()?.GetFlag6() ?? false);
						}
						try
						{
							manifestVersionDtoManager.GetSummaryModel().SetSchemaVersionDto(_pcBenchmarkService3.ResolveSchemaVersionDto(manifestVersionDtoManager.GetSummaryModel(), activeMemorySnapshot));
							AppLogger.InfoInternal("[PCBenchmark] Extended system profile collected for " + statusDto.RunId + ".");
						}
						catch (Exception exception)
						{
							AppLogger.WarnString("[PCBenchmark] Extended system profile collection failed; benchmark result remains valid.", exception);
						}
						CapturePolicyRevisionModel capturePolicyRevisionModel = PcBenchmarkHelper3.ResolveCapturePolicyRevisionModel(manifestVersionDtoManager.GetSummaryModel());
						capturePolicyRevisionModel.UserProfileName = kindModelManager.GetKindModel5().GetText2();
						_pcBenchmarkService5.AddEntry(capturePolicyRevisionModel);
						AppLogger.InfoInternal("[PCBenchmark] History saved for " + statusDto.RunId + ".");
						ApplyState10((State10)6);
						StateModel2 stateModel = new StateModel2();
						stateModel.State = (State10)6;
						stateModel.SetNumber(processIdModel.GetNumber());
						stateModel.SetSummaryModel(manifestVersionDtoManager.GetSummaryModel());
						stateModel.SetCapturePolicyRevisionModel(capturePolicyRevisionModel);
						result = stateModel;
					}
				}
				finally
				{
					if (nameModel != null)
					{
						((IDisposable)nameModel).Dispose();
					}
				}
			}
		}
		catch (OperationCanceledException)
		{
			ApplyState10((State10)8);
			result = ResolveStateModel2(EngineMissingMode.Canceled, 3, "The benchmark was canceled.", null, flag4: false, null);
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is BoosterXException3 || ex2 is InvalidDataException || ex2 is TimeoutException || ex2 is Win32Exception || ex2 is ArgumentException || ex2 is AggregateException || ex2 is CryptographicException) ? 1 : 0) != 0)
		{
			AppLogger.WarnString("[PCBenchmark] Integration failure.", ex2);
			ApplyState10((State10)7);
			result = ResolveStateModel2((ex2 is InvalidDataException) ? EngineMissingMode.CorruptResult : EngineMissingMode.InvalidEnvironment, 0, ex2.Message, null, flag4: false, null);
		}
		finally
		{
			if (taskEntry != null)
			{
				try
				{
					await taskEntry.UpdateAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception exception2)
				{
					AppLogger.WarnString("[PCBenchmark] QuietMode restoration failed.", exception2);
				}
			}
			lock (_state)
			{
				_cancellationTokenSource = null;
			}
			if (flag)
			{
				ApplyPcBenchmarkService22(this, taskCompletionSource);
			}
			_semaphore.Release();
		}
		return result;
	}

	Task<StateModel2> StateModel12.ResolveStateModel2Async(KindModelManager kindModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveStateModel2Async(kindModelManager, cancellationToken);
	}

	public void CancelOperation()
	{
		CancellationTokenSource cts;
		lock (_state)
		{
			cts = _cancellationTokenSource;
		}
		if (cts != null && !cts.IsCancellationRequested)
		{
			AppLogger.InfoInternal("[PCBenchmark] Cancellation requested by BoosterX.");
			ApplyState10((State10)4);
			try
			{
				cts.Cancel();
			}
			catch (ObjectDisposedException)
			{
			}
		}
	}

	void StateModel12.CancelOperation()
	{

		this.CancelOperation();
	}

	public IReadOnlyList<CapturePolicyRevisionModel> GetCapturePolicyRevisionModel()
	{
		IReadOnlyList<CapturePolicyRevisionModel> capturePolicyRevisionModel = _pcBenchmarkService5.GetCapturePolicyRevisionModel();
		long length = PcBenchmarkService.GetInstance().GetInt64Handler3()?.GetNumber() ?? 0L;
		CapturePolicyRevisionModel[] array = capturePolicyRevisionModel.Where((CapturePolicyRevisionModel capturePolicyR23) => (length <= 0L) ? (capturePolicyR23.ScoreModelId == "score-model-1.2-candidate-1" && capturePolicyR23.RankingScoreModel != "score-model-2.0-candidate-1") : (capturePolicyR23.RankingPolicyRevision != length)).ToArray();
		if (array.Length == 0)
		{
			return capturePolicyRevisionModel;
		}
		ReasonModel18 reasonModel = _engineContractService.GetReasonModel18();
		if (!reasonModel.IsSupported)
		{
			return capturePolicyRevisionModel;
		}
		bool flag = false;
		CapturePolicyRevisionModel[] array2 = array;
		foreach (CapturePolicyRevisionModel capturePolicyRevisionModel2 in array2)
		{
			try
			{
				ManifestVersionDtoManager result = _benchmarkPolicyService.ResolveManifestVersionDtoManagerAsync(HistoryHelper.GetText3(), capturePolicyRevisionModel2.BundlePath, capturePolicyRevisionModel2.RunId, reasonModel.GetExecutablePathModel(), CancellationToken.None, flag5: false, flag6: true).GetAwaiter().GetResult();
				capturePolicyRevisionModel2.RankingPolicyRevision = result.GetSummaryModel().GetCpuModel3()?.GetNumber() ?? 0L;
				capturePolicyRevisionModel2.CapturePolicyRevision = result.GetSummaryModel().GetTransitionModelManager().GetNumber();
				capturePolicyRevisionModel2.MeasurementProfileId = result.GetSummaryModel().GetTransitionModelManager().GetText2();
				capturePolicyRevisionModel2.RankingPerformanceScore = result.GetSummaryModel().GetCpuModel3()?.GetNullable3();
				capturePolicyRevisionModel2.RankingCoreLatencyScore = result.GetSummaryModel().GetCpuModel3()?.GetNullable4();
				capturePolicyRevisionModel2.RankingPcScore = result.GetSummaryModel().GetCpuModel3()?.GetNullable2();
				capturePolicyRevisionModel2.RankingConsistencyScore = result.GetSummaryModel().GetCpuModel3()?.GetNullable5();
				capturePolicyRevisionModel2.RankingScoreModel = result.GetSummaryModel().GetCpuModel3()?.GetText();
				flag = true;
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is BoosterXException3 || ex is InvalidDataException) ? 1 : 0) != 0)
			{
				AppLogger.WarnString("[PCBenchmark] Historical score upgrade skipped an invalid or unavailable bundle.", ex);
			}
		}
		if (flag)
		{
			_pcBenchmarkService5.CleanupResources(capturePolicyRevisionModel);
		}
		return capturePolicyRevisionModel;
	}

	IReadOnlyList<CapturePolicyRevisionModel> StateModel12.GetCapturePolicyRevisionModel()
	{

		return this.GetCapturePolicyRevisionModel();
	}

	public async Task<SummaryModel> ResolveSummaryModelAsync(CapturePolicyRevisionModel capturePolicyRevisionModel, CancellationToken cancellationToken)
	{
		if (capturePolicyRevisionModel == null)
		{
			throw new ArgumentNullException("record");
		}
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			ReasonModel18 reasonModel = _engineContractService.GetReasonModel18();
			if (!reasonModel.IsSupported)
			{
				throw new InvalidOperationException(reasonModel.Reason);
			}
			ManifestVersionDtoManager manifestVersionDtoManager = await _benchmarkPolicyService.ResolveManifestVersionDtoManagerAsync(HistoryHelper.GetText3(), capturePolicyRevisionModel.BundlePath, capturePolicyRevisionModel.RunId, reasonModel.GetExecutablePathModel(), cancellationToken, flag5: true, flag6: true).ConfigureAwait(continueOnCapturedContext: false);
			manifestVersionDtoManager.GetSummaryModel().SetSchemaVersionDto(capturePolicyRevisionModel.SystemProfile);
			if (manifestVersionDtoManager.GetSummaryModel().GetOperatingSystemModel() != null && manifestVersionDtoManager.GetSummaryModel().GetOperatingSystemModel().RuntimeEnvironment == null)
			{
				manifestVersionDtoManager.GetSummaryModel().GetOperatingSystemModel().RuntimeEnvironment = capturePolicyRevisionModel.Hardware?.RuntimeEnvironment;
			}
			return manifestVersionDtoManager.GetSummaryModel();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	Task<SummaryModel> StateModel12.ResolveSummaryModelAsync(CapturePolicyRevisionModel capturePolicyRevisionModel, CancellationToken cancellationToken)
	{

		return this.ResolveSummaryModelAsync(capturePolicyRevisionModel, cancellationToken);
	}

	public async Task ApplyCapturePolicyRevisionModelAsync(CapturePolicyRevisionModel capturePolicyRevisionModel, CancellationToken cancellationToken)
	{
		if (capturePolicyRevisionModel == null)
		{
			throw new ArgumentNullException("record");
		}
		if (!_semaphore.Wait(0))
		{
			throw new InvalidOperationException("An active benchmark operation protects its bundle from deletion.");
		}
		try
		{
			await Task.Run(delegate
			{
				cancellationToken.ThrowIfCancellationRequested();
				string text = CryptoHelper9.EnsureDirectory(HistoryHelper.GetText3());
				string path = CryptoHelper9.FormatTextString(text, Path.Combine(text, capturePolicyRevisionModel.RunId), capturePolicyRevisionModel.RunId);
				bool flag;
				if ((flag = Directory.Exists(path)) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
				{
					throw new InvalidDataException("The benchmark bundle has an unsafe directory layout.");
				}
				if (flag && Directory.EnumerateDirectories(path).Any())
				{
					throw new InvalidDataException("The benchmark bundle has an unsafe directory layout.");
				}
				if (flag)
				{
					foreach (string item in Directory.EnumerateFiles(path))
					{
						cancellationToken.ThrowIfCancellationRequested();
						if ((File.GetAttributes(item) & FileAttributes.ReparsePoint) != 0)
						{
							throw new InvalidDataException("Benchmark bundle reparse points cannot be deleted.");
						}
					}
					Directory.Delete(path, recursive: true);
				}
				_pcBenchmarkService5.RemoveEntry(capturePolicyRevisionModel.RunId, capturePolicyRevisionModel.BundlePath);
				AppLogger.InfoInternal(flag ? ("[PCBenchmark] Deleted benchmark bundle " + capturePolicyRevisionModel.RunId + ".") : ("[PCBenchmark] Removed history for missing benchmark bundle " + capturePolicyRevisionModel.RunId + "."));
			}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	Task StateModel12.ApplyCapturePolicyRevisionModelAsync(CapturePolicyRevisionModel capturePolicyRevisionModel, CancellationToken cancellationToken)
	{

		return this.ApplyCapturePolicyRevisionModelAsync(capturePolicyRevisionModel, cancellationToken);
	}

	public async Task<IReadOnlyList<CapturePolicyRevisionModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			ReasonModel18 reasonModel = _engineContractService.GetReasonModel18();
			if (!reasonModel.IsSupported)
			{
				throw new InvalidOperationException(reasonModel.Reason);
			}
			string text = CryptoHelper9.EnsureDirectory(HistoryHelper.GetText3());
			List<CapturePolicyRevisionModel> list = new List<CapturePolicyRevisionModel>();
			foreach (string item in Directory.EnumerateDirectories(text))
			{
				cancellationToken.ThrowIfCancellationRequested();
				string fileName = Path.GetFileName(item);
				try
				{
					list.Add(PcBenchmarkHelper3.ResolveCapturePolicyRevisionModel((await _benchmarkPolicyService.ResolveManifestVersionDtoManagerAsync(text, item, fileName, reasonModel.GetExecutablePathModel(), cancellationToken, flag5: true, flag6: true).ConfigureAwait(continueOnCapturedContext: false)).GetSummaryModel()));
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is BoosterXException3 || ex is InvalidDataException) ? 1 : 0) != 0)
				{
					AppLogger.WarnString("[PCBenchmark] History rebuild skipped invalid bundle '" + item + "'.", ex);
				}
			}
			_pcBenchmarkService5.CleanupResources(list);
			AppLogger.InfoInternal("[PCBenchmark] History rebuilt from " + list.Count + " valid bundle(s).");
			return list.OrderByDescending((CapturePolicyRevisionModel capturePolicyR11) => capturePolicyR11.TimestampUtc).ToArray();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	Task<IReadOnlyList<CapturePolicyRevisionModel>> StateModel12.ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{

		return this.ResolveReadOnlyListAsync(cancellationToken);
	}

	public MetricsModel ResolveMetricsModel(SummaryModel summaryModel, SummaryModel summaryModel2)
	{
		return MetricsModel.Create(summaryModel, summaryModel2);
	}

	MetricsModel StateModel12.ResolveMetricsModel(SummaryModel summaryModel, SummaryModel summaryModel2)
	{

		return this.ResolveMetricsModel(summaryModel, summaryModel2);
	}

	private void ApplyState10(State10 state10)
	{
		bool flag;
		lock (_state)
		{
			flag = _state10 != state10;
			_state10 = state10;
		}
		if (flag)
		{
			_callback?.Invoke(state10);
		}
	}

	private static void ApplyPcBenchmarkService2(PcBenchmarkService2 pcBenchmarkService2, TaskCompletionSource<bool> taskCompletionSource)
	{
		lock (_syncRoot)
		{
			if (_pcBenchmarkService2 != null)
			{
				throw new InvalidOperationException("A PC Benchmark X run is already active in BoosterX.");
			}
			_pcBenchmarkService2 = pcBenchmarkService2;
			_taskCompletionSource = taskCompletionSource;
		}
	}

	private static void ApplyPcBenchmarkService22(PcBenchmarkService2 pcBenchmarkService2, TaskCompletionSource<bool> taskCompletionSource)
	{
		lock (_syncRoot)
		{
			if (_pcBenchmarkService2 == pcBenchmarkService2)
			{
				_pcBenchmarkService2 = null;
				_taskCompletionSource = null;
			}
		}
		taskCompletionSource.TrySetResult(result: true);
	}

	private static bool IsValidException(Exception exception)
	{
		if (!(exception is IOException) && !(exception is UnauthorizedAccessException) && !(exception is BoosterXException3) && !(exception is InvalidDataException) && !(exception is TimeoutException) && !(exception is Win32Exception) && !(exception is ArgumentException) && !(exception is CryptographicException))
		{
			return false;
		}
		return true;
	}

	private static StateModel2 ResolveStateModel2(EngineMissingMode engineMissingMode, int count, string text2, ErrorSchemaVersionDto errorSchemaVersionDto, bool flag4, AdapterIndexDto2 adapterIndexDto2)
	{
		StateModel2 stateModel = new StateModel2();
		stateModel.State = ((engineMissingMode == EngineMissingMode.Canceled) ? ((State10)8) : ((State10)7));
		stateModel.SetNumber(count);
		stateModel.SetFlag(flag4);
		MessageModel2 messageModel = new MessageModel2();
		messageModel.SetAdapterIndexDto2(adapterIndexDto2);
		messageModel.SetEngineMissingMode(engineMissingMode);
		messageModel.SetNumber(count);
		messageModel.SetText(errorSchemaVersionDto?.Error?.Code);
		messageModel.Message = text2;
		messageModel.Details = errorSchemaVersionDto?.Error?.Details;
		messageModel.SetTextString(errorSchemaVersionDto?.Error?.Phase);
		messageModel.SetNumberInt32((errorSchemaVersionDto?.Error?.Win32).GetValueOrDefault());
		messageModel.SetText2(errorSchemaVersionDto?.Error?.Hresult);
		messageModel.SetFlag((errorSchemaVersionDto?.Error?.Recoverable).GetValueOrDefault());
		stateModel.SetMessageModel2(messageModel);
		return stateModel;
	}

	private static EngineMissingMode ResolveEngineMissingMode(SupportedMode supportedMode)
	{
		return supportedMode switch
		{
			SupportedMode.EngineMissing => EngineMissingMode.EngineMissing,
			SupportedMode.EngineTooOld => EngineMissingMode.ProtocolMismatch,
			SupportedMode.EngineContractUnsupported => EngineMissingMode.ProtocolMismatch,
			SupportedMode.ProtocolUnsupported => EngineMissingMode.ProtocolMismatch,
			SupportedMode.SelfCheckFailed => EngineMissingMode.SelfCheckFailed,
			SupportedMode.HardwareUnsupported => EngineMissingMode.UnsupportedGpu,
			_ => EngineMissingMode.InvalidEnvironment,
		};
	}

	private ActiveMemorySnapshot GetActiveMemorySnapshot()
	{
		return ResolveActiveMemorySnapshot(_factory);
	}
}
