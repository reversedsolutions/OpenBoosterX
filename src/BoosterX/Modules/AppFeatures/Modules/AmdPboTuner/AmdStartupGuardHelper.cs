using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdStartupGuardHelper
{
	internal static ReasonModel12 ResolveReasonModel12(VersionModel17 versionModel17, ReasonModel16 reasonModel16, IReadOnlyList<CSummitCPUModeManager> items, bool flag3)
	{
		if (versionModel17 == null || !versionModel17.ApplyAtStartupOptIn)
		{
			return CreateReasonModel12(DisabledMode.Disabled, "AmdPboProductStartupNotOptedIn");
		}
		if (versionModel17.Controls != null && versionModel17.CurveOptimizer != null)
		{
			if (versionModel17.Source == AmdTuningProfileSource.Imported)
			{
				return CreateReasonModel12(DisabledMode.ImportedProfileUnreviewed, "AmdPboProductStartupImportedProfileNotReviewed");
			}
			if (reasonModel16 == null || !reasonModel16.GetFlag())
			{
				return CreateReasonModel12(DisabledMode.ProfileIncompatible, reasonModel16?.Reason);
			}
			if (flag3)
			{
				return CreateReasonModel12(DisabledMode.RecoveryBlocked, "AmdPboProductStartupRecoveryBlocked");
			}
			if (versionModel17.SyntheticEvidence)
			{
				return CreateReasonModel12(DisabledMode.UnqualifiedControl, "AmdPboProductSyntheticProfileBlocked");
			}
			if (versionModel17.Controls.Count == 0 && versionModel17.CurveOptimizer.Count == 0)
			{
				return CreateReasonModel12(DisabledMode.UnqualifiedControl, "AmdPboProductStartupUnqualifiedControl");
			}
			HashSet<AmdPboControl> _set2 = (items ?? Array.Empty<CSummitCPUModeManager>()).Where((CSummitCPUModeManager cSummitCPUMode3) => cSummitCPUMode3.GetFlag6()).Select((CSummitCPUModeManager cSummitCPUMode4) => cSummitCPUMode4.GetAmdPboControl()).ToHashSet();
			HashSet<AmdPboControl> _set = (versionModel17.QualifiedControls ?? Array.Empty<AmdPboControl>()).ToHashSet();
			if (!versionModel17.Controls.Keys.Any((AmdPboControl amdPboControl6) => !_set.Contains(amdPboControl6)) && !versionModel17.Controls.Keys.Any((AmdPboControl amdPboControl7) => !_set2.Contains(amdPboControl7)) && !_set.Any((AmdPboControl amdPboControl8) => !_set2.Contains(amdPboControl8)) && (versionModel17.CurveOptimizer.Count <= 0 || (_set2.Contains(versionModel17.CurveOptimizer.ContainsKey("all") ? AmdPboControl.CurveOptimizerAllCore : AmdPboControl.CurveOptimizerPerCore) && _set.Contains(versionModel17.CurveOptimizer.ContainsKey("all") ? AmdPboControl.CurveOptimizerAllCore : AmdPboControl.CurveOptimizerPerCore))))
			{
				return CreateReasonModel12(DisabledMode.ReadyButNotEnabled, "AmdPboProductStartupDisabled");
			}
			return CreateReasonModel12(DisabledMode.UnqualifiedControl, "AmdPboProductStartupUnqualifiedControl");
		}
		return CreateReasonModel12(DisabledMode.UnqualifiedControl, "AmdPboProductProfileValueInvalid");
	}

	private static ReasonModel12 CreateReasonModel12(DisabledMode disabledMode, string text)
	{
		return new ReasonModel12
		{
			State = disabledMode,
			Reason = text
		};
	}
}
