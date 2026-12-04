using System;
using System.Linq.Expressions;
using System.Reflection;
using IGDB.Serialization;

namespace BoosterX.Core;

internal static class ObjectActivatorHelper
{
	public static ObjectActivator ResolveObjectActivator(ConstructorInfo constructorInfo)
	{
		ParameterInfo[] parameters = constructorInfo.GetParameters();
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object[]), "args");
		Expression[] array = new Expression[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			Expression index = Expression.Constant(i);
			Type parameterType = parameters[i].ParameterType;
			Expression expression = Expression.Convert(Expression.ArrayIndex(parameterExpression, index), parameterType);
			array[i] = expression;
		}
		NewExpression body = Expression.New(constructorInfo, array);
		return (ObjectActivator)Expression.Lambda(typeof(ObjectActivator), body, parameterExpression).Compile();
	}
}
