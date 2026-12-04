using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CustomSerializationBinder : SerializationBinder, ITypeProvider
{
	internal static readonly CustomSerializationBinder _customSerializationBinder = new CustomSerializationBinder();

	private readonly BoosterX.Core.ConcurrentDictionaryEntry<BoosterX.Core.CoreRecord<string, string>, Type> _concurrentDictionaryEntry;

	public CustomSerializationBinder()
	{
		_concurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<BoosterX.Core.CoreRecord<string, string>, Type>(ResolveType);
	}

	private Type ResolveType(BoosterX.Core.CoreRecord<string, string> coreRecord)
	{
		string value = coreRecord._value;
		string t = coreRecord.T12;
		if (value != null)
		{
			Assembly assembly = Assembly.LoadWithPartialName(value);
			if (assembly == null)
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly2 in assemblies)
				{
					if (assembly2.FullName == value || assembly2.GetName().Name == value)
					{
						assembly = assembly2;
						break;
					}
				}
			}
			if (assembly == null)
			{
				throw new PathModel3("Could not load assembly '{0}'.".FormatText(CultureInfo.InvariantCulture, value));
			}
			Type type = assembly.GetType(t);
			if (type == null)
			{
				if (StringUtils.CalculateValue(t, '`') >= 0)
				{
					try
					{
						type = ResolveTypeString(t, assembly);
					}
					catch (Exception exception)
					{
						throw new PathModel3("Could not find type '{0}' in assembly '{1}'.".FormatTextString(CultureInfo.InvariantCulture, t, assembly.FullName), exception);
					}
				}
				if (type == null)
				{
					throw new PathModel3("Could not find type '{0}' in assembly '{1}'.".FormatTextString(CultureInfo.InvariantCulture, t, assembly.FullName));
				}
			}
			return type;
		}
		return Type.GetType(t);
	}

	private Type ResolveTypeString(string value, Assembly assembly)
	{
		Type result = null;
		int num = StringUtils.CalculateValue(value, '[');
		if (num >= 0)
		{
			string name = value.Substring(0, num);
			Type type = assembly.GetType(name);
			if (type != null)
			{
				List<Type> list = new List<Type>();
				int num2 = 0;
				int num3 = 0;
				int num4 = value.Length - 1;
				for (int i = num + 1; i < num4; i++)
				{
					switch (value[i])
					{
					case ']':
						num2--;
						if (num2 == 0)
						{
							BoosterX.Core.CoreRecord<string, string> coreRecord = ReflectionUtils.ResolveCoreRecord(value.Substring(num3, i - num3));
							list.Add(ResolveTypeCoreRecord(coreRecord));
						}
						break;
					case '[':
						if (num2 == 0)
						{
							num3 = i + 1;
						}
						num2++;
						break;
					}
				}
				result = type.MakeGenericType(list.ToArray());
			}
		}
		return result;
	}

	private Type ResolveTypeCoreRecord(BoosterX.Core.CoreRecord<string, string> coreRecord)
	{
		return _concurrentDictionaryEntry.Compute(coreRecord);
	}

	public override Type BindToType(string value, string text)
	{
		return ResolveTypeCoreRecord(new BoosterX.Core.CoreRecord<string, string>(value, text));
	}

	Type ITypeProvider.BindToType(string value, string text)
	{

		return this.BindToType(value, text);
	}

	public override void BindToName(Type type, out string text, out string text2)
	{
		text = type.Assembly.FullName;
		text2 = type.FullName;
	}

	void ITypeProvider.BindToName(Type type, out string text, out string text2)
	{

		this.BindToName(type, out text, out text2);
	}
}
