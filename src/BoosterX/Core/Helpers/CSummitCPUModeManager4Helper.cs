namespace BoosterX.Core;

internal static class CSummitCPUModeManager4Helper
{
	internal static CSummitCPUModeManager4 ResolveCSummitCPUModeManager4(int? value, int? count, int? count2, string text3)
	{
		ReasonModel21 reasonModel = PackageTypeNotInClassTableHelper.ResolveReasonModel21(value, count, count2);
		CSummitCPUModeManager4 cSummitCPUModeManager = new CSummitCPUModeManager4();
		cSummitCPUModeManager.SetInt32(value);
		cSummitCPUModeManager.SetInt322(count);
		cSummitCPUModeManager.SetInt323(count2);
		cSummitCPUModeManager.SetCSummitCPUMode(reasonModel.GetCSummitCPUMode());
		cSummitCPUModeManager.SetRsmuG1Mode(reasonModel.GetRsmuG1Mode());
		cSummitCPUModeManager.SetMatisseMode(ResolveMatisseModeCSummitCPUMode(reasonModel.GetCSummitCPUMode(), count, count2));
		cSummitCPUModeManager.SetAm4V2Mode(ResolveAm4V2ModeCSummitCPUMode(reasonModel.GetCSummitCPUMode()));
		cSummitCPUModeManager.SetNumber(CalculateValue(reasonModel.GetCSummitCPUMode()));
		cSummitCPUModeManager.SetFlag(reasonModel.GetFlag2());
		cSummitCPUModeManager.SetInt324(reasonModel.GetNullable());
		cSummitCPUModeManager.SetText(reasonModel.Reason);
		return cSummitCPUModeManager;
	}

	internal static CSummitCPUMode ResolveCSummitCPUMode(MatisseMode matisseMode)
	{
		switch (matisseMode)
		{
		default:
			return CSummitCPUMode.Unknown;
		case MatisseMode.Matisse:
			return CSummitCPUMode.CMatisseCPU;
		case MatisseMode.Vermeer:
			return CSummitCPUMode.CVermeerCPU;
		case MatisseMode.Raphael:
		case MatisseMode.DragonRange:
			return CSummitCPUMode.CRaphaelCPU;
		case MatisseMode.GraniteRidge:
		case MatisseMode.FireRange:
			return CSummitCPUMode.CGraniteCPU;
		case MatisseMode.StormPeak:
			return CSummitCPUMode.CStormPeakCPU;
		case MatisseMode.Cezanne:
			return CSummitCPUMode.CCezanneCPU;
		case MatisseMode.Rembrandt:
			return CSummitCPUMode.CRembrandtCPU;
		case MatisseMode.Phoenix:
		case MatisseMode.HawkPoint:
			return CSummitCPUMode.CPhoenixCPU;
		case MatisseMode.StrixPoint:
			return CSummitCPUMode.CStrixCPU;
		case MatisseMode.KrackanPoint:
			return CSummitCPUMode.CKrackanCPU;
		case MatisseMode.StrixHalo:
			return CSummitCPUMode.CStrixHaloCPU;
		case MatisseMode.ShimadaPeak:
			return CSummitCPUMode.CShimadaPeakCPU;
		case MatisseMode.CastlePeak:
			return CSummitCPUMode.CCatslePeakCPU;
		case MatisseMode.Renoir:
			return CSummitCPUMode.CRenoirCPU;
		}
	}

	internal static MatisseMode ResolveMatisseMode(CSummitCPUMode cSummitCPUMode)
	{
		switch (cSummitCPUMode)
		{
		case CSummitCPUMode.CRenoirCPU:
			return MatisseMode.Renoir;
		case CSummitCPUMode.CMatisseCPU:
			return MatisseMode.Matisse;
		case CSummitCPUMode.CCatslePeakCPU:
			return MatisseMode.CastlePeak;
		case CSummitCPUMode.CVermeerCPU:
			return MatisseMode.Vermeer;
		case CSummitCPUMode.CCezanneCPU:
			return MatisseMode.Cezanne;
		default:
			return MatisseMode.Unknown;
		case CSummitCPUMode.CRembrandtCPU:
			return MatisseMode.Rembrandt;
		case CSummitCPUMode.CRaphaelCPU:
			return MatisseMode.Raphael;
		case CSummitCPUMode.CPhoenixCPU:
			return MatisseMode.Phoenix;
		case CSummitCPUMode.CStormPeakCPU:
			return MatisseMode.StormPeak;
		case CSummitCPUMode.CGraniteCPU:
			return MatisseMode.GraniteRidge;
		case CSummitCPUMode.CStrixCPU:
			return MatisseMode.StrixPoint;
		case CSummitCPUMode.CStrixHaloCPU:
			return MatisseMode.StrixHalo;
		case CSummitCPUMode.CKrackanCPU:
		case CSummitCPUMode.CKrackan2CPU:
			return MatisseMode.KrackanPoint;
		case CSummitCPUMode.CShimadaPeakCPU:
			return MatisseMode.ShimadaPeak;
		}
	}

