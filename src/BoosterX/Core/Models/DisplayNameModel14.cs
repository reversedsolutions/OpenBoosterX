using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal class DisplayNameModel14 : IEquatable<DisplayNameModel14>, IDisplayNameModel
{
	private ValueRecord5 _valueRecord5;

	private string _displayName;

	private AbsolutePath _installLocation;

	private IReadOnlyList<string> _items;

	[CompilerGenerated]
	protected virtual Type TargetType => typeof(DisplayNameModel14);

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

	public AbsolutePath InstallLocation
	{
		[CompilerGenerated]
		get
		{
			return _installLocation;
		}
		[CompilerGenerated]
		set
		{
			_installLocation = value;
		}
	}

	public DisplayNameModel14(ValueRecord5 valueRecord5, string text, AbsolutePath absolutePath, IReadOnlyList<string> items)
	{
		_valueRecord5 = valueRecord5;
		_displayName = text;
		_installLocation = absolutePath;
		_items = items;
	}

	[CompilerGenerated]
	protected DisplayNameModel14(DisplayNameModel14 displayNameModel14)
	{
		_valueRecord5 = displayNameModel14._valueRecord5;
		_displayName = displayNameModel14._displayName;
		_installLocation = displayNameModel14._installLocation;
		_items = displayNameModel14._items;
	}

	public ValueRecord5 GetValueRecord5()
	{
		return _valueRecord5;
	}

	public void SetValueRecord5(ValueRecord5 valueRecord5)
	{
		_valueRecord5 = valueRecord5;
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("EGSGame");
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
		builder.Append("CatalogItemId = ");
		builder.Append(GetValueRecord5().ToString());
		builder.Append(", DisplayName = ");
		builder.Append((object)DisplayName);
		builder.Append(", InstallLocation = ");
		builder.Append(InstallLocation.ToString());
		builder.Append(", ManifestHash = ");
		builder.Append(GetReadOnlyList());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(DisplayNameModel14 displayNameModel14, DisplayNameModel14 displayNameModel142)
	{
		return !(displayNameModel14 == displayNameModel142);
	}

	[CompilerGenerated]
	public static bool operator ==(DisplayNameModel14 displayNameModel14, DisplayNameModel14 displayNameModel142)
	{
		if ((object)displayNameModel14 != displayNameModel142)
		{
			return displayNameModel14?.Equals(displayNameModel142) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(TargetType) * -1521134295 + EqualityComparer<ValueRecord5>.Default.GetHashCode(_valueRecord5)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_displayName)) * -1521134295 + EqualityComparer<AbsolutePath>.Default.GetHashCode(_installLocation)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_items);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as DisplayNameModel14);
	}

	[CompilerGenerated]
	public virtual bool Equals(DisplayNameModel14 displayNameModel14)
	{
		if ((object)this != displayNameModel14)
		{
			if ((object)displayNameModel14 != null && TargetType == displayNameModel14.TargetType && EqualityComparer<ValueRecord5>.Default.Equals(_valueRecord5, displayNameModel14._valueRecord5) && EqualityComparer<string>.Default.Equals(_displayName, displayNameModel14._displayName) && EqualityComparer<AbsolutePath>.Default.Equals(_installLocation, displayNameModel14._installLocation))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(_items, displayNameModel14._items);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<DisplayNameModel14>.Equals(DisplayNameModel14 displayNameModel14)
	{

		return this.Equals(displayNameModel14);
	}

	public virtual DisplayNameModel14 CreateDisplayNameModel14()
	{
		return new DisplayNameModel14(this);
	}

	public void TryResolve(out ValueRecord5 valueRecord5, out string text, out AbsolutePath absolutePath, out IReadOnlyList<string> items)
	{
		valueRecord5 = GetValueRecord5();
		text = DisplayName;
		absolutePath = InstallLocation;
		items = GetReadOnlyList();
	}
}
