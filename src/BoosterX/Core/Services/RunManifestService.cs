using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using BoosterX.UI;
using PcBenchmark.Policy;

namespace BoosterX.Core;

internal sealed class RunManifestService
{
	internal BuildIdDto ResolveBuildIdDto(ManifestVersionDtoManager manifestVersionDtoManager, PublicAliasModel publicAliasModel, string text2)
	{
		if (publicAliasModel == null)
		{
			publicAliasModel = new PublicAliasModel();
		}
		SummaryModel summaryModel;
		PolicyRevisionDto2 policyRevisionDto;
		ManifestVersionDto2 manifestVersionDto;
		string text3;
		CpuThroughputFpsDto cpuThroughputFpsDto;
		CpuModel4 cpuModel;
		BenchmarkScorePolicy benchmarkScorePolicy;
		if (manifestVersionDtoManager?.GetManifestVersionDto2() != null && manifestVersionDtoManager.GetPolicyRevisionDto2() != null && manifestVersionDtoManager.GetSummaryModel() != null)
		{
			summaryModel = manifestVersionDtoManager.GetSummaryModel();
			policyRevisionDto = manifestVersionDtoManager.GetPolicyRevisionDto2();
			manifestVersionDto = manifestVersionDtoManager.GetManifestVersionDto2();
			ApplySummaryModel(summaryModel, policyRevisionDto, manifestVersionDto, manifestVersionDtoManager.GetInt64Handler3());
			text3 = FormatText(manifestVersionDtoManager);
			if (!Guid.TryParse(text3, out var _))
			{
				throw CreateBoosterXException5((BoosterXExceptionKind)1, "The benchmark build is not registered.");
			}
			cpuThroughputFpsDto = CpuThroughputFpsDtoHelper.ResolveCpuThroughputFpsDto(policyRevisionDto);
			CpuFpsModel cpuFpsModel = CpuFpsModelHelper.ResolveCpuFpsModel(summaryModel.Score.GetText2());
			if (cpuFpsModel != null && string.Equals(summaryModel.GetTransitionModelManager().GetText15(), "provisional-dev-reference-2026-08-21", StringComparison.Ordinal) && CryptoHelper9.Matches(summaryModel.GetTransitionModelManager().GetText16(), "C2615F5961D470F764AC11BFFB3B2DA546564A178FE9F2D0F3AEB6DC803D2206"))
			{
				if (!(summaryModel.Score.GetText() == "score-model-configurable-v1"))
				{
					cpuModel = CpuModelHelper.ResolveCpuModel4CpuThroughputFpsDto(cpuThroughputFpsDto, cpuFpsModel, summaryModel.Score.GetText());
					goto IL_013f;
				}
				Int64Handler3 int64Handler = manifestVersionDtoManager.GetInt64Handler3();
				if (int64Handler != null)
				{
					benchmarkScorePolicy = int64Handler.GetBenchmarkPolicyDocument().Score;
					if (benchmarkScorePolicy != null)
					{
						goto IL_011a;
					}
				}
				benchmarkScorePolicy = new BenchmarkScorePolicy();
				goto IL_011a;
			}
			throw CreateBoosterXException5((BoosterXExceptionKind)5, "The score reference profile is not supported by this submission protocol.");
		}
		throw CreateBoosterXException5((BoosterXExceptionKind)6, "A validated finalized bundle is required.");
		IL_011a:
		Int64Handler3 int64Handler2 = manifestVersionDtoManager.GetInt64Handler3();
		object obj;
		if (int64Handler2 != null)
		{
			obj = int64Handler2.GetBenchmarkPolicyDocument().Algorithm;
			if (obj != null)
			{
				goto IL_013a;
			}
		}
		obj = "weighted-geometric-v1";
		goto IL_013a;
		IL_013a:
		cpuModel = CpuModelHelper.ResolveCpuModel4(cpuThroughputFpsDto, benchmarkScorePolicy, (string)obj);
		goto IL_013f;
		IL_013f:
		CpuModel4 cpuModel2 = cpuModel;
		if (!cpuModel2.GetFlag())
		{
			throw CreateBoosterXException5((BoosterXExceptionKind)10, cpuModel2.GetText());
		}
		PerformanceDto performanceDto = ResolvePerformanceDto(summaryModel.Score);
		if (CpuModelHelper.IsValidDouble(performanceDto.Pc, cpuModel2.GetAmount4()) && CpuModelHelper.IsValidDouble(performanceDto.Performance, cpuModel2.GetAmount()) && CpuModelHelper.IsValidDouble(performanceDto.CoreLatency, cpuModel2.GetAmount2()) && CpuModelHelper.IsValidDouble(performanceDto.Consistency, cpuModel2.GetAmount3()))
		{
			string text4 = ReadFile(manifestVersionDtoManager.GetText());
			List<NameDto5> items = ResolveNameDto5(manifestVersionDtoManager, text4);
			string text5 = (publicAliasModel.GetFlag4() ? AZHelper.NormalizeText(publicAliasModel.PublicAlias) : null);
			BuildIdDto obj2 = new BuildIdDto
			{
				BuildId = text3,
				Identity = new PolicyRevisionDto3
				{
					RunId = summaryModel.Summary.RunId,
					PolicyRevision = summaryModel.GetTransitionModelManager().GetNumber(),
					PolicySha256 = (summaryModel.GetTransitionModelManager().GetText() ?? string.Empty),
					EngineVersion = summaryModel.GetTransitionModelManager().GetText4(),
					EngineContract = summaryModel.GetTransitionModelManager().GetText5(),
					BenchmarkProtocol = summaryModel.GetTransitionModelManager().GetText6(),
					WorkloadVersion = summaryModel.GetTransitionModelManager().GetText7(),
					WorkloadFingerprint = summaryModel.GetTransitionModelManager().GetText10(),
					ResultSchema = summaryModel.GetTransitionModelManager().GetText8(),
					RawSchema = policyRevisionDto.Measurement.RawSchemaVersion,
					StatisticsVersion = policyRevisionDto.Measurement.StatisticsModelVersion,
					ScoreModel = summaryModel.Score.GetText(),
					QualityModel = summaryModel.GetDebuggerModel()?.GetText(),
					ProtocolManifestVersion = "protocol-manifest-v1",
					RunManifestVersion = summaryModel.GetTransitionModelManager().GetText9(),
					EngineExeSha256 = manifestVersionDto.Identity?.ExeSha256,
					ProtocolIdentityVersion = summaryModel.GetTransitionModelManager().GetText13(),
					ProtocolIdentityHash = summaryModel.GetTransitionModelManager().GetText14(),
					ReferenceProfileId = summaryModel.GetTransitionModelManager().GetText15(),
					ReferenceProfileHash = summaryModel.GetTransitionModelManager().GetText16(),
					DurationProfileId = summaryModel.GetTransitionModelManager().GetText18(),
					ExecutionProfileVersion = summaryModel.GetTransitionModelManager().GetText20(),
					ExecutionProfileKind = summaryModel.GetTransitionModelManager().GetText21(),
					ExecutionProfileHash = summaryModel.GetTransitionModelManager().GetText22(),
					EnabledTests = ResolveString(summaryModel.GetTransitionModelManager().GetReadOnlyList()),
					EffectiveDurationsMs = ResolveTransitionDto2(summaryModel.GetTransitionModelManager().GetTransitionModel())
				},
				Run = new TimestampUtcDto
				{
					TimestampUtc = summaryModel.Summary.GetDateTimeOffset().ToUniversalTime().ToString("O", CultureInfo.InvariantCulture),
					DurationMs = summaryModel.Summary.GetNumber(),
					Status = summaryModel.Summary.Status,
					DiagnosticRun = (summaryModel.GetDebuggerModel()?.GetFlag2() ?? false)
				},
				Benchmark = new ScoreClassDto
				{
					ScoreClass = ((summaryModel.Score.Kind == BoosterX.UI.CandidateMode.Official) ? CandidateMode.Official : CandidateMode.Candidate),
					ReferenceProfile = summaryModel.Score.GetText2(),
					ScoreAvailable = summaryModel.Score.GetFlag(),
					ScoreEligible = summaryModel.Score.GetNullable().GetValueOrDefault(),
					ClientReportedScore = performanceDto
				},
				Hardware = CpuDtoHelper.ResolveCpuDto(summaryModel.GetOperatingSystemModel(), flag: true, summaryModel.GetSchemaVersionDto()?.Memory?.GetInt64()),
				Metrics = new CanonicalScoreInputsDto
				{
					CanonicalScoreInputs = cpuThroughputFpsDto,
					OptionalDisplayLatency = (publicAliasModel.GetFlag2() ? ResolveAvailableDto(summaryModel.Display) : null),
					Diagnostics = ResolveSchemaVersionDto4(policyRevisionDto, summaryModel, publicAliasModel)
				},
				Quality = ResolveEligibleDto(summaryModel.GetDebuggerModel()),
				Artifacts = new ItemsDto
				{
					Items = items,
					RawAuditOptIn = publicAliasModel.GetFlag3()
				},
				Client = new ClientProtocolDto
				{
					ApplicationVersion = AZHelper.FormatText(text2 ?? Assembly.GetExecutingAssembly().GetName().Version?.ToString())
				},
				Integrity = new CanonicalizationDto
				{
					BundleManifestSha256 = text4,
					ChallengeBinding = null
				},
				Publication = new PublishAliasDto
				{
					PublishAlias = (text5 != null),
					PublicAlias = text5,
					PublishProBadge = publicAliasModel.GetFlag5(),
					OptimizationIndex = (publicAliasModel.GetFlag6() ? publicAliasModel.OptimizationIndex : null),
					PublishOptimizationIndex = (publicAliasModel.GetFlag6() && publicAliasModel.OptimizationIndex != null)
				},
				SystemProfile = SchemaVersionDtoHelper.ResolveSchemaVersionDto(summaryModel.GetSchemaVersionDto(), publicAliasModel)
			};
			CryptoHelper4.ApplyBuildIdDto(obj2);
			return obj2;
		}
		throw CreateBoosterXException5((BoosterXExceptionKind)11, "Client-reported score does not match independent recomputation.");
	}