	internal static MatisseMode ResolveMatisseModeCSummitCPUMode(CSummitCPUMode cSummitCPUMode, int? count, int? count2)
	{
		switch (cSummitCPUMode)
		{
		case CSummitCPUMode.CRaphaelCPU:
			return (count2.GetValueOrDefault() == 1) ? MatisseMode.DragonRange : MatisseMode.Raphael;
		case CSummitCPUMode.CPhoenixCPU:
		{
			bool flag;
			switch (count)
			{
			case 117:
			case 124:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return flag ? MatisseMode.HawkPoint : MatisseMode.Phoenix;
		}
		default:
			return ResolveMatisseMode(cSummitCPUMode);
		case CSummitCPUMode.CGraniteCPU:
			return (count2.GetValueOrDefault() == 1) ? MatisseMode.FireRange : MatisseMode.GraniteRidge;
		}
	}

	internal static Am4V2Mode ResolveAm4V2Mode(MatisseMode matisseMode)
	{
		return ResolveAm4V2ModeCSummitCPUMode(ResolveCSummitCPUMode(matisseMode));
	}

	internal static Am4V2Mode ResolveAm4V2ModeCSummitCPUMode(CSummitCPUMode cSummitCPUMode)
	{
		switch (cSummitCPUMode)
		{
		default:
			return Am4V2Mode.Unknown;
		case CSummitCPUMode.CRavenCPU:
		case CSummitCPUMode.CRavenRidge2CPU:
		case CSummitCPUMode.CPicassoCPU:
		case CSummitCPUMode.CCezanneCPU:
			return Am4V2Mode.Fp6Am4;
		case CSummitCPUMode.CSummitCPU:
		case CSummitCPUMode.CPinnacleCPU:
		case CSummitCPUMode.CThreadRipperCPU:
		case CSummitCPUMode.CColfaxCPU:
		case CSummitCPUMode.CMatisseCPU:
		case CSummitCPUMode.CCatslePeakCPU:
		case CSummitCPUMode.CVermeerCPU:
		case CSummitCPUMode.CChagallCPU:
			return Am4V2Mode.Am4V2;
		case CSummitCPUMode.CRenoirCPU:
		case CSummitCPUMode.CRembrandtCPU:
		case CSummitCPUMode.CPhoenixCPU:
		case CSummitCPUMode.CStrixCPU:
		case CSummitCPUMode.CStrixHaloCPU:
		case CSummitCPUMode.CKrackanCPU:
		case CSummitCPUMode.CKrackan2CPU:
			return Am4V2Mode.Ft6Fp7Fp8;
		case CSummitCPUMode.CRaphaelCPU:
		case CSummitCPUMode.CStormPeakCPU:
		case CSummitCPUMode.CGraniteCPU:
		case CSummitCPUMode.CShimadaPeakCPU:
			return Am4V2Mode.Am5V1;
		}
	}

	internal static int CalculateValue(CSummitCPUMode cSummitCPUMode)
	{
		switch (cSummitCPUMode)
		{
		default:
			return 0;
		case CSummitCPUMode.CSummitCPU:
		case CSummitCPUMode.CPinnacleCPU:
		case CSummitCPUMode.CThreadRipperCPU:
		case CSummitCPUMode.CColfaxCPU:
			return 1;
		case CSummitCPUMode.CRavenCPU:
		case CSummitCPUMode.CPicassoCPU:
			return 1;
		case CSummitCPUMode.CRavenRidge2CPU:
		case CSummitCPUMode.CRenoirCPU:
		case CSummitCPUMode.CMatisseCPU:
		case CSummitCPUMode.CCatslePeakCPU:
			return 2;
		case CSummitCPUMode.CVermeerCPU:
		case CSummitCPUMode.CCezanneCPU:
		case CSummitCPUMode.CChagallCPU:
		case CSummitCPUMode.CRembrandtCPU:
			return 3;
		case CSummitCPUMode.CRaphaelCPU:
		case CSummitCPUMode.CPhoenixCPU:
		case CSummitCPUMode.CStormPeakCPU:
			return 4;
		case CSummitCPUMode.CGraniteCPU:
		case CSummitCPUMode.CStrixCPU:
		case CSummitCPUMode.CStrixHaloCPU:
		case CSummitCPUMode.CKrackanCPU:
		case CSummitCPUMode.CKrackan2CPU:
		case CSummitCPUMode.CShimadaPeakCPU:
			return 5;
		}
	}
}
