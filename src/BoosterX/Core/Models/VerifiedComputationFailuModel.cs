using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class VerifiedComputationFailuModel
{
	public List<Dictionary<string, int>> VerifiedComputationFailureVectors { get; set; } = new List<Dictionary<string, int>>();


	public Dictionary<string, List<ClassificationModel>> OriginalPerformanceReferences { get; set; } = new Dictionary<string, List<ClassificationModel>>();


	public Dictionary<string, List<ClassificationModel>> BestPerformanceReferences { get; set; } = new Dictionary<string, List<ClassificationModel>>();


	public BootIdentityModel2 PreSessionAppliedVector { get; set; }

	public string PreSessionTopology { get; set; }

	public string PrimaryFailure { get; set; }

	public RestoreStatus RestoreStatus { get; set; }

	public string RestoreFailure { get; set; }

	public int ValidationContractVersion { get; set; }

	public int ValidationSeed { get; set; }

	public List<int> RangeFloorCores { get; set; } = new List<int>();


	public CandidateMode2 ResultState { get; set; }

	public DateTime? ProbationStartedUtc { get; set; }

	public DateTime? ProbationDeadlineUtc { get; set; }

	public string AlgorithmVersion { get; set; } = "AdaptiveVectorDescent-2";


	public LegacyMode Phase { get; set; }

	public string ConfigurationHash { get; set; }

	public Dictionary<string, int> WorkingScreenPassedVector { get; set; } = new Dictionary<string, int>();


	public Dictionary<string, int> KnownGoodVector { get; set; } = new Dictionary<string, int>();


	public Dictionary<string, int> CandidateVector { get; set; } = new Dictionary<string, int>();


	public List<int> CandidateCoreIndices { get; set; } = new List<int>();


	public List<int> CandidateParentCoreIndices { get; set; } = new List<int>();


	public int CandidateDepth { get; set; }

	public string CandidateRelationship { get; set; }

	public List<int> FrozenCoreIndices { get; set; } = new List<int>();


	public List<CandidateModel> InteractionFailures { get; set; } = new List<CandidateModel>();


	public int StressEvaluations { get; set; }

	public double EstimatedStressSeconds { get; set; }

	public Dictionary<string, int> PendingVector { get; set; } = new Dictionary<string, int>();


	public int Version { get; set; } = 10;


	public Guid SessionId { get; set; }

	public AlgorithmVersionModel Configuration { get; set; }

	public string ConditionsFingerprint { get; set; }

	public Dictionary<int, StagesModel> FinalBaselineByCore { get; set; } = new Dictionary<int, StagesModel>();


	public string BootIdentity { get; set; }

	public string CpuKey { get; set; }

	public NotStartedMode State { get; set; }

	public int TargetCore { get; set; }

	public int? Candidate { get; set; }

	public int Iteration { get; set; }

	public AmdAutoCoOption Tier { get; set; }

	public AmdAutoCoOption SearchTier { get; set; }

	public string Stage { get; set; }

	public int? StableBound { get; set; }

	public int? UnstableBound { get; set; }

	public bool Active { get; set; }

	public bool ResumeRequired { get; set; }

	public string RecoveryClassification { get; set; }

	public DateTime UpdatedUtc { get; set; }

	public bool RebootRequired { get; set; }

	public bool PartialStateApplied { get; set; }

	public int ResumeAttempts { get; set; }

	public Dictionary<string, int> QualifiedBackoff { get; set; } = new Dictionary<string, int>();


	public List<int> CompletedCores { get; set; } = new List<int>();


	public List<int> FinalValidatedCores { get; set; } = new List<int>();


	public bool CombinedValidated { get; set; }

	public Dictionary<string, int> FinalVector { get; set; } = new Dictionary<string, int>();


	public bool FinalVectorApplied { get; set; }

	public string AppliedVectorFingerprint { get; set; }

	public Dictionary<string, int> ExpectedAppliedVector { get; set; } = new Dictionary<string, int>();


	public Dictionary<string, List<ValidationTierModel>> QualifiedEvidence { get; set; } = new Dictionary<string, List<ValidationTierModel>>();


	public Dictionary<int, StagesModel> BaselineByCore { get; set; } = new Dictionary<int, StagesModel>();


	public string AppliedVectorSource { get; set; }

	public StagesModel BaselinePerformance { get; set; }

	public string WorkloadSignature { get; set; }

	public string SessionPolicyVersion { get; set; }

	public string Failure { get; set; }

	public bool IsSchemaSupported
	{
		get
		{
			int version = Version;
			if (version >= 1)
			{
				return version <= 10;
			}
			return false;
		}
	}
}
