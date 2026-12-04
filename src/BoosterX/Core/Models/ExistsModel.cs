using System;

namespace BoosterX.Core;

internal sealed class ExistsModel : IEquatable<ExistsModel>
{
	public bool Exists { get; set; }

	public string Value { get; set; }

	public int ParentDepth { get; set; }

	internal static ExistsModel Create(int value)
	{
		return new ExistsModel
		{
			Exists = false,
			ParentDepth = value
		};
	}

	internal static ExistsModel CreateString(string value, int count)
	{
		return new ExistsModel
		{
			Exists = true,
			Value = value,
			ParentDepth = count
		};
	}

	internal ExistsModel CreateExistsModel()
	{
		return new ExistsModel
		{
			Exists = Exists,
			Value = Value,
			ParentDepth = ParentDepth
		};
	}

	public bool Equals(ExistsModel existsModel)
	{
		if (existsModel != null && Exists == existsModel.Exists)
		{
			if (Exists)
			{
				return string.Equals(Value, existsModel.Value, StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	bool IEquatable<ExistsModel>.Equals(ExistsModel existsModel)
	{

		return this.Equals(existsModel);
	}

	public override bool Equals(object value)
	{
		return Equals(value as ExistsModel);
	}

	public override int GetHashCode()
	{
		if (!Exists)
		{
			return 0;
		}
		return Value?.GetHashCode() ?? 0;
	}
}
