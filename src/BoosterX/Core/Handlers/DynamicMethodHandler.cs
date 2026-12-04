using System;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class DynamicMethodHandler : MemberInfoHandler
{
	private static readonly DynamicMethodHandler _dynamicMethodHandler = new DynamicMethodHandler();

	internal static DynamicMethodHandler GetInstance()
	{
		return _dynamicMethodHandler;
	}

	private static DynamicMethod ResolveDynamicMethod(string value, Type type, Type[] typeArray, Type type2)
	{
		if (type2.IsValidType2())
		{
			return new DynamicMethod(value, type, typeArray, type2.Module, skipVisibility: true);
		}
		return new DynamicMethod(value, type, typeArray, type2, skipVisibility: true);
	}

	public override BoosterX.Core.ParameterizedConstructor<object> ResolveParameterizedConstructor(MethodBase methodBase)
	{
		DynamicMethod dynamicMethod = ResolveDynamicMethod(methodBase.ToString(), typeof(object), new Type[1] { typeof(object[]) }, methodBase.DeclaringType);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		ApplyMethodBase(methodBase, iLGenerator, 0);
		return (BoosterX.Core.ParameterizedConstructor<object>)dynamicMethod.CreateDelegate(typeof(BoosterX.Core.ParameterizedConstructor<object>));
	}

	public override BoosterX.Core.MethodInvoker<T, object> ResolveMethodInvoker<T>(MethodBase methodBase)
	{
		DynamicMethod dynamicMethod = ResolveDynamicMethod(methodBase.ToString(), typeof(object), new Type[2]
		{
			typeof(object),
			typeof(object[])
		}, methodBase.DeclaringType);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		ApplyMethodBase(methodBase, iLGenerator, 1);
		return (BoosterX.Core.MethodInvoker<T, object>)dynamicMethod.CreateDelegate(typeof(BoosterX.Core.MethodInvoker<T, object>));
	}

	private void ApplyMethodBase(MethodBase methodBase, ILGenerator lGenerator, int count2)
	{
		ParameterInfo[] parameters = methodBase.GetParameters();
		Label label = lGenerator.DefineLabel();
		lGenerator.Emit(OpCodes.Ldarg, count2);
		lGenerator.Emit(OpCodes.Ldlen);
		lGenerator.Emit(OpCodes.Ldc_I4, parameters.Length);
		lGenerator.Emit(OpCodes.Beq, label);
		lGenerator.Emit(OpCodes.Newobj, typeof(TargetParameterCountException).GetConstructor(ReflectionUtils.TypeArray));
		lGenerator.Emit(OpCodes.Throw);
		lGenerator.MarkLabel(label);
		if (!methodBase.IsConstructor && !methodBase.IsStatic)
		{
			lGenerator.ApplyLGenerator(methodBase.DeclaringType);
		}
		LocalBuilder local = lGenerator.DeclareLocal(typeof(IConvertible));
		LocalBuilder local2 = lGenerator.DeclareLocal(typeof(object));
		OpCode opcode = ((parameters.Length < 256) ? OpCodes.Ldloca_S : OpCodes.Ldloca);
		OpCode opcode2 = ((parameters.Length < 256) ? OpCodes.Ldloc_S : OpCodes.Ldloc);
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			Type parameterType = parameterInfo.ParameterType;
			if (parameterType.IsByRef)
			{
				parameterType = parameterType.GetElementType();
				LocalBuilder local3 = lGenerator.DeclareLocal(parameterType);
				if (!parameterInfo.IsOut)
				{
					lGenerator.ApplyLGenerator2(count2, i);
					if (parameterType.IsValidType10())
					{
						Label label2 = lGenerator.DefineLabel();
						Label label3 = lGenerator.DefineLabel();
						lGenerator.Emit(OpCodes.Brtrue_S, label2);
						lGenerator.Emit(opcode, local3);
						lGenerator.Emit(OpCodes.Initobj, parameterType);
						lGenerator.Emit(OpCodes.Br_S, label3);
						lGenerator.MarkLabel(label2);
						lGenerator.ApplyLGenerator2(count2, i);
						lGenerator.ApplyLGenerator4(parameterType);
						lGenerator.Emit(OpCodes.Stloc_S, local3);
						lGenerator.MarkLabel(label3);
					}
					else
					{
						lGenerator.ApplyLGenerator4(parameterType);
						lGenerator.Emit(OpCodes.Stloc_S, local3);
					}
				}
				lGenerator.Emit(opcode, local3);
			}
			else if (parameterType.IsValidType10())
			{
				lGenerator.ApplyLGenerator2(count2, i);
				lGenerator.Emit(OpCodes.Stloc_S, local2);
				Label label4 = lGenerator.DefineLabel();
				Label label5 = lGenerator.DefineLabel();
				lGenerator.Emit(OpCodes.Ldloc_S, local2);
				lGenerator.Emit(OpCodes.Brtrue_S, label4);
				LocalBuilder local4 = lGenerator.DeclareLocal(parameterType);
				lGenerator.Emit(opcode, local4);
				lGenerator.Emit(OpCodes.Initobj, parameterType);
				lGenerator.Emit(opcode2, local4);
				lGenerator.Emit(OpCodes.Br_S, label5);
				lGenerator.MarkLabel(label4);
				if (parameterType.IsValidType11())
				{
					MethodInfo method = typeof(IConvertible).GetMethod("To" + parameterType.Name, new Type[1] { typeof(IFormatProvider) });
					if (method != null)
					{
						Label label6 = lGenerator.DefineLabel();
						lGenerator.Emit(OpCodes.Ldloc_S, local2);
						lGenerator.Emit(OpCodes.Isinst, parameterType);
						lGenerator.Emit(OpCodes.Brtrue_S, label6);
						lGenerator.Emit(OpCodes.Ldloc_S, local2);
						lGenerator.Emit(OpCodes.Isinst, typeof(IConvertible));
						lGenerator.Emit(OpCodes.Stloc_S, local);
						lGenerator.Emit(OpCodes.Ldloc_S, local);
						lGenerator.Emit(OpCodes.Brfalse_S, label6);
						lGenerator.Emit(OpCodes.Ldloc_S, local);
						lGenerator.Emit(OpCodes.Ldnull);
						lGenerator.Emit(OpCodes.Callvirt, method);
						lGenerator.Emit(OpCodes.Br_S, label5);
						lGenerator.MarkLabel(label6);
					}
				}
				lGenerator.Emit(OpCodes.Ldloc_S, local2);
				lGenerator.ApplyLGenerator4(parameterType);
				lGenerator.MarkLabel(label5);
			}
			else
			{
				lGenerator.ApplyLGenerator2(count2, i);
				lGenerator.ApplyLGenerator4(parameterType);
			}
		}
		if (methodBase.IsConstructor)
		{
			lGenerator.Emit(OpCodes.Newobj, (ConstructorInfo)methodBase);
		}
		else
		{
			lGenerator.ApplyLGenerator5((MethodInfo)methodBase);
		}
		Type type = (methodBase.IsConstructor ? methodBase.DeclaringType : ((MethodInfo)methodBase).ReturnType);
		if (type != typeof(void))
		{
			lGenerator.ApplyLGenerator3(type);
		}
		else
		{
			lGenerator.Emit(OpCodes.Ldnull);
		}
		lGenerator.ApplyLGenerator6();
	}

	public override Func<T> Compute<T>(Type type)
	{
		DynamicMethod dynamicMethod = ResolveDynamicMethod("Create" + type.FullName, typeof(T), ReflectionUtils.TypeArray, type);
		dynamicMethod.InitLocals = true;
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		ApplyType(type, iLGenerator, typeof(T));
		return (Func<T>)dynamicMethod.CreateDelegate(typeof(Func<T>));
	}

	private void ApplyType(Type type, ILGenerator lGenerator, Type type2)
	{
		if (type.IsValidType10())
		{
			lGenerator.DeclareLocal(type);
			lGenerator.Emit(OpCodes.Ldloc_0);
			if (type != type2)
			{
				lGenerator.Emit(OpCodes.Box, type);
			}
		}
		else
		{
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, ReflectionUtils.TypeArray, null);
			if (constructor == null)
			{
				throw new ArgumentException("Could not get constructor for {0}.".FormatText(CultureInfo.InvariantCulture, type));
			}
			lGenerator.Emit(OpCodes.Newobj, constructor);
		}
		lGenerator.ApplyLGenerator6();
	}

	public override Func<T, object> Compute2<T>(PropertyInfo propertyInfo)
	{
		DynamicMethod dynamicMethod = ResolveDynamicMethod("Get" + propertyInfo.Name, typeof(object), new Type[1] { typeof(T) }, propertyInfo.DeclaringType);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		ApplyPropertyInfo(propertyInfo, iLGenerator);
		return (Func<T, object>)dynamicMethod.CreateDelegate(typeof(Func<T, object>));
	}

	private void ApplyPropertyInfo(PropertyInfo propertyInfo, ILGenerator lGenerator)
	{
		MethodInfo getMethod = propertyInfo.GetGetMethod(nonPublic: true);
		if (getMethod == null)
		{
			throw new ArgumentException("Property '{0}' does not have a getter.".FormatText(CultureInfo.InvariantCulture, propertyInfo.Name));
		}
		if (!getMethod.IsStatic)
		{
			lGenerator.ApplyLGenerator(propertyInfo.DeclaringType);
		}
		lGenerator.ApplyLGenerator5(getMethod);
		lGenerator.ApplyLGenerator3(propertyInfo.PropertyType);
		lGenerator.ApplyLGenerator6();
	}

	public override Func<T, object> Compute2<T>(FieldInfo fieldInfo)
	{
		if (fieldInfo.IsLiteral)
		{
			object state = fieldInfo.GetValue(null);
			return (T item2) => state;
		}
		DynamicMethod dynamicMethod = ResolveDynamicMethod("Get" + fieldInfo.Name, typeof(T), new Type[1] { typeof(object) }, fieldInfo.DeclaringType);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		ApplyFieldInfo(fieldInfo, iLGenerator);
		return (Func<T, object>)dynamicMethod.CreateDelegate(typeof(Func<T, object>));
	}

	private void ApplyFieldInfo(FieldInfo fieldInfo, ILGenerator lGenerator)
	{
		if (!fieldInfo.IsStatic)
		{
			lGenerator.ApplyLGenerator(fieldInfo.DeclaringType);
			lGenerator.Emit(OpCodes.Ldfld, fieldInfo);
		}
		else
		{
			lGenerator.Emit(OpCodes.Ldsfld, fieldInfo);
		}
		lGenerator.ApplyLGenerator3(fieldInfo.FieldType);
		lGenerator.ApplyLGenerator6();
	}

	public override Action<T, object> Compute3<T>(FieldInfo fieldInfo)
	{
		DynamicMethod dynamicMethod = ResolveDynamicMethod("Set" + fieldInfo.Name, null, new Type[2]
		{
			typeof(T),
			typeof(object)
		}, fieldInfo.DeclaringType);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		ApplyFieldInfo2(fieldInfo, iLGenerator);
		return (Action<T, object>)dynamicMethod.CreateDelegate(typeof(Action<T, object>));
	}

	internal static void ApplyFieldInfo2(FieldInfo fieldInfo, ILGenerator lGenerator)
	{
		if (!fieldInfo.IsStatic)
		{
			lGenerator.ApplyLGenerator(fieldInfo.DeclaringType);
		}
		lGenerator.Emit(OpCodes.Ldarg_1);
		lGenerator.ApplyLGenerator4(fieldInfo.FieldType);
		if (!fieldInfo.IsStatic)
		{
			lGenerator.Emit(OpCodes.Stfld, fieldInfo);
		}
		else
		{
			lGenerator.Emit(OpCodes.Stsfld, fieldInfo);
		}
		lGenerator.ApplyLGenerator6();
	}

	public override Action<T, object> Compute3<T>(PropertyInfo propertyInfo)
	{
		DynamicMethod dynamicMethod = ResolveDynamicMethod("Set" + propertyInfo.Name, null, new Type[2]
		{
			typeof(T),
			typeof(object)
		}, propertyInfo.DeclaringType);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		ApplyPropertyInfo2(propertyInfo, iLGenerator);
		return (Action<T, object>)dynamicMethod.CreateDelegate(typeof(Action<T, object>));
	}

	internal static void ApplyPropertyInfo2(PropertyInfo propertyInfo, ILGenerator lGenerator)
	{
		MethodInfo setMethod = propertyInfo.GetSetMethod(nonPublic: true);
		if (!setMethod.IsStatic)
		{
			lGenerator.ApplyLGenerator(propertyInfo.DeclaringType);
		}
		lGenerator.Emit(OpCodes.Ldarg_1);
		lGenerator.ApplyLGenerator4(propertyInfo.PropertyType);
		lGenerator.ApplyLGenerator5(setMethod);
		lGenerator.ApplyLGenerator6();
	}
}
