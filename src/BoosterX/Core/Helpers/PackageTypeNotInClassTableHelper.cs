using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class PackageTypeNotInClassTableHelper
{
	private static readonly PackagesModel3[] _packagesModel3Array = new PackagesModel3[23]
	{
		ResolvePackagesModel3(CSummitCPUMode.CSummitCPU, 23, 1, 1, RsmuG1Mode.RsmuG1, 10, new BoosterX.Core.SingleItemReadOnlyList<int>(2), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CPinnacleCPU, 23, 8, 8, RsmuG1Mode.RsmuG1, 6, new BoosterX.Core.SingleItemReadOnlyList<int>(2), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CThreadRipperCPU, 23, 0, 15, RsmuG1Mode.RsmuG1, 11, new BoosterX.Core.SingleItemReadOnlyList<int>(7), new BoosterX.Core.SingleItemReadOnlyList<int>(8), flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CColfaxCPU, 23, 8, 8, RsmuG1Mode.RsmuG1, 4, new BoosterX.Core.SingleItemReadOnlyList<int>(7), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CRavenCPU, 23, 16, 23, RsmuG1Mode.RsmuApu, 8, new BoosterX.Core.SingleItemReadOnlyList<int>(2), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CPicassoCPU, 23, 24, 24, RsmuG1Mode.RsmuApu, 5, null, null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CRavenRidge2CPU, 23, 24, 47, RsmuG1Mode.RsmuApu, 7, Array.Empty<int>(), new BoosterX.Core.SingleItemReadOnlyList<int>(24), flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CRenoirCPU, 23, 96, 111, RsmuG1Mode.RsmuApu, 9, null, null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CMatisseCPU, 23, 112, 127, RsmuG1Mode.RsmuG2, 2, new BoosterX.Core.SingleItemReadOnlyList<int>(2), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CCatslePeakCPU, 23, 48, 63, RsmuG1Mode.RsmuG2, 3, new BoosterX.Core.SingleItemReadOnlyList<int>(7), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CVermeerCPU, 25, 32, 47, RsmuG1Mode.RsmuG2, 12, new BoosterX.Core.SingleItemReadOnlyList<int>(2), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CCezanneCPU, 25, 80, 95, RsmuG1Mode.RsmuApu, 13, null, null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CChagallCPU, 25, 0, 15, RsmuG1Mode.RsmuG2, 14, new BoosterX.Core.SingleItemReadOnlyList<int>(4), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CStormPeakCPU, 25, 16, 31, RsmuG1Mode.RsmuG2, 18, new BoosterX.Core.SingleItemReadOnlyList<int>(8), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CRembrandtCPU, 25, 64, 79, RsmuG1Mode.RsmuApu, 15, new BoosterX.Core.ArrayReadOnlyList<int>(new int[4] { 1, 2, 4, 5 }), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CRaphaelCPU, 25, 96, 111, RsmuG1Mode.RsmuG2, 16, new BoosterX.Core.ArrayReadOnlyList<int>(new int[2] { 0, 1 }), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CPhoenixCPU, 25, 112, 127, RsmuG1Mode.RsmuApu, 17, new BoosterX.Core.ArrayReadOnlyList<int>(new int[6] { 0, 1, 4, 5, 8, 9 }), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CGraniteCPU, 26, 64, 79, RsmuG1Mode.RsmuG2, 19, new BoosterX.Core.ArrayReadOnlyList<int>(new int[2] { 0, 1 }), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CStrixCPU, 26, 32, 47, RsmuG1Mode.RsmuApu, 20, new BoosterX.Core.SingleItemReadOnlyList<int>(1), null, flag8: true, null),
		ResolvePackagesModel3(CSummitCPUMode.CStrixHaloCPU, 26, 112, 127, RsmuG1Mode.RsmuApu, null, new BoosterX.Core.SingleItemReadOnlyList<int>(1), null, flag8: false, null),
		ResolvePackagesModel3(CSummitCPUMode.CKrackanCPU, 26, 96, 99, RsmuG1Mode.RsmuApu, null, new BoosterX.Core.ArrayReadOnlyList<int>(new int[2] { 0, 1 }), null, flag8: false, null),
		ResolvePackagesModel3(CSummitCPUMode.CKrackan2CPU, 26, 104, 111, RsmuG1Mode.RsmuApu, null, new BoosterX.Core.ArrayReadOnlyList<int>(new int[2] { 0, 1 }), null, flag8: false, null),
		ResolvePackagesModel3(CSummitCPUMode.CShimadaPeakCPU, 26, 0, 15, RsmuG1Mode.RsmuG3, null, new BoosterX.Core.SingleItemReadOnlyList<int>(7), null, flag8: false, null)
	};

	internal static ReasonModel21 ResolveReasonModel21(int? value, int? count, int? count2)
	{
		if (value.HasValue && count.HasValue)
		{
			bool hasValue = count2.HasValue;
			PackagesModel3 packagesModel = null;
			PackagesModel3[] packagesModel3Array = _packagesModel3Array;
			int num = 0;
			PackagesModel3 packagesModel2;
			while (true)
			{
				if (num < packagesModel3Array.Length)
				{
					packagesModel2 = packagesModel3Array[num];
					if (packagesModel2.GetNumber() == value.Value && count.Value >= packagesModel2.GetNumber2() && count.Value <= packagesModel2.GetNumber3() && !packagesModel2.GetReadOnlyList().Contains(count.Value))
					{
						if (!hasValue || packagesModel2.Packages.Count <= 0 || packagesModel2.Packages.Contains(count2.Value))
						{
							break;
						}
						if (packagesModel == null)
						{
							packagesModel = packagesModel2;
						}
					}
					num++;
					continue;
				}
				if (packagesModel != null)
				{
					ReasonModel21 reasonModel = new ReasonModel21();
					reasonModel.SetCSummitCPUMode(packagesModel.GetCSummitCPUMode());
					reasonModel.SetRsmuG1Mode(packagesModel.GetRsmuG1Mode());
					reasonModel.SetFlag(enabled: true);
					reasonModel.SetFlagBoolean(enabled: false);
					reasonModel.SetInt32(packagesModel.GetNullable());
					reasonModel.SetInt322(value);
					reasonModel.SetInt323(count);
					reasonModel.SetInt324(count2);
					reasonModel.Reason = "PackageTypeNotInClassTable";
					return reasonModel;
				}
				ReasonModel21 reasonModel2 = new ReasonModel21();
				reasonModel2.SetCSummitCPUMode(CSummitCPUMode.Unknown);
				reasonModel2.SetRsmuG1Mode(RsmuG1Mode.Unknown);
				reasonModel2.SetInt322(value);
				reasonModel2.SetInt323(count);
				reasonModel2.SetInt324(count2);
				reasonModel2.Reason = "CpuIdNotInClassTable";
				return reasonModel2;
			}
			bool flag = hasValue && packagesModel2.GetReadOnlyList2().Contains(count2.Value);
			ReasonModel21 reasonModel3 = new ReasonModel21();
			reasonModel3.SetCSummitCPUMode(packagesModel2.GetCSummitCPUMode());
			reasonModel3.SetRsmuG1Mode(packagesModel2.GetRsmuG1Mode());
			reasonModel3.SetFlag(enabled: true);
			reasonModel3.SetFlagBoolean(packagesModel2.GetFlag() && !flag && packagesModel2.GetNullable().HasValue);
			reasonModel3.SetInt32(packagesModel2.GetNullable());
			reasonModel3.SetFlag2(!packagesModel2.GetNullable().HasValue);
			reasonModel3.SetInt322(value);
			reasonModel3.SetInt323(count);
			reasonModel3.SetInt324(count2);
			reasonModel3.Reason = ((!packagesModel2.GetNullable().HasValue) ? "PlatformRejectsClass" : (flag ? "PlatformRejectsPackage" : (packagesModel2.GetFlag() ? "Matched" : "PlatformDoesNotSupportClass")));
			return reasonModel3;
		}
		return ReasonModel21._reasonModel21;
	}

	internal static bool ContainsItem(CSummitCPUMode cSummitCPUMode, int? count)
	{
		PackagesModel3[] packagesModel3Array = _packagesModel3Array;
		int num = 0;
		PackagesModel3 packagesModel;
		while (true)
		{
			if (num < packagesModel3Array.Length)
			{
				packagesModel = packagesModel3Array[num];
				if (packagesModel.GetCSummitCPUMode() == cSummitCPUMode)
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		if (packagesModel.GetFlag() && packagesModel.GetNullable().HasValue)
		{
			if (count.HasValue && packagesModel.GetReadOnlyList2().Count != 0)
			{
				return !packagesModel.GetReadOnlyList2().Contains(count.Value);
			}
			return true;
		}
		return false;
	}

	internal static RsmuG1Mode ResolveRsmuG1Mode(CSummitCPUMode cSummitCPUMode)
	{
		PackagesModel3[] packagesModel3Array = _packagesModel3Array;
		int num = 0;
		PackagesModel3 packagesModel;
		while (true)
		{
			if (num < packagesModel3Array.Length)
			{
				packagesModel = packagesModel3Array[num];
				if (packagesModel.GetCSummitCPUMode() == cSummitCPUMode)
				{
					break;
				}
				num++;
				continue;
			}
			return RsmuG1Mode.Unknown;
		}
		return packagesModel.GetRsmuG1Mode();
	}

	private static PackagesModel3 ResolvePackagesModel3(CSummitCPUMode cSummitCPUMode, int count, int count2, int count3, RsmuG1Mode rsmuG1Mode, int? count5, IReadOnlyList<int> items, IReadOnlyList<int> items2, bool flag8, IReadOnlyList<int> items3)
	{
		PackagesModel3 packagesModel = new PackagesModel3();
		packagesModel.SetCSummitCPUMode(cSummitCPUMode);
		packagesModel.SetNumber(count);
		packagesModel.SetNumberInt32(count2);
		packagesModel.SetNumber2(count3);
		packagesModel.SetInt32(items2 ?? Array.Empty<int>());
		packagesModel.Packages = items ?? Array.Empty<int>();
		packagesModel.SetRsmuG1Mode(rsmuG1Mode);
		packagesModel.SetInt322(count5);
		packagesModel.SetFlag(flag8);
		packagesModel.SetInt323(items3 ?? Array.Empty<int>());
		return packagesModel;
	}
}
