using System;
using System.Collections.ObjectModel;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.ProcessX;

namespace BoosterX.Core;

internal abstract class CpuPriorityOptionsModel : ObservableViewModelBase
{
	private readonly IRegistry4 _registry4;

	private string _selectedCpuPriority;

	private string _selectedIoPriority;

	private string _selectedPagePriority;

	public ObservableCollection<DisplayNameModel16> CpuPriorityOptions { get; } = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper.Items.Select(((string, string) valueTuple3) => new DisplayNameModel16(valueTuple3.Item1, valueTuple3.Item2)));


	public ObservableCollection<DisplayNameModel16> IoPriorityOptions { get; } = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper.Items2.Select(((string, string) valueTuple4) => new DisplayNameModel16(valueTuple4.Item1, valueTuple4.Item2)));


	public ObservableCollection<DisplayNameModel16> PagePriorityOptions { get; } = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper._list5.Select(((string, string) valueTuple5) => new DisplayNameModel16(valueTuple5.Item1, valueTuple5.Item2)));


	public string SelectedCpuPriority
	{
		get
		{
			return _selectedCpuPriority;
		}
		set
		{
			if (SetProperty(ref _selectedCpuPriority, value, "SelectedCpuPriority", RunAction2, Array.Empty<string>()))
			{
				Execute();
			}
		}
	}

	public string SelectedIoPriority
	{
		get
		{
			return _selectedIoPriority;
		}
		set
		{
			if (SetProperty(ref _selectedIoPriority, value, "SelectedIoPriority", RunAction2, Array.Empty<string>()))
			{
				Execute();
			}
		}
	}

	public string SelectedPagePriority
	{
		get
		{
			return _selectedPagePriority;
		}
		set
		{
			if (SetProperty(ref _selectedPagePriority, value, "SelectedPagePriority", RunAction2, Array.Empty<string>()))
			{
				Execute();
			}
		}
	}

	protected CpuPriorityOptionsModel(IRegistry4 registry4)
	{
		_registry4 = registry4;
	}

	protected IRegistry4 GetRegistry4()
	{
		return _registry4;
	}

	protected void RunActionString(string value, string text, string text2)
	{
		_selectedCpuPriority = FormatText(CpuPriorityOptions, value);
		_selectedIoPriority = FormatText(IoPriorityOptions, text);
		_selectedPagePriority = FormatText(PagePriorityOptions, text2);
		RunActionString(new string[3] { "SelectedCpuPriority", "SelectedIoPriority", "SelectedPagePriority" });
	}

	private void RunAction2()
	{
		GetRegistry4().CleanupResources(Evaluate(), SelectedCpuPriority, SelectedIoPriority, SelectedPagePriority);
	}

	protected abstract string Evaluate();

	protected abstract void Execute();

	private static string FormatText(ObservableCollection<DisplayNameModel16> observableCollection, string text)
	{
		if (!string.IsNullOrWhiteSpace(text) && observableCollection.Any((DisplayNameModel16 displayNameMod7) => displayNameMod7.RegistryValue == text))
		{
			return text;
		}
		DisplayNameModel16 displayNameModel = observableCollection.FirstOrDefault();
		string text2;
		if (displayNameModel != null)
		{
			text2 = displayNameModel.RegistryValue;
			if (text2 != null)
			{
				goto IL_0050;
			}
		}
		text2 = string.Empty;
		goto IL_0050;
		IL_0050:
		return text2;
	}
}
