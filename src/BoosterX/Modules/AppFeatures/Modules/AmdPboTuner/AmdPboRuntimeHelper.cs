using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;
using LibreHardwareMonitor.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdPboRuntimeHelper
{
	internal static SingleManager5 ResolveSingleManager5(DateTimeManager4 dateTimeManager4)
	{
		double? num = dateTimeManager4?.ResolveDouble(DateTime.UtcNow);
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault <= 2500.0)
			{
				SensorTypeManager[] array = LibreHardwareService.GetSensorTypeManager().Where((SensorTypeManager sensorTypeMana10) => string.Equals(sensorTypeMana10.GetText3(), "Cpu", StringComparison.OrdinalIgnoreCase)).ToArray();
				SingleManager5 singleManager = new SingleManager5();
				singleManager.SetSingle9(dateTimeManager4.GetNullable2());
				singleManager.SetSingle4(dateTimeManager4.GetNullable3());
				singleManager.SetSingle8(dateTimeManager4.GetNullable4());
				singleManager.SetSingle10(ResolveSingle2(array, SensorType.Clock, "Effective"));
				singleManager.SetSingle11(ResolveSingle2(array.Where((SensorTypeManager sensorTypeMana11) => sensorTypeMana11.GetText7().IndexOf("Effective", StringComparison.OrdinalIgnoreCase) < 0), SensorType.Clock, "Core"));
				return singleManager;
			}
		}
		return new SingleManager5();
	}

	internal static SingleManager5 ResolveSingleManager5Boolean(bool enabled)
	{
		using (AmdOperationHelper.RunSynchronizedCancellationToken(default(CancellationToken)))
		{
			return ResolveSingleManager52(enabled);
		}
	}

	internal static SingleManager5 ResolveSingleManager52(bool enabled)
	{
		float? single = null;
		float? single2 = null;
		float? single3 = null;
		float? single4 = null;
		float? single5 = null;
		float? single6 = null;
		float? single7 = null;
		uint? uInt = null;
		RyzenSmu ryzenSmu = null;
		try
		{
			if (enabled)
			{
				ryzenSmu = new RyzenSmu();
				ErrorModel2 errorModel = CpuPerformanceStackHelper4.GetErrorModel2();
				ReasonModel21 reasonModel = PackageTypeNotInClassTableHelper.ResolveReasonModel21(errorModel.GetNullable(), errorModel.GetNullable2(), errorModel.GetNullable4());
				ryzenSmu.ResolvePmTable(out var version, out var _);
				if (reasonModel.GetFlag2() && string.Equals(errorModel.GetText(), "AuthenticAMD", StringComparison.Ordinal) && CryptoHelper6.TryGetValueCSummitCPUMode(reasonModel.GetCSummitCPUMode(), version, out var versionModel))
				{
					uInt = version;
					ValuesModel3 valuesModel = ResolveValuesModel3(versionModel, () => ryzenSmu.TryUpdatePmTable()?.Status, (int value5) => ryzenSmu.ReadPmTable(value5));
					if (valuesModel != null)
					{
						single = ResolveSingle(valuesModel.ResolveSingle(PptLimitMode.PptLimit), 1000f);
						single2 = ResolveSingle(valuesModel.ResolveSingle(PptLimitMode.TdcLimit), 1000f);
						single3 = ResolveSingle(valuesModel.ResolveSingle(PptLimitMode.EdcLimit), 1000f);
						single4 = ResolveSingle(valuesModel.ResolveSingle(PptLimitMode.PptObserved), 400f);
						single5 = ResolveSingle(valuesModel.ResolveSingle(PptLimitMode.TdcObserved), 400f);
						single6 = ResolveSingle(valuesModel.ResolveSingle(PptLimitMode.EdcObserved), 400f);
						single7 = ResolveSingle(valuesModel.ResolveSingle(PptLimitMode.PackagePower), 400f);
					}
				}
			}
		}
		catch (Exception ex)
		{
			AppLogger.Debug("[AmdPboRuntime] Observed PM telemetry unavailable: " + ex.Message);
		}
		finally
		{
			ryzenSmu?.Close();
		}
		SensorTypeManager[] array = (enabled ? LibreHardwareService.GetSensorTypeManager().Where((SensorTypeManager sensorTypeMana12) => string.Equals(sensorTypeMana12.GetText3(), "Cpu", StringComparison.OrdinalIgnoreCase)).ToArray() : Array.Empty<SensorTypeManager>());
		SingleManager5 singleManager = new SingleManager5();
		singleManager.SetSingle(single);
		singleManager.SetSingle2(single2);
		singleManager.SetSingle3(single3);
		singleManager.SetSingle4(ResolveSingleSensorTypeManager(array, SensorType.Load, new string[1] { "CPU Total" }));
		singleManager.SetSingle5(single4);
		singleManager.SetSingle6(single5);
		singleManager.SetSingle7(single6);
		singleManager.SetSingle8(single7);
		singleManager.SetSingle9(ResolveSingleSensorTypeManager(array, SensorType.Temperature, new string[2] { "Package", "Tctl/Tdie" }));
		singleManager.SetSingle10(ResolveSingle2(array, SensorType.Clock, "Effective"));
		singleManager.SetSingle11(ResolveSingle2(array.Where((SensorTypeManager sensorTypeMana13) => sensorTypeMana13.GetText7().IndexOf("Effective", StringComparison.OrdinalIgnoreCase) < 0), SensorType.Clock, "Core"));
		singleManager.SetUInt32(uInt);
		return singleManager;
	}

	internal static ValuesModel3 ResolveValuesModel3(VersionModel6 versionModel6, Func<RyzenSmuPmTableUpdateStatus?> selector, Func<int, long[]> selector2)
	{
		RyzenSmuPmTableUpdateStatus? ryzenSmuPmTableUpdateStatus = selector();
		RyzenSmuPmTableUpdateStatus? ryzenSmuPmTableUpdateStatus2 = ryzenSmuPmTableUpdateStatus;
		RyzenSmuPmTableUpdateStatus ryzenSmuPmTableUpdateStatus3 = RyzenSmuPmTableUpdateStatus.Success;
		object obj;
		if (!((ryzenSmuPmTableUpdateStatus2.GetValueOrDefault() == RyzenSmuPmTableUpdateStatus.Success) & ryzenSmuPmTableUpdateStatus2.HasValue))
		{
			if (ryzenSmuPmTableUpdateStatus.HasValue)
			{
				obj = ryzenSmuPmTableUpdateStatus.GetValueOrDefault().ToString();
				if (obj != null)
				{
					goto IL_0050;
				}
			}
			obj = "Unavailable";
			goto IL_0050;
		}
		long[] int64Array = selector2(checked((int)versionModel6.GetUInt32() + 8 - 1) / 8);
		if (!CryptoHelper6.ComputeHash(versionModel6, int64Array, out var valuesModel))
		{
			return null;
		}
		return valuesModel;
		IL_0050:
		AppLogger.Debug("[AmdPboRuntime] Observed PM refresh unavailable: " + (string)obj);
		return null;
	}

	private static float? ResolveSingle(float? value, float amount)
	{
		if (value.HasValue && value.GetValueOrDefault() > 0f && value <= amount)
		{
			return value;
		}
		return null;
	}

	private static float? ResolveSingleSensorTypeManager(IEnumerable<SensorTypeManager> items, SensorType sensorType, string[] values)
	{
		return items.FirstOrDefault((SensorTypeManager sensorTypeMana7) => sensorTypeMana7.GetSensorType() == sensorType && sensorTypeMana7.GetNullable().HasValue && values.Any((string value2) => sensorTypeMana7.GetText7().IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0))?.GetNullable();
	}

	private static float? ResolveSingle2(IEnumerable<SensorTypeManager> items, SensorType sensorType, string text2)
	{
		float[] array = items.Where((SensorTypeManager sensorTypeMana17) => sensorTypeMana17.GetSensorType() == sensorType && sensorTypeMana17.GetNullable().HasValue && sensorTypeMana17.GetText7().IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0).Select((SensorTypeManager sensorTypeMana14) => sensorTypeMana14.GetNullable().Value).Where((float value15) => !float.IsNaN(value15) && !float.IsInfinity(value15))
			.ToArray();
		if (array.Length != 0)
		{
			return array.Average();
		}
		return null;
	}
}
