using System;

namespace BoosterX.Core;

internal static class UInt16Extensions
{
	public static string FormatText(this ushort[] uInt16Array)
	{
		return new string(Array.ConvertAll(uInt16Array, Convert.ToChar));
	}

	public static string FormatTextByte(this byte[] bytes)
	{
		char[] array = new char[bytes.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (char)bytes[i];
		}
		return new string(array);
	}

	public static byte[] ResolveByte(this byte[] bytes, int count)
	{
		byte[] array = new byte[bytes.Length];
		for (int i = 0; i < bytes.Length; i++)
		{
			array[i] = (byte)(bytes[i] ^ count);
		}
		return array;
	}
}
