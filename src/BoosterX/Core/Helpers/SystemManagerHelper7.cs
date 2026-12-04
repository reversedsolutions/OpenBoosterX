using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper7
{
	internal enum Kind
	{
		Closed = 1,
		Listen,
		SynSent,
		SynReceived,
		Established,
		FinWait1,
		FinWait2,
		CloseWait,
		Closing,
		LastAck,
		TimeWait,
		DeleteTcb
	}

	[CompilerGenerated]
	private struct ClosureScope_1_0
	{
		public uint count;

		public uint count2;

		public uint count3;

		public uint count4;

		public uint count5;

		public uint count6;
	}

	[CompilerGenerated]
	private struct ClosureScope_2_0
	{
		public uint count;

		public uint count2;

		public uint count3;
	}

	public static List<ProcessIdModel2> CreateProcessIdModel2()
	{
		List<ProcessIdModel2> list = new List<ProcessIdModel2>();
		list.AddRange(GetProcessIdModel2());
		list.AddRange(GetProcessIdModel22());
		return list;
	}

	private static IEnumerable<ProcessIdModel2> GetProcessIdModel2()
	{
		List<ProcessIdModel2> list = new List<ProcessIdModel2>();
		int dwOutBufLen = 0;
		PManagerX.GetExtendedTcpTable(IntPtr.Zero, ref dwOutBufLen, sort: true, 2, 5, 0);
		IntPtr intPtr = Marshal.AllocHGlobal(dwOutBufLen);
		try
		{
			if (PManagerX.GetExtendedTcpTable(intPtr, ref dwOutBufLen, sort: true, 2, 5, 0) != 0)
			{
				return list;
			}
			int num = Marshal.ReadInt32(intPtr);
			IntPtr intPtr2 = IntPtr.Add(intPtr, 4);
			int offset = Marshal.SizeOf<ClosureScope_1_0>();
			for (int i = 0; i < num; i++)
			{
				ClosureScope_1_0 closureScope1 = Marshal.PtrToStructure<ClosureScope_1_0>(intPtr2);
				ProcessIdModel2 processIdModel = new ProcessIdModel2();
				processIdModel.SetText("TCP");
				processIdModel.ProcessId = (int)closureScope1.count6;
				processIdModel.SetTextString(FormatText(closureScope1.count2));
				processIdModel.SetNumber(CalculateValue(closureScope1.count3));
				processIdModel.SetText2(FormatText(closureScope1.count4));
				processIdModel.SetNullable(CalculateValue(closureScope1.count5));
				Kind count = (Kind)closureScope1.count;
				processIdModel.State = count.ToString();
				list.Add(processIdModel);
				intPtr2 = IntPtr.Add(intPtr2, offset);
			}
		}
		catch
		{
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		return list;
	}

	private static IEnumerable<ProcessIdModel2> GetProcessIdModel22()
	{
		List<ProcessIdModel2> list = new List<ProcessIdModel2>();
		int dwOutBufLen = 0;
		PManagerX.GetExtendedUdpTable(IntPtr.Zero, ref dwOutBufLen, sort: true, 2, 1, 0);
		IntPtr intPtr = Marshal.AllocHGlobal(dwOutBufLen);
		try
		{
			if (PManagerX.GetExtendedUdpTable(intPtr, ref dwOutBufLen, sort: true, 2, 1, 0) != 0)
			{
				return list;
			}
			int num = Marshal.ReadInt32(intPtr);
			IntPtr intPtr2 = IntPtr.Add(intPtr, 4);
			int offset = Marshal.SizeOf<ClosureScope_2_0>();
			for (int i = 0; i < num; i++)
			{
				ClosureScope_2_0 closureScope2 = Marshal.PtrToStructure<ClosureScope_2_0>(intPtr2);
				ProcessIdModel2 processIdModel = new ProcessIdModel2();
				processIdModel.SetText("UDP");
				processIdModel.ProcessId = (int)closureScope2.count3;
				processIdModel.SetTextString(FormatText(closureScope2.count));
				processIdModel.SetNumber(CalculateValue(closureScope2.count2));
				list.Add(processIdModel);
				intPtr2 = IntPtr.Add(intPtr2, offset);
			}
		}
		catch
		{
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		return list;
	}

	private static string FormatText(uint value)
	{
		return new IPAddress(BitConverter.GetBytes(value)).ToString();
	}

	private static int CalculateValue(uint value)
	{
		return (ushort)IPAddress.NetworkToHostOrder(BitConverter.ToInt16(BitConverter.GetBytes(value), 0));
	}
}
