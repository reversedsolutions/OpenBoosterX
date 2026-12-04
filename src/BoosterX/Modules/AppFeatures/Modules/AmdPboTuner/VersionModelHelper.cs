using System;
using System.Collections.Generic;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class VersionModelHelper
{
	internal static CoreController34 ResolveCoreController34(VersionModel20 versionModel20, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2)
	{
		if (versionModel20 == null)
		{
			return CreateCoreController34("AmdPboProductStartupSnapshotMissing");
		}
		if (versionModel20.Version == 1 && string.Equals(versionModel20.PolicyVersion, "startup-apply-v1", StringComparison.Ordinal))
		{
			ReasonModel16 reasonModel = AmdProfileValidator.Check(new VersionModel17
			{
				Version = 3,
				Name = versionModel20.ProfileName,
				CpuName = versionModel20.CpuName,
				Family = versionModel20.Family,
				Model = versionModel20.Model,
				Stepping = versionModel20.Stepping,
				PackageType = versionModel20.PackageType,
				CodeName = versionModel20.CodeName,
				ProtocolGroup = versionModel20.ProtocolGroup,
				IsX3D = (cpuNameModel?.GetFlag5() ?? false),
				SmuVersion = versionModel20.SmuVersion,
				Topology = versionModel20.Topology,
				Controls = (versionModel20.Controls ?? new Dictionary<AmdPboControl, int>()),
				CurveOptimizer = (versionModel20.CurveOptimizer ?? new Dictionary<string, int>()),
				QualifiedControls = (versionModel20.QualifiedControls ?? Array.Empty<AmdPboControl>())
			}, cpuNameModel, input2);
			if (!reasonModel.GetFlag())
			{
				return CreateCoreController34(reasonModel.Reason);
			}
			CoreController34 coreController = new CoreController34();
			coreController.SetFlag(enabled: true);
			return coreController;
		}
		return CreateCoreController34("AmdPboProductStartupSnapshotVersionUnsupported");
	}

	private static CoreController34 CreateCoreController34(string value)
	{
		CoreController34 coreController = new CoreController34();
		coreController.SetText(value);
		return coreController;
	}
}
