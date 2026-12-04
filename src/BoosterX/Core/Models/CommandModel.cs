using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class CommandModel
{
	private int _count;

	private Guid _guid;

	private BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel _cpuNameModel;

	private NormalizedCoreIndexModelManager _normalizedCoreIndexModelManager;

	private CommandModel6 _commandModel6;

	private CoreController32 _coreController32;

	public ControlModelManager Command => GetCommandModel6()?.Command;

	public CpuIdentityModel Baseline => GetCommandModel6()?.Baseline;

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

	public CommandModel6 GetCommandModel6()
	{
		return _commandModel6;
	}

	public void SetCommandModel6(CommandModel6 commandModel6)
	{
		_commandModel6 = commandModel6;
	}

	public CoreController32 GetCoreController32()
	{
		return _coreController32;
	}

	public void SetCoreController32(CoreController32 coreController32)
	{
		_coreController32 = coreController32;
	}

	public string GetText()
	{
		return GetCommandModel6()?.GetText();
	}

	public bool Validate()
	{
		if (GetText() == null)
		{
			return GetCommandModel6()?.GetFlag() ?? false;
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

	internal CpuNameModel2 GetCpuNameModel2()
	{
		CpuNameModel2 cpuNameModel = new CpuNameModel2();
		cpuNameModel.SetCpuIdentityModel(Baseline);
		cpuNameModel.SetReadOnlyDictionary((GetCommandModel6()?.GetReadOnlyDictionary() == null) ? new Dictionary<string, int>(StringComparer.Ordinal) : GetCommandModel6().GetReadOnlyDictionary().ToDictionary((KeyValuePair<string, int> keyValuePair3) => keyValuePair3.Key, (KeyValuePair<string, int> keyValuePair4) => keyValuePair4.Value, StringComparer.Ordinal));
		cpuNameModel.CpuName = GetCpuNameModel()?.CpuName;
		cpuNameModel.SetNumber((GetCpuNameModel()?.GetNullable()).GetValueOrDefault());
		cpuNameModel.SetNumberInt32((GetCpuNameModel()?.GetNullable2()).GetValueOrDefault());
		cpuNameModel.SetNumber2((GetCpuNameModel()?.GetNullable3()).GetValueOrDefault());
		cpuNameModel.SetNumber3((GetCpuNameModel()?.GetNullable4()).GetValueOrDefault());
		cpuNameModel.SetText(GetCpuNameModel()?.GetMatisseMode().ToString());
		cpuNameModel.SetTextString(GetCpuNameModel()?.GetAm4V2Mode().ToString());
		cpuNameModel.SetNumberUInt32((GetCpuNameModel()?.GetUInt32Manager()?.GetNullable6()).GetValueOrDefault());
		cpuNameModel.SetNumber4((GetCommandModel6()?.GetNullable()).GetValueOrDefault());
		cpuNameModel.SetNumber5((Command?.GetCommandModel4()?.Command).GetValueOrDefault());
		cpuNameModel.SetText2(Command?.GetCommandModel4()?.GetMp1Mode().ToString());
		ControlModelManager command = Command;
		cpuNameModel.SetNumber6((command != null && command.GetCommandModel4()?.GetReadOnlyList()?.Count > 0) ? Command.GetCommandModel4().GetReadOnlyList()[0] : 0u);
		return cpuNameModel;
	}
}