	private static List<string> ResolveString(IReadOnlyList<string> items)
	{
		string[] entries = "cpu,gpu_geometry,gpu_shader,gpu_compute,combined,latency_baseline,latency_loaded".Split(',');
		Dictionary<string, int> cache = entries.Select((string value5, int count5P1) => new
		{
			id = value5,
			index = count5P1
		}).ToDictionary(input6 => input6.id, input7 => input7.index, StringComparer.Ordinal);
		int value10;
		return (items ?? Array.Empty<string>()).Where((string value8) => !string.IsNullOrWhiteSpace(value8)).Distinct(StringComparer.Ordinal).OrderBy((string value2) => (!cache.TryGetValue(value2, out value10)) ? entries.Length : value10)
			.ThenBy((string value9) => value9, StringComparer.Ordinal)
			.ToList();
	}

	private static TransitionDto2 ResolveTransitionDto2(TransitionModel transitionModel)
	{
		if (transitionModel != null)
		{
			return new TransitionDto2
			{
				Transition = transitionModel.Transition,
				Warmup = transitionModel.Warmup,
				Cpu = transitionModel.Cpu,
				Gpu = transitionModel.Gpu,
				Combined = transitionModel.Combined,
				Calibration = transitionModel.Calibration,
				LatencyWarmup = transitionModel.LatencyWarmup,
				LatencyBaseline = transitionModel.LatencyBaseline,
				LatencyLoaded = transitionModel.LatencyLoaded
			};
		}
		return null;
	}

