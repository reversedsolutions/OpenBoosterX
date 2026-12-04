using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace IGDB.Serialization;

public class IdentityConverter : JsonConverter3
{
	private static readonly string _name = typeof(IdentitiesOrValues<>).Name;

	private static readonly string _name2 = typeof(IdentityOrValue<>).Name;

	private static readonly ConcurrentDictionary<Type, ObjectActivator> _cache = new ConcurrentDictionary<Type, ObjectActivator>();

	private static readonly ConcurrentDictionary<Type, ObjectActivator> _cache2 = new ConcurrentDictionary<Type, ObjectActivator>();

	private static readonly ConcurrentDictionary<Type, ObjectActivator> _cache3 = new ConcurrentDictionary<Type, ObjectActivator>();

	private static readonly ConcurrentDictionary<Type, ObjectActivator> _cache4 = new ConcurrentDictionary<Type, ObjectActivator>();

	public override bool CanConvert(Type objectType)
	{
		if (!IsIdentityOrValue(objectType))
		{
			return IsIdentitiesOrValues(objectType);
		}
		return true;
	}

	public override object ReadJson(JsonTextReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		if (reader.GetJsonToken() == JsonToken.Null)
		{
			return existingValue;
		}
		Type type = objectType.GetGenericArguments()[0];
		if (IsIdentitiesOrValues(objectType))
		{
			if (reader.GetJsonToken() != JsonToken.StartArray)
			{
				throw new InvalidCastException("Cannot convert non-array JSON value to IdentitiesOrValues type");
			}
			List<object> list = new List<object>();
			while (reader.Validate() && reader.GetJsonToken() != JsonToken.EndArray)
			{
				if (reader.GetJsonToken() == JsonToken.StartObject)
				{
					list.Add(serializer.Compute3(reader, type));
				}
				else if (reader.GetJsonToken() == JsonToken.Integer)
				{
					list.Add(reader.Value);
				}
			}
			ObjectActivator valuesActivator = GetValuesActivator(objectType);
			ObjectActivator identitiesActivator = GetIdentitiesActivator(objectType);
			if (list.All((object value3) => value3.GetType().IsAssignableFrom(typeof(long))))
			{
				return identitiesActivator(list.Cast<long>().ToArray());
			}
			object[] array = list.Where((object value4) => !value4.GetType().IsAssignableFrom(typeof(long))).ToArray();
			object[] args = new object[1][] { array };
			return valuesActivator(args);
		}
		if (IsIdentityOrValue(objectType))
		{
			ObjectActivator identityActivator = GetIdentityActivator(objectType);
			ObjectActivator valueActivator = GetValueActivator(objectType);
			if (reader.GetJsonToken() == JsonToken.StartObject)
			{
				return valueActivator(serializer.Compute3(reader, type));
			}
			if (reader.GetJsonToken() == JsonToken.Integer)
			{
				return identityActivator((long)reader.Value);
			}
		}
		throw new InvalidCastException("Could not deserialize JSON into identity");
	}

	public override void WriteJson(TopModel writer, object value2, JsonSerializer serializer)
	{
		if (value2 != null)
		{
			if (IsIdentitiesOrValues(value2.GetType()))
			{
				serializer.ApplyTopModel3(writer, ((dynamic)value2).Ids ?? ((dynamic)value2).Values ?? null);
			}
			else if (IsIdentityOrValue(value2.GetType()))
			{
				serializer.ApplyTopModel3(writer, ((dynamic)value2).Id ?? ((dynamic)value2).Value ?? null);
			}
			else
			{
				serializer.ApplyTopModel3(writer, null);
			}
		}
	}

	public static bool IsIdentityOrValue(Type givenType)
	{
		return givenType.Name.Contains(_name2);
	}

	public static bool IsIdentitiesOrValues(Type givenType)
	{
		return givenType.Name.Contains(_name);
	}

	public static ObjectActivator GetIdentitiesActivator(Type objectType)
	{
		return _cache.GetOrAdd(objectType, ResolveObjectActivator);
	}

	public static ObjectActivator GetValuesActivator(Type objectType)
	{
		return _cache2.GetOrAdd(objectType, ResolveObjectActivatorType);
	}

	public static ObjectActivator GetIdentityActivator(Type objectType)
	{
		return _cache3.GetOrAdd(objectType, ResolveObjectActivator2);
	}

	public static ObjectActivator GetValueActivator(Type objectType)
	{
		return _cache4.GetOrAdd(objectType, ResolveObjectActivator3);
	}

	private static ObjectActivator ResolveObjectActivator(Type type)
	{
		return ObjectActivatorHelper.ResolveObjectActivator(type.GetConstructors().Skip(1).First());
	}

	private static ObjectActivator ResolveObjectActivatorType(Type type)
	{
		return ObjectActivatorHelper.ResolveObjectActivator(type.GetConstructors().Skip(2).First());
	}

	private static ObjectActivator ResolveObjectActivator2(Type type)
	{
		return ObjectActivatorHelper.ResolveObjectActivator(type.GetConstructors().Skip(1).First());
	}

	private static ObjectActivator ResolveObjectActivator3(Type type)
	{
		return ObjectActivatorHelper.ResolveObjectActivator(type.GetConstructors().Skip(2).First());
	}
}
