using System;
using System.Windows;

namespace BoosterX.Core;

public static class PointHelper
{
	public static void TryResolve(Point[] pointArray, out Point[] pointArray2, out Point[] pointArray3)
	{
		if (pointArray == null)
		{
			throw new ArgumentNullException("pointArray");
		}
		int num = pointArray.Length - 1;
		if (num < 1)
		{
			throw new ArgumentException("At least two knot points required", "pointArray");
		}
		if (num == 1)
		{
			pointArray2 = new Point[1];
			pointArray2[0].X = (2.0 * pointArray[0].X + pointArray[1].X) / 3.0;
			pointArray2[0].Y = (2.0 * pointArray[0].Y + pointArray[1].Y) / 3.0;
			pointArray3 = new Point[1];
			pointArray3[0].X = 2.0 * pointArray2[0].X - pointArray[0].X;
			pointArray3[0].Y = 2.0 * pointArray2[0].Y - pointArray[0].Y;
			return;
		}
		double[] array = new double[num];
		for (int i = 1; i < num - 1; i++)
		{
			array[i] = 4.0 * pointArray[i].X + 2.0 * pointArray[i + 1].X;
		}
		array[0] = pointArray[0].X + 2.0 * pointArray[1].X;
		array[num - 1] = (8.0 * pointArray[num - 1].X + pointArray[num].X) / 2.0;
		double[] array2 = ResolveDouble(array);
		for (int j = 1; j < num - 1; j++)
		{
			array[j] = 4.0 * pointArray[j].Y + 2.0 * pointArray[j + 1].Y;
		}
		array[0] = pointArray[0].Y + 2.0 * pointArray[1].Y;
		array[num - 1] = (8.0 * pointArray[num - 1].Y + pointArray[num].Y) / 2.0;
		double[] array3 = ResolveDouble(array);
		pointArray2 = new Point[num];
		pointArray3 = new Point[num];
		for (int k = 0; k < num; k++)
		{
			pointArray2[k] = new Point(array2[k], array3[k]);
			if (k < num - 1)
			{
				pointArray3[k] = new Point(2.0 * pointArray[k + 1].X - array2[k + 1], 2.0 * pointArray[k + 1].Y - array3[k + 1]);
			}
			else
			{
				pointArray3[k] = new Point((pointArray[num].X + array2[num - 1]) / 2.0, (pointArray[num].Y + array3[num - 1]) / 2.0);
			}
		}
	}

	private static double[] ResolveDouble(double[] doubleArray)
	{
		int num = doubleArray.Length;
		double[] array = new double[num];
		double[] array2 = new double[num];
		double num2 = 2.0;
		array[0] = doubleArray[0] / num2;
		for (int i = 1; i < num; i++)
		{
			array2[i] = 1.0 / num2;
			num2 = ((i < num - 1) ? 4.0 : 3.5) - array2[i];
			array[i] = (doubleArray[i] - array[i - 1]) / num2;
		}
		for (int j = 1; j < num; j++)
		{
			array[num - j - 1] -= array2[num - j] * array[num - j];
		}
		return array;
	}
}
