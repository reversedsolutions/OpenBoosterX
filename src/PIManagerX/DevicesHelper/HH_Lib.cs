using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace DevicesHelper;

public class HH_Lib
{
	private Version m_Versions = new Version(1, 0, 0);

	public List<DEVICE_INFO> GetAll()
	{
		List<DEVICE_INFO> list = new List<DEVICE_INFO>();
		try
		{
			Guid gClass = Guid.Empty;
			IntPtr intPtr = Native.SetupDiGetClassDevs(ref gClass, 0u, IntPtr.Zero, 6u);
			if (intPtr.ToInt64() == -1)
			{
				throw new Exception("Invalid Handle");
			}
			Native.SP_DEVINFO_DATA sP_DEVINFO_DATA = new Native.SP_DEVINFO_DATA();
			if (IntPtr.Size == 4)
			{
				sP_DEVINFO_DATA.cbSize = 28;
			}
			else if (IntPtr.Size == 8)
			{
				sP_DEVINFO_DATA.cbSize = 32;
			}
			sP_DEVINFO_DATA.devInst = 0u;
			sP_DEVINFO_DATA.classGuid = Guid.Empty;
			sP_DEVINFO_DATA.reserved = 0uL;
			StringBuilder stringBuilder = new StringBuilder("", 1000);
			StringBuilder stringBuilder2 = new StringBuilder("", 1000);
			StringBuilder stringBuilder3 = new StringBuilder("", 1000);
			for (uint num = 0u; Native.SetupDiEnumDeviceInfo(intPtr, num, sP_DEVINFO_DATA); num++)
			{
				try
				{
					stringBuilder = new StringBuilder("", 1000);
					stringBuilder2 = new StringBuilder("", 1000);
					stringBuilder3 = new StringBuilder("", 1000);
					StringBuilder stringBuilder4 = new StringBuilder("", 1000);
					StringBuilder stringBuilder5 = new StringBuilder("", 1000);
					StringBuilder stringBuilder6 = new StringBuilder("", 1000);
					StringBuilder stringBuilder7 = new StringBuilder("", 1000);
					StringBuilder stringBuilder8 = new StringBuilder("", 1000);
					Native.SetupDiGetDeviceRegistryProperty(intPtr, sP_DEVINFO_DATA, 0u, 0u, stringBuilder, 1000u, IntPtr.Zero);
					Native.SetupDiGetDeviceRegistryProperty(intPtr, sP_DEVINFO_DATA, 12u, 0u, stringBuilder2, 1000u, IntPtr.Zero);
					Native.SetupDiGetDeviceRegistryProperty(intPtr, sP_DEVINFO_DATA, 1u, 0u, stringBuilder3, 1000u, IntPtr.Zero);
					Native.SetupDiGetDeviceInstanceId(intPtr, sP_DEVINFO_DATA, stringBuilder4, 1000, out var _);
					Native.SetupDiGetDeviceRegistryProperty(intPtr, sP_DEVINFO_DATA, 7u, 0u, stringBuilder5, 1000u, IntPtr.Zero);
					Native.SetupDiGetDeviceRegistryProperty(intPtr, sP_DEVINFO_DATA, 8u, 0u, stringBuilder6, 1000u, IntPtr.Zero);
					Native.SetupDiGetDeviceRegistryProperty(intPtr, sP_DEVINFO_DATA, 11u, 0u, stringBuilder7, 1000u, IntPtr.Zero);
					Native.SetupDiGetDeviceRegistryProperty(intPtr, sP_DEVINFO_DATA, 9u, 0u, stringBuilder8, 1000u, IntPtr.Zero);
					string statusstr = "";
					string text = "";
					DeviceStatus status = DeviceStatus.Unknown;
					if (Native.CM_Get_DevNode_Status(out var status2, out var probNum, sP_DEVINFO_DATA.devInst, 0) == 0)
					{
						status = (((status2 & 8u) != 0) ? DeviceStatus.Enabled : DeviceStatus.Disabled);
						statusstr = status.ToString();
						text = probNum.ToString();
					}
					list.Add(new DEVICE_INFO
					{
						name = stringBuilder.ToString().Trim(),
						friendlyName = stringBuilder2.ToString().Trim(),
						hardwareId = stringBuilder3.ToString().Trim(),
						status = status,
						statusstr = statusstr,
						hasaproblem = text,
						id = stringBuilder4.ToString().Trim(),
						driverDescription = stringBuilder.ToString().Trim(),
						className = stringBuilder5.ToString().Trim(),
						classGuid = stringBuilder6.ToString().Trim(),
						manufacturer = stringBuilder7.ToString().Trim(),
						driverName = stringBuilder8.ToString().Trim(),
						errorCode = text,
						errorStatus = status2.ToString()
					});
				}
				catch
				{
				}
			}
			Native.SetupDiDestroyDeviceInfoList(intPtr);
			return list;
		}
		catch (Exception innerException)
		{
			throw new Exception("Failed to enumerate device tree!", innerException);
		}
	}

