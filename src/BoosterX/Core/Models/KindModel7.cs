using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class KindModel7
{
	public WholeCpuMode Kind { get; }

	public int? PhysicalCoreIndex { get; }

	public ThreadMode ThreadMode { get; }

	private KindModel7(WholeCpuMode wholeCpuMode, int? count, ThreadMode threadMode)
	{
		Kind = wholeCpuMode;
		PhysicalCoreIndex = count;
		ThreadMode = threadMode;
	}

	public static KindModel7 GetInstance()
	{
		return new KindModel7(WholeCpuMode.WholeCpu, null, (ThreadMode)1);
	}

	internal static KindModel7 GetInstance2()
	{
		return new KindModel7(WholeCpuMode.WholeCpu, null, (ThreadMode)0);
	}

	public static KindModel7 Create(int value, ThreadMode threadMode)
	{
		return new KindModel7(WholeCpuMode.PhysicalCore, value, threadMode);
	}
}
