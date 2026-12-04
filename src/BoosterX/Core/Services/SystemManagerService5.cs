using System;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class SystemManagerService5 : IDisposable
{
	private readonly CpuIdExecutor _cpuIdExecutor = new CpuIdExecutor();

	public UInt32Data CreateUInt32Data(uint value, uint count)
	{
		_cpuIdExecutor.Execute(value, count, out var eax, out var ebx, out var ecx, out var edx);
		return new UInt32Data(eax, ebx, ecx, edx);
	}

	public void Dispose()
	{
		_cpuIdExecutor.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
