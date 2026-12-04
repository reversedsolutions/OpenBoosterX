namespace BoosterX.Core;

internal static class NewBootRequiresExplicitReArmHelper
{
	internal static ReasonModel22 ResolveReasonModel22(ReasonModel24 reasonModel24, bool flag, bool flag2)
	{
		if (!flag2)
		{
			return CreateReasonModel22((State12)5, "JournalSchemaUnreadableFailClosed");
		}
		if (reasonModel24 != null && reasonModel24.GetFlag())
		{
			if (reasonModel24.GetSameBootMode() == SameBootMode.ResumeUncertain)
			{
				return CreateReasonModel22((State12)4, "ResumeUncertainNoAutomaticWrites");
			}
			if (!flag && !reasonModel24.GetFlag3())
			{
				if (reasonModel24.GetSameBootMode() == SameBootMode.NewBoot)
				{
					return CreateReasonModel22((State12)3, "NewBootRequiresExplicitReArm");
				}
				if (reasonModel24.GetFlag4())
				{
					return CreateReasonModel22((State12)1, reasonModel24.Reason);
				}
				return new ReasonModel22
				{
					State = (State12)0,
					Reason = "NoPendingRecovery"
				};
			}
			return CreateReasonModel22((State12)1, "PendingRecoveryRequiresExplicitReview");
		}
		return CreateReasonModel22((State12)2, "BootIdentityUnknownNoGuessing");
	}

	private static ReasonModel22 CreateReasonModel22(State12 state12, string text)
	{
		return new ReasonModel22
		{
			State = state12,
			Reason = text
		};
	}
}