	public bool SetDeviceState(DEVICE_INFO deviceToChangeState, bool bEnable)
	{
		Guid gClass = Guid.Empty;
		IntPtr intPtr = Native.SetupDiGetClassDevs(ref gClass, 0u, IntPtr.Zero, 6u);
		if (intPtr.ToInt64() == -1)
		{
			throw new Exception("Could retrieve handle for device");
		}
		Native.SP_DEVINFO_DATA sP_DEVINFO_DATA = new Native.SP_DEVINFO_DATA();
		if (IntPtr.Size == 4)
		{
			sP_DEVINFO_DATA.cbSize = 28;
		}
		else if (IntPtr.Size == 8)
		{
			sP_DEVINFO_DATA.cbSize = 32;
		}
		sP_DEVINFO_DATA.devInst = 0u;
		sP_DEVINFO_DATA.classGuid = Guid.Empty;
		sP_DEVINFO_DATA.reserved = 0uL;
		StringBuilder stringBuilder = new StringBuilder("", 1000);
		StringBuilder stringBuilder2 = new StringBuilder("", 1000);
		for (uint num = 0u; Native.SetupDiEnumDeviceInfo(intPtr, num, sP_DEVINFO_DATA); num++)
		{
			stringBuilder2 = new StringBuilder("", 1000);
			stringBuilder = new StringBuilder("", 1000);
			Native.SetupDiGetDeviceRegistryProperty(intPtr, sP_DEVINFO_DATA, 1u, 0u, stringBuilder, 1000u, IntPtr.Zero);
			Native.SetupDiGetDeviceRegistryProperty(intPtr, sP_DEVINFO_DATA, 12u, 0u, stringBuilder2, 1000u, IntPtr.Zero);
			if (stringBuilder.ToString().ToLower().Contains(deviceToChangeState.hardwareId.ToLower()))
			{
				if (ChangeIt(intPtr, sP_DEVINFO_DATA, bEnable))
				{
					break;
				}
				throw new Exception("Unable to change " + stringBuilder2?.ToString() + " device state, make sure you have administrator privileges");
			}
		}
		Native.SetupDiDestroyDeviceInfoList(intPtr);
		return true;
	}

	public bool HookHardwareNotifications(IntPtr callback, bool UseWindowHandle)
	{
		try
		{
			Native.DEV_BROADCAST_DEVICEINTERFACE dEV_BROADCAST_DEVICEINTERFACE = new Native.DEV_BROADCAST_DEVICEINTERFACE();
			dEV_BROADCAST_DEVICEINTERFACE.dbcc_size = Marshal.SizeOf(dEV_BROADCAST_DEVICEINTERFACE);
			dEV_BROADCAST_DEVICEINTERFACE.dbcc_reserved = 0;
			dEV_BROADCAST_DEVICEINTERFACE.dbcc_devicetype = 5;
			if (UseWindowHandle)
			{
				Native.RegisterDeviceNotification(callback, dEV_BROADCAST_DEVICEINTERFACE, 4u);
			}
			else
			{
				Native.RegisterDeviceNotification(callback, dEV_BROADCAST_DEVICEINTERFACE, 5u);
			}
			return true;
		}
		catch (Exception ex)
		{
			_ = ex.Message;
			return false;
		}
	}

