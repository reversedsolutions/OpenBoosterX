using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class TypeHelper
{
	internal sealed class SubEntry
	{
		private string _text;

		private string _text2;

		private string _text3;

		public SubEntry(string value, string text, string text2)
		{
			SetText(value);
			SetTextString(text);
			SetText2(text2);
		}

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}
	}

	private static readonly IList<SubEntry> _list = new List<SubEntry>
	{
		new SubEntry("System.Collections.Immutable.IImmutableList`1", "System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableList"),
		new SubEntry("System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableList"),
		new SubEntry("System.Collections.Immutable.IImmutableQueue`1", "System.Collections.Immutable.ImmutableQueue`1", "System.Collections.Immutable.ImmutableQueue"),
		new SubEntry("System.Collections.Immutable.ImmutableQueue`1", "System.Collections.Immutable.ImmutableQueue`1", "System.Collections.Immutable.ImmutableQueue"),
		new SubEntry("System.Collections.Immutable.IImmutableStack`1", "System.Collections.Immutable.ImmutableStack`1", "System.Collections.Immutable.ImmutableStack"),
		new SubEntry("System.Collections.Immutable.ImmutableStack`1", "System.Collections.Immutable.ImmutableStack`1", "System.Collections.Immutable.ImmutableStack"),
		new SubEntry("System.Collections.Immutable.IImmutableSet`1", "System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableHashSet"),
		new SubEntry("System.Collections.Immutable.ImmutableSortedSet`1", "System.Collections.Immutable.ImmutableSortedSet`1", "System.Collections.Immutable.ImmutableSortedSet"),
		new SubEntry("System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableHashSet"),
		new SubEntry("System.Collections.Immutable.ImmutableArray`1", "System.Collections.Immutable.ImmutableArray`1", "System.Collections.Immutable.ImmutableArray")
	};

	private static readonly IList<SubEntry> _list2 = new List<SubEntry>
	{
		new SubEntry("System.Collections.Immutable.IImmutableDictionary`2", "System.Collections.Immutable.ImmutableDictionary`2", "System.Collections.Immutable.ImmutableDictionary"),
		new SubEntry("System.Collections.Immutable.ImmutableSortedDictionary`2", "System.Collections.Immutable.ImmutableSortedDictionary`2", "System.Collections.Immutable.ImmutableSortedDictionary"),
		new SubEntry("System.Collections.Immutable.ImmutableDictionary`2", "System.Collections.Immutable.ImmutableDictionary`2", "System.Collections.Immutable.ImmutableDictionary")
	};

	internal static bool TryGetValue(Type type, Type type2, out Type type3, out BoosterX.Core.ParameterizedConstructor<object> parameterizedConstructor)
	{
		if (type.IsValidType3())
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			string text = genericTypeDefinition.FullName;
			SubEntry subEntry9 = _list.FirstOrDefault((SubEntry subEntry8) => subEntry8.GetText() == text);
			if (subEntry9 != null)
			{
				Type type4 = genericTypeDefinition.ResolveAssembly().GetType(subEntry9.GetText2());
				Type type5 = genericTypeDefinition.ResolveAssembly().GetType(subEntry9.GetText3());
				if (type4 != null && type5 != null)
				{
					MethodInfo methodInfo4 = type5.GetMethods().FirstOrDefault((MethodInfo methodInfo3) => methodInfo3.Name == "CreateRange" && methodInfo3.GetParameters().Length == 1);
					if (methodInfo4 != null)
					{
						type3 = type4.MakeGenericType(type2);
						MethodInfo methodBase = methodInfo4.MakeGenericMethod(type2);
						parameterizedConstructor = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(methodBase);
						return true;
					}
				}
			}
		}
		type3 = null;
		parameterizedConstructor = null;
		return false;
	}

	internal static bool TryGetValueType(Type type, Type type2, Type type3, out Type type4, out BoosterX.Core.ParameterizedConstructor<object> parameterizedConstructor)
	{
		if (type.IsValidType3())
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			string text = genericTypeDefinition.FullName;
			SubEntry subEntry7 = _list2.FirstOrDefault((SubEntry subEntry6) => subEntry6.GetText() == text);
			if (subEntry7 != null)
			{
				Type type5 = genericTypeDefinition.ResolveAssembly().GetType(subEntry7.GetText2());
				Type type6 = genericTypeDefinition.ResolveAssembly().GetType(subEntry7.GetText3());
				if (type5 != null && type6 != null)
				{
					MethodInfo methodInfo5 = type6.GetMethods().FirstOrDefault(delegate(MethodInfo methodInfo4)
					{
						ParameterInfo[] parameters = methodInfo4.GetParameters();
						return methodInfo4.Name == "CreateRange" && parameters.Length == 1 && parameters[0].ParameterType.IsValidType3() && parameters[0].ParameterType.GetGenericTypeDefinition() == typeof(IEnumerable<>);
					});
					if (methodInfo5 != null)
					{
						type4 = type5.MakeGenericType(type2, type3);
						MethodInfo methodBase = methodInfo5.MakeGenericMethod(type2, type3);
						parameterizedConstructor = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(methodBase);
						return true;
					}
				}
			}
		}
		type4 = null;
		parameterizedConstructor = null;
		return false;
	}
}
