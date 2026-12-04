using System;

namespace BoosterX.Core;

public sealed class NameModel7
{
	public string Name { get; set; }

	public string Value { get; set; }

	public NameModel7(string value, object target)
	{
		Name = value;
		Value = target?.ToString();
	}

	public NameModel7(string value)
	{
		bool flag = value[0] == '/' && value[1] == '/';
		string[] array = value.Split(new string[1] { " " }, flag ? 1 : 3, StringSplitOptions.RemoveEmptyEntries);
		int num = array.Length - 1;
		Name = ((array.Length == 3) ? (array[0] + " " + array[1]) : array[0]);
		Value = ((array.Length > 1) ? array[num].Replace("\"", null) : null);
	}

	public static bool operator ==(NameModel7 nameModel7, NameModel7 nameModel72)
	{
		if (nameModel7.Name == nameModel72.Name)
		{
			return nameModel7.Value == nameModel72.Value;
		}
		return false;
	}

	public static bool operator !=(NameModel7 nameModel7, NameModel7 nameModel72)
	{
		return nameModel7 != nameModel72;
	}

	public override bool Equals(object value)
	{
		return base.Equals(value);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		return Name + " " + ((!string.IsNullOrEmpty(Value)) ? ("\"" + Value + "\"") : null);
	}
}
