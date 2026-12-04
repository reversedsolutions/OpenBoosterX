using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class CoSessionPlanMissingHelper
{
	internal static CoreController10Manager ResolveCoreController10Manager(PolicyIdModelManager policyIdModelManager, IReadOnlyList<BlockedModeManager> items, CoreController24 coreController24)
	{
		if (policyIdModelManager == null)
		{
			return CreateCoreController10Manager("CoSessionPlanMissing");
		}
		PolicyIdModel policyIdModel = policyIdModelManager.GetPolicyIdModel() ?? PolicyIdModel.Create();
		if (policyIdModelManager.GetText() != null)
		{
			return CreateCoreController10Manager(policyIdModelManager.GetText());
		}
		if (policyIdModel.Activation != (ActivationKind)1)
		{
			return CreateCoreController10Manager("CoSessionNotActivated");
		}
		if (string.IsNullOrWhiteSpace(policyIdModel.ReviewedEvidenceId))
		{
			return CreateCoreController10Manager("CoSessionReviewedEvidenceRequired");
		}
		if (policyIdModel.RequiresOwnershipLease && (coreController24 == null || !coreController24.Validate()))
		{
			return CreateCoreController10Manager("CoSessionOwnershipRequired");
		}
		if (policyIdModel.RequiresOwnershipLease && !string.IsNullOrWhiteSpace(policyIdModelManager.GetText2()) && !string.Equals(policyIdModelManager.GetText2(), coreController24.GetText(), StringComparison.Ordinal))
		{
			return CreateCoreController10Manager("CoSessionOwnershipChanged");
		}
		List<BlockedModeManager> source = (items ?? Array.Empty<BlockedModeManager>()).ToList();
		List<CoreController10> list = new List<CoreController10>();
		int num = 0;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (ControlModelManager readOnly in policyIdModelManager.GetReadOnlyList())
		{
			string text = StatusModelHelper2.FormatText(readOnly.GetControlModel());
			List<BlockedModeManager> list2 = source.Where((BlockedModeManager blockedModeMan7) => blockedModeMan7 != null && string.Equals(blockedModeMan7.GetText(), text, StringComparison.Ordinal)).OrderBy((BlockedModeManager blockedModeMan3) => blockedModeMan3.GetNumber()).ToList();
			BlockedModeManager blockedModeManager = ByteHelper.Compute(list2);
			if (list2.Count <= policyIdModel.MaximumAttemptsPerCore)
			{
				num += list2.Count;
				BoosterXOptionKind28 boosterXOptionKind = ((blockedModeManager != null) ? ResolveBoosterXOptionKind28(blockedModeManager) : ((BoosterXOptionKind28)0));
				CoreController10 coreController25 = new CoreController10();
				coreController25.SetText(text);
				coreController25.SetBoosterXOptionKind28(boosterXOptionKind);
				list.Add(coreController25);
				flag = flag || boosterXOptionKind == (BoosterXOptionKind28)1;
				flag2 = flag2 || boosterXOptionKind == (BoosterXOptionKind28)2;
				bool flag4 = flag3;
				bool flag5 = (uint)(boosterXOptionKind - 3) <= 1u;
				flag3 = flag4 || flag5;
				continue;
			}
			return CreateCoreController10Manager("CoSessionAttemptBoundExceeded:" + text);
		}
		if (flag)
		{
			CoreController10Manager coreController10Manager = new CoreController10Manager();
			coreController10Manager.SetFlag(enabled: false);
			coreController10Manager.SetTextString("TransportAmbiguous");
			coreController10Manager.SetFlagBoolean(enabled: true);
			coreController10Manager.SetFlag2(enabled: true);
			coreController10Manager.SetCoreController10(list);
			return coreController10Manager;
		}
		if (flag2 && policyIdModel.StopOnFirstFailure)
		{
			CoreController10Manager coreController10Manager2 = new CoreController10Manager();
			coreController10Manager2.SetFlag(enabled: false);
			coreController10Manager2.SetTextString("CommandRejected");
			coreController10Manager2.SetFlagBoolean(enabled: false);
			coreController10Manager2.SetFlag2(enabled: false);
			coreController10Manager2.SetCoreController10(list);
			return coreController10Manager2;
		}
		if (list.All(delegate(CoreController10 coreController4)
		{
			BoosterXOptionKind28 boosterXOptionKind2 = coreController4.GetBoosterXOptionKind28();
			return (uint)(boosterXOptionKind2 - 3) <= 1u;
		}))
		{
			CoreController10Manager coreController10Manager3 = new CoreController10Manager();
			coreController10Manager3.SetFlag(enabled: false);
			coreController10Manager3.SetTextString("AllCommandsCompleted");
			coreController10Manager3.SetFlagBoolean(enabled: false);
			coreController10Manager3.SetFlag2(enabled: false);
			coreController10Manager3.SetCoreController10(list);
			return coreController10Manager3;
		}
		bool flag6 = num < policyIdModel.MaximumCommandCount;
		CoreController10Manager coreController10Manager4 = new CoreController10Manager();
		coreController10Manager4.SetFlag(flag6);
		coreController10Manager4.SetTextString(flag6 ? null : "CommandBudgetExhausted");
		coreController10Manager4.SetFlagBoolean(enabled: false);
		coreController10Manager4.SetFlag2(flag3 && list.Any((CoreController10 coreController5) => coreController5.GetBoosterXOptionKind28() == (BoosterXOptionKind28)0));
		coreController10Manager4.SetCoreController10(list);
		return coreController10Manager4;
	}

	private static BoosterXOptionKind28 ResolveBoosterXOptionKind28(BlockedModeManager blockedModeManager)
	{
		switch (blockedModeManager.GetBlockedMode4())
		{
		default:
			return (BoosterXOptionKind28)1;
		case BlockedMode4.CommandRejected:
			return (BoosterXOptionKind28)2;
		case BlockedMode4.Accepted:
			if (blockedModeManager.GetFlag())
			{
				return (BoosterXOptionKind28)4;
			}
			return (BoosterXOptionKind28)3;
		}
	}

	private static CoreController10Manager CreateCoreController10Manager(string value)
	{
		CoreController10Manager coreController10Manager = new CoreController10Manager();
		coreController10Manager.SetFlag(enabled: false);
		coreController10Manager.SetText(value);
		coreController10Manager.SetCoreController10(Array.Empty<CoreController10>());
		return coreController10Manager;
	}
}