	private static void ApplySummaryModel(SummaryModel summaryModel, PolicyRevisionDto2 policyRevisionDto2, ManifestVersionDto2 manifestVersionDto2, Int64Handler3 int64Handler3)
	{
		bool num;
		if (summaryModel.Score.GetText() == "score-model-configurable-v1")
		{
			if (int64Handler3 != null)
			{
				if (int64Handler3.GetNumber() == summaryModel.GetTransitionModelManager().GetNumber())
				{
					num = int64Handler3.GetText2() != summaryModel.GetTransitionModelManager().GetText();
					goto IL_006b;
				}
			}
			else if (summaryModel.GetTransitionModelManager().GetNumber() == 0L)
			{
				num = !string.IsNullOrEmpty(summaryModel.GetTransitionModelManager().GetText());
				goto IL_006b;
			}
			goto IL_006d;
		}
		goto IL_0079;
		IL_01c8:
		object obj;
		string text = (string)obj;
		int num2;
		bool flag;
		string text2 = ((num2 != 0) ? "CC2090677484FEF5684C9F1805EEDAFC91F707F805706E2E083285F8E643B0D7" : (flag ? "146789EA7B171C6F41D9D1FF1FD7770518D2BC1E49535B6CE19A156782931F65" : "432D84E702B7C8A68919AB429D503C996635BA4BBBBABD26D76AC68CEF20A96C"));
		string b = ((num2 != 0) ? "candidate-duration-profile-v1" : "candidate-duration-profile-v2");
		if (string.Equals(summaryModel.GetTransitionModelManager()?.GetText20(), "execution-profile-v1", StringComparison.Ordinal) && string.Equals(summaryModel.GetTransitionModelManager()?.GetText21(), "candidate", StringComparison.Ordinal) && CryptoHelper9.Matches(summaryModel.GetTransitionModelManager()?.GetText22(), text))
		{
			if (!string.Equals(summaryModel.GetTransitionModelManager()?.GetText13(), "protocol-identity-v1", StringComparison.Ordinal) || !CryptoHelper9.Matches(summaryModel.GetTransitionModelManager()?.GetText14(), text2) || !string.Equals(summaryModel.GetTransitionModelManager()?.GetText18(), b, StringComparison.Ordinal))
			{
				throw CreateBoosterXException5((BoosterXExceptionKind)0, "The run does not carry a supported Candidate protocol identity.");
			}
			return;
		}
		throw CreateBoosterXException5((BoosterXExceptionKind)7, "Only the canonical Candidate execution profile can be submitted.");
		IL_006b:
		if (num)
		{
			goto IL_006d;
		}
		goto IL_0079;
		IL_0079:
		if (manifestVersionDto2.Finalized && string.Equals(manifestVersionDto2.Status, "completed", StringComparison.Ordinal) && string.Equals(summaryModel.Summary?.Status, "completed", StringComparison.Ordinal) && string.Equals(summaryModel.Summary?.RunId, manifestVersionDto2.RunId, StringComparison.OrdinalIgnoreCase))
		{
			if (!policyRevisionDto2.DiagnosticRun)
			{
				DebuggerModel debuggerModel = summaryModel.GetDebuggerModel();
				if (debuggerModel == null || !debuggerModel.GetFlag2())
				{
					if (summaryModel.GetDebuggerModel() != null && !summaryModel.GetDebuggerModel().GetFlag())
					{
						CpuModel3 score = summaryModel.Score;
						if (score != null && score.GetFlag() && summaryModel.Score.GetNullable().GetValueOrDefault())
						{
							if (summaryModel.Score.Kind == BoosterX.UI.CandidateMode.Unknown)
							{
								throw CreateBoosterXException5((BoosterXExceptionKind)4, "Score classification is unknown.");
							}
							if (flag = CoreUtility34.Validate(summaryModel.GetTransitionModelManager()?.GetText4(), summaryModel.Score.GetText()))
							{
								num2 = ((summaryModel.Score.GetText() == "score-model-1.2-candidate-1") ? 1 : 0);
								if (num2 != 0)
								{
									obj = "1AE6911A02FA5785BEDDDD1841F6DC3CB8AC00AE2CCF80FA0F1BA6D82A6E5EFD";
									goto IL_01c8;
								}
							}
							else
							{
								num2 = 0;
							}
							obj = ((int64Handler3 == null) ? "2D03776A08DEDA7A2A5CB580BA5A50B2B04CC925B791A9133B7E2ECDF1672090" : Int64Handler3.FormatText(int64Handler3.CreateBenchmarkMeasurementProfile("candidate")));
							goto IL_01c8;
						}
						throw CreateBoosterXException5((BoosterXExceptionKind)6, "The engine did not mark this score as available and eligible.");
					}
					throw CreateBoosterXException5((BoosterXExceptionKind)8, "Run Quality is invalid or unavailable.");
				}
			}
			throw CreateBoosterXException5((BoosterXExceptionKind)7, "Diagnostic runs are not leaderboard eligible.");
		}
		throw CreateBoosterXException5((BoosterXExceptionKind)6, "Only a completed finalized run can be submitted.");
		IL_006d:
		throw CreateBoosterXException5((BoosterXExceptionKind)0, "Signed capture policy is missing.");
	}

