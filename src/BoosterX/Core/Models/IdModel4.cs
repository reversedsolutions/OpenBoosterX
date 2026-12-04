using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal class IdModel4 : IEquatable<IdModel4>, IDisplayNameModel
{
	private ValueRecord _valueRecord;

	private AbsolutePath _absolutePath;

	public ValueRecord Id
	{
		[CompilerGenerated]
		get
		{
			return _valueRecord;
		}
		[CompilerGenerated]
		set
		{
			_valueRecord = value;
		}
	}

	public IdModel4(ValueRecord valueRecord, AbsolutePath absolutePath)
	{
		_valueRecord = valueRecord;
		_absolutePath = absolutePath;
	}

	[CompilerGenerated]
	protected IdModel4(IdModel4 idModel4)
	{
		_valueRecord = idModel4._valueRecord;
		_absolutePath = idModel4._absolutePath;
	}

	protected new virtual Type GetType()
	{
		return typeof(IdModel4);
	}

	public AbsolutePath GetAbsolutePath()
	{
		return _absolutePath;
	}

	public void SetAbsolutePath(AbsolutePath absolutePath)
	{
		_absolutePath = absolutePath;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("OriginGame");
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
		builder.Append(", InstallPath = ");
		builder.Append(GetAbsolutePath().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(IdModel4 idModel4, IdModel4 idModel42)
	{
		return !(idModel4 == idModel42);
	}

	[CompilerGenerated]
	public static bool operator ==(IdModel4 idModel4, IdModel4 idModel42)
	{
		if ((object)idModel4 != idModel42)
		{
			return idModel4?.Equals(idModel42) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Type>.Default.GetHashCode(GetType()) * -1521134295 + EqualityComparer<ValueRecord>.Default.GetHashCode(_valueRecord)) * -1521134295 + EqualityComparer<AbsolutePath>.Default.GetHashCode(_absolutePath);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as IdModel4);
	}

	[CompilerGenerated]
	public virtual bool Equals(IdModel4 idModel4)
	{
		if ((object)this != idModel4)
		{
			if ((object)idModel4 != null && GetType() == idModel4.GetType() && EqualityComparer<ValueRecord>.Default.Equals(_valueRecord, idModel4._valueRecord))
			{
				return EqualityComparer<AbsolutePath>.Default.Equals(_absolutePath, idModel4._absolutePath);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<IdModel4>.Equals(IdModel4 idModel4)
	{

		return this.Equals(idModel4);
	}

	public virtual IdModel4 CreateIdModel4()
	{
		return new IdModel4(this);
	}

	public void TryResolve(out ValueRecord valueRecord, out AbsolutePath absolutePath)
	{
		valueRecord = Id;
		absolutePath = GetAbsolutePath();
	}
}
