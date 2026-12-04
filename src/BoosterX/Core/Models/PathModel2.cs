using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal class PathModel2 : IEquatable<PathModel2>, IDisplayNameModel
{
	private ValueRecord6 _id;

	private string _name;

	private AbsolutePath _absolutePath;

	private ulong _uInt64;

	private ValueRecord6? _nullable;

	[CompilerGenerated]
	protected virtual Type TargetType => typeof(PathModel2);

	public ValueRecord6 Id
	{
		[CompilerGenerated]
		get
		{
			return _id;
		}
		[CompilerGenerated]
		set
		{
			_id = value;
		}
	}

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

	public AbsolutePath Path
	{
		[CompilerGenerated]
		get
		{
			return _absolutePath;
		}
		[CompilerGenerated]
		set
		{
			_absolutePath = value;
		}
	}

	public PathModel2(ValueRecord6 valueRecord6, string text, AbsolutePath absolutePath, ulong count3, ValueRecord6? valueRecord62 = null)
	{
		_id = valueRecord6;
		_name = text;
		_absolutePath = absolutePath;
		_uInt64 = count3;
		_nullable = valueRecord62;
	}

	[CompilerGenerated]
	protected PathModel2(PathModel2 pathModel2)
	{
		_id = pathModel2._id;
		_name = pathModel2._name;
		_absolutePath = pathModel2._absolutePath;
		_uInt64 = pathModel2._uInt64;
		_nullable = pathModel2._nullable;
	}

	public ulong GetUInt64()
	{
		return _uInt64;
	}

	public void SetNumber(ulong value)
	{
		_uInt64 = value;
	}

	public ValueRecord6? GetNullable()
	{
		return _nullable;
	}

	public void SetValueRecord6(ValueRecord6? valueRecord6)
	{
		_nullable = valueRecord6;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("GOGGame");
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
		builder.Append("Id = ");
		builder.Append(Id.ToString());
		builder.Append(", Name = ");
		builder.Append((object)Name);
		builder.Append(", Path = ");
		builder.Append(Path.ToString());
		builder.Append(", BuildId = ");
		builder.Append(GetUInt64().ToString());
		builder.Append(", ParentGameId = ");
		builder.Append(GetNullable().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PathModel2 pathModel2, PathModel2 pathModel22)
	{
		return !(pathModel2 == pathModel22);
	}

	[CompilerGenerated]
	public static bool operator ==(PathModel2 pathModel2, PathModel2 pathModel22)
	{
		if ((object)pathModel2 != pathModel22)
		{
			return pathModel2?.Equals(pathModel22) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Type>.Default.GetHashCode(TargetType) * -1521134295 + EqualityComparer<ValueRecord6>.Default.GetHashCode(_id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_name)) * -1521134295 + EqualityComparer<AbsolutePath>.Default.GetHashCode(_absolutePath)) * -1521134295 + EqualityComparer<ulong>.Default.GetHashCode(_uInt64)) * -1521134295 + EqualityComparer<ValueRecord6?>.Default.GetHashCode(_nullable);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as PathModel2);
	}

	[CompilerGenerated]
	public virtual bool Equals(PathModel2 pathModel2)
	{
		if ((object)this != pathModel2)
		{
			if ((object)pathModel2 != null && TargetType == pathModel2.TargetType && EqualityComparer<ValueRecord6>.Default.Equals(_id, pathModel2._id) && EqualityComparer<string>.Default.Equals(_name, pathModel2._name) && EqualityComparer<AbsolutePath>.Default.Equals(_absolutePath, pathModel2._absolutePath) && EqualityComparer<ulong>.Default.Equals(_uInt64, pathModel2._uInt64))
			{
				return EqualityComparer<ValueRecord6?>.Default.Equals(_nullable, pathModel2._nullable);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<PathModel2>.Equals(PathModel2 pathModel2)
	{

		return this.Equals(pathModel2);
	}

	public virtual PathModel2 CreatePathModel2()
	{
		return new PathModel2(this);
	}

	public void TryResolve(out ValueRecord6 valueRecord6, out string text, out AbsolutePath absolutePath, out ulong count3, out ValueRecord6? valueRecord62)
	{
		valueRecord6 = Id;
		text = Name;
		absolutePath = Path;
		count3 = GetUInt64();
		valueRecord62 = GetNullable();
	}
}
