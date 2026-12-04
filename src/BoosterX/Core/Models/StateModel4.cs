using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.PcBenchmark;
using BoosterX.Modules.PcBenchmark.Online.Contracts;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StateModel4 : StateModel15
{
	private readonly EngineContractService _engineContractService;

	private readonly BenchmarkPolicyService _benchmarkPolicyService;

	private readonly RunManifestService _runManifestService;

	private readonly IPcBenchmark4 _pcBenchmark4;

	private readonly PcBenchmarkService6 _pcBenchmarkService6;

	private readonly string _name;

	private Action<NotSubmittedMode> _callback;

	public NotSubmittedMode State { get; private set; }

	internal StateModel4(EngineContractService engineContractService = null, BenchmarkPolicyService benchmarkPolicyService = null, RunManifestService runManifestService = null, IPcBenchmark4 pcBenchmark4 = null, PcBenchmarkService6 pcBenchmarkService6 = null, string text5 = null)
	{
		_engineContractService = engineContractService ?? new EngineContractService();
		_benchmarkPolicyService = benchmarkPolicyService ?? new BenchmarkPolicyService();
		_runManifestService = runManifestService ?? new RunManifestService();
		_pcBenchmark4 = pcBenchmark4 ?? new PcBenchmarkService9();
		_pcBenchmarkService6 = pcBenchmarkService6 ?? new PcBenchmarkService6();
		_name = text5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Subscribe(Action<NotSubmittedMode> callback)
	{
		Action<NotSubmittedMode> action = _callback;
		Action<NotSubmittedMode> action2;
		do
		{
			action2 = action;
			Action<NotSubmittedMode> value = (Action<NotSubmittedMode>)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	void StateModel15.Subscribe(Action<NotSubmittedMode> callback)
	{

		this.Subscribe(callback);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Unsubscribe(Action<NotSubmittedMode> callback)
	{
		Action<NotSubmittedMode> action = _callback;
		Action<NotSubmittedMode> action2;
		do
		{
			action2 = action;
			Action<NotSubmittedMode> value = (Action<NotSubmittedMode>)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	void StateModel15.Unsubscribe(Action<NotSubmittedMode> callback)
	{

		this.Unsubscribe(callback);
	}

	internal async Task<StateModel14> ResolveStateModel14Async(CapturePolicyRevisionModel capturePolicyRevisionModel, PublicAliasModel publicAliasModel, CancellationToken cancellationToken)
	{
		SetState(NotSubmittedMode.Preparing);
		try
		{
			if (capturePolicyRevisionModel == null || string.IsNullOrWhiteSpace(capturePolicyRevisionModel.RunId))
			{
				throw new ArgumentException("A benchmark history record is required.", "record");
			}
			ReasonModel18 reasonModel = await Task.Run((Func<ReasonModel18>)_engineContractService.GetReasonModel18, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!reasonModel.IsSupported)
			{
				throw new BoosterXException5((BoosterXExceptionKind)2, reasonModel.Reason ?? "The packaged engine is unavailable.");
			}
			ManifestVersionDtoManager manifestVersionDtoManager = await _benchmarkPolicyService.ResolveManifestVersionDtoManagerAsync(BoosterX.Modules.PcBenchmark.HistoryHelper.GetText3(), capturePolicyRevisionModel.BundlePath, capturePolicyRevisionModel.RunId, reasonModel.GetExecutablePathModel(), cancellationToken, flag5: true, flag6: true).ConfigureAwait(continueOnCapturedContext: false);
			manifestVersionDtoManager.GetSummaryModel().SetSchemaVersionDto(capturePolicyRevisionModel.SystemProfile);
			if (manifestVersionDtoManager.GetSummaryModel().GetOperatingSystemModel() != null && manifestVersionDtoManager.GetSummaryModel().GetOperatingSystemModel().RuntimeEnvironment == null)
			{
				manifestVersionDtoManager.GetSummaryModel().GetOperatingSystemModel().RuntimeEnvironment = capturePolicyRevisionModel.Hardware?.RuntimeEnvironment;
			}
			BuildIdDto buildIdDto = _runManifestService.ResolveBuildIdDto(manifestVersionDtoManager, publicAliasModel, _name);
			CoreController39 coreController = ResolveCoreController39(buildIdDto);
			if (coreController.GetNumber() > 262144)
			{
				throw new InvalidDataException($"Compact benchmark submission exceeds the {262144}-byte limit.");
			}
			SetState(NotSubmittedMode.Ready);
			StateModel14 stateModel = new StateModel14();
			stateModel.State = NotSubmittedMode.Ready;
			stateModel.SetBuildIdDto(buildIdDto);
			stateModel.SetCoreController39(coreController);
			return stateModel;
		}
		catch
		{
			SetState(NotSubmittedMode.Failed);
			throw;
		}
	}

	public async Task<ProtocolVersionDto3> ResolveProtocolVersionDto3Async(CapturePolicyRevisionModel capturePolicyRevisionModel, PublicAliasModel publicAliasModel, CancellationToken cancellationToken)
	{
		return await ResolveProtocolVersionDto3AsyncStateModel14(await ResolveStateModel14Async(capturePolicyRevisionModel, publicAliasModel, cancellationToken).ConfigureAwait(continueOnCapturedContext: false), publicAliasModel, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task<ProtocolVersionDto3> StateModel15.ResolveProtocolVersionDto3Async(CapturePolicyRevisionModel capturePolicyRevisionModel, PublicAliasModel publicAliasModel, CancellationToken cancellationToken)
	{

		return this.ResolveProtocolVersionDto3Async(capturePolicyRevisionModel, publicAliasModel, cancellationToken);
	}

	internal async Task<ProtocolVersionDto3> ResolveProtocolVersionDto3AsyncStateModel14(StateModel14 stateModel14, PublicAliasModel publicAliasModel, CancellationToken cancellationToken)
	{
		if (publicAliasModel == null || !publicAliasModel.GetFlag())
		{
			throw new BoosterXException5((BoosterXExceptionKind)13, "Explicit submission consent is required.");
		}
		if (stateModel14 != null && stateModel14.State == NotSubmittedMode.Ready && stateModel14.GetBuildIdDto() != null)
		{
			if (!_pcBenchmark4.CanExecute())
			{
				SetState(NotSubmittedMode.Failed);
				return new ProtocolVersionDto3
				{
					SubmissionId = stateModel14.GetBuildIdDto().SubmissionId,
					Status = AcceptedMode.Failed,
					ReasonCodes = new List<BoosterXExceptionKind>(1) { (BoosterXExceptionKind)19 },
					VerificationLevel = PcBenchmarkVerificationLevel.BundleValidated,
					ScoreModel = stateModel14.GetBuildIdDto().Identity.ScoreModel,
					ReferenceProfile = stateModel14.GetBuildIdDto().Benchmark.ReferenceProfile
				};
			}
			SetState(NotSubmittedMode.Uploading);
			ProtocolVersionDto3 protocolVersionDto;
			try
			{
				protocolVersionDto = await _pcBenchmark4.ResolveProtocolVersionDto3Async(stateModel14.GetBuildIdDto(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (protocolVersionDto == null || !string.Equals(protocolVersionDto.ProtocolVersion, "pcbx-submission-response-v1", StringComparison.Ordinal))
				{
					throw new InvalidDataException("The leaderboard returned an unsupported response.");
				}
				ProtocolVersionDto3 protocolVersionDto2 = protocolVersionDto;
				if (protocolVersionDto2.ReasonCodes == null)
				{
					protocolVersionDto2.ReasonCodes = new List<BoosterXExceptionKind>();
				}
				protocolVersionDto2 = protocolVersionDto;
				if (protocolVersionDto2.SuspicionCodes == null)
				{
					protocolVersionDto2.SuspicionCodes = new List<BoosterXOptionKind16>();
				}
				protocolVersionDto2 = protocolVersionDto;
				if (protocolVersionDto2.Ranks == null)
				{
					protocolVersionDto2.Ranks = new List<ScopeDto>();
				}
				protocolVersionDto2 = protocolVersionDto;
				if (protocolVersionDto2.RequiredArtifacts == null)
				{
					protocolVersionDto2.RequiredArtifacts = new List<NameDto>();
				}
			}
			catch
			{
				SetState(NotSubmittedMode.Failed);
				throw;
			}
			NotSubmittedMode notSubmittedMode;
			switch (protocolVersionDto.Status)
			{
			default:
				notSubmittedMode = NotSubmittedMode.Failed;
				break;
			case AcceptedMode.Rejected:
				notSubmittedMode = NotSubmittedMode.Rejected;
				break;
			case AcceptedMode.PendingVerification:
				notSubmittedMode = NotSubmittedMode.NeedsVerification;
				break;
			case AcceptedMode.Accepted:
			case AcceptedMode.Duplicate:
				notSubmittedMode = NotSubmittedMode.Submitted;
				break;
			}
			NotSubmittedMode notSubmittedMode2 = notSubmittedMode;
			_pcBenchmarkService6.AddEntry(new RunIdDto
			{
				RunId = stateModel14.GetBuildIdDto().Identity.RunId,
				SubmissionId = (protocolVersionDto.SubmissionId ?? stateModel14.GetBuildIdDto().SubmissionId),
				Status = notSubmittedMode2,
				VerificationLevel = protocolVersionDto.VerificationLevel,
				ServerRecomputedScore = protocolVersionDto.RecomputedScore,
				ProtocolIdentityHash = stateModel14.GetBuildIdDto().Identity.ProtocolIdentityHash,
				Ranks = protocolVersionDto.Ranks.ToList(),
				LastReasonCode = ((protocolVersionDto.ReasonCodes.Count == 0) ? null : new BoosterXExceptionKind?(protocolVersionDto.ReasonCodes[0])),
				LastAttemptUtc = DateTimeOffset.UtcNow,
				RawUploadConsent = false,
				RequiredArtifacts = protocolVersionDto.RequiredArtifacts.ToList()
			});
			SetState(notSubmittedMode2);
			return protocolVersionDto;
		}
		throw new InvalidOperationException("A prepared submission is required.");
	}

	public CoreController39 ResolveCoreController39(BuildIdDto buildIdDto)
	{
		string text = CryptoHelper4.FormatText(buildIdDto);
		CoreController39 coreController = new CoreController39();
		coreController.SetText(text);
		coreController.SetNumber(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetByteCount(text));
		coreController.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[10] { "identity", "run", "benchmark", "hardware", "canonical score inputs", "quality", "artifact descriptors", "client version", "integrity", "publication choices" }));
		coreController.SetString2(AZHelper._entries);
		coreController.SetNumberInt32((buildIdDto?.Artifacts?.Items?.Count).GetValueOrDefault());
		coreController.SetFlag(buildIdDto != null && (buildIdDto.Artifacts?.RawAuditOptIn).GetValueOrDefault());
		coreController.SetFlagBoolean(buildIdDto != null && (buildIdDto.Publication?.PublishAlias).GetValueOrDefault());
		coreController.SetFlag2(buildIdDto != null && (buildIdDto.Publication?.PublishProBadge).GetValueOrDefault());
		coreController.SetFlag3(buildIdDto != null && (buildIdDto.Publication?.PublishOptimizationIndex).GetValueOrDefault());
		return coreController;
	}

	CoreController39 StateModel15.ResolveCoreController39(BuildIdDto buildIdDto)
	{

		return this.ResolveCoreController39(buildIdDto);
	}

	public RunIdDto ResolveRunIdDto(string value)
	{
		return _pcBenchmarkService6.ResolveRunIdDto(value);
	}

	RunIdDto StateModel15.ResolveRunIdDto(string value)
	{

		return this.ResolveRunIdDto(value);
	}

	public void RunAction(string value, ProtocolVersionDto4 protocolVersionDto4)
	{
		RunIdDto runIdDto = _pcBenchmarkService6.ResolveRunIdDto(value) ?? throw new InvalidOperationException("Submission metadata is unavailable.");
		RunIdDto runIdDto2 = runIdDto;
		ValidityKind validity = protocolVersionDto4.Validity;
		NotSubmittedMode status;
		if (validity != (ValidityKind)2)
		{
			if (validity != (ValidityKind)3)
			{
				goto IL_004b;
			}
			status = NotSubmittedMode.Rejected;
		}
		else
		{
			if (protocolVersionDto4.RawRequired || protocolVersionDto4.Visibility != 0)
			{
				goto IL_004b;
			}
			status = NotSubmittedMode.Submitted;
		}
		goto IL_004d;
		IL_004b:
		status = NotSubmittedMode.NeedsVerification;
		goto IL_004d;
		IL_004d:
		runIdDto2.Status = status;
		runIdDto2 = runIdDto;
		PcBenchmarkVerificationLevel verificationLevel;
		switch (protocolVersionDto4.Verification)
		{
		default:
			verificationLevel = PcBenchmarkVerificationLevel.BundleValidated;
			break;
		case (VerificationKind)4:
			verificationLevel = PcBenchmarkVerificationLevel.ServerRecomputed;
			break;
		case (VerificationKind)1:
		case (VerificationKind)2:
		case (VerificationKind)3:
		case (VerificationKind)5:
			verificationLevel = PcBenchmarkVerificationLevel.ServerRecomputed;
			break;
		}
		runIdDto2.VerificationLevel = verificationLevel;
		runIdDto.ServerRecomputedScore = protocolVersionDto4.RecomputedScore;
		runIdDto.LastAttemptUtc = DateTimeOffset.UtcNow;
		_pcBenchmarkService6.AddEntry(runIdDto);
	}

	void StateModel15.RunAction(string value, ProtocolVersionDto4 protocolVersionDto4)
	{

		this.RunAction(value, protocolVersionDto4);
	}

	public void RunAction2(string value, bool flag, SubmissionIdDto2 submissionIdDto2)
	{
		RunIdDto runIdDto = _pcBenchmarkService6.ResolveRunIdDto(value) ?? throw new InvalidOperationException("Submission metadata is unavailable.");
		runIdDto.RawUploadConsent = flag;
		runIdDto.RawTicketSubmissionId = submissionIdDto2?.SubmissionId;
		runIdDto.LastAttemptUtc = DateTimeOffset.UtcNow;
		_pcBenchmarkService6.AddEntry(runIdDto);
	}

	void StateModel15.RunAction2(string value, bool flag, SubmissionIdDto2 submissionIdDto2)
	{

		this.RunAction2(value, flag, submissionIdDto2);
	}

	private void SetState(NotSubmittedMode notSubmittedMode)
	{
		State = notSubmittedMode;
		_callback?.Invoke(notSubmittedMode);
	}
}
