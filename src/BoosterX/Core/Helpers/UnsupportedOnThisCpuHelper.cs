namespace BoosterX.Core;

internal static class UnsupportedOnThisCpuHelper
{
	internal static StateModel10 ResolveStateModel10(MatisseMode matisseMode)
	{
		switch (matisseMode)
		{
		case MatisseMode.Raphael:
		{
			StateModel10 stateModel3 = new StateModel10();
			stateModel3.SetMatisseMode(matisseMode);
			stateModel3.State = (State16)0;
			stateModel3.SetText("UnsupportedOnThisCpu");
			stateModel3.SetTextString("Curve Shaper is not qualified for Raphael. No setter or getter is exposed.");
			return stateModel3;
		}
		case MatisseMode.GraniteRidge:
		{
			StateModel10 stateModel2 = new StateModel10();
			stateModel2.SetMatisseMode(matisseMode);
			stateModel2.State = (State16)1;
			stateModel2.SetFlagBoolean(enabled: true);
			stateModel2.SetUInt32(166u);
			stateModel2.SetUInt322(132u);
			stateModel2.SetUInt323(131161u);
			stateModel2.SetText("QualificationRequired");
			stateModel2.SetTextString("Granite Ridge values are a protocol candidate only. Exact object semantics, range, signedness, readback, and hardware effect remain unqualified.");
			return stateModel2;
		}
		default:
		{
			StateModel10 stateModel = new StateModel10();
			stateModel.SetMatisseMode(matisseMode);
			stateModel.State = (State16)2;
			stateModel.SetText("UnknownCpu");
			stateModel.SetTextString("Curve Shaper has no qualified capability entry for this CPU code name.");
			return stateModel;
		}
		}
	}

	internal static bool IsValidMatisseMode(MatisseMode matisseMode)
	{
		return false;
	}
}
