using System;
using System.Linq;
using System.Numerics;

namespace BoosterX.Core;

public sealed class CoreItem24
{
	public static int[] ResolveInt32(string value)
	{
		BigInteger bigInteger = BigInteger.Zero;
		char[] array = StringExtensions3.FormatText(value).ToCharArray();
		foreach (char value2 in array)
		{
			bigInteger = bigInteger * 57 + "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefhijkmnopqrstuvwxyz23456789".IndexOf(value2);
		}
		byte[] array2 = bigInteger.ToByteArray().Reverse().ToArray();
		int[] array3 = new int[array2.Length];
		for (int j = 0; j < array2.Length; j++)
		{
			array3[j] = Convert.ToUInt16(array2[j]);
		}
		if (array3[0] != 0)
		{
			int[] array4 = array3;
			array3 = new int[array4.Length + 1];
			Array.Copy(array4, 0, array3, 1, array2.Length - 1);
			array3[0] = 0;
		}
		return array3;
	}
}
