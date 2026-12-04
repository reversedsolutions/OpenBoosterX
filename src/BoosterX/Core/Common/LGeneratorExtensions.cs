using System;
using System.Reflection;
using System.Reflection.Emit;

namespace BoosterX.Core;

internal static class LGeneratorExtensions
{
	public static void ApplyLGenerator(this ILGenerator lGenerator, Type type)
	{
		lGenerator.Emit(OpCodes.Ldarg_0);
		if (type.IsValidType10())
		{
			lGenerator.Emit(OpCodes.Unbox, type);
		}
		else
		{
			lGenerator.Emit(OpCodes.Castclass, type);
		}
	}

	public static void ApplyLGenerator2(this ILGenerator lGenerator, int count, int count2)
	{
		lGenerator.Emit(OpCodes.Ldarg, count);
		lGenerator.Emit(OpCodes.Ldc_I4, count2);
		lGenerator.Emit(OpCodes.Ldelem_Ref);
	}

	public static void ApplyLGenerator3(this ILGenerator lGenerator, Type type)
	{
		if (type.IsValidType10())
		{
			lGenerator.Emit(OpCodes.Box, type);
		}
		else
		{
			lGenerator.Emit(OpCodes.Castclass, type);
		}
	}

	public static void ApplyLGenerator4(this ILGenerator lGenerator, Type type)
	{
		if (type.IsValidType10())
		{
			lGenerator.Emit(OpCodes.Unbox_Any, type);
		}
		else
		{
			lGenerator.Emit(OpCodes.Castclass, type);
		}
	}

	public static void ApplyLGenerator5(this ILGenerator lGenerator, MethodInfo methodInfo)
	{
		if (!methodInfo.IsFinal && methodInfo.IsVirtual)
		{
			lGenerator.Emit(OpCodes.Callvirt, methodInfo);
		}
		else
		{
			lGenerator.Emit(OpCodes.Call, methodInfo);
		}
	}

	public static void ApplyLGenerator6(this ILGenerator lGenerator)
	{
		lGenerator.Emit(OpCodes.Ret);
	}
}
