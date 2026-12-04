namespace BoosterX.Core;

internal static class BootIdentityModelHelper2
{
	internal static BootIdentityModel ResolveBootIdentityModel(BootIdentityModel2 bootIdentityModel2, NormalizedCoreIndexModel normalizedCoreIndexModel, int count2, string text3)
	{
		if (bootIdentityModel2 == null)
		{
			bootIdentityModel2 = new BootIdentityModel2();
		}
		string value = BootIdentityModel2.FormatTextInt32(normalizedCoreIndexModel?.CcdIndex, normalizedCoreIndexModel?.CoreIndexWithinCcd);
		return new BootIdentityModel
		{
			BootIdentity = bootIdentityModel2.BootIdentity,
			CpuKey = bootIdentityModel2.CpuKey,
			VectorFingerprint = (bootIdentityModel2.Validate() ? bootIdentityModel2.GetText() : null),
			VectorSource = bootIdentityModel2.Source,
			PendingTransaction = bootIdentityModel2.PendingTransaction,
			TargetCoreMargin = count2,
			TargetCoreApplied = bootIdentityModel2.ValidateString(value, count2),
			WorkloadSignature = text3
		};
	}
}
