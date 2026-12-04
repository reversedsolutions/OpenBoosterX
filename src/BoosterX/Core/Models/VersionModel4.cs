using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BoosterX.Core;

internal class VersionModel4 : IEquatable<VersionModel4>
{
	private int _version;

	public int Version
	{
		[CompilerGenerated]
		get
		{
			return _version;
		}
		[CompilerGenerated]
		set
		{
			_version = value;
		}
	}

	public VersionModel4(int Version)
	{
		_version = Version;
	}

	[CompilerGenerated]
	protected VersionModel4(VersionModel4 versionModel4)
	{
		_version = versionModel4._version;
	}

	protected new virtual Type GetType()
	{
		return typeof(VersionModel4);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("Schema");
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
		builder.Append("Version = ");
		builder.Append(Version.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(VersionModel4 versionModel4, VersionModel4 versionModel42)
	{
		return !(versionModel4 == versionModel42);
	}

	[CompilerGenerated]
	public static bool operator ==(VersionModel4 versionModel4, VersionModel4 versionModel42)
	{
		if ((object)versionModel4 != versionModel42)
		{
			return versionModel4?.Equals(versionModel42) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Type>.Default.GetHashCode(GetType()) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(_version);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as VersionModel4);
	}

	[CompilerGenerated]
	public virtual bool Equals(VersionModel4 versionModel4)
	{
		if ((object)this != versionModel4)
		{
			if ((object)versionModel4 != null && GetType() == versionModel4.GetType())
			{
				return EqualityComparer<int>.Default.Equals(_version, versionModel4._version);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<VersionModel4>.Equals(VersionModel4 versionModel4)
	{

		return this.Equals(versionModel4);
	}

	public virtual VersionModel4 CreateVersionModel4()
	{
		return new VersionModel4(this);
	}

	public void TryResolve(out int value)
	{
		value = Version;
	}
}
