using System;
using System.Collections.Generic;
using System.Linq;
using DevicesHelper;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class RegistryService2
{
	private static RegistryService2 _registryService2;

	private static HH_Lib _hH_Lib;

	private RegistryService2()
	{
		if (_hH_Lib == null)
		{
			_hH_Lib = new HH_Lib();
		}
	}

	public static RegistryService2 GetInstance()
	{
		return _registryService2 ?? (_registryService2 = new RegistryService2());
	}

	public List<ManufacturerModel2> GetManufacturerModel2()
	{
		List<ManufacturerModel2> list = new List<ManufacturerModel2>();
		foreach (DEVICE_INFO item in _hH_Lib.GetAll())
		{
			ManufacturerModel2 manufacturerModel = new ManufacturerModel2();
			manufacturerModel.Id = item.id;
			manufacturerModel.Name = (item.friendlyName.IsNullOrEmptyOrLiteralNull() ? item.name : item.friendlyName);
			manufacturerModel.SetText(item.className);
			manufacturerModel.SetTextString(item.classGuid);
			manufacturerModel.Manufacturer = item.manufacturer;
			manufacturerModel.Status = item.statusstr;
			manufacturerModel.DriverName = item.driverName;
			manufacturerModel.SetText2(item.errorCode);
			manufacturerModel.SetFlag(ReadRegistryValue(item.id));
			manufacturerModel.SetFlagBoolean(!ReadRegistryValueString(item.id));
			list.Add(manufacturerModel);
		}
		return list;
	}

	public void RunAction(string value, bool flag)
	{
		if (!(flag ? PnpUtilsService.Validate(value, null, null) : PnpUtilsService.ValidateString(value, null)))
		{
			throw new InvalidOperationException($"Device state change was not verified: {value}; disable={flag}");
		}
	}

	public bool Validate(string value)
	{
		try
		{
			return _hH_Lib.GetAll().First((DEVICE_INFO dEVICE_INFO2) => dEVICE_INFO2.id.ToLower() == value.ToLower()).status == DeviceStatus.Enabled;
		}
		catch
		{
			return true;
		}
	}

	public List<DEVICE_INFO> GetDEVICE_INFO()
	{
		return _hH_Lib.GetAll();
	}

	public bool ReadRegistryValue(string value)
	{
		try
		{
			string name = "SYSTEM\\CurrentControlSet\\Enum\\" + value + "\\Device Parameters\\Interrupt Management\\MessageSignaledInterruptProperties";
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
			if (registryKey == null)
			{
				return false;
			}
			object value2 = registryKey.GetValue("MSISupported");
			return value2 != null && !string.IsNullOrEmpty(value2.ToString());
		}
		catch
		{
			return false;
		}
	}

	public bool ReadRegistryValueString(string value)
	{
		try
		{
			string name = "SYSTEM\\CurrentControlSet\\Enum\\" + value + "\\Device Parameters\\Interrupt Management\\MessageSignaledInterruptProperties";
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
			if (registryKey == null)
			{
				return false;
			}
			object value2 = registryKey.GetValue("MSISupported");
			return value2 != null && value2.ToString() == "1";
		}
		catch
		{
			return false;
		}
	}
}
