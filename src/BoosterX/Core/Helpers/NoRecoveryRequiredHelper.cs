using System.Linq;

namespace BoosterX.Core;

internal static class NoRecoveryRequiredHelper
{
	internal static ReasonModel5 ResolveReasonModel5(CoreController10Manager coreController10Manager)
	{
		if (coreController10Manager != null && coreController10Manager.GetReadOnlyList().Count != 0)
		{
			if (coreController10Manager.GetReadOnlyList().Any((CoreController10 coreController3) => coreController3.GetBoosterXOptionKind28() == (BoosterXOptionKind28)1))
			{
				ReasonModel5 reasonModel = new ReasonModel5();
				reasonModel.State = (State11)2;
				reasonModel.Reason = "AmbiguousDispatchLeavesUnknownVector";
				reasonModel.SetFlag(enabled: true);
				return reasonModel;
			}
			if (coreController10Manager.GetReadOnlyList().Any((CoreController10 coreController4) => coreController4.GetBoosterXOptionKind28() == (BoosterXOptionKind28)0) && coreController10Manager.GetReadOnlyList().Any(delegate(CoreController10 coreController5)
			{
				BoosterXOptionKind28 boosterXOptionKind = coreController5.GetBoosterXOptionKind28();
				return (uint)(boosterXOptionKind - 3) <= 1u;
			}))
			{
				ReasonModel5 reasonModel2 = new ReasonModel5();
				reasonModel2.State = (State11)1;
				reasonModel2.Reason = "PartialVectorWithoutExactRollbackEvidence";
				reasonModel2.SetFlag(enabled: false);
				reasonModel2.SetString(coreController10Manager.GetReadOnlyList().Where((CoreController10 coreController6) => coreController6.GetBoosterXOptionKind28() == (BoosterXOptionKind28)0).Select((CoreController10 coreController7) => coreController7.GetText())
					.ToArray());
				return reasonModel2;
			}
			return new ReasonModel5
			{
				State = (State11)0,
				Reason = "NoRecoveryRequired"
			};
		}
		return new ReasonModel5
		{
			State = (State11)0,
			Reason = "NoSessionAttempts"
		};
	}
}
