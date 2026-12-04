using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace BoosterX.Core;

internal class BinModel : IEquatable<BinModel>
{
	private string _bin;

	private string _name;

	private string _type;

	[JsonPropertyName("bin")]
	public string Bin
	{
		[CompilerGenerated]
		get
		{
			return _bin;
		}
		[CompilerGenerated]
		set
		{
			_bin = value;
		}
	}

	[JsonPropertyName("name")]
	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _name;
		}
		[CompilerGenerated]
		set
		{
			_name = value;
		}
	}

	[JsonPropertyName("type")]
	public string Type
	{
		[CompilerGenerated]
		get
		{
			return _type;
		}
		[CompilerGenerated]
		set
		{
			_type = value;
		}
	}

	public BinModel(string Bin, string Name, string Type)
	{
		_bin = Bin;
		_name = Name;
		_type = Type;
	}

	[CompilerGenerated]
	protected BinModel(BinModel binModel)
	{
		_bin = binModel._bin;
		_name = binModel._name;
		_type = binModel._type;
	}

	protected new virtual Type GetType()
	{
		return typeof(BinModel);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("WineVersion");
		stringBuilder.Append(" { ");
		if (BuildText(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	protected virtual bool BuildText(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Bin = ");
		builder.Append((object)Bin);
		builder.Append(", Name = ");
		builder.Append((object)Name);
		builder.Append(", Type = ");
		builder.Append((object)Type);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BinModel binModel, BinModel binModel2)
	{
		return !(binModel == binModel2);
	}

	[CompilerGenerated]
	public static bool operator ==(BinModel binModel, BinModel binModel2)
	{
		if ((object)binModel != binModel2)
		{
			return binModel?.Equals(binModel2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<System.Type>.Default.GetHashCode(GetType()) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_bin)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_name)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_type);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as BinModel);
	}

	[CompilerGenerated]
	public virtual bool Equals(BinModel binModel)
	{
		if ((object)this != binModel)
		{
			if ((object)binModel != null && GetType() == binModel.GetType() && EqualityComparer<string>.Default.Equals(_bin, binModel._bin) && EqualityComparer<string>.Default.Equals(_name, binModel._name))
			{
				return EqualityComparer<string>.Default.Equals(_type, binModel._type);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<BinModel>.Equals(BinModel binModel)
	{

		return this.Equals(binModel);
	}

	public virtual BinModel CreateBinModel()
	{
		return new BinModel(this);
	}

	public void TryResolve(out string value, out string text, out string text2)
	{
		value = Bin;
		text = Name;
		text2 = Type;
	}
}
