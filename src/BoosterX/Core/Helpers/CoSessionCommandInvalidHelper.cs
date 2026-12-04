using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class CoSessionCommandInvalidHelper
{
	internal static PolicyIdModelManager ResolvePolicyIdModelManager(PolicyIdModel policyIdModel, IReadOnlyList<ControlModelManager> items, CoreController24 coreController24)
	{
		if (policyIdModel == null)
		{
			policyIdModel = PolicyIdModel.Create();
		}
		if (items == null)
		{
			items = Array.Empty<ControlModelManager>();
		}
		string text = FormatText(policyIdModel, items, coreController24);
		PolicyIdModelManager policyIdModelManager = new PolicyIdModelManager();
		policyIdModelManager.SetPolicyIdModel(policyIdModel);
		policyIdModelManager.SetControlModelManager(items);
		policyIdModelManager.SetText(text);
		policyIdModelManager.SetTextString(coreController24?.GetText());
		return policyIdModelManager;
	}

	internal static string FormatText(PolicyIdModel policyIdModel, IReadOnlyList<ControlModelManager> items, CoreController24 coreController24)
	{
		if (items != null && items.Count != 0)
		{
			if (items.Any((ControlModelManager controlModelMa3) => controlModelMa3 == null || controlModelMa3.GetControlModel() == null || !controlModelMa3.GetFlag()))
			{
				return "CoSessionCommandInvalid";
			}
			if (policyIdModel.MaximumCommandCount >= 1 && policyIdModel.MaximumCommandCount <= 16)
			{
				if (items.Count > policyIdModel.MaximumCommandCount)
				{
					return "CoSessionCommandBoundExceeded";
				}
				if (policyIdModel.MaximumAttemptsPerCore < 1)
				{
					return "CoSessionAttemptBoundInvalid";
				}
				if (items.Select((ControlModelManager controlModelMa4) => StatusModelHelper2.FormatText(controlModelMa4.GetControlModel())).Distinct(StringComparer.Ordinal).Count() != items.Count)
				{
					return "CoSessionDuplicateCommandSelector";
				}
				if (!policyIdModel.AllowsAllCoreOpcode && items.Any((ControlModelManager controlModelMa5) => controlModelMa5.GetControlModel().Control == (MarginKind)0))
				{
					return "CoSessionAllCoreOpcodeRequiresSeparateQualification";
				}
				if (!policyIdModel.AllowsAllCoreOpcode && items.Any((ControlModelManager controlModelMa6) => controlModelMa6.GetControlModel().Control != (MarginKind)1))
				{
					return "CoSessionUnsupportedControl";
				}
				if (items.Any((ControlModelManager controlModelMa7) => controlModelMa7.GetCommandModel4()?.GetZen3ModeManager() == null))
				{
					return "CoSessionEncodingMissing";
				}
				if (items.Select((ControlModelManager controlModelMa8) => controlModelMa8.GetCommandModel4().GetZen3ModeManager().GetZen3Mode()).Distinct().Count() != 1)
				{
					return "CoSessionProtocolFamilyMismatch";
				}
				if (policyIdModel.Activation != (ActivationKind)1)
				{
					return "CoSessionNotActivated";
				}
				if (string.IsNullOrWhiteSpace(policyIdModel.ReviewedEvidenceId))
				{
					return "CoSessionReviewedEvidenceRequired";
				}
				if (policyIdModel.RequiresOwnershipLease && (coreController24 == null || !coreController24.Validate()))
				{
					return "CoSessionOwnershipRequired";
				}
				return null;
			}
			return "CoSessionCommandBoundInvalid";
		}
		return "CoSessionCommandsMissing";
	}
}
