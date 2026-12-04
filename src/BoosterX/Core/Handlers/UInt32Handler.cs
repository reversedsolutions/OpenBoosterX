using System;
using System.Runtime.InteropServices;

namespace BoosterX.Core;

internal sealed class UInt32Handler
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 12)]
	internal struct Entry
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 24)]
	internal struct Entry2
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 16)]
	internal struct Entry3
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 3)]
	internal struct Entry4
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 68)]
	internal struct Entry5
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 20)]
	internal struct Entry6
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 80)]
	internal struct Entry7
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 256)]
	internal struct Entry8
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 14)]
	internal struct Entry9
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 40)]
	internal struct Entry10
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 36)]
	internal struct Entry11
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 6)]
	internal struct Entry12
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 48)]
	internal struct Entry13
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 72)]
	internal struct Entry14
	{
	}

	internal static readonly Entry11 _entry11;

	internal static readonly long _length;

	internal static readonly Entry9 _entry9;

	internal static readonly Entry2 _entry2;

	internal static readonly Entry10 _entry10;

	internal static readonly Entry12 _entry12;

	internal static readonly Entry10 _entry102;

	internal static readonly Entry11 _entry112;

	internal static readonly Entry13 _entry13;

	internal static readonly Entry3 _entry3;

	internal static readonly Entry11 _entry113;

	internal static readonly Entry3 _entry32;

	internal static readonly Entry3 _entry33;

	internal static readonly Entry5 _entry5;

	internal static readonly Entry4 _entry4;

	internal static readonly Entry3 _entry34;

	internal static readonly Entry2 _entry22;

	internal static readonly Entry6 _entry6;

	internal static readonly Entry9 _entry92;

	internal static readonly Entry _entry;

	internal static readonly Entry2 _entry23;

	internal static readonly Entry7 _entry7;

	internal static readonly Entry8 _entry8;

	internal static readonly Entry12 _entry122;

	internal static readonly Entry10 _entry103;

	internal static readonly Entry2 _entry24;

	internal static readonly Entry10 _entry104;

	internal static readonly Entry2 _entry25;

	internal static readonly Entry14 _entry14;

	internal static readonly Entry13 _entry132;

	internal static readonly Entry12 _entry123;

	internal static readonly Entry13 _entry133;

	internal static readonly Entry2 _entry26;

	internal static uint CalculateValue(string value)
	{
		uint num = default(uint);
		if (value != null)
		{
			num = 2166136261u;
			for (int i = 0; i < value.Length; i++)
			{
				num = (value[i] ^ num) * 16777619;
			}
		}
		return num;
	}

	internal static void RunAction()
	{
		throw new InvalidOperationException();
	}
}
