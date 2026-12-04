using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using BoosterX.Core;

namespace BoosterX.UI.Converters;

public sealed class MitigationSummaryConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		if (!(value is DepEnableModel depEnableModel))
		{
			return "MIT: X";
		}
		List<string> list = new List<string>();
		if (depEnableModel.DepEnable)
		{
			list.Add("DEP");
		}
		if (depEnableModel.ForceRelocateImages || depEnableModel.BottomUpAslr || depEnableModel.HighEntropyAslr)
		{
			list.Add("ASLR");
		}
		if (depEnableModel.ControlFlowGuard)
		{
			list.Add("CFG");
		}
		if (depEnableModel.StrictHandleChecks)
		{
			list.Add("StrictHandles");
		}
		if (depEnableModel.DisableDynamicCode)
		{
			list.Add("NoDynCode");
		}
		if (depEnableModel.AuditOnly)
		{
			list.Add("Audit");
		}
		if (list.Count == 0)
		{
			return "MIT: X";
		}
		return "MIT: O";
	}

	object IValueConverter.Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{

		return this.Convert(value, type, obj2, formatProvider);
	}

	public object ConvertBack(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		return Binding.DoNothing;
	}

	object IValueConverter.ConvertBack(object value, Type type, object obj2, CultureInfo formatProvider)
	{

		return this.ConvertBack(value, type, obj2, formatProvider);
	}
}