	private static string FormatText(ManifestVersionDtoManager manifestVersionDtoManager)
	{
		SummaryModel summaryModel = manifestVersionDtoManager.GetSummaryModel();
		if (!string.IsNullOrEmpty(summaryModel.GetTransitionModelManager().GetText3()))
		{
			return summaryModel.GetTransitionModelManager().GetText3();
		}
		PolicyRevisionDto identity = manifestVersionDtoManager.GetManifestVersionDto2().Identity;
		if (!CoreUtility34.Validate(identity?.Engine, identity?.Score))
		{
			return null;
		}
		return Guid.ParseExact(CryptoHelper4.FormatText2(new
		{
			engine_version = identity.Engine,
			exe_sha256 = identity.ExeSha256.ToUpperInvariant(),
			engine_contract_version = manifestVersionDtoManager.GetManifestVersionDto2().EngineContractVersion,
			benchmark_protocol = identity.Protocol,
			workload_version = identity.Workload,
			result_schema_version = identity.ResultSchema,
			raw_schema_version = identity.RawSchema,
			statistics_version = identity.Statistics,
			quality_model_id = summaryModel.GetDebuggerModel().GetText(),
			protocol_manifest_version = "protocol-manifest-v1",
			run_manifest_version = manifestVersionDtoManager.GetManifestVersionDto2().ManifestVersion,
			workload_fingerprint = identity.Fingerprint.ToUpperInvariant(),
			protocol_identity_version = identity.ProtocolIdentityVersion,
			protocol_identity_hash = identity.ProtocolIdentityHash.ToUpperInvariant(),
			reference_profile_id = identity.ReferenceProfileId,
			reference_profile_hash = identity.ReferenceProfileHash.ToUpperInvariant(),
			duration_profile_id = identity.DurationProfileId,
			score_model_id = identity.Score,
			candidate_execution_profile_version = identity.ExecutionProfileVersion,
			candidate_execution_profile_hash = identity.ExecutionProfileHash.ToUpperInvariant(),
			candidate_enabled_tests = ResolveString(summaryModel.GetTransitionModelManager().GetReadOnlyList()),
			candidate_effective_durations_ms = ResolveTransitionDto2(summaryModel.GetTransitionModelManager().GetTransitionModel())
		}).Substring(0, 32), "N").ToString("D");
	}

