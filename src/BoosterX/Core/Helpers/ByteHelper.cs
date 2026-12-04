using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BoosterX.Core;

[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
internal static class ByteHelper
{
	internal static T Compute<T>(List<T> items)
	{
		if (items == null)
		{
			throw new ArgumentNullException();
		}
		if (items.Count > 0)
		{
			return items[0];
		}
		return default(T);
	}

	internal static bool CreateBoolean<T>(List<T> items)
	{
		if (items == null)
		{
			throw new ArgumentNullException();
		}
		return items.Count != 0;
	}

	internal static bool IsValidByte(byte[] bytes, byte[] bytes2)
	{
		if (bytes != null && bytes2 != null)
		{
			if (bytes == bytes2)
			{
				return true;
			}
			if (bytes.Length != bytes2.Length)
			{
				return false;
			}
			int num = 0;
			while (true)
			{
				if (num < bytes.Length)
				{
					if (bytes[num] != bytes2[num])
					{
						break;
					}
					num++;
					continue;
				}
				return true;
			}
			return false;
		}
		throw new ArgumentNullException();
	}

	internal static T Compute2<T>(T[] items)
	{
		if (items == null)
		{
			throw new ArgumentNullException();
		}
		if (items.Length != 0)
		{
			return items[0];
		}
		return default(T);
	}

	internal static bool CreateBoolean2<T>(T[] items)
	{
		if (items == null)
		{
			throw new ArgumentNullException();
		}
		return items.Length != 0;
	}
}
