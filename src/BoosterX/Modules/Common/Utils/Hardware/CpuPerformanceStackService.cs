using System;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceProcess;
using BoosterX.Core;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class CpuPerformanceStackService : IDisposable
{
	private readonly PawnIo _pawnIo;

	private readonly bool _isEnabled;

	private readonly bool _isEnabled2;

	private int? _count;

	public ReasonModel11 Status { get; }

	private CpuPerformanceStackService(PawnIo pawnIo, bool flag, bool flag2, ReasonModel11 reasonModel11)
	{
		_pawnIo = pawnIo;
		_isEnabled = flag;
		_isEnabled2 = flag2;
		Status = reasonModel11;
	}

	public bool Validate()
	{
		if (Status.GetAvailableMode() == AvailableMode.Available)
		{
			return _pawnIo?.IsLoaded ?? false;
		}
		return false;
	}

	public static CpuPerformanceStackService Create(ErrorModel2 errorModel2)
	{
		bool flag = string.Equals(errorModel2.GetText(), "AuthenticAMD", StringComparison.Ordinal);
		bool flag2 = string.Equals(errorModel2.GetText(), "GenuineIntel", StringComparison.Ordinal);
		if (!flag && !flag2)
		{
			return CreateAvailableMode(AvailableMode.Unsupported, FormatText("CpuStackTelemetryPawnVendorUnsupported", Array.Empty<object>()));
		}
		if (!(flag ? errorModel2.GetNullable12().GetValueOrDefault() : errorModel2.GetNullable9().GetValueOrDefault()))
		{
			return CreateAvailableMode(AvailableMode.Unsupported, FormatText("CpuStackTelemetryCounterCapabilityUnsupported", Array.Empty<object>()));
		}
		if (!ConfigureWindowsService(out var value))
		{
			return CreateAvailableMode(AvailableMode.Unavailable, value);
		}
		string resourceName = (flag ? "LibreHardwareMonitor.Resources.PawnIo.AMDFamily17.bin" : "LibreHardwareMonitor.Resources.PawnIo.IntelMSR.bin");
		try
		{
			PawnIo pawnIo = PawnIo.LoadModuleFromResource(typeof(PawnIo).Assembly, resourceName);
			if (!pawnIo.IsLoaded)
			{
				pawnIo.Close();
				return CreateAvailableMode(AvailableMode.Unavailable, FormatText("CpuStackTelemetryPawnModuleUnavailable", Array.Empty<object>()));
			}
			bool flag3 = flag && errorModel2.GetNullable11().GetValueOrDefault() && errorModel2.GetNullable().HasValue && ValidateInt32(errorModel2.GetNullable().Value);
			ReasonModel11 reasonModel = new ReasonModel11();
			reasonModel.Id = (flag ? "pawnio-amd-family17" : "pawnio-intel-msr");
			reasonModel.Name = (flag ? "PawnIO AMDFamily17 0.1.6" : "PawnIO IntelMSR 0.1.6");
			reasonModel.SetAvailableMode(AvailableMode.Available);
			reasonModel.Reason = FormatText("CpuStackTelemetryPawnAvailable", Array.Empty<object>());
			reasonModel.SetLowMode(LowMode.High);
			return new CpuPerformanceStackService(pawnIo, flag, flag3, reasonModel)
			{
				_count = errorModel2.GetNullable()
			};
		}
		catch (Exception ex)
		{
			AppLogger.WarnString("[CpuPerformanceStack] PawnIO telemetry initialization failed", ex);
			return CreateAvailableMode(AvailableMode.Unavailable, ex.GetType().Name);
		}
	}

	public UInt16Manager TryResolve(IdModel3 idModel3, bool flag, out int count2, bool flag3)
	{
		count2 = 0;
		if (!Validate())
		{
			return ResolveUInt16Manager(idModel3, "PawnIOUnavailable");
		}
		try
		{
			using (CpuPerformanceStackService3.Create(idModel3.GetUInt16(), idModel3.GetByte()))
			{
				long timestamp = Stopwatch.GetTimestamp();
				uint value = (_isEnabled ? 3221225703u : 231u);
				uint value2 = (_isEnabled ? 3221225704u : 232u);
				ulong count3;
				ulong? uInt = (TryGetValue(value, out count3) ? new ulong?(count3) : null);
				ulong count4;
				ulong? uInt2 = (TryGetValue(value2, out count4) ? new ulong?(count4) : null);
				double? @double = null;
				double? double2 = null;
				if (flag3 && _isEnabled)
				{
					if (TryGetValue(3221291108u, out var count5) && (count5 & 0x8000000000000000uL) != 0L)
					{
						@double = ResolveDouble(count5, _count);
					}
					if (TryGetValue(3221291667u, out var count6))
					{
						double2 = ResolveDouble(count6, _count);
					}
				}
				long timestamp2 = Stopwatch.GetTimestamp();
				if (!uInt.HasValue)
				{
					count2++;
				}
				if (!uInt2.HasValue)
				{
					count2++;
				}
				ulong? uInt3 = null;
				ulong? uInt4 = null;
				ulong? uInt5 = null;
				ulong? uInt6 = null;
				ulong? uInt7 = null;
				if (flag && _isEnabled2)
				{
					uInt3 = CreateUInt64(3221291696u);
					uInt4 = CreateUInt64(3221291698u);
					uInt5 = CreateUInt64(3221291697u);
					uInt6 = CreateUInt64(3221291699u);
					uInt7 = CreateUInt64(3221291700u);
				}
				UInt16Manager uInt16Manager = new UInt16Manager();
				uInt16Manager.SetUInt16(idModel3.GetUInt16());
				uInt16Manager.SetByte(idModel3.GetByte());
				uInt16Manager.SetByte2(idModel3.GetByte2());
				uInt16Manager.SetByte3(idModel3.GetByte3());
				uInt16Manager.SetBoolean(idModel3.GetFlag());
				uInt16Manager.SetUInt64(uInt2);
				uInt16Manager.SetUInt642(uInt);
				uInt16Manager.SetDouble(@double);
				uInt16Manager.SetDouble2(double2);
				uInt16Manager.SetNumber(timestamp + (timestamp2 - timestamp) / 2L);
				uInt16Manager.SetAmount((double)(timestamp2 - timestamp) * 1000.0 / (double)Stopwatch.Frequency);
				uInt16Manager.SetText((!uInt2.HasValue || !uInt.HasValue) ? "PawnIOReadFailed" : null);
				uInt16Manager.SetUInt643(uInt3);
				uInt16Manager.SetUInt644(uInt4);
				uInt16Manager.SetUInt645(uInt5);
				uInt16Manager.SetUInt646(uInt6);
				uInt16Manager.SetUInt647(uInt7);
				return uInt16Manager;
			}
		}
		catch (Exception ex)
		{
			count2 += 2;
			return ResolveUInt16Manager(idModel3, ex.GetType().Name);
		}
	}

	public void Dispose()
	{
		_pawnIo?.Close();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	internal static double? ResolveDouble(ulong value, int? count)
	{
		double num;
		if (count.GetValueOrDefault() == 26)
		{
			num = (double)(value & 0xFFFuL) * 5.0;
		}
		else
		{
			bool flag;
			switch (count)
			{
			case 23:
			case 25:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				return null;
			}
			ulong num2 = (value >> 8) & 0x3FuL;
			if (num2 == 0L)
			{
				return null;
			}
			num = (double)(value & 0xFFuL) * 200.0 / (double)num2;
		}
		if (num > 0.0 && !(num >= 10000.0))
		{
			return num;
		}
		return null;
	}

	private bool TryGetValue(uint value, out ulong count)
	{
		long[] inBuffer = new long[1] { value };
		long[] array = new long[1];
		count = 0uL;
		try
		{
			if (_pawnIo.ExecuteHr("ioctl_read_msr", inBuffer, 1u, array, 1u, out var returnSize) >= 0 && returnSize == 1)
			{
				count = (ulong)array[0];
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private ulong? CreateUInt64(uint value)
	{
		if (TryGetValue(value, out var count))
		{
			return count;
		}
		return null;
	}

	private static CpuPerformanceStackService CreateAvailableMode(AvailableMode availableMode, string text)
	{
		ReasonModel11 reasonModel = new ReasonModel11();
		reasonModel.Id = "pawnio-msr";
		reasonModel.Name = "PawnIO MSR telemetry";
		reasonModel.SetAvailableMode(availableMode);
		reasonModel.Reason = text;
		reasonModel.SetLowMode(LowMode.High);
		return new CpuPerformanceStackService(null, flag: false, flag2: false, reasonModel);
	}

	private static bool ValidateInt32(int value)
	{
		if (value != 23 && value != 25)
		{
			return value == 26;
		}
		return true;
	}

	private static string FormatText(string value, object[] args)
	{
		return LocalizedText.Create(value, args).GetText3();
	}

	private static bool ConfigureWindowsService(out string value)
	{
		try
		{
			ServiceController serviceController = new ServiceController("PawnIO");
			try
			{
				if (serviceController.Status != ServiceControllerStatus.Running)
				{
					value = FormatText("CpuStackTelemetryPawnServiceStateFormat", new object[1] { serviceController.Status });
					return false;
				}
				value = null;
				return true;
			}
			finally
			{
				((IDisposable)serviceController).Dispose();
			}
		}
		catch (InvalidOperationException)
		{
			value = FormatText("CpuStackTelemetryPawnServiceUnavailable", Array.Empty<object>());
			return false;
		}
		catch (Win32Exception ex2)
		{
			value = FormatText("CpuStackTelemetryPawnServiceQueryFailedFormat", new object[1] { ex2.NativeErrorCode });
			return false;
		}
	}

	private static UInt16Manager ResolveUInt16Manager(IdModel3 idModel3, string text)
	{
		UInt16Manager uInt16Manager = new UInt16Manager();
		uInt16Manager.SetUInt16(idModel3.GetUInt16());
		uInt16Manager.SetByte(idModel3.GetByte());
		uInt16Manager.SetByte2(idModel3.GetByte2());
		uInt16Manager.SetByte3(idModel3.GetByte3());
		uInt16Manager.SetBoolean(idModel3.GetFlag());
		uInt16Manager.SetText(text);
		return uInt16Manager;
	}
}