	private static PerformanceDto ResolvePerformanceDto(CpuModel3 cpuModel3)
	{
		if (!cpuModel3.GetNullable2().HasValue || !cpuModel3.GetNullable3().HasValue || !cpuModel3.GetNullable4().HasValue || !cpuModel3.GetNullable5().HasValue)
		{
			throw CreateBoosterXException5((BoosterXExceptionKind)9, "One or more client score fields are missing.");
		}
		return new PerformanceDto
		{
			Pc = cpuModel3.GetNullable2().Value,
			Performance = cpuModel3.GetNullable3().Value,
			CoreLatency = cpuModel3.GetNullable4().Value,
			Consistency = cpuModel3.GetNullable5().Value
		};
	}

	private static AvailableDto ResolveAvailableDto(CountModelManager countModelManager)
	{
		if (countModelManager != null)
		{
			return new AvailableDto
			{
				Available = countModelManager.GetFlag(),
				BaselineP50Ms = ((!countModelManager.GetFlag()) ? null : countModelManager.GetCountModel()?.GetNullable4()),
				BaselineP95Ms = ((!countModelManager.GetFlag()) ? null : countModelManager.GetCountModel()?.GetNullable6()),
				BaselineP99Ms = ((!countModelManager.GetFlag()) ? null : countModelManager.GetCountModel()?.GetNullable7()),
				LoadedP50Ms = ((!countModelManager.GetFlag()) ? null : countModelManager.GetCountModel2()?.GetNullable4()),
				LoadedP95Ms = ((!countModelManager.GetFlag()) ? null : countModelManager.GetCountModel2()?.GetNullable6()),
				LoadedP99Ms = ((!countModelManager.GetFlag()) ? null : countModelManager.GetCountModel2()?.GetNullable7())
			};
		}
		return null;
	}

