using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class EngineContractService
{
	private static readonly object _syncRoot = new object();

	private readonly string _name;

	private readonly ProcessIdModelHandler _processIdModelHandler;

	internal EngineContractService(string value = null, ProcessIdModelHandler processIdModelHandler = null)
	{
		_name = null;
		_processIdModelHandler = processIdModelHandler ?? new ProcessIdModelHandler();
	}

	internal ReasonModel18 GetReasonModel18()
	{
		string text;
		try
		{
			text = (string.IsNullOrWhiteSpace(_name) ? GetText() : FormatText(_name));
		}
		catch (Exception ex)
		{
			return ResolveReasonModel18SupportedMode(SupportedMode.EnvironmentInvalid, "Engine package installation failed: " + ex.Message, null, null, null);
		}
		if (!File.Exists(text))
		{
			return ResolveReasonModel18SupportedMode(SupportedMode.EngineMissing, "PCBenchmarkX.exe is missing.", null, null, null);
		}
		string directoryName = Path.GetDirectoryName(text);
		string text2 = Path.Combine(directoryName, "engine-contract.json");
		string text3 = Path.Combine(directoryName, "protocol-manifest.json");
		if (!File.Exists(text2) || !File.Exists(text3))
		{
			return ResolveReasonModel18SupportedMode(SupportedMode.EngineContractUnsupported, "The installed engine contract or protocol manifest is missing.", null, null, null);
		}
		try
		{
			RunAction(directoryName);
			RunAction(text);
			RunAction(text2);
			RunAction(text3);
			BuildIdDto2 buildIdDto = ReadFile<BuildIdDto2>(text2);
			ManifestVersionDto manifestVersionDto = ReadFile<ManifestVersionDto>(text3);
			string text4;
			SupportedMode supportedMode = TryResolve(buildIdDto, manifestVersionDto, out text4);
			if (supportedMode != 0)
			{
				return ResolveReasonModel18SupportedMode(supportedMode, text4, null, null, null);
			}
			string value = CryptoHelper9.FormatText(text);
			if (!CryptoHelper9.Matches(value, manifestVersionDto.Build?.ExeSha256) || !CryptoHelper9.Matches(value, "7C11CE5110352DD9EA19E20349C13EBBFA5A6F51366698B1CBB46A593DBCF939"))
			{
				return ResolveReasonModel18SupportedMode(SupportedMode.EnvironmentInvalid, "PCBenchmarkX.exe SHA-256 does not match the packaged protocol manifest.", null, null, null);
			}
			ReasonModel18 obj = new ReasonModel18
			{
				Status = SupportedMode.Supported
			};
			ExecutablePathModel executablePathModel = new ExecutablePathModel();
			executablePathModel.SetText(directoryName);
			executablePathModel.ExecutablePath = text;
			executablePathModel.SetTextString(text2);
			executablePathModel.SetText2(text3);
			executablePathModel.SetBuildIdDto2(buildIdDto);
			executablePathModel.SetManifestVersionDto(manifestVersionDto);
			obj.SetExecutablePathModel(executablePathModel);
			return obj;
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is BoosterXException3 || ex2 is InvalidDataException || ex2 is CryptographicException) ? 1 : 0) != 0)
		{
			return ResolveReasonModel18SupportedMode(SupportedMode.EngineContractUnsupported, "Engine package validation failed: " + ex2.Message, null, null, null);
		}
	}

	internal async Task<ReasonModel18> ResolveReasonModel18Async(CancellationToken cancellationToken, Action<int> callback)
	{
		ReasonModel18 reasonModel = GetReasonModel18();
		if (!reasonModel.IsSupported)
		{
			return reasonModel;
		}
		ExecutablePathModel executablePathModel = reasonModel.GetExecutablePathModel();
		ProcessIdModel processIdModel = await ResolveProcessIdModelAsync(executablePathModel, new BoosterX.Core.SingleItemReadOnlyList<string>("--version"), cancellationToken, callback).ConfigureAwait(continueOnCapturedContext: false);
		if (processIdModel.GetNumber() != 0)
		{
			return ResolveReasonModel18(executablePathModel, processIdModel, "--version", null, null);
		}
		EngineVersionDto engineVersionDto = Compute<EngineVersionDto>(processIdModel.GetText());
		string text;
		SupportedMode supportedMode = TryResolveEngineVersionDto(engineVersionDto, out text);
		if (supportedMode != 0)
		{
			return ResolveReasonModel18SupportedMode(supportedMode, text, executablePathModel, engineVersionDto, null);
		}
		if (!string.Equals(engineVersionDto.EngineVersion, executablePathModel.GetManifestVersionDto().Identity.Engine, StringComparison.Ordinal))
		{
			return ResolveReasonModel18SupportedMode(SupportedMode.EngineContractUnsupported, "The executable version does not match the packaged protocol manifest.", executablePathModel, engineVersionDto, null);
		}
		ProcessIdModel processIdModel2 = await ResolveProcessIdModelAsync(executablePathModel, new BoosterX.Core.SingleItemReadOnlyList<string>("--protocol-info"), cancellationToken, callback).ConfigureAwait(continueOnCapturedContext: false);
		if (processIdModel2.GetNumber() != 0)
		{
			return ResolveReasonModel18(executablePathModel, processIdModel2, "--protocol-info", engineVersionDto, null);
		}
		RawSchemaVersionDto rawSchemaVersionDto = Compute<RawSchemaVersionDto>(processIdModel2.GetText());
		string text2;
		SupportedMode supportedMode2 = TryResolveRawSchemaVersionDto(rawSchemaVersionDto, out text2);
		if (supportedMode2 == SupportedMode.Supported && !string.Equals(rawSchemaVersionDto.EngineVersion, engineVersionDto.EngineVersion, StringComparison.Ordinal))
		{
			supportedMode2 = SupportedMode.EngineContractUnsupported;
			text2 = "Protocol info does not match the executable version.";
		}
		if (supportedMode2 != 0)
		{
			return ResolveReasonModel18SupportedMode(supportedMode2, text2, executablePathModel, engineVersionDto, rawSchemaVersionDto);
		}
		ProcessIdModel processIdModel3 = await ResolveProcessIdModelAsync(executablePathModel, new BoosterX.Core.SingleItemReadOnlyList<string>("--capabilities"), cancellationToken, callback).ConfigureAwait(continueOnCapturedContext: false);
		if (processIdModel3.GetNumber() != 0)
		{
			return ResolveReasonModel18(executablePathModel, processIdModel3, "--capabilities", engineVersionDto, rawSchemaVersionDto);
		}
		AdapterIndexDto2 adapterIndexDto = Compute<AdapterIndexDto2>(processIdModel3.GetText());
		string text3;
		SupportedMode supportedMode3 = TryResolveAdapterIndexDto2(adapterIndexDto, out text3);
		if (supportedMode3 == SupportedMode.Supported && (!string.Equals(adapterIndexDto.EngineVersion, engineVersionDto.EngineVersion, StringComparison.Ordinal) || !string.Equals(adapterIndexDto.EngineContractVersion, "engine-contract-v1", StringComparison.Ordinal) || !string.Equals(adapterIndexDto.ProtocolVersion, "dev-phase4.6", StringComparison.Ordinal)))
		{
			supportedMode3 = SupportedMode.EngineContractUnsupported;
			text3 = "Capability identity does not match the validated engine.";
		}
		ReasonModel18 reasonModel2 = new ReasonModel18();
		reasonModel2.Status = supportedMode3;
		reasonModel2.Reason = ((supportedMode3 == SupportedMode.Supported) ? null : text3);
		reasonModel2.SetExecutablePathModel(executablePathModel);
		reasonModel2.Version = engineVersionDto;
		reasonModel2.SetRawSchemaVersionDto(rawSchemaVersionDto);
		reasonModel2.SetAdapterIndexDto2(adapterIndexDto);
		return reasonModel2;
	}

	internal async Task<ReasonModel15> ResolveReasonModel15Async(CancellationToken cancellationToken, Action<int> callback)
	{
		ReasonModel18 reasonModel = await ResolveReasonModel18Async(cancellationToken, callback).ConfigureAwait(continueOnCapturedContext: false);
		if (!reasonModel.IsSupported)
		{
			return new ReasonModel15
			{
				Status = reasonModel.Status,
				Reason = reasonModel.Reason,
				Error = reasonModel.Error
			};
		}
		string text = CryptoHelper9.EnsureDirectory(HistoryHelper.GetText4());
		ProcessIdModel processIdModel = await ResolveProcessIdModelAsync(reasonModel.GetExecutablePathModel(), new BoosterX.Core.ArrayReadOnlyList<string>(new string[3] { "--self-check", "--output-dir", text }), cancellationToken, callback).ConfigureAwait(continueOnCapturedContext: false);
		if (processIdModel.GetNumber() == 0)
		{
			try
			{
				StatusDto2 statusDto = Compute<StatusDto2>(processIdModel.GetText());
				string text2 = CryptoHelper9.FormatTextString(text, statusDto.Bundle, statusDto.RunId);
				if ((await ResolveProcessIdModelAsync(reasonModel.GetExecutablePathModel(), new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "--verify-bundle", text2 }), cancellationToken, callback).ConfigureAwait(continueOnCapturedContext: false)).GetNumber() != 0)
				{
					throw new InvalidDataException("Native self-check bundle verification failed.");
				}
				StatusDto3 statusDto2 = ReadFile<StatusDto3>(Path.Combine(text2, "self-check.json"));
				ManifestVersionDto2 manifestVersionDto = ReadFile<ManifestVersionDto2>(Path.Combine(text2, "run-manifest.json"));
				bool flag = string.Equals(statusDto2.Status, "passed", StringComparison.Ordinal) && statusDto2.Checks != null && statusDto2.Checks.OutputWritable && statusDto2.Checks.ExeIntegrity && statusDto2.Checks.EngineContractIntegrity && statusDto2.Checks.ProtocolManifestIntegrity && statusDto2.Checks.ShaderIntegrity && statusDto2.Checks.D3d12 && statusDto2.Checks.TimestampQueries && statusDto2.Checks.GpuValidationInfrastructure && statusDto2.Checks.WorkloadFingerprint && string.Equals(statusDto2.Fingerprint, "3F420C2AD6831B441690340EF3BC90C9133AA2B31BE2E015FAB6A05F81661184", StringComparison.OrdinalIgnoreCase) && manifestVersionDto.Finalized && string.Equals(manifestVersionDto.Mode, "self_check", StringComparison.Ordinal) && string.Equals(manifestVersionDto.RunId, statusDto.RunId, StringComparison.OrdinalIgnoreCase);
				ReasonModel15 reasonModel2 = new ReasonModel15();
				reasonModel2.Status = ((!flag) ? SupportedMode.SelfCheckFailed : SupportedMode.Supported);
				reasonModel2.Reason = (flag ? null : "One or more engine self-check assertions failed.");
				reasonModel2.SetText(text2);
				reasonModel2.SetStatusDto3(statusDto2);
				return reasonModel2;
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is BoosterXException3 || ex is InvalidDataException) ? 1 : 0) != 0)
			{
				return new ReasonModel15
				{
					Status = SupportedMode.SelfCheckFailed,
					Reason = ex.Message
				};
			}
		}
		return new ReasonModel15
		{
			Status = SupportedMode.SelfCheckFailed,
			Reason = "Engine self-check exited with code " + processIdModel.GetNumber() + ".",
			Error = ResolveErrorSchemaVersionDto(processIdModel.GetText())
		};
	}

	private Task<ProcessIdModel> ResolveProcessIdModelAsync(ExecutablePathModel executablePathModel, IReadOnlyList<string> items, CancellationToken cancellationToken, Action<int> callback)
	{
		ProcessIdModelHandler processIdModelHandler = _processIdModelHandler;
		TimeSpanManager3 timeSpanManager = new TimeSpanManager3();
		timeSpanManager.SetText(executablePathModel.ExecutablePath);
		timeSpanManager.SetTextString(executablePathModel.GetText());
		timeSpanManager.SetString(items);
		timeSpanManager.SetTimeSpan(TimeSpan.FromSeconds(2.0));
		timeSpanManager.SetInt32(callback);
		return processIdModelHandler.LaunchProcessAsync(timeSpanManager, cancellationToken);
	}

	private static SupportedMode TryResolve(BuildIdDto2 buildIdDto2, ManifestVersionDto manifestVersionDto, out string text2)
	{
		string[] first;
		List<string> list;
		if (buildIdDto2?.Identity != null && manifestVersionDto?.Identity != null && manifestVersionDto.Build != null && Guid.TryParse(buildIdDto2.BuildId, out var _) && string.Equals(manifestVersionDto.ManifestVersion, "protocol-manifest-v1", StringComparison.Ordinal) && string.Equals(buildIdDto2.EngineContractVersion, "engine-contract-v1", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.Engine, "0.8.1", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.RunManifestSchema, "run-manifest-v2", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.ErrorSchema, "error-v1", StringComparison.Ordinal) && Validate(buildIdDto2.Identity.ResultSchema) && Validate(manifestVersionDto.Identity.ResultSchema) && string.Equals(buildIdDto2.Identity.Engine, manifestVersionDto.Identity.Engine, StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.ResultSchema, manifestVersionDto.Identity.ResultSchema, StringComparison.Ordinal) && buildIdDto2.Identity.RawSchema == 6 && manifestVersionDto.Identity.RawSchema == 6 && string.Equals(buildIdDto2.Identity.Statistics, "stats-phase4.6-v1", StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.Statistics, "stats-phase4.6-v1", StringComparison.Ordinal) && !CoreUtility34._entries.Except(buildIdDto2.Modes ?? new List<string>(), StringComparer.Ordinal).Any() && !CoreUtility34._entries2.Except(buildIdDto2.CapabilityFlags ?? new List<string>(), StringComparer.Ordinal).Any() && string.Equals(buildIdDto2.Artifacts?.CompleteMarker, "bundle.complete", StringComparison.Ordinal) && string.Equals(buildIdDto2.Artifacts?.IncompleteMarker, "bundle.incomplete", StringComparison.Ordinal) && string.Equals(buildIdDto2.Artifacts?.ExtraFilePolicy, "reject unmanifested files and unknown artifact names in finalized bundles", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.ProtocolIdentityVersion, "protocol-identity-v1", StringComparison.Ordinal) && CryptoHelper9.Matches(buildIdDto2.Identity.ProtocolIdentityHash, "432D84E702B7C8A68919AB429D503C996635BA4BBBBABD26D76AC68CEF20A96C") && string.Equals(buildIdDto2.Identity.ReferenceProfileId, "provisional-dev-reference-2026-08-21", StringComparison.Ordinal) && CryptoHelper9.Matches(buildIdDto2.Identity.ReferenceProfileHash, "C2615F5961D470F764AC11BFFB3B2DA546564A178FE9F2D0F3AEB6DC803D2206") && string.Equals(buildIdDto2.Identity.DurationProfileId, "candidate-duration-profile-v2", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.ExecutionProfileVersion, "execution-profile-v1", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.ExecutionProfileKind, "candidate", StringComparison.Ordinal) && CryptoHelper9.Matches(buildIdDto2.Identity.ExecutionProfileHash, "2D03776A08DEDA7A2A5CB580BA5A50B2B04CC925B791A9133B7E2ECDF1672090") && string.Equals(buildIdDto2.Identity.ExecutionProfileDurationsMs, "500,15000,20000,30000,30000,10000,2000,20000,20000", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.EnabledTests, "cpu,gpu_geometry,gpu_shader,gpu_compute,combined,latency_baseline,latency_loaded", StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.ProtocolIdentityVersion, "protocol-identity-v1", StringComparison.Ordinal) && CryptoHelper9.Matches(manifestVersionDto.Identity.ProtocolIdentityHash, "432D84E702B7C8A68919AB429D503C996635BA4BBBBABD26D76AC68CEF20A96C") && string.Equals(manifestVersionDto.Identity.ReferenceProfileId, "provisional-dev-reference-2026-08-21", StringComparison.Ordinal) && CryptoHelper9.Matches(manifestVersionDto.Identity.ReferenceProfileHash, "C2615F5961D470F764AC11BFFB3B2DA546564A178FE9F2D0F3AEB6DC803D2206") && string.Equals(manifestVersionDto.Identity.DurationProfileId, "candidate-duration-profile-v2", StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.ExecutionProfileVersion, "execution-profile-v1", StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.ExecutionProfileKind, "candidate", StringComparison.Ordinal) && CryptoHelper9.Matches(manifestVersionDto.Identity.ExecutionProfileHash, "2D03776A08DEDA7A2A5CB580BA5A50B2B04CC925B791A9133B7E2ECDF1672090") && string.Equals(manifestVersionDto.Identity.ExecutionProfileDurationsMs, "500,15000,20000,30000,30000,10000,2000,20000,20000", StringComparison.Ordinal) && string.Equals(string.Join(",", manifestVersionDto.Identity.EnabledTests ?? new List<string>()), "cpu,gpu_geometry,gpu_shader,gpu_compute,combined,latency_baseline,latency_loaded", StringComparison.Ordinal))
		{
			first = new string[5] { "result.json", "raw-samples.pcbx", "engine.jsonl", "protocol-manifest.json", "run-manifest.json" };
			BenchmarkRequiredDto artifacts = buildIdDto2.Artifacts;
			if (artifacts != null)
			{
				list = artifacts.BenchmarkRequired;
				if (list != null)
				{
					goto IL_04a8;
				}
			}
			list = new List<string>();
			goto IL_04a8;
		}
		goto IL_0697;
		IL_0589:
		List<string> list2;
		if (((IEnumerable<string>)list2).Contains("crash.dmp", StringComparer.Ordinal))
		{
			if (string.Equals(buildIdDto2.Identity.Protocol, "dev-phase4.6", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.Workload, "phase4.6-dev-1", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.Score, "score-model-configurable-v1", StringComparison.Ordinal) && string.Equals(buildIdDto2.Identity.Fingerprint, "3F420C2AD6831B441690340EF3BC90C9133AA2B31BE2E015FAB6A05F81661184", StringComparison.OrdinalIgnoreCase) && string.Equals(manifestVersionDto.Identity.Protocol, "dev-phase4.6", StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.Workload, "phase4.6-dev-1", StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.Fingerprint, "3F420C2AD6831B441690340EF3BC90C9133AA2B31BE2E015FAB6A05F81661184", StringComparison.OrdinalIgnoreCase) && string.Equals(manifestVersionDto.Identity.Score, "score-model-configurable-v1", StringComparison.Ordinal))
			{
				if (!CryptoHelper9.Matches(manifestVersionDto.Build.ExeSha256, "7C11CE5110352DD9EA19E20349C13EBBFA5A6F51366698B1CBB46A593DBCF939"))
				{
					text2 = "The packaged protocol manifest has an unsupported executable identity.";
					return SupportedMode.EngineContractUnsupported;
				}
				text2 = null;
				return SupportedMode.Supported;
			}
			text2 = "The packaged protocol, workload, score model or fingerprint is unsupported.";
			return SupportedMode.ProtocolUnsupported;
		}
		goto IL_0697;
		IL_055a:
		object first2;
		List<string> list3;
		if (!((IEnumerable<string>)first2).Except((IEnumerable<string>)list3, StringComparer.Ordinal).Any())
		{
			BenchmarkRequiredDto artifacts2 = buildIdDto2.Artifacts;
			if (artifacts2 != null)
			{
				list2 = artifacts2.Optional;
				if (list2 != null)
				{
					goto IL_0589;
				}
			}
			list2 = new List<string>();
			goto IL_0589;
		}
		goto IL_0697;
		IL_04fd:
		object first3;
		List<string> list4;
		if (!((IEnumerable<string>)first3).Except((IEnumerable<string>)list4, StringComparer.Ordinal).Any())
		{
			first2 = new string[5] { "result.json", "self-check.json", "engine.jsonl", "protocol-manifest.json", "run-manifest.json" };
			BenchmarkRequiredDto artifacts3 = buildIdDto2.Artifacts;
			if (artifacts3 != null)
			{
				list3 = artifacts3.SelfCheckRequired;
				if (list3 != null)
				{
					goto IL_055a;
				}
			}
			list3 = new List<string>();
			goto IL_055a;
		}
		goto IL_0697;
		IL_0697:
		text2 = "The packaged engine contract, artifacts or required CLI capabilities are unsupported.";
		return SupportedMode.EngineContractUnsupported;
		IL_04a8:
		if (!first.Except(list, StringComparer.Ordinal).Any())
		{
			first3 = new string[4] { "result.json", "reanalysis.json", "engine.jsonl", "run-manifest.json" };
			BenchmarkRequiredDto artifacts4 = buildIdDto2.Artifacts;
			if (artifacts4 != null)
			{
				list4 = artifacts4.ReanalysisRequired;
				if (list4 != null)
				{
					goto IL_04fd;
				}
			}
			list4 = new List<string>();
			goto IL_04fd;
		}
		goto IL_0697;
	}

	private static SupportedMode TryResolveEngineVersionDto(EngineVersionDto engineVersionDto, out string text)
	{
		if (!Version.TryParse(engineVersionDto?.EngineVersion, out var result))
		{
			text = "The engine returned an invalid version identity.";
			return SupportedMode.EngineContractUnsupported;
		}
		if (!Version.TryParse("0.5.2", out var result2))
		{
			throw new InvalidOperationException("BoosterX has an invalid minimum engine version.");
		}
		if (result < result2)
		{
			text = "The engine is older than 0.5.2.";
			return SupportedMode.EngineTooOld;
		}
		if (string.Equals(engineVersionDto.EngineContractVersion, "engine-contract-v1", StringComparison.Ordinal) && Validate(engineVersionDto.ResultSchemaVersion) && string.Equals(engineVersionDto.RunManifestSchemaVersion, "run-manifest-v2", StringComparison.Ordinal) && string.Equals(engineVersionDto.ErrorSchemaVersion, "error-v1", StringComparison.Ordinal))
		{
			if (!string.Equals(engineVersionDto.ProtocolVersion, "dev-phase4.6", StringComparison.Ordinal))
			{
				text = "The engine protocol is unsupported.";
				return SupportedMode.ProtocolUnsupported;
			}
			text = null;
			return SupportedMode.Supported;
		}
		text = "The engine contract or result/error/manifest schema is unsupported.";
		return SupportedMode.EngineContractUnsupported;
	}

	private static SupportedMode TryResolveRawSchemaVersionDto(RawSchemaVersionDto rawSchemaVersionDto, out string text)
	{
		SupportedMode supportedMode = TryResolveEngineVersionDto(rawSchemaVersionDto, out text);
		if (supportedMode != 0)
		{
			return supportedMode;
		}
		if (string.Equals(rawSchemaVersionDto.WorkloadVersion, "phase4.6-dev-1", StringComparison.Ordinal) && string.Equals(rawSchemaVersionDto.WorkloadFingerprint, "3F420C2AD6831B441690340EF3BC90C9133AA2B31BE2E015FAB6A05F81661184", StringComparison.OrdinalIgnoreCase) && string.Equals(rawSchemaVersionDto.ScoreModelVersion, "score-model-configurable-v1", StringComparison.Ordinal) && rawSchemaVersionDto.RawSchemaVersion == 6 && string.Equals(rawSchemaVersionDto.StatisticsModelVersion, "stats-phase4.6-v1", StringComparison.Ordinal) && string.Equals(rawSchemaVersionDto.ProtocolIdentityVersion, "protocol-identity-v1", StringComparison.Ordinal) && CryptoHelper9.Matches(rawSchemaVersionDto.ProtocolIdentityHash, "432D84E702B7C8A68919AB429D503C996635BA4BBBBABD26D76AC68CEF20A96C") && string.Equals(rawSchemaVersionDto.ReferenceProfileId, "provisional-dev-reference-2026-08-21", StringComparison.Ordinal) && CryptoHelper9.Matches(rawSchemaVersionDto.ReferenceProfileHash, "C2615F5961D470F764AC11BFFB3B2DA546564A178FE9F2D0F3AEB6DC803D2206") && string.Equals(rawSchemaVersionDto.DurationProfileId, "candidate-duration-profile-v2", StringComparison.Ordinal))
		{
			text = null;
			return SupportedMode.Supported;
		}
		text = "The workload fingerprint or candidate score model is unsupported.";
		return SupportedMode.ProtocolUnsupported;
	}

	internal static SupportedMode TryResolveAdapterIndexDto2(AdapterIndexDto2 adapterIndexDto2, out string text)
	{
		if (adapterIndexDto2 != null && adapterIndexDto2.D3d12 && adapterIndexDto2.HardwareAdapter && adapterIndexDto2.TimestampQueries)
		{
			if ((adapterIndexDto2.DisplayAvailable ?? adapterIndexDto2.AttachedOutput) && adapterIndexDto2.GpuValidationInfrastructure && adapterIndexDto2.PresentDataEmbedded && !adapterIndexDto2.DebuggerAttached.GetValueOrDefault() && !adapterIndexDto2.RemoteSession.GetValueOrDefault())
			{
				string[] failureCodes = adapterIndexDto2.FailureCodes;
				if ((failureCodes == null || failureCodes.Length == 0) && adapterIndexDto2.CanStartOfficial)
				{
					text = null;
					return SupportedMode.Supported;
				}
			}
			text = adapterIndexDto2.Reason ?? "The environment cannot start an official benchmark.";
			return SupportedMode.EnvironmentInvalid;
		}
		object obj;
		if (adapterIndexDto2 != null)
		{
			obj = adapterIndexDto2.Reason;
			if (obj != null)
			{
				goto IL_00c3;
			}
		}
		obj = "Required D3D12 hardware capabilities are unavailable.";
		goto IL_00c3;
		IL_00c3:
		text = (string)obj;
		return SupportedMode.HardwareUnsupported;
	}

	internal static bool Validate(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (int.TryParse(value.Split('.')[0], out var result))
		{
			return result == 5;
		}
		return false;
	}

	private static ReasonModel18 ResolveReasonModel18(ExecutablePathModel executablePathModel, ProcessIdModel processIdModel, string text2, EngineVersionDto engineVersionDto, RawSchemaVersionDto rawSchemaVersionDto)
	{
		ErrorSchemaVersionDto errorSchemaVersionDto = ResolveErrorSchemaVersionDto(processIdModel.GetText());
		SupportedMode status = ((processIdModel.GetNumber() == 10) ? SupportedMode.HardwareUnsupported : ((processIdModel.GetNumber() == 12) ? SupportedMode.ProtocolUnsupported : SupportedMode.EnvironmentInvalid));
		ReasonModel18 obj = new ReasonModel18
		{
			Status = status
		};
		string text3;
		if (errorSchemaVersionDto != null)
		{
			CodeDto error = errorSchemaVersionDto.Error;
			if (error != null)
			{
				text3 = error.Message;
				if (text3 != null)
				{
					goto IL_0071;
				}
			}
		}
		text3 = text2 + " exited with code " + processIdModel.GetNumber() + ".";
		goto IL_0071;
		IL_0071:
		obj.Reason = text3;
		obj.SetExecutablePathModel(executablePathModel);
		obj.Version = engineVersionDto;
		obj.SetRawSchemaVersionDto(rawSchemaVersionDto);
		obj.Error = errorSchemaVersionDto;
		return obj;
	}

	private static ReasonModel18 ResolveReasonModel18SupportedMode(SupportedMode supportedMode, string text, ExecutablePathModel executablePathModel, EngineVersionDto engineVersionDto, RawSchemaVersionDto rawSchemaVersionDto)
	{
		ReasonModel18 reasonModel = new ReasonModel18();
		reasonModel.Status = supportedMode;
		reasonModel.Reason = text;
		reasonModel.SetExecutablePathModel(executablePathModel);
		reasonModel.Version = engineVersionDto;
		reasonModel.SetRawSchemaVersionDto(rawSchemaVersionDto);
		return reasonModel;
	}

	private static T Compute<T>(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new InvalidDataException("The engine returned no JSON output.");
		}
		try
		{
			T val = JsonConvert.DeserializeObject<T>(value);
			if (val == null)
			{
				throw new InvalidDataException("The engine returned an empty JSON object.");
			}
			return val;
		}
		catch (BoosterXException3 innerException)
		{
			throw new InvalidDataException("The engine returned invalid JSON.", innerException);
		}
	}

	internal static ErrorSchemaVersionDto ResolveErrorSchemaVersionDto(string value)
	{
		try
		{
			ErrorSchemaVersionDto errorSchemaVersionDto = Compute<ErrorSchemaVersionDto>(value);
			return string.Equals(errorSchemaVersionDto.ErrorSchemaVersion, "error-v1", StringComparison.Ordinal) ? errorSchemaVersionDto : null;
		}
		catch (Exception ex) when (((ex is BoosterXException3 || ex is InvalidDataException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	internal static T ReadFile<T>(string value)
	{
		try
		{
			T val = JsonConvert.DeserializeObject<T>(File.ReadAllText(value, Encoding.UTF8));
			if (val == null)
			{
				throw new InvalidDataException("JSON file is empty: " + value);
			}
			return val;
		}
		catch (BoosterXException3 innerException)
		{
			throw new InvalidDataException("JSON file is invalid: " + value, innerException);
		}
	}

	private static string GetText()
	{
		lock (_syncRoot)
		{
			string path = CryptoHelper9.EnsureDirectory(HistoryHelper.GetText2());
			Assembly assembly = typeof(EngineContractService).Assembly;
			string[] array = new string[4] { "PCBenchmarkX.exe", "engine-contract.json", "protocol-manifest.json", "THIRD_PARTY_NOTICES.md" };
			foreach (string text in array)
			{
				DeletePath(assembly, "BoosterX.Resources.Embedded.PcBenchmark." + text, Path.Combine(path, text));
			}
			return Path.Combine(path, "PCBenchmarkX.exe");
		}
	}

	private static void DeletePath(Assembly assembly, string text, string text2)
	{
		if (File.Exists(text2))
		{
			RunAction(text2);
		}
		string text3;
		using (Stream stream = assembly.GetManifestResourceStream(text) ?? throw new InvalidDataException("Missing embedded PC Benchmark X resource: " + text))
		{
			text3 = CryptoHelper9.ComputeHash(stream);
		}
		if (File.Exists(text2) && CryptoHelper9.Matches(CryptoHelper9.FormatText(text2), text3))
		{
			return;
		}
		string text4 = text2 + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			using (Stream stream2 = assembly.GetManifestResourceStream(text) ?? throw new InvalidDataException("Missing embedded PC Benchmark X resource: " + text))
			{
				FileStream fileStream = new FileStream(text4, System.IO.FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.WriteThrough);
				try
				{
					stream2.CopyTo(fileStream);
					fileStream.Flush(flushToDisk: true);
				}
				finally
				{
					((IDisposable)fileStream).Dispose();
				}
			}
			if (!CryptoHelper9.Matches(CryptoHelper9.FormatText(text4), text3))
			{
				throw new InvalidDataException("Embedded engine resource failed SHA-256 verification.");
			}
			if (File.Exists(text2))
			{
				File.Replace(text4, text2, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text4, text2);
			}
		}
		finally
		{
			if (File.Exists(text4))
			{
				File.Delete(text4);
			}
		}
	}

	private static void RunAction(string value)
	{
		if ((File.GetAttributes(value) & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException("Reparse points are not allowed for the engine package: " + value);
		}
	}

	private static string FormatText(string value)
	{
		if (!Path.IsPathRooted(value))
		{
			throw new InvalidDataException("PCBX_ENGINE_PATH must be absolute.");
		}
		string fullPath = Path.GetFullPath(value);
		if (!string.Equals(Path.GetFileName(fullPath), "PCBenchmarkX.exe", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidDataException("PCBX_ENGINE_PATH must point to PCBenchmarkX.exe.");
		}
		return fullPath;
	}

	private static string GetText2()
	{
		return null;
	}
}
