using System;

namespace BoosterX.Core;

public sealed class CpuPriorityModel : ObservableViewModelBase
{
	private string _cpuPriority = string.Empty;

	private string _ioPriority = string.Empty;

	private string _pagePriority = string.Empty;

	public string CpuPriority
	{
		get
		{
			return _cpuPriority;
		}
		set
		{
			SetProperty(ref _cpuPriority, value ?? string.Empty, "CpuPriority", null, Array.Empty<string>());
		}
	}

	public string IoPriority
	{
		get
		{
			return _ioPriority;
		}
		set
		{
			SetProperty(ref _ioPriority, value ?? string.Empty, "IoPriority", null, Array.Empty<string>());
		}
	}

	public string PagePriority
	{
		get
		{
			return _pagePriority;
		}
		set
		{
			SetProperty(ref _pagePriority, value ?? string.Empty, "PagePriority", null, Array.Empty<string>());
		}
	}

	public CpuPriorityModel CreateCpuPriorityModel()
	{
		return new CpuPriorityModel
		{
			CpuPriority = CpuPriority,
			IoPriority = IoPriority,
			PagePriority = PagePriority
		};
	}
}