	private static SchemaVersionDto4 ResolveSchemaVersionDto4(PolicyRevisionDto2 policyRevisionDto2, SummaryModel summaryModel, PublicAliasModel publicAliasModel)
	{
		if (policyRevisionDto2 == null)
		{
			return null;
		}
		SchemaVersionDto4 schemaVersionDto = new SchemaVersionDto4
		{
			Presentation = (publicAliasModel.GetFlag11() ? policyRevisionDto2.Presentation : null),
			Statistics = policyRevisionDto2.Measurement?.Statistics?.Phases?.Where((PhaseDto phaseDto10) => phaseDto10 != null).Take(64).ToList(),
			LatencyPath = ((publicAliasModel.GetFlag2() || publicAliasModel.GetFlag12()) ? policyRevisionDto2.LatencyPath : null),
			PresentData = ((publicAliasModel.GetFlag2() || publicAliasModel.GetFlag12()) ? policyRevisionDto2.PresentData : null),
			Quality = policyRevisionDto2.Quality
		};
		object obj;
		if (summaryModel != null)
		{
			DebuggerModel debuggerModel = summaryModel.GetDebuggerModel();
			if (debuggerModel != null)
			{
				obj = debuggerModel.Issues;
				if (obj != null)
				{
					goto IL_00e9;
				}
			}
		}
		obj = Array.Empty<BoosterX.UI.HighBackgroundCpuMode>();
		goto IL_00e9;
		IL_016a:
		object obj2;
		schemaVersionDto.EngineWarnings = ((IEnumerable<string>)obj2).Select(AZHelper.FormatText).Where((string value12) => !string.IsNullOrWhiteSpace(value12)).Distinct(StringComparer.Ordinal)
			.Take(32)
			.ToList();
		if (schemaVersionDto.Presentation == null && (schemaVersionDto.Statistics == null || schemaVersionDto.Statistics.Count == 0) && schemaVersionDto.LatencyPath == null && schemaVersionDto.PresentData == null && schemaVersionDto.Quality == null)
		{
			return null;
		}
		return schemaVersionDto;
		IL_00e9:
		schemaVersionDto.QualityWarnings = ((IEnumerable<BoosterX.UI.HighBackgroundCpuMode>)obj).Select(ResolveHighBackgroundCpuMode).Select((HighBackgroundCpuMode highBackground11) => highBackground11.ToString()).Distinct(StringComparer.Ordinal)
			.Take(32)
			.ToList();
		if (summaryModel != null)
		{
			DebuggerModel debuggerModel2 = summaryModel.GetDebuggerModel();
			if (debuggerModel2 != null)
			{
				obj2 = debuggerModel2.GetReadOnlyList();
				if (obj2 != null)
				{
					goto IL_016a;
				}
			}
		}
		obj2 = Array.Empty<string>();
		goto IL_016a;
	}

	private static EligibleDto ResolveEligibleDto(DebuggerModel debuggerModel)
	{
		EligibleDto obj = new EligibleDto
		{
			Eligible = (debuggerModel != null && !debuggerModel.GetFlag() && !debuggerModel.GetFlag2()),
			Classification = AZHelper.FormatText(debuggerModel?.Status),
			Invalid = (debuggerModel?.GetFlag() ?? true),
			DiagnosticRun = (debuggerModel?.GetFlag2() ?? false)
		};
		object obj2;
		if (debuggerModel != null)
		{
			obj2 = debuggerModel.Issues;
			if (obj2 != null)
			{
				goto IL_0073;
			}
		}
		obj2 = Array.Empty<BoosterX.UI.HighBackgroundCpuMode>();
		goto IL_0073;
		IL_0073:
		obj.Warnings = ((IEnumerable<BoosterX.UI.HighBackgroundCpuMode>)obj2).Select(ResolveHighBackgroundCpuMode).Distinct().OrderBy((HighBackgroundCpuMode highBackground13) => highBackground13.ToString(), StringComparer.Ordinal)
			.ToList();
		obj.EngineWarningCount = (debuggerModel?.GetReadOnlyList()?.Count).GetValueOrDefault();
		return obj;
	}

	private static HighBackgroundCpuMode ResolveHighBackgroundCpuMode(BoosterX.UI.HighBackgroundCpuMode highBackgroundCpuMode)
	{
		return highBackgroundCpuMode switch
		{
			BoosterX.UI.HighBackgroundCpuMode.HighBackgroundCpu => HighBackgroundCpuMode.HighBackgroundCpu, 
			BoosterX.UI.HighBackgroundCpuMode.FocusLost => HighBackgroundCpuMode.FocusLost, 
			BoosterX.UI.HighBackgroundCpuMode.DisplayChanged => HighBackgroundCpuMode.DisplayChanged, 
			BoosterX.UI.HighBackgroundCpuMode.DebuggerAttached => HighBackgroundCpuMode.DebuggerAttached, 
			BoosterX.UI.HighBackgroundCpuMode.RemoteSession => HighBackgroundCpuMode.RemoteSession, 
			BoosterX.UI.HighBackgroundCpuMode.OnBattery => HighBackgroundCpuMode.OnBattery, 
			BoosterX.UI.HighBackgroundCpuMode.BatterySaver => HighBackgroundCpuMode.BatterySaver, 
			BoosterX.UI.HighBackgroundCpuMode.CollectionIssue => HighBackgroundCpuMode.CollectionIssue, 
			_ => throw new ArgumentOutOfRangeException("issue", highBackgroundCpuMode, null), 
		};
	}

