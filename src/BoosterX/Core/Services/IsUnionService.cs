using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class IsUnionService
{
	private static readonly object _syncRoot = new object();

	private static IsUnionService _isUnionService;

	private MethodInfo _methodInfo;

	private Type _targetType;

	private Assembly _assembly;

	private Func<object, object> _selector;

	private Func<object, object> _func2;

	private Func<object, object> _func3;

	public BoosterX.Core.MethodInvoker<object, object> MethodInvoker { get; private set; }

	public BoosterX.Core.MethodInvoker<object, object> MethodInvoker2 { get; private set; }

	public BoosterX.Core.MethodInvoker<object, object> MethodInvoker3 { get; private set; }

	public BoosterX.Core.MethodInvoker<object, object> MethodInvoker4 { get; private set; }

	public BoosterX.Core.MethodInvoker<object, object> MethodInvoker5 { get; private set; }

	public BoosterX.Core.MethodInvoker<object, object> MethodInvoker6 { get; private set; }

	private IsUnionService(Assembly assembly)
	{
		SetAssembly(assembly);
		Type type = assembly.GetType("Microsoft.FSharp.Reflection.FSharpType");
		MethodInfo methodBase = ResolveMethodInfo(type, "IsUnion", BindingFlags.Static | BindingFlags.Public);
		MethodInvoker = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(methodBase);
		MethodInfo methodBase2 = ResolveMethodInfo(type, "GetUnionCases", BindingFlags.Static | BindingFlags.Public);
		MethodInvoker2 = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(methodBase2);
		Type type2 = assembly.GetType("Microsoft.FSharp.Reflection.FSharpValue");
		MethodInvoker3 = ResolveMethodInvoker(type2, "PreComputeUnionTagReader");
		MethodInvoker4 = ResolveMethodInvoker(type2, "PreComputeUnionReader");
		MethodInvoker5 = ResolveMethodInvoker(type2, "PreComputeUnionConstructor");
		Type type3 = assembly.GetType("Microsoft.FSharp.Reflection.UnionCaseInfo");
		SetFunc2(JsonTypeReflector.GetMemberInfoHandler().Compute2<object>(type3.GetProperty("Name")));
		SetFunc3(JsonTypeReflector.GetMemberInfoHandler().Compute2<object>(type3.GetProperty("Tag")));
		SetFunc(JsonTypeReflector.GetMemberInfoHandler().Compute2<object>(type3.GetProperty("DeclaringType")));
		MethodInvoker6 = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(type3.GetMethod("GetFields"));
		Type type4 = assembly.GetType("Microsoft.FSharp.Collections.ListModule");
		_methodInfo = type4.GetMethod("OfSeq");
		_targetType = assembly.GetType("Microsoft.FSharp.Collections.FSharpMap`2");
	}

	public static IsUnionService GetInstance()
	{
		return _isUnionService;
	}

	public Assembly GetAssembly()
	{
		return _assembly;
	}

	private void SetAssembly(Assembly assembly)
	{
		_assembly = assembly;
	}

	public Func<object, object> GetFunc()
	{
		return _selector;
	}

	private void SetFunc(Func<object, object> selector)
	{
		_selector = selector;
	}

	public Func<object, object> GetFunc2()
	{
		return _func2;
	}

	private void SetFunc2(Func<object, object> selector)
	{
		_func2 = selector;
	}

	public Func<object, object> GetFunc3()
	{
		return _func3;
	}

	private void SetFunc3(Func<object, object> selector)
	{
		_func3 = selector;
	}

	public static void ApplyAssembly(Assembly assembly)
	{
		if (_isUnionService != null)
		{
			return;
		}
		lock (_syncRoot)
		{
			if (_isUnionService == null)
			{
				_isUnionService = new IsUnionService(assembly);
			}
		}
	}

	private static MethodInfo ResolveMethodInfo(Type type, string text, BindingFlags bindingFlags)
	{
		MethodInfo method = type.GetMethod(text, bindingFlags);
		if (method == null && (bindingFlags & BindingFlags.NonPublic) != BindingFlags.NonPublic)
		{
			method = type.GetMethod(text, bindingFlags | BindingFlags.NonPublic);
		}
		return method;
	}

	private static BoosterX.Core.MethodInvoker<object, object> ResolveMethodInvoker(Type type, string text)
	{
		MethodInfo methodInfo = ResolveMethodInfo(type, text, BindingFlags.Static | BindingFlags.Public);
		MethodInfo method = methodInfo.ReturnType.GetMethod("Invoke", BindingFlags.Instance | BindingFlags.Public);
		BoosterX.Core.MethodInvoker<object, object> methodInvoker = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(methodInfo);
		BoosterX.Core.MethodInvoker<object, object> methodInvoker2 = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(method);
		return (object value5, object[] args5P1) => new CoreItem18(methodInvoker(value5, args5P1), methodInvoker2);
	}

	public BoosterX.Core.ParameterizedConstructor<object> ResolveParameterizedConstructor(Type type)
	{
		MethodInfo methodBase = _methodInfo.MakeGenericMethod(type);
		return JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(methodBase);
	}

	public BoosterX.Core.ParameterizedConstructor<object> ResolveParameterizedConstructorType(Type type, Type type2)
	{
		return (BoosterX.Core.ParameterizedConstructor<object>)typeof(IsUnionService).GetMethod("GetParameterizedConstructor", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).MakeGenericMethod(type, type2).Invoke(this, null);
	}

	public BoosterX.Core.ParameterizedConstructor<object> GetParameterizedConstructor<TKey, TValue>()
	{
		ConstructorInfo constructor = _targetType.MakeGenericType(typeof(TKey), typeof(TValue)).GetConstructor(new Type[1] { typeof(IEnumerable<Tuple<TKey, TValue>>) });
		BoosterX.Core.ParameterizedConstructor<object> parameterizedConstructor = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(constructor);
		return delegate(object[] args7)
		{
			IEnumerable<Tuple<TKey, TValue>> enumerable = ((IEnumerable<KeyValuePair<TKey, TValue>>)args7[0]).Select((KeyValuePair<TKey, TValue> keyValuePair3) => new Tuple<TKey, TValue>(keyValuePair3.Key, keyValuePair3.Value));
			return parameterizedConstructor(enumerable);
		};
	}
}
