using System;
using System.Collections.ObjectModel;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.ProcessX;

namespace BoosterX.Core;

internal sealed class CpuPriorityOptionsModel2 : ObservableViewModelBase
{
	private DisplayNameModel16 _selectedCpuPriority;

	private DisplayNameModel16 _selectedIoPriority;

	private DisplayNameModel16 _selectedPagePriority;

	public ObservableCollection<DisplayNameModel16> CpuPriorityOptions { get; }

	public ObservableCollection<DisplayNameModel16> IoPriorityOptions { get; }

	public ObservableCollection<DisplayNameModel16> PagePriorityOptions { get; }

	public DisplayNameModel16 SelectedCpuPriority
	{
		get
		{
			return _selectedCpuPriority;
		}
		set
		{
			SetProperty(ref _selectedCpuPriority, value, "SelectedCpuPriority", null, Array.Empty<string>());
		}
	}

	public DisplayNameModel16 SelectedIoPriority
	{
		get
		{
			return _selectedIoPriority;
		}
		set
		{
			SetProperty(ref _selectedIoPriority, value, "SelectedIoPriority", null, Array.Empty<string>());
		}
	}

	public DisplayNameModel16 SelectedPagePriority
	{
		get
		{
			return _selectedPagePriority;
		}
		set
		{
			SetProperty(ref _selectedPagePriority, value, "SelectedPagePriority", null, Array.Empty<string>());
		}
	}

	public CpuPriorityOptionsModel2()
	{
		CpuPriorityOptions = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper.Items.Select(((string, string) valueTuple3) => new DisplayNameModel16(valueTuple3.Item1, valueTuple3.Item2)));
		IoPriorityOptions = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper.Items2.Select(((string, string) valueTuple4) => new DisplayNameModel16(valueTuple4.Item1, valueTuple4.Item2)));
		PagePriorityOptions = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper._list5.Select(((string, string) valueTuple5) => new DisplayNameModel16(valueTuple5.Item1, valueTuple5.Item2)));
		SelectedCpuPriority = CpuPriorityOptions.FirstOrDefault();
		SelectedIoPriority = IoPriorityOptions.FirstOrDefault();
		SelectedPagePriority = PagePriorityOptions.FirstOrDefault();
	}
}