	private static List<NameDto5> ResolveNameDto5(ManifestVersionDtoManager manifestVersionDtoManager, string text)
	{
		List<NameDto5> list = (manifestVersionDtoManager.GetManifestVersionDto2().Artifacts ?? new List<PathDto>()).Select((PathDto pathDto14) => ResolveNameDto5String(pathDto14.Path, pathDto14.Size, pathDto14.Sha256)).OrderBy((NameDto5 nameDto515) => nameDto515.Name, StringComparer.Ordinal).ToList();
		string fileName = Path.Combine(manifestVersionDtoManager.GetText(), "run-manifest.json");
		list.Add(ResolveNameDto5String("run-manifest.json", new FileInfo(fileName).Length, text));
		return list.OrderBy((NameDto5 nameDto516) => nameDto516.Name, StringComparer.Ordinal).ToList();
	}

	private static NameDto5 ResolveNameDto5String(string value, long count, string text2)
	{
		if (!string.IsNullOrWhiteSpace(value) && !Path.IsPathRooted(value) && string.Equals(Path.GetFileName(value), value, StringComparison.Ordinal) && count >= 0L && CryptoHelper9.Validate(text2))
		{
			ResultMode resultMode = value switch
			{
				"engine.jsonl" => ResultMode.EngineLog, 
				"raw-samples.pcbx" => ResultMode.RawSamples, 
				"run-manifest.json" => ResultMode.RunManifest, 
				"protocol-manifest.json" => ResultMode.ProtocolManifest, 
				"result.json" => ResultMode.Result, 
				_ => ResultMode.Other, 
			};
			NameDto5 nameDto = new NameDto5();
			nameDto.Name = value;
			nameDto.Kind = resultMode;
			nameDto.SizeBytes = count;
			nameDto.Sha256 = text2.ToUpperInvariant();
			nameDto.Required = true;
			NameDto5 nameDto2 = nameDto;
			string uploadPolicy;
			switch (resultMode)
			{
			default:
				uploadPolicy = "DescriptorOnly";
				break;
			case ResultMode.RawSamples:
				uploadPolicy = "VerificationChallengeOnly";
				break;
			case ResultMode.Result:
			case ResultMode.ProtocolManifest:
			case ResultMode.RunManifest:
				uploadPolicy = "CompactSubmission";
				break;
			}
			nameDto2.UploadPolicy = uploadPolicy;
			nameDto.ContentEncoding = ((resultMode == ResultMode.RawSamples) ? "pcbx-native" : "identity");
			return nameDto;
		}
		throw CreateBoosterXException5((BoosterXExceptionKind)16, "Artifact metadata is invalid.");
	}

	private static string ReadFile(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw CreateBoosterXException5((BoosterXExceptionKind)6, "Bundle path is unavailable locally.");
		}
		string path = Path.Combine(value, "bundle.complete");
		string text = Path.Combine(value, "run-manifest.json");
		if (File.Exists(path) && File.Exists(text))
		{
			string text2 = File.ReadAllText(path, Encoding.ASCII).Trim();
			if (!CryptoHelper9.Validate(text2) || !CryptoHelper9.Matches(text2, CryptoHelper9.FormatText(text)))
			{
				throw CreateBoosterXException5((BoosterXExceptionKind)16, "Run manifest identity is invalid.");
			}
			return text2.ToUpperInvariant();
		}
		throw CreateBoosterXException5((BoosterXExceptionKind)6, "Finalized bundle markers are missing.");
	}

	private static BoosterXException5 CreateBoosterXException5(BoosterXExceptionKind boosterXExceptionKind, string text)
	{
		return new BoosterXException5(boosterXExceptionKind, text);
	}
}
