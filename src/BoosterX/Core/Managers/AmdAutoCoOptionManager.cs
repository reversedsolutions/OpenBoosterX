using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class AmdAutoCoOptionManager
{
	private AmdAutoCoOption _amdAutoCoOption;

	private IReadOnlyList<NameModel9> _items = Array.Empty<NameModel9>();

	private string _text = string.Empty;

	private MemoryCacheMappingIncompleteService _memoryCacheMappingIncompleteService;

	public AmdAutoCoOption GetAmdAutoCoOption()
	{
		return _amdAutoCoOption;
	}

	public void SetAmdAutoCoOption(AmdAutoCoOption amdAutoCoOption)
	{
		_amdAutoCoOption = amdAutoCoOption;
	}

	public IReadOnlyList<NameModel9> GetReadOnlyList()
	{
		return _items;
	}

	public void SetNameModel9(IReadOnlyList<NameModel9> items)
	{
		_items = items;
	}

	public bool Validate()
	{
		return true;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public MemoryCacheMappingIncompleteService GetMemoryCacheMappingIncompleteService()
	{
		return _memoryCacheMappingIncompleteService;
	}

	public void SetMemoryCacheMappingIncompleteService(MemoryCacheMappingIncompleteService input)
	{
		_memoryCacheMappingIncompleteService = input;
	}

	internal static string FormatText(IReadOnlyList<NameModel9> items)
	{
		return string.Join("|", (items ?? Array.Empty<NameModel9>()).Select((NameModel9 nameModel93) => $"{nameModel93.Name}:{nameModel93.GetKindModel7()?.Kind}:{nameModel93.GetKindModel7()?.PhysicalCoreIndex}:{nameModel93.GetTimeSpanManager()?.GetIntegerMode()}:{nameModel93.GetTimeSpanManager()?.GetTimeSpan().TotalSeconds:F0}:" + string.Format("{0}:{1}:{2}:{3}:{4}", string.Join(",", nameModel93.GetReadOnlyList() ?? Array.Empty<int>()), nameModel93.GetTimeSpanManager()?.GetFlag(), nameModel93.GetTimeSpanManager()?.GetSeed(), nameModel93.GetTimeSpanManager()?.GetWorkingSetKib(), nameModel93.GetTimeSpan().TotalSeconds)));
	}
}
