using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class DynamicMetaObjectProviderExtensions
{
	internal static class SubEntry
	{
		private static object _state;

		private static object _state2;

		private static BoosterX.Core.MethodInvoker<object, object> _methodInvoker;

		private static BoosterX.Core.MethodInvoker<object, object> _methodInvoker2;

		private static bool _isEnabled;

		private static void RunAction()
		{
			if (!_isEnabled)
			{
				if (Type.GetType("Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: false) == null)
				{
					throw new InvalidOperationException("Could not resolve type '{0}'. You may need to add a reference to Microsoft.CSharp.dll to work with dynamic types.".FormatText(CultureInfo.InvariantCulture, "Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"));
				}
				_state = Compute(new int[1]);
				_state2 = Compute(new int[2] { 0, 3 });
				RunAction2();
				_isEnabled = true;
			}
		}

		private static object Compute(int[] int32Array)
		{
			Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: true);
			Type type2 = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfoFlags, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: true);
			Array array = Array.CreateInstance(type, int32Array.Length);
			for (int i = 0; i < int32Array.Length; i++)
			{
				object value = type.GetMethod("Create", new Type[2]
				{
					type2,
					typeof(string)
				}).Invoke(null, new object[2] { 0, null });
				array.SetValue(value, i);
			}
			return array;
		}

		private static void RunAction2()
		{
			Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: true);
			Type type2 = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpBinderFlags, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: true);
			Type type3 = Type.GetType("Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: true);
			Type type4 = typeof(IEnumerable<>).MakeGenericType(type);
			MethodInfo method = type3.GetMethod("GetMember", new Type[4]
			{
				type2,
				typeof(string),
				typeof(Type),
				type4
			});
			_methodInvoker = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(method);
			MethodInfo method2 = type3.GetMethod("SetMember", new Type[4]
			{
				type2,
				typeof(string),
				typeof(Type),
				type4
			});
			_methodInvoker2 = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(method2);
		}

		public static CallSiteBinder ResolveCallSiteBinder(string value, Type type)
		{
			RunAction();
			return (CallSiteBinder)_methodInvoker(null, 0, value, type, _state);
		}

		public static CallSiteBinder ResolveCallSiteBinderString(string value, Type type)
		{
			RunAction();
			return (CallSiteBinder)_methodInvoker2(null, 0, value, type, _state2);
		}
	}

	public static IEnumerable<string> ResolveString(this IDynamicMetaObjectProvider dynamicMetaObjectProvider)
	{
		return dynamicMetaObjectProvider.GetMetaObject(Expression.Constant(dynamicMetaObjectProvider)).GetDynamicMemberNames();
	}
}
