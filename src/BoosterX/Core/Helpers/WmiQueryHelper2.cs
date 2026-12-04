using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Threading;

namespace BoosterX.Core;

internal static class WmiQueryHelper2
{
	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(5.0);

	internal static CoreController30Manager QueryWmi()
	{
		bool flag = false;
		Mutex mutex = new Mutex(initiallyOwned: false, "AOD_WMI_HANDLER_MUTEX");
		try
		{
			try
			{
				try
				{
					flag = mutex.WaitOne(_duration);
				}
				catch (AbandonedMutexException)
				{
					flag = true;
				}
				if (flag)
				{
					ManagementScope managementScope = new ManagementScope("\\\\.\\root\\wmi");
					managementScope.Connect();
					ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, new ObjectQuery("SELECT * FROM AMD_ACPI"));
					try
					{
						using ManagementObjectCollection source = managementObjectSearcher.Get();
						ManagementObject managementObject = source.Cast<ManagementObject>().FirstOrDefault(delegate(ManagementObject managementObje7)
						{
							ManagementPath path = managementObje7.Path;
							string text;
							if (path != null)
							{
								text = path.Path;
								if (text != null)
								{
									goto IL_001b;
								}
							}
							text = string.Empty;
							goto IL_001b;
							IL_001b:
							return text.IndexOf("AOD", StringComparison.OrdinalIgnoreCase) >= 0;
						});
						if (managementObject != null)
						{
							using (managementObject)
							{
								return ResolveCoreController30Manager(managementObject);
							}
						}
						CoreController30Manager coreController30Manager = new CoreController30Manager();
						coreController30Manager.SetFlag(enabled: false);
						coreController30Manager.SetText2("ProviderAbsent");
						return coreController30Manager;
					}
					finally
					{
						((IDisposable)managementObjectSearcher).Dispose();
					}
				}
				CoreController30Manager coreController30Manager2 = new CoreController30Manager();
				coreController30Manager2.SetText2("MutexTimeout");
				return coreController30Manager2;
			}
			catch (Exception ex2)
			{
				CoreController30Manager coreController30Manager3 = new CoreController30Manager();
				coreController30Manager3.SetFlag(enabled: false);
				coreController30Manager3.SetText2($"{ex2.GetType().Name}:0x{ex2.HResult:X8}");
				return coreController30Manager3;
			}
			finally
			{
				if (flag)
				{
					mutex.ReleaseMutex();
				}
			}
		}
		finally
		{
			((IDisposable)mutex).Dispose();
		}
	}

	private static CoreController30Manager ResolveCoreController30Manager(ManagementObject managementObject)
	{
		var (coreController, num) = ResolveValueTuple(managementObject);
		bool flag;
		if (!(flag = !coreController.Validate()))
		{
			bool flag2;
			switch (num)
			{
			default:
				flag2 = true;
				break;
			case null:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		if (flag)
		{
			CoreController30Manager coreController30Manager = new CoreController30Manager();
			coreController30Manager.SetFlag(enabled: true);
			coreController30Manager.SetText(managementObject.Path?.Path);
			coreController30Manager.SetInt32(num);
			coreController30Manager.SetCoreController30(coreController);
			coreController30Manager.SetText2("ProviderVersionUnsupported");
			return coreController30Manager;
		}
		int? num2 = num;
		int num3 = 4;
		string text = ((num2 > 4) ? "GetObjectID2" : "GetObjectID");
		(CoreController30, uint[], uint[], int, string) tuple2 = ResolveValueTupleManagementObject(managementObject, text);
		CoreController30 item = tuple2.Item1;
		uint[] item2 = tuple2.Item2;
		uint[] item3 = tuple2.Item3;
		int item4 = tuple2.Item4;
		string item5 = tuple2.Item5;
		List<LabelModel> list = new List<LabelModel>();
		foreach (uint item12 in item3.Distinct().OrderBy((uint value8) => value8).Take(512))
		{
			(CoreController30, uint[]) tuple3 = ResolveValueTuple2(managementObject, item12);
			CoreController30 item6 = tuple3.Item1;
			uint[] item7 = tuple3.Item2;
			(CoreController30, int?, int?, int?) tuple4 = ResolveValueTuple3(managementObject, item12);
			CoreController30 item8 = tuple4.Item1;
			int? item9 = tuple4.Item2;
			int? item10 = tuple4.Item3;
			int? item11 = tuple4.Item4;
			LabelModel labelModel = new LabelModel();
			labelModel.SetNumber(item12);
			labelModel.Label = FormatText(item12);
			labelModel.SetAllowedValuesMode(ResolveAllowedValuesMode(item12));
			labelModel.SetCoreController30(item6);
			labelModel.SetUInt32(item7);
			labelModel.SetCoreController302(item8);
			labelModel.Minimum = item9;
			labelModel.Maximum = item10;
			labelModel.Step = item11;
			list.Add(labelModel);
		}
		CoreController30Manager coreController30Manager2 = new CoreController30Manager();
		coreController30Manager2.SetFlag(enabled: true);
		coreController30Manager2.SetText(managementObject.Path?.Path);
		coreController30Manager2.SetInt32(num);
		coreController30Manager2.SetCoreController30(coreController);
		coreController30Manager2.SetCoreController302(item);
		coreController30Manager2.SetUInt32(item2);
		coreController30Manager2.SetUInt322(item3);
		coreController30Manager2.SetNumber(item4);
		coreController30Manager2.SetTextString(item5);
		coreController30Manager2.SetLabelModel(list);
		coreController30Manager2.SetText2(item.Validate() ? null : item.GetText5());
		return coreController30Manager2;
	}

	private static (CoreController30, int?) ResolveValueTuple(ManagementObject managementObject)
	{
		try
		{
			using ManagementBaseObject managementBaseObject = ResolveManagementBaseObject(managementObject, "QueryVersion", null);
			PropertyData propertyData = ResolvePropertyData(managementBaseObject, "Version");
			int? item = ((propertyData == null || propertyData.Value == null) ? null : new int?(Convert.ToInt32(propertyData.Value)));
			return (ResolveCoreController30("QueryVersion", propertyData, null, (propertyData == null) ? "VersionMissing" : null), item);
		}
		catch (Exception exception)
		{
			return (CreateCoreController30("QueryVersion", exception), null);
		}
	}

	private static (CoreController30, uint[], uint[], int, string) ResolveValueTupleManagementObject(ManagementObject managementObject, string text)
	{
		try
		{
			using ManagementBaseObject managementBaseObject = ResolveManagementBaseObject(managementObject, text, null);
			ManagementBaseObject managementBaseObject2 = ResolveManagementBaseObject2(managementBaseObject, "pack");
			PropertyData propertyData = ResolvePropertyData(managementBaseObject2, "ID");
			int? count = ResolveInt32(managementBaseObject2, "length");
			uint[] array = ResolveUInt32(propertyData?.Value);
			ValuesModel valuesModel = ResolveValuesModel(array, count);
			var (item, item2) = ResolveValueTupleUInt32(valuesModel.Values);
			return (ResolveCoreController30String(text, propertyData, valuesModel, (propertyData == null) ? "IDMissing" : null, null), array, item, item2, "TrailingZeroCapacityTrim");
		}
		catch (Exception exception)
		{
			return (CreateCoreController30(text, exception), Array.Empty<uint>(), Array.Empty<uint>(), 0, "TrailingZeroCapacityTrim");
		}
	}

	private static (CoreController30, uint[]) ResolveValueTuple2(ManagementObject managementObject, uint count)
	{
		try
		{
			using ManagementBaseObject managementBaseObject = ResolveManagementBaseObject(managementObject, "GetDValues", count);
			ManagementBaseObject managementBaseObject2 = ResolveManagementBaseObject2(managementBaseObject, "pack");
			PropertyData propertyData = ResolvePropertyData(managementBaseObject2, "DValuesBuffer");
			int? count2 = ResolveInt32(managementBaseObject2, "length");
			ValuesModel valuesModel = ResolveValuesModel(ResolveUInt32(propertyData?.Value), count2);
			return (ResolveCoreController30String("GetDValues", propertyData, valuesModel, (propertyData == null) ? "DValuesBufferMissing" : null, null), valuesModel.Values.ToArray());
		}
		catch (Exception exception)
		{
			return (CreateCoreController30("GetDValues", exception), Array.Empty<uint>());
		}
	}

	private static (CoreController30, int?, int?, int?) ResolveValueTuple3(ManagementObject managementObject, uint count)
	{
		try
		{
			using ManagementBaseObject managementBaseObject = ResolveManagementBaseObject(managementObject, "GetMinMaxSteppingValues", count);
			ManagementBaseObject managementBaseObject2 = ResolveManagementBaseObject2(managementBaseObject, "pack");
			PropertyData propertyData = ResolvePropertyData(managementBaseObject2, "Min");
			PropertyData propertyData2 = ResolvePropertyData(managementBaseObject2, "Max");
			PropertyData propertyData3 = ResolvePropertyData(managementBaseObject2, "Stepping");
			(int?, int?, int?, string) tuple = ResolveValueTuple4(propertyData?.Value, propertyData2?.Value, propertyData3?.Value);
			return (ResolveCoreController30("GetMinMaxSteppingValues", propertyData, null, tuple.Item4), tuple.Item1, tuple.Item2, tuple.Item3);
		}
		catch (Exception exception)
		{
			return (CreateCoreController30("GetMinMaxSteppingValues", exception), null, null, null);
		}
	}

	internal static (int?, int?, int?, string) ResolveValueTuple4(object value, object target, object obj2)
	{
		int? num = ResolveInt322(value);
		int? num2 = ResolveInt322(target);
		int? item = ResolveInt322(obj2);
		if (num.HasValue && num2.HasValue && item.HasValue && item.GetValueOrDefault() > 0 && num <= num2)
		{
			return (num, num2, item, null);
		}
		return (null, null, null, "MinMaxStepInvalid");
	}

	private static ManagementBaseObject ResolveManagementBaseObject(ManagementObject managementObject, string text, uint? count2)
	{
		if (!AmdAodReadOnlyService._readOnlyCollection.Contains(text))
		{
			throw new InvalidOperationException("The requested AMD_ACPI method is not read-only allowlisted.");
		}
		using ManagementBaseObject managementBaseObject = managementObject.GetMethodParameters(text);
		if (count2.HasValue)
		{
			(ResolvePropertyData(managementBaseObject, "id") ?? throw new InvalidOperationException("AMD_ACPI input property 'id' is unavailable.")).Value = (int)count2.Value;
		}
		return managementObject.InvokeMethod(text, managementBaseObject, new InvokeMethodOptions
		{
			Timeout = _duration
		});
	}

	internal static ValuesModel ResolveValuesModel(uint[] uInt32Array, int? count)
	{
		if (uInt32Array == null)
		{
			uInt32Array = Array.Empty<uint>();
		}
		bool flag = !count.HasValue || count.Value < 0 || count.Value > uInt32Array.Length;
		int num = ((count.HasValue && count.Value >= 0) ? Math.Min(count.Value, uInt32Array.Length) : 0);
		ValuesModel valuesModel = new ValuesModel();
		valuesModel.Values = uInt32Array.Take(num).ToArray();
		valuesModel.SetNumber(uInt32Array.Length);
		valuesModel.SetInt32(count);
		valuesModel.SetNumberInt32(num);
		valuesModel.SetFlag(flag);
		return valuesModel;
	}

	internal static (uint[], int) ResolveValueTupleUInt32(IReadOnlyList<uint> items)
	{
		if (items == null)
		{
			items = Array.Empty<uint>();
		}
		int num = items.Count;
		while (num > 0 && items[num - 1] == 0)
		{
			num--;
		}
		return (items.Take(num).ToArray(), items.Count - num);
	}

	private static CoreController30 ResolveCoreController30(string value, PropertyData propertyData, int? count2, string text3)
	{
		return ResolveCoreController30String(value, propertyData, null, text3, count2);
	}

	private static CoreController30 ResolveCoreController30String(string value, PropertyData propertyData, ValuesModel valuesModel, string text3, int? count4)
	{
		Array array = propertyData?.Value as Array;
		CoreController30 coreController = new CoreController30();
		coreController.SetText(value);
		coreController.SetNumber(0);
		coreController.SetTextString((propertyData == null) ? null : string.Format("{0}{1}", propertyData.Type, propertyData.IsArray ? "[]" : string.Empty));
		coreController.SetInt32(array?.Rank);
		coreController.SetText2((array == null) ? null : string.Join(",", Enumerable.Range(0, array.Rank).Select((int value2) => $"{array.GetLowerBound(value2)}..{array.GetUpperBound(value2)}")));
		coreController.SetText3(array?.GetType().GetElementType()?.FullName);
		coreController.SetInt322(valuesModel?.GetNullable() ?? count4);
		coreController.SetInt323(valuesModel?.GetNumber());
		coreController.SetInt324(valuesModel?.GetNumber2());
		coreController.SetFlag(valuesModel?.GetFlag() ?? false);
		coreController.SetText4(text3 ?? ((valuesModel == null || !valuesModel.GetFlag()) ? null : "DeclaredLengthInvalid"));
		return coreController;
	}

	private static CoreController30 CreateCoreController30(string value, Exception exception)
	{
		CoreController30 coreController = new CoreController30();
		coreController.SetText(value);
		coreController.SetNumber(exception.HResult);
		coreController.SetText4(exception.GetType().Name);
		return coreController;
	}

	private static ManagementBaseObject ResolveManagementBaseObject2(ManagementBaseObject managementBaseObject, string text)
	{
		return (ResolvePropertyData(managementBaseObject, text)?.Value as ManagementBaseObject) ?? managementBaseObject;
	}

	private static PropertyData ResolvePropertyData(ManagementBaseObject managementBaseObject, string text)
	{
		return managementBaseObject?.Properties.Cast<PropertyData>().FirstOrDefault((PropertyData propertyData4) => string.Equals(propertyData4.Name, text, StringComparison.OrdinalIgnoreCase));
	}

	private static int? ResolveInt32(ManagementBaseObject managementBaseObject, string text)
	{
		object obj = ResolvePropertyData(managementBaseObject, text)?.Value;
		if (obj != null)
		{
			return Convert.ToInt32(obj);
		}
		return null;
	}

	private static uint[] ResolveUInt32(object value)
	{
		if (value is Array source)
		{
			return source.Cast<object>().Select(Convert.ToUInt32).ToArray();
		}
		return Array.Empty<uint>();
	}

	private static string FormatText(uint value)
	{
		return value switch
		{
			327690u => "CPU Curve Optimizer", 
			327681u => "PPT", 
			327682u => "TDC", 
			327683u => "EDC", 
			327684u => "Scalar", 
			_ => "Unknown", 
		};
	}

	private static AllowedValuesMode ResolveAllowedValuesMode(uint value)
	{
		switch (value)
		{
		default:
			return AllowedValuesMode.UnknownMetadata;
		case 327690u:
			return AllowedValuesMode.MinMaxStepMetadata;
		case 327681u:
		case 327682u:
		case 327683u:
		case 327684u:
			return AllowedValuesMode.AllowedValues;
		}
	}

	internal static int? ResolveInt322(object value)
	{
		if (value is int value2)
		{
			return value2;
		}
		if (value is uint num && num <= int.MaxValue)
		{
			return (int)num;
		}
		return null;
	}
}
