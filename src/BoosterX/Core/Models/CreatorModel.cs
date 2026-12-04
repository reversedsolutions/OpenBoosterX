using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CreatorModel
{
	private readonly IDictionary<string, TypeManager4> _dictionary;

	public BoosterX.Core.ParameterizedConstructor<object> Creator { get; }

	private CreatorModel(BoosterX.Core.ParameterizedConstructor<object> parameterizedConstructor)
	{
		_dictionary = new Dictionary<string, TypeManager4>();
		Creator = parameterizedConstructor;
	}

	public IDictionary<string, TypeManager4> GetDictionary()
	{
		return _dictionary;
	}

	public object Compute(object value, string text)
	{
		return GetDictionary()[text].Value(value);
	}

	public void RunAction(object value, string text, object obj2)
	{
		GetDictionary()[text].Value2(value, obj2);
	}

	public Type ResolveType(string value)
	{
		return GetDictionary()[value].GetType();
	}

	public static CreatorModel Create(Type type, string[] values)
	{
		return CreateType(type, null, values);
	}

	public static CreatorModel CreateType(Type type, MethodBase methodBase, string[] values)
	{
		MemberInfoHandler memberInfoHandler = JsonTypeReflector.GetMemberInfoHandler();
		BoosterX.Core.ParameterizedConstructor<object> parameterizedConstructor = null;
		if (methodBase != null)
		{
			parameterizedConstructor = memberInfoHandler.ResolveParameterizedConstructor(methodBase);
		}
		else if (ReflectionUtils.IsValidType(type, flag: false))
		{
			Func<object> factory = memberInfoHandler.Compute<object>(type);
			parameterizedConstructor = (object[] args6) => factory();
		}
		CreatorModel creatorModel = new CreatorModel(parameterizedConstructor);
		foreach (string text in values)
		{
			MemberInfo[] member = type.GetMember(text, BindingFlags.Instance | BindingFlags.Public);
			if (member.Length == 1)
			{
				MemberInfo memberInfo = member.Single();
				TypeManager4 typeManager = new TypeManager4();
				switch (memberInfo.ResolveMemberTypes())
				{
				case MemberTypes.Method:
				{
					MethodInfo methodInfo = (MethodInfo)memberInfo;
					if (!methodInfo.IsPublic)
					{
						break;
					}
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length == 0 && methodInfo.ReturnType != typeof(void))
					{
						BoosterX.Core.MethodInvoker<object, object> methodInvoker2 = memberInfoHandler.ResolveMethodInvoker<object>(methodInfo);
						typeManager.Value = (object value4) => methodInvoker2(value4);
					}
					else if (parameters.Length == 1 && methodInfo.ReturnType == typeof(void))
					{
						BoosterX.Core.MethodInvoker<object, object> methodInvoker = memberInfoHandler.ResolveMethodInvoker<object>(methodInfo);
						typeManager.Value2 = delegate(object value2, object target2P1)
						{
							methodInvoker(value2, target2P1);
						};
					}
					break;
				}
				case MemberTypes.Field:
				case MemberTypes.Property:
					if (ReflectionUtils.IsValidMemberInfo(memberInfo, flag: false))
					{
						typeManager.Value = memberInfoHandler.ComputeMemberInfo<object>(memberInfo);
					}
					if (ReflectionUtils.IsValidMemberInfo2(memberInfo, flag: false, flag2: false))
					{
						typeManager.Value2 = memberInfoHandler.Compute4<object>(memberInfo);
					}
					break;
				default:
					throw new ArgumentException("Unexpected member type '{0}' for member '{1}'.".FormatTextString(CultureInfo.InvariantCulture, memberInfo.ResolveMemberTypes(), memberInfo.Name));
				}
				typeManager.SetType(ReflectionUtils.ResolveTypeMemberInfo(memberInfo));
				creatorModel.GetDictionary()[text] = typeManager;
				continue;
			}
			throw new ArgumentException("Expected a single member with the name '{0}'.".FormatText(CultureInfo.InvariantCulture, text));
		}
		return creatorModel;
	}
}
