using System;
using System.Globalization;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class TypeHandler
{
	public object Compute(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		string text = value as string;
		MaterialIconKind materialIconKind = MaterialIconKind.Folder;
		if (!(text == "Group1"))
		{
			if (text == "Group2")
			{
				materialIconKind = MaterialIconKind.Alarm;
			}
		}
		else
		{
			materialIconKind = MaterialIconKind.AccountCircle;
		}
		return materialIconKind;
	}
}
