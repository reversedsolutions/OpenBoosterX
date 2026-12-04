using System;
using System.Collections.Generic;
using System.IO;
using BoosterX.Core;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal readonly struct AbsolutePath : IEquatable<AbsolutePath>
{
	private readonly string _text;

	private readonly ICoreItem34Provider _coreItem34Provider;

	public AbsolutePath(string value, ICoreItem34Provider coreItem34Provider)
	{
		_text = value;
		_coreItem34Provider = coreItem34Provider;
	}

	public string GetText()
	{
		return _text;
	}

	public ICoreItem34Provider GetCoreItem34Provider()
	{
		return _coreItem34Provider;
	}

	public AbsolutePath CreateAbsolutePath(ValueRecord4 valueRecord4)
	{
		return new AbsolutePath(Path.Combine(GetText(), valueRecord4.Value), GetCoreItem34Provider());
	}

	public AbsolutePath CreateAbsolutePathString(string value)
	{
		return new AbsolutePath(Path.Combine(GetText(), value), GetCoreItem34Provider());
	}

	public IEnumerable<AbsolutePath> ResolveAbsolutePath(string value, bool flag)
	{
		return GetCoreItem34Provider().CreateAbsolutePath2(this, value, flag);
	}

	public IEnumerable<AbsolutePath> ResolveAbsolutePathString(string value, bool flag)
	{
		return GetCoreItem34Provider().CreateAbsolutePath3(this, value, flag);
	}

	public bool Validate()
	{
		return GetCoreItem34Provider().IsValidAbsolutePath(this);
	}

	public bool Validate2()
	{
		return GetCoreItem34Provider().IsValidAbsolutePath2(this);
	}

	public AbsolutePath CreateAbsolutePath2()
	{
		string directoryName = Path.GetDirectoryName(GetText());
		if (directoryName != null)
		{
			return new AbsolutePath(directoryName, GetCoreItem34Provider());
		}
		return this;
	}

	public string GetText2()
	{
		return Path.GetDirectoryName(GetText());
	}

	public Stream GetStream()
	{
		return GetCoreItem34Provider().ResolveStream(this);
	}

	public string GetText3()
	{
		return GetText();
	}

	public override string ToString()
	{
		return GetText();
	}

	public bool Equals(AbsolutePath absolutePath)
	{
		return string.Equals(GetText(), absolutePath.GetText(), StringComparison.OrdinalIgnoreCase);
	}

	bool IEquatable<AbsolutePath>.Equals(AbsolutePath absolutePath)
	{

		return this.Equals(absolutePath);
	}

	public override bool Equals(object value)
	{
		if (value is AbsolutePath absolutePath)
		{
			return Equals(absolutePath);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return StringComparer.OrdinalIgnoreCase.GetHashCode(GetText() ?? string.Empty);
	}

	public static bool operator ==(AbsolutePath absolutePath, AbsolutePath absolutePath2)
	{
		return absolutePath.Equals(absolutePath2);
	}

	public static bool operator !=(AbsolutePath absolutePath, AbsolutePath absolutePath2)
	{
		return !absolutePath.Equals(absolutePath2);
	}
}