	public void CutLooseHardwareNotifications(IntPtr callback)
	{
		try
		{
			Native.UnregisterDeviceNotification(callback);
		}
		catch
		{
		}
	}

	private bool ChangeIt(IntPtr hDevInfo, Native.SP_DEVINFO_DATA devInfoData, bool bEnable)
	{
		try
		{
			Native.SP_PROPCHANGE_PARAMS sP_PROPCHANGE_PARAMS = new Native.SP_PROPCHANGE_PARAMS();
			IntPtr intPtr;
			IntPtr deviceInfoData;
			if (bEnable)
			{
				sP_PROPCHANGE_PARAMS.ClassInstallHeader.cbSize = Marshal.SizeOf(typeof(Native.SP_CLASSINSTALL_HEADER));
				sP_PROPCHANGE_PARAMS.ClassInstallHeader.InstallFunction = 18;
				sP_PROPCHANGE_PARAMS.StateChange = 1;
				sP_PROPCHANGE_PARAMS.Scope = 1;
				sP_PROPCHANGE_PARAMS.HwProfile = 0;
				intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(sP_PROPCHANGE_PARAMS));
				Marshal.StructureToPtr(sP_PROPCHANGE_PARAMS, intPtr, fDeleteOld: true);
				deviceInfoData = Marshal.AllocHGlobal(Marshal.SizeOf(devInfoData));
				if (Native.SetupDiSetClassInstallParams(hDevInfo, deviceInfoData, intPtr, Marshal.SizeOf(typeof(Native.SP_PROPCHANGE_PARAMS))))
				{
					Native.SetupDiCallClassInstaller(18u, hDevInfo, deviceInfoData);
				}
				sP_PROPCHANGE_PARAMS.ClassInstallHeader.cbSize = Marshal.SizeOf(typeof(Native.SP_CLASSINSTALL_HEADER));
				sP_PROPCHANGE_PARAMS.ClassInstallHeader.InstallFunction = 18;
				sP_PROPCHANGE_PARAMS.StateChange = 1;
				sP_PROPCHANGE_PARAMS.Scope = 2;
				sP_PROPCHANGE_PARAMS.HwProfile = 0;
			}
			else
			{
				sP_PROPCHANGE_PARAMS.ClassInstallHeader.cbSize = Marshal.SizeOf(typeof(Native.SP_CLASSINSTALL_HEADER));
				sP_PROPCHANGE_PARAMS.ClassInstallHeader.InstallFunction = 18;
				sP_PROPCHANGE_PARAMS.StateChange = 2;
				sP_PROPCHANGE_PARAMS.Scope = 2;
				sP_PROPCHANGE_PARAMS.HwProfile = 0;
			}
			intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(sP_PROPCHANGE_PARAMS));
			Marshal.StructureToPtr(sP_PROPCHANGE_PARAMS, intPtr, fDeleteOld: true);
			deviceInfoData = Marshal.AllocHGlobal(Marshal.SizeOf(devInfoData));
			Marshal.StructureToPtr(devInfoData, deviceInfoData, fDeleteOld: true);
			bool num = Native.SetupDiSetClassInstallParams(hDevInfo, deviceInfoData, intPtr, Marshal.SizeOf(typeof(Native.SP_PROPCHANGE_PARAMS)));
			bool flag = Native.SetupDiCallClassInstaller(18u, hDevInfo, deviceInfoData);
			if (!num || !flag)
			{
				throw new Exception("Unable to change device state!");
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
