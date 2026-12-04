using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal class DisplayNameModel4 : IEquatable<DisplayNameModel4>, IDisplayNameModel
{
	private ValueRecord3 _id;

	private string _displayName;

	private AbsolutePath _absolutePath;

	[CompilerGenerated]
	protected virtual Type TargetType => typeof(DisplayNameModel4);

	public ValueRecord3 Id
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

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return _displayName;
		}
		[CompilerGenerated]
		set
		{
			_displayName = value;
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

	public DisplayNameModel4(ValueRecord3 valueRecord3, string text, AbsolutePath absolutePath)
	{
		_id = valueRecord3;
		_displayName = text;
		_absolutePath = absolutePath;
	}

	[CompilerGenerated]
	protected DisplayNameModel4(DisplayNameModel4 displayNameModel4)
	{
		_id = displayNameModel4._id;
		_displayName = displayNameModel4._displayName;
		_absolutePath = displayNameModel4._absolutePath;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("XboxGame");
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
		builder.Append(", DisplayName = ");
		builder.Append((object)DisplayName);
		builder.Append(", Path = ");
		builder.Append(Path.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(DisplayNameModel4 displayNameModel4, DisplayNameModel4 displayNameModel42)
	{
		return !(displayNameModel4 == displayNameModel42);
	}

	[CompilerGenerated]
	public static bool operator ==(DisplayNameModel4 displayNameModel4, DisplayNameModel4 displayNameModel42)
	{
		if ((object)displayNameModel4 != displayNameModel42)
		{
			return displayNameModel4?.Equals(displayNameModel42) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(TargetType) * -1521134295 + EqualityComparer<ValueRecord3>.Default.GetHashCode(_id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_displayName)) * -1521134295 + EqualityComparer<AbsolutePath>.Default.GetHashCode(_absolutePath);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as DisplayNameModel4);
	}

	[CompilerGenerated]
	public virtual bool Equals(DisplayNameModel4 displayNameModel4)
	{
		if ((object)this != displayNameModel4)
		{
			if ((object)displayNameModel4 != null && TargetType == displayNameModel4.TargetType && EqualityComparer<ValueRecord3>.Default.Equals(_id, displayNameModel4._id) && EqualityComparer<string>.Default.Equals(_displayName, displayNameModel4._displayName))
			{
				return EqualityComparer<AbsolutePath>.Default.Equals(_absolutePath, displayNameModel4._absolutePath);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<DisplayNameModel4>.Equals(DisplayNameModel4 displayNameModel4)
	{

		return this.Equals(displayNameModel4);
	}

	public virtual DisplayNameModel4 CreateDisplayNameModel4()
	{
		return new DisplayNameModel4(this);
	}

	public void TryResolve(out ValueRecord3 valueRecord3, out string text, out AbsolutePath absolutePath)
	{
		valueRecord3 = Id;
		text = DisplayName;
		absolutePath = Path;
	}
}
