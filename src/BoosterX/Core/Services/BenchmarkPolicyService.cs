using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.PcBenchmark;
using PcBenchmark.Policy;

namespace BoosterX.Core;

internal sealed class BenchmarkPolicyService
{
	private readonly ProcessIdModelHandler _processIdModelHandler;

	internal BenchmarkPolicyService(ProcessIdModelHandler processIdModelHandler = null)
	{
		_processIdModelHandler = processIdModelHandler ?? new ProcessIdModelHandler();
	}

	internal async Task<ManifestVersionDtoManager> ResolveManifestVersionDtoManagerAsync(string value, string text, string text2, ExecutablePathModel executablePathModel, CancellationToken cancellationToken, bool flag5, bool flag6)
	{
		string fullPath = Path.GetFullPath(value);
		if (!Directory.Exists(fullPath))
		{
			throw new InvalidDataException("The benchmark output root does not exist.");
		}
		RunAction(fullPath);
		string text3 = CryptoHelper9.FormatTextString(fullPath, text, text2);
		if (!Directory.Exists(text3))
		{
			throw new InvalidDataException("The engine bundle directory does not exist.");
		}
		RunAction(text3);
		string text4 = Path.Combine(text3, "bundle.complete");
		string path = Path.Combine(text3, "bundle.incomplete");
		string text5 = Path.Combine(text3, "run-manifest.json");
		string text6;
		if (File.Exists(text4) && !File.Exists(path) && File.Exists(text5))
		{
			ManifestVersionDto2 manifestVersionDto = EngineContractService.ReadFile<ManifestVersionDto2>(text5);
			if (flag5 && (!flag6 || !IsValidPolicyRevisionDto(manifestVersionDto?.Identity)))
			{
				ProcessIdModelHandler processIdModelHandler = _processIdModelHandler;
				TimeSpanManager3 timeSpanManager = new TimeSpanManager3();
				timeSpanManager.SetText(executablePathModel.ExecutablePath);
				timeSpanManager.SetTextString(executablePathModel.GetText());
				timeSpanManager.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "--verify-bundle", text3 }));
				timeSpanManager.SetTimeSpan(TimeSpan.FromSeconds(2.0));
				ProcessIdModel processIdModel = await processIdModelHandler.LaunchProcessAsync(timeSpanManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (processIdModel.GetNumber() != 0)
				{
					ErrorSchemaVersionDto errorSchemaVersionDto = EngineContractService.ResolveErrorSchemaVersionDto(processIdModel.GetText());
					if (errorSchemaVersionDto != null)
					{
						CodeDto error = errorSchemaVersionDto.Error;
						if (error != null)
						{
							text6 = error.Message;
							if (text6 != null)
							{
								goto IL_0253;
							}
						}
					}
					text6 = "Native bundle verification failed with exit code " + processIdModel.GetNumber() + ".";
					goto IL_0253;
				}
			}
			string text7 = Path.Combine(text3, "benchmark-policy.json");
			Int64Handler3 int64Handler = ((manifestVersionDto != null && manifestVersionDto.Identity?.PolicyRevision > 0L) ? Int64Handler3.ReadFile(text7) : null);
			if (int64Handler == null && File.Exists(text7))
			{
				throw new InvalidDataException("Unbound benchmark policy artifact.");
			}
			ApplyManifestVersionDto2(manifestVersionDto, text2, executablePathModel, flag6, int64Handler);
			ReadFile(text4, text5);
			AddEntry(text3, manifestVersionDto, executablePathModel.GetBuildIdDto2());
			PolicyRevisionDto2 policyRevisionDto = EngineContractService.ReadFile<PolicyRevisionDto2>(Path.Combine(text3, "result.json"));
			ApplyPolicyRevisionDto2(policyRevisionDto, manifestVersionDto, executablePathModel);
			ManifestVersionDto manifestVersionDto2 = EngineContractService.ReadFile<ManifestVersionDto>(Path.Combine(text3, "protocol-manifest.json"));
			ApplyManifestVersionDto(manifestVersionDto2, manifestVersionDto, executablePathModel);
			if (manifestVersionDto.Identity.PolicyRevision == policyRevisionDto.PolicyRevision && !(manifestVersionDto.Identity.PolicySha256 != policyRevisionDto.PolicySha256) && manifestVersionDto2.Identity.PolicyRevision == policyRevisionDto.PolicyRevision && !(manifestVersionDto2.Identity.PolicySha256 != policyRevisionDto.PolicySha256))
			{
				if (int64Handler != null)
				{
					CleanupResources(Path.Combine(text3, "raw-samples.pcbx"), int64Handler, manifestVersionDto.Identity);
				}
				ManifestVersionDtoManager manifestVersionDtoManager = new ManifestVersionDtoManager();
				manifestVersionDtoManager.SetInt64Handler3(int64Handler);
				manifestVersionDtoManager.SetText(text3);
				manifestVersionDtoManager.SetManifestVersionDto2(manifestVersionDto);
				manifestVersionDtoManager.SetPolicyRevisionDto2(policyRevisionDto);
				manifestVersionDtoManager.SetSummaryModel(PcBenchmarkHelper3.ResolveSummaryModel(policyRevisionDto, manifestVersionDto, text3, CryptoHelper9.Matches(manifestVersionDto.Identity.ExeSha256, executablePathModel.GetManifestVersionDto().Build.ExeSha256) ? executablePathModel.GetBuildIdDto2().BuildId : null));
				return manifestVersionDtoManager;
			}
			throw new InvalidDataException("Bundle capture policy identity mismatch.");
		}
		throw new InvalidDataException("The engine bundle is not authoritatively complete.");
		IL_0253:
		throw new InvalidDataException(text6);
	}

	private static void ApplyManifestVersionDto2(ManifestVersionDto2 manifestVersionDto2, string text, ExecutablePathModel executablePathModel, bool flag3, Int64Handler3 int64Handler3)
	{
		if (manifestVersionDto2 != null && manifestVersionDto2.Finalized && string.Equals(manifestVersionDto2.ManifestVersion, "run-manifest-v2", StringComparison.Ordinal) && string.Equals(manifestVersionDto2.EngineContractVersion, "engine-contract-v1", StringComparison.Ordinal) && string.Equals(manifestVersionDto2.Mode, "benchmark", StringComparison.Ordinal) && string.Equals(manifestVersionDto2.Status, "completed", StringComparison.Ordinal) && string.Equals(manifestVersionDto2.RunId, text, StringComparison.OrdinalIgnoreCase) && manifestVersionDto2.FinalizedUtc.HasValue && !(manifestVersionDto2.FinalizedUtc.Value < manifestVersionDto2.StartedUtc))
		{
			PolicyRevisionDto policyRevisionDto = manifestVersionDto2.Identity;
			PolicyRevisionDto4 identity = executablePathModel.GetManifestVersionDto().Identity;
			bool flag4 = flag3 && IsValidPolicyRevisionDto(policyRevisionDto);
			bool flag5 = policyRevisionDto?.Score == "score-model-1.2-candidate-1";
			if (int64Handler3 != null)
			{
				BenchmarkMeasurementProfile benchmarkMeasurementProfile = int64Handler3.CreateBenchmarkMeasurementProfile(policyRevisionDto.ExecutionProfileKind);
				if (policyRevisionDto.Score != "score-model-configurable-v1" || int64Handler3.GetNumber() != policyRevisionDto.PolicyRevision || int64Handler3.GetText2() != policyRevisionDto.PolicySha256 || !benchmarkMeasurementProfile.Enabled || !CryptoHelper9.Matches(Int64Handler3.FormatText(benchmarkMeasurementProfile), policyRevisionDto.ExecutionProfileHash) || Int64Handler3.SetDurationsMs(benchmarkMeasurementProfile) != policyRevisionDto.ExecutionProfileDurationsMs || string.Join(",", policyRevisionDto.EnabledTests) != "cpu,gpu_geometry,gpu_shader,gpu_compute,combined,latency_baseline,latency_loaded")
				{
					throw new InvalidDataException("Run profile does not match its signed policy.");
				}
			}
			else if (policyRevisionDto != null)
			{
				if (policyRevisionDto.PolicyRevision != 0L || !string.IsNullOrEmpty(policyRevisionDto.PolicySha256))
				{
					throw new InvalidDataException("Signed benchmark policy is required for a bound run.");
				}
				if (policyRevisionDto.Score == "score-model-configurable-v1" && policyRevisionDto.ExecutionProfileKind != "custom")
				{
					BenchmarkMeasurementProfile benchmarkMeasurementProfile2 = new BenchmarkPolicyDocument().Profiles.SingleOrDefault((BenchmarkMeasurementProfile input2) => input2.Kind == policyRevisionDto.ExecutionProfileKind);
					if (benchmarkMeasurementProfile2 == null || Int64Handler3.SetDurationsMs(benchmarkMeasurementProfile2) != policyRevisionDto.ExecutionProfileDurationsMs || !CryptoHelper9.Matches(Int64Handler3.FormatText(benchmarkMeasurementProfile2), policyRevisionDto.ExecutionProfileHash) || string.Join(",", policyRevisionDto.EnabledTests ?? new List<string>()) != "cpu,gpu_geometry,gpu_shader,gpu_compute,combined,latency_baseline,latency_loaded")
					{
						throw new InvalidDataException("Unbound run does not match the built-in benchmark profile.");
					}
				}
			}
			if (policyRevisionDto != null && (flag4 || string.Equals(policyRevisionDto.Engine, identity.Engine, StringComparison.Ordinal)) && (!MatchesPolicyRevisionDto(policyRevisionDto) || flag3 || CryptoHelper9.Matches(policyRevisionDto.ExeSha256, executablePathModel.GetManifestVersionDto().Build.ExeSha256)) && string.Equals(policyRevisionDto.Protocol, "dev-phase4.6", StringComparison.Ordinal) && EngineContractService.Validate(policyRevisionDto.ResultSchema) && policyRevisionDto.RawSchema == (flag4 ? 5 : 6) && string.Equals(policyRevisionDto.Statistics, "stats-phase4.6-v1", StringComparison.Ordinal) && string.Equals(policyRevisionDto.Workload, "phase4.6-dev-1", StringComparison.Ordinal) && (flag4 || string.Equals(policyRevisionDto.Score, "score-model-configurable-v1", StringComparison.Ordinal)) && string.Equals(policyRevisionDto.Fingerprint, "3F420C2AD6831B441690340EF3BC90C9133AA2B31BE2E015FAB6A05F81661184", StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(policyRevisionDto.ProtocolIdentityVersion, "protocol-identity-v1", StringComparison.Ordinal) && string.Equals(policyRevisionDto.ReferenceProfileId, "provisional-dev-reference-2026-08-21", StringComparison.Ordinal) && CryptoHelper9.Matches(policyRevisionDto.ReferenceProfileHash, "C2615F5961D470F764AC11BFFB3B2DA546564A178FE9F2D0F3AEB6DC803D2206") && Validate(policyRevisionDto.ExecutionProfileKind) && string.Equals(policyRevisionDto.ExecutionProfileVersion, "execution-profile-v1", StringComparison.Ordinal) && CryptoHelper9.Validate(policyRevisionDto.ProtocolIdentityHash) && CryptoHelper9.Validate(policyRevisionDto.ExecutionProfileHash) && !string.IsNullOrWhiteSpace(policyRevisionDto.DurationProfileId) && !string.IsNullOrWhiteSpace(policyRevisionDto.ExecutionProfileDurationsMs) && policyRevisionDto.EnabledTests != null && policyRevisionDto.EnabledTests.Count != 0 && manifestVersionDto2.DiagnosticRun == !MatchesPolicyRevisionDto(policyRevisionDto))
				{
					if (MatchesPolicyRevisionDto(policyRevisionDto) && (!CryptoHelper9.Matches(policyRevisionDto.ProtocolIdentityHash, flag5 ? "CC2090677484FEF5684C9F1805EEDAFC91F707F805706E2E083285F8E643B0D7" : (flag4 ? "146789EA7B171C6F41D9D1FF1FD7770518D2BC1E49535B6CE19A156782931F65" : "432D84E702B7C8A68919AB429D503C996635BA4BBBBABD26D76AC68CEF20A96C")) || !string.Equals(policyRevisionDto.DurationProfileId, flag5 ? "candidate-duration-profile-v1" : "candidate-duration-profile-v2", StringComparison.Ordinal) || !CryptoHelper9.Matches(policyRevisionDto.ExecutionProfileHash, flag5 ? "1AE6911A02FA5785BEDDDD1841F6DC3CB8AC00AE2CCF80FA0F1BA6D82A6E5EFD" : ((int64Handler3 != null) ? Int64Handler3.FormatText(int64Handler3.CreateBenchmarkMeasurementProfile("candidate")) : "2D03776A08DEDA7A2A5CB580BA5A50B2B04CC925B791A9133B7E2ECDF1672090")) || !string.Equals(policyRevisionDto.ExecutionProfileDurationsMs, flag5 ? "500,15000,20000,30000,30000,10000,2000,5000,20000" : ((int64Handler3 != null) ? Int64Handler3.SetDurationsMs(int64Handler3.CreateBenchmarkMeasurementProfile("candidate")) : "500,15000,20000,30000,30000,10000,2000,20000,20000"), StringComparison.Ordinal) || !string.Equals(string.Join(",", policyRevisionDto.EnabledTests), "cpu,gpu_geometry,gpu_shader,gpu_compute,combined,latency_baseline,latency_loaded", StringComparison.Ordinal)))
					{
						throw new InvalidDataException("The Candidate run manifest identity is not canonical.");
					}
					if (!MatchesPolicyRevisionDto(policyRevisionDto) && int64Handler3 == null && (!policyRevisionDto.DurationProfileId.StartsWith("diagnostic-duration-", StringComparison.Ordinal) || !CryptoHelper9.Validate(policyRevisionDto.DurationProfileId.Substring(20))))
					{
						throw new InvalidDataException("The diagnostic run manifest duration identity is invalid.");
					}
					return;
				}
				throw new InvalidDataException("The run manifest protocol identity is incompatible with BoosterX.");
			}
			throw new InvalidDataException("The run manifest identity is incompatible with BoosterX.");
		}
		throw new InvalidDataException("The run manifest is incomplete or does not describe a completed benchmark.");
	}

	private static void ReadFile(string value, string text)
	{
		RunAction(value);
		RunAction(text);
		if (!CryptoHelper9.Matches(File.ReadAllText(value, Encoding.ASCII).Trim(), CryptoHelper9.FormatText(text)))
		{
			throw new InvalidDataException("bundle.complete does not match run-manifest.json.");
		}
	}

	private static void AddEntry(string value, ManifestVersionDto2 manifestVersionDto2, BuildIdDto2 buildIdDto2)
	{
		HashSet<string> _set;
		List<string> list;
		if (manifestVersionDto2.Artifacts != null && manifestVersionDto2.Artifacts.Count != 0)
		{
			_set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (buildIdDto2 != null)
			{
				BenchmarkRequiredDto artifacts = buildIdDto2.Artifacts;
				if (artifacts != null)
				{
					list = artifacts.BenchmarkRequired;
					if (list != null)
					{
						goto IL_0052;
					}
				}
			}
			list = new List<string>();
			goto IL_0052;
		}
		throw new InvalidDataException("The run manifest has no artifacts.");
		IL_0235:
		List<string> list2;
		string text = ((IEnumerable<string>)list2).Where((string value9) => !string.Equals(value9, "run-manifest.json", StringComparison.OrdinalIgnoreCase)).FirstOrDefault((string value4) => !_set.Contains(value4));
		if (text != null)
		{
			throw new InvalidDataException("A contract-required artifact is not listed: " + text);
		}
		if (_set.Contains("result.json") && _set.Contains("raw-samples.pcbx") && _set.Contains("engine.jsonl") && _set.Contains("protocol-manifest.json"))
		{
			if (Directory.EnumerateDirectories(value).Any())
			{
				throw new InvalidDataException("Finalized benchmark bundles cannot contain nested directories.");
			}
			HashSet<string> _set2 = new HashSet<string>(_set, StringComparer.OrdinalIgnoreCase) { "run-manifest.json", "bundle.complete" };
			string text2 = Directory.EnumerateFiles(value).Select(Path.GetFileName).FirstOrDefault((string value5) => !_set2.Contains(value5));
			if (text2 != null || Directory.EnumerateFiles(value).Count() != _set2.Count)
			{
				throw new InvalidDataException("The benchmark bundle contains an unmanifested or unknown file" + ((text2 == null) ? "." : (": " + text2)));
			}
			return;
		}
		throw new InvalidDataException("The benchmark bundle does not contain the required runtime artifacts.");
		IL_0052:
		List<string> list3;
		if (buildIdDto2 != null)
		{
			BenchmarkRequiredDto artifacts2 = buildIdDto2.Artifacts;
			if (artifacts2 != null)
			{
				list3 = artifacts2.Optional;
				if (list3 != null)
				{
					goto IL_0073;
				}
			}
		}
		list3 = new List<string>();
		goto IL_0073;
		IL_0073:
		HashSet<string> hashSet = new HashSet<string>(list.Concat(list3).Concat(new string[1] { "benchmark-policy.json" }).Where((string value8) => !string.Equals(value8, "run-manifest.json", StringComparison.OrdinalIgnoreCase)), StringComparer.OrdinalIgnoreCase);
		foreach (PathDto artifact in manifestVersionDto2.Artifacts)
		{
			if (artifact != null && !string.IsNullOrWhiteSpace(artifact.Path) && !Path.IsPathRooted(artifact.Path) && !artifact.Path.Contains("..") && artifact.Path.IndexOf(Path.DirectorySeparatorChar) < 0 && artifact.Path.IndexOf(Path.AltDirectorySeparatorChar) < 0 && string.Equals(Path.GetFileName(artifact.Path), artifact.Path, StringComparison.Ordinal) && _set.Add(artifact.Path) && hashSet.Contains(artifact.Path))
			{
				string text3 = Path.Combine(value, artifact.Path);
				if (File.Exists(text3))
				{
					RunAction(text3);
					if (new FileInfo(text3).Length != artifact.Size || !CryptoHelper9.Matches(CryptoHelper9.FormatText(text3), artifact.Sha256))
					{
						throw new InvalidDataException("Bundle artifact integrity failed: " + artifact.Path);
					}
					continue;
				}
				throw new InvalidDataException("A required bundle artifact is missing: " + artifact.Path);
			}
			throw new InvalidDataException("The run manifest contains an unsafe or duplicate artifact path.");
		}
		if (buildIdDto2 != null)
		{
			BenchmarkRequiredDto artifacts3 = buildIdDto2.Artifacts;
			if (artifacts3 != null)
			{
				list2 = artifacts3.BenchmarkRequired;
				if (list2 != null)
				{
					goto IL_0235;
				}
			}
		}
		list2 = new List<string>();
		goto IL_0235;
	}

	private static void ApplyPolicyRevisionDto2(PolicyRevisionDto2 policyRevisionDto2, ManifestVersionDto2 manifestVersionDto2, ExecutablePathModel executablePathModel)
	{
		if (policyRevisionDto2 != null && EngineContractService.Validate(policyRevisionDto2.SchemaVersion) && string.Equals(policyRevisionDto2.RunId, manifestVersionDto2.RunId, StringComparison.OrdinalIgnoreCase) && string.Equals(policyRevisionDto2.Status, "completed", StringComparison.Ordinal) && string.Equals(policyRevisionDto2.EngineVersion, manifestVersionDto2.Identity.Engine, StringComparison.Ordinal) && string.Equals(policyRevisionDto2.BenchmarkProtocolVersion, "dev-phase4.6", StringComparison.Ordinal) && string.Equals(policyRevisionDto2.WorkloadVersion, "phase4.6-dev-1", StringComparison.Ordinal) && string.Equals(policyRevisionDto2.WorkloadFingerprint, "3F420C2AD6831B441690340EF3BC90C9133AA2B31BE2E015FAB6A05F81661184", StringComparison.OrdinalIgnoreCase) && string.Equals(policyRevisionDto2.ScoreModelVersion, manifestVersionDto2.Identity.Score, StringComparison.Ordinal) && policyRevisionDto2.Measurement != null && policyRevisionDto2.Measurement.Complete && policyRevisionDto2.Measurement.RawSchemaVersion == manifestVersionDto2.Identity.RawSchema && string.Equals(policyRevisionDto2.Measurement.StatisticsModelVersion, "stats-phase4.6-v1", StringComparison.Ordinal) && policyRevisionDto2.Measurement.Statistics != null && string.Equals(policyRevisionDto2.Measurement.Statistics.StatisticsModelVersion, "stats-phase4.6-v1", StringComparison.Ordinal) && policyRevisionDto2.Score != null && string.Equals(policyRevisionDto2.Score.ModelVersion, manifestVersionDto2.Identity.Score, StringComparison.Ordinal) && policyRevisionDto2.Quality != null && policyRevisionDto2.System != null && policyRevisionDto2.Selection != null)
		{
			if (policyRevisionDto2.Score.Eligible.GetValueOrDefault() && !policyRevisionDto2.Score.Available)
			{
				throw new InvalidDataException("result.json violates the score eligibility invariant.");
			}
			if (policyRevisionDto2.ProtocolIdentity != null && string.Equals(policyRevisionDto2.ProtocolIdentity.Version, "protocol-identity-v1", StringComparison.Ordinal) && CryptoHelper9.Matches(policyRevisionDto2.ProtocolIdentity.Hash, manifestVersionDto2.Identity.ProtocolIdentityHash) && string.Equals(policyRevisionDto2.ProtocolIdentity.StatisticsVersion, "stats-phase4.6-v1", StringComparison.Ordinal) && string.Equals(policyRevisionDto2.ProtocolIdentity.ScoreModelId, manifestVersionDto2.Identity.Score, StringComparison.Ordinal) && string.Equals(policyRevisionDto2.ProtocolIdentity.ReferenceProfileId, "provisional-dev-reference-2026-08-21", StringComparison.Ordinal) && CryptoHelper9.Matches(policyRevisionDto2.ProtocolIdentity.ReferenceProfileHash, "C2615F5961D470F764AC11BFFB3B2DA546564A178FE9F2D0F3AEB6DC803D2206") && string.Equals(policyRevisionDto2.ProtocolIdentity.RunQualityModel, "run-quality-v2", StringComparison.Ordinal) && string.Equals(policyRevisionDto2.ProtocolIdentity.DurationProfileId, manifestVersionDto2.Identity.DurationProfileId, StringComparison.Ordinal) && string.Equals(policyRevisionDto2.ProtocolIdentity.CalibrationContractId, "calibration-phase4.5-v1", StringComparison.Ordinal))
			{
				if (policyRevisionDto2.ExecutionProfile == null || !string.Equals(policyRevisionDto2.ExecutionProfile.Version, "execution-profile-v1", StringComparison.Ordinal) || !string.Equals(policyRevisionDto2.ExecutionProfile.Kind, manifestVersionDto2.Identity.ExecutionProfileKind, StringComparison.Ordinal) || policyRevisionDto2.ExecutionProfile.EnabledTests == null || policyRevisionDto2.ExecutionProfile.EnabledTests.Count == 0 || policyRevisionDto2.ExecutionProfile.EffectiveDurationsMs == null || !CryptoHelper9.Matches(policyRevisionDto2.ExecutionProfile.Hash, manifestVersionDto2.Identity.ExecutionProfileHash) || !policyRevisionDto2.ExecutionProfile.EnabledTests.SequenceEqual(manifestVersionDto2.Identity.EnabledTests, StringComparer.Ordinal) || !string.Equals(FormatText(policyRevisionDto2.ExecutionProfile.EffectiveDurationsMs), manifestVersionDto2.Identity.ExecutionProfileDurationsMs, StringComparison.Ordinal) || policyRevisionDto2.DiagnosticRun != manifestVersionDto2.DiagnosticRun || (!MatchesPolicyRevisionDto(manifestVersionDto2.Identity) && policyRevisionDto2.Score.Eligible.GetValueOrDefault()))
				{
					throw new InvalidDataException("result.json has invalid execution profile provenance.");
				}
				return;
			}
			throw new InvalidDataException("result.json has an incompatible protocol identity.");
		}
		throw new InvalidDataException("result.json is incomplete or incompatible with BoosterX.");
	}

	private static void ApplyManifestVersionDto(ManifestVersionDto manifestVersionDto, ManifestVersionDto2 manifestVersionDto2, ExecutablePathModel executablePathModel)
	{
		if (manifestVersionDto?.Identity != null && manifestVersionDto.Build != null && string.Equals(manifestVersionDto.ManifestVersion, "protocol-manifest-v1", StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.Engine, manifestVersionDto2.Identity.Engine, StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.Protocol, manifestVersionDto2.Identity.Protocol, StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.Workload, manifestVersionDto2.Identity.Workload, StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.ResultSchema, manifestVersionDto2.Identity.ResultSchema, StringComparison.Ordinal) && manifestVersionDto.Identity.RawSchema == manifestVersionDto2.Identity.RawSchema && string.Equals(manifestVersionDto.Identity.Statistics, manifestVersionDto2.Identity.Statistics, StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.Score, manifestVersionDto2.Identity.Score, StringComparison.Ordinal) && string.Equals(manifestVersionDto.Identity.Fingerprint, manifestVersionDto2.Identity.Fingerprint, StringComparison.OrdinalIgnoreCase) && CryptoHelper9.Matches(manifestVersionDto.Build.ExeSha256, manifestVersionDto2.Identity.ExeSha256))
		{
			PolicyRevisionDto4 policyRevisionDto = executablePathModel?.GetManifestVersionDto()?.Identity;
			bool num = Matches(manifestVersionDto.Identity, manifestVersionDto2.Identity);
			bool flag = MatchesPolicyRevisionDto4(manifestVersionDto.Identity, policyRevisionDto);
			if ((!num && !flag) || !string.Equals(manifestVersionDto.Identity.ExecutionProfileVersion, manifestVersionDto2.Identity.ExecutionProfileVersion, StringComparison.Ordinal) || !string.Equals(manifestVersionDto.Identity.ExecutionProfileKind, manifestVersionDto2.Identity.ExecutionProfileKind, StringComparison.Ordinal) || !CryptoHelper9.Matches(manifestVersionDto.Identity.ExecutionProfileHash, manifestVersionDto2.Identity.ExecutionProfileHash) || !string.Equals(manifestVersionDto.Identity.ExecutionProfileDurationsMs, manifestVersionDto2.Identity.ExecutionProfileDurationsMs, StringComparison.Ordinal) || manifestVersionDto.Identity.EnabledTests == null || !manifestVersionDto.Identity.EnabledTests.SequenceEqual(manifestVersionDto2.Identity.EnabledTests, StringComparer.Ordinal))
			{
				throw new InvalidDataException("The bundle protocol identity does not match the run manifest.");
			}
			return;
		}
		throw new InvalidDataException("The bundle protocol manifest does not match the run manifest.");
	}

	private static bool Matches(PolicyRevisionDto4 policyRevisionDto4, PolicyRevisionDto policyRevisionDto)
	{
		if (policyRevisionDto4 != null && policyRevisionDto != null && string.Equals(policyRevisionDto4.ProtocolIdentityVersion, policyRevisionDto.ProtocolIdentityVersion, StringComparison.Ordinal) && CryptoHelper9.Matches(policyRevisionDto4.ProtocolIdentityHash, policyRevisionDto.ProtocolIdentityHash) && string.Equals(policyRevisionDto4.ReferenceProfileId, policyRevisionDto.ReferenceProfileId, StringComparison.Ordinal) && CryptoHelper9.Matches(policyRevisionDto4.ReferenceProfileHash, policyRevisionDto.ReferenceProfileHash))
		{
			return string.Equals(policyRevisionDto4.DurationProfileId, policyRevisionDto.DurationProfileId, StringComparison.Ordinal);
		}
		return false;
	}

	private static bool MatchesPolicyRevisionDto4(PolicyRevisionDto4 policyRevisionDto4, PolicyRevisionDto4 policyRevisionDto42)
	{
		if (policyRevisionDto4 != null && policyRevisionDto42 != null && string.Equals(policyRevisionDto4.ProtocolIdentityVersion, policyRevisionDto42.ProtocolIdentityVersion, StringComparison.Ordinal) && CryptoHelper9.Matches(policyRevisionDto4.ProtocolIdentityHash, policyRevisionDto42.ProtocolIdentityHash) && string.Equals(policyRevisionDto4.ReferenceProfileId, policyRevisionDto42.ReferenceProfileId, StringComparison.Ordinal) && CryptoHelper9.Matches(policyRevisionDto4.ReferenceProfileHash, policyRevisionDto42.ReferenceProfileHash))
		{
			return string.Equals(policyRevisionDto4.DurationProfileId, policyRevisionDto42.DurationProfileId, StringComparison.Ordinal);
		}
		return false;
	}

	private static void CleanupResources(string value, Int64Handler3 int64Handler3, PolicyRevisionDto policyRevisionDto)
	{
		using FileStream fileStream = File.OpenRead(value);
		BinaryReader binaryReader = new BinaryReader(fileStream);
		try
		{
			if (fileStream.Length < 1078L)
			{
				throw new InvalidDataException("Truncated policy raw header.");
			}
			fileStream.Position = 8L;
			if (binaryReader.ReadUInt32() == 6 && binaryReader.ReadUInt32() == 1078)
			{
				fileStream.Position = 684L;
				string text = Encoding.ASCII.GetString(binaryReader.ReadBytes(65)).TrimEnd(default(char));
				fileStream.Position = 1005L;
				long num = binaryReader.ReadInt64();
				string text2 = Encoding.ASCII.GetString(binaryReader.ReadBytes(65)).TrimEnd(default(char));
				if (num != int64Handler3.GetNumber() || text2 != int64Handler3.GetText2() || text != policyRevisionDto.ExecutionProfileHash)
				{
					throw new InvalidDataException("Raw capture policy identity mismatch.");
				}
				return;
			}
			throw new InvalidDataException("Invalid policy raw schema.");
		}
		finally
		{
			((IDisposable)binaryReader).Dispose();
		}
	}

	private static bool IsValidPolicyRevisionDto(PolicyRevisionDto policyRevisionDto)
	{
		return CoreUtility34.Validate(policyRevisionDto?.Engine, policyRevisionDto?.Score);
	}

	private static bool MatchesPolicyRevisionDto(PolicyRevisionDto policyRevisionDto)
	{
		return string.Equals(policyRevisionDto?.ExecutionProfileKind, "candidate", StringComparison.Ordinal);
	}

	private static bool Validate(string value)
	{
		switch (value)
		{
		default:
			return false;
		case "candidate":
		case "quick":
		case "extended":
		case "custom":
			return true;
		}
	}

	private static string FormatText(TransitionDto transitionDto)
	{
		return string.Join(",", transitionDto.Transition.ToString(CultureInfo.InvariantCulture), transitionDto.Warmup.ToString(CultureInfo.InvariantCulture), transitionDto.Cpu.ToString(CultureInfo.InvariantCulture), transitionDto.Gpu.ToString(CultureInfo.InvariantCulture), transitionDto.Combined.ToString(CultureInfo.InvariantCulture), transitionDto.Calibration.ToString(CultureInfo.InvariantCulture), transitionDto.LatencyWarmup.ToString(CultureInfo.InvariantCulture), transitionDto.LatencyBaseline.ToString(CultureInfo.InvariantCulture), transitionDto.LatencyLoaded.ToString(CultureInfo.InvariantCulture));
	}

	private static void RunAction(string value)
	{
		if ((File.GetAttributes(value) & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException("Bundle reparse points are not allowed: " + value);
		}
	}
}
