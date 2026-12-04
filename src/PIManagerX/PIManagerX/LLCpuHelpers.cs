using System;
using System.Runtime.InteropServices;

namespace PIManagerX;

public class LLCpuHelpers
{
	public enum LOGICAL_PROCESSOR_RELATIONSHIP
	{
		RelationProcessorCore = 0,
		RelationNumaNode = 1,
		RelationCache = 2,
		RelationProcessorPackage = 3,
		RelationGroup = 4,
		RelationProcessorDie = 5,
		RelationAll = 65535
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool GetLogicalProcessorInformationEx(LOGICAL_PROCESSOR_RELATIONSHIP relationshipType, IntPtr buffer, ref int returnedLength);
}
