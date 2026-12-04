using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace BoosterX.Core;

internal class KeyModel2 : IEquatable<KeyModel2>
{
	private string _key;

	private string __value;

	[JsonPropertyName("key")]
	public string Key
	{
		[CompilerGenerated]
		get
		{
			return _key;
		}
		[CompilerGenerated]
		set
		{
			_key = value;
		}
	}

	[JsonPropertyName("value")]
	public string Value
	{
		[CompilerGenerated]
		get
		{
			return __value;
		}
		[CompilerGenerated]
		set
		{
			__value = value;
		}
	}

	public KeyModel2(string Key, string Value)
	{
		_key = Key;
		__value = Value;
	}

	[CompilerGenerated]
	protected KeyModel2(KeyModel2 keyModel2)
	{
		_key = keyModel2._key;
		__value = keyModel2.__value;
	}

	protected new virtual Type GetType()
	{
		return typeof(KeyModel2);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("EnvironmentOption");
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
		builder.Append("Key = ");
		builder.Append((object)Key);
		builder.Append(", Value = ");
		builder.Append((object)Value);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(KeyModel2 keyModel2, KeyModel2 keyModel22)
	{
		return !(keyModel2 == keyModel22);
	}

	[CompilerGenerated]
	public static bool operator ==(KeyModel2 keyModel2, KeyModel2 keyModel22)
	{
		if ((object)keyModel2 != keyModel22)
		{
			return keyModel2?.Equals(keyModel22) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Type>.Default.GetHashCode(GetType()) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_key)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(__value);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as KeyModel2);
	}

	[CompilerGenerated]
	public virtual bool Equals(KeyModel2 keyModel2)
	{
		if ((object)this != keyModel2)
		{
			if ((object)keyModel2 != null && GetType() == keyModel2.GetType() && EqualityComparer<string>.Default.Equals(_key, keyModel2._key))
			{
				return EqualityComparer<string>.Default.Equals(__value, keyModel2.__value);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<KeyModel2>.Equals(KeyModel2 keyModel2)
	{

		return this.Equals(keyModel2);
	}

	public virtual KeyModel2 CreateKeyModel2()
	{
		return new KeyModel2(this);
	}

	public void TryResolve(out string value, out string text)
	{
		value = Key;
		text = Value;
	}
}
