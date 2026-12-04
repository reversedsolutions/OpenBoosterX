using System;
using System.Runtime.Serialization;

namespace BoosterX.Core;

internal sealed class SerializationBinderEntry : ITypeProvider
{
	public readonly SerializationBinder SerializationBinder;

	public SerializationBinderEntry(SerializationBinder serializationBinder)
	{
		SerializationBinder = serializationBinder;
	}

	public Type BindToType(string value, string text)
	{
		return SerializationBinder.BindToType(value, text);
	}

	Type ITypeProvider.BindToType(string value, string text)
	{

		return this.BindToType(value, text);
	}

	public void BindToName(Type type, out string text, out string text2)
	{
		SerializationBinder.BindToName(type, out text, out text2);
	}

	void ITypeProvider.BindToName(Type type, out string text, out string text2)
	{

		this.BindToName(type, out text, out text2);
	}
}
