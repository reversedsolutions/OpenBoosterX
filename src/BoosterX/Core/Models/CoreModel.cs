using System;
using System.Collections.Generic;
using System.Threading;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class CoreModel
{
	private int _count;

	private Guid _guid;

	private BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel _cpuNameModel;

	private NormalizedCoreIndexModelManager _normalizedCoreIndexModelManager;

	private CoreController41 _coreController41;

	private IReadOnlyList<string> _items = Array.Empty<string>();

	private string _text;

	public NormalizedCoreIndexModel Core { get; set; }

	public ControlModelManager Command { get; set; }

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel GetCpuNameModel()
	{
		return _cpuNameModel;
	}

	public void SetCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		_cpuNameModel = cpuNameModel;
	}

	public NormalizedCoreIndexModelManager GetNormalizedCoreIndexModelManager()
	{
		return _normalizedCoreIndexModelManager;
	}

	public void SetNormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input)
	{
		_normalizedCoreIndexModelManager = input;
	}

	public CoreController41 GetCoreController41()
	{
		return _coreController41;
	}

	public void SetCoreController41(CoreController41 coreController41)
	{
		_coreController41 = coreController41;
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public bool Validate()
	{
		if (GetText() == null)
		{
			return Command?.GetFlag() ?? false;
		}
		return false;
	}

	public bool Validate2()
	{
		return true;
	}

	public int CalculateValue()
	{
		return (Command?.GetFlag() ?? false) ? 1 : 0;
	}

	internal bool Validate3()
	{
		return Interlocked.CompareExchange(ref _count, 1, 0) == 0;
	}

	internal CpuNameModel3 GetCpuNameModel3()
	{
		CpuNameModel3 cpuNameModel = new CpuNameModel3();
		cpuNameModel.CpuName = GetCpuNameModel()?.CpuName;
		cpuNameModel.SetNumber((GetCpuNameModel()?.GetNullable()).GetValueOrDefault());
		cpuNameModel.SetNumberInt32((GetCpuNameModel()?.GetNullable2()).GetValueOrDefault());
		cpuNameModel.SetNumber2((GetCpuNameModel()?.GetNullable3()).GetValueOrDefault());
		cpuNameModel.SetNumber3((GetCpuNameModel()?.GetNullable4()).GetValueOrDefault());
		cpuNameModel.SetText(GetCpuNameModel()?.GetMatisseMode().ToString());
		cpuNameModel.SetTextString(GetCpuNameModel()?.GetAm4V2Mode().ToString());
		cpuNameModel.SetNumberUInt32((GetCpuNameModel()?.GetUInt32Manager()?.GetNullable6()).GetValueOrDefault());
		cpuNameModel.SetNumber4(Core?.NormalizedCoreIndex ?? (-1));
		cpuNameModel.SetNumber5((Core?.CcdIndex).GetValueOrDefault(-1));
		cpuNameModel.SetNumber6((Core?.CoreIndexWithinCcd).GetValueOrDefault(-1));
		cpuNameModel.SetNumber7((Core?.SmuCoreSelector).GetValueOrDefault(-1));
		cpuNameModel.SetNumber8((Command?.GetControlModel()?.Margin).GetValueOrDefault());
		cpuNameModel.SetNumber9((Command?.GetCommandModel4()?.Command).GetValueOrDefault());
		cpuNameModel.SetText2(Command?.GetCommandModel4()?.GetMp1Mode().ToString());
		ControlModelManager command = Command;
		cpuNameModel.SetNumber10((command != null && command.GetCommandModel4()?.GetReadOnlyList()?.Count > 0) ? Command.GetCommandModel4().GetReadOnlyList()[0] : 0u);
		return cpuNameModel;
	}
}
