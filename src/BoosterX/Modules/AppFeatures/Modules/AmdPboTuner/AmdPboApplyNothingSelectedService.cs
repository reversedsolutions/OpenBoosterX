using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdPboApplyNothingSelectedService
{
	private readonly CpuNameModel _cpuNameModel;

	private readonly string _txId;

	private readonly IReadOnlyDictionary<AmdPboControl, int> _readOnlyDictionary;

	private readonly uint _uInt32;

	private readonly string _text;

	internal AmdPboApplyNothingSelectedService(string value, IReadOnlyDictionary<AmdPboControl, int> map, uint count2, string text3, CpuNameModel cpuNameModel = null)
	{
		_cpuNameModel = cpuNameModel;
		_txId = value;
		Dictionary<AmdPboControl, int> dictionary;
		if (map != null)
		{
			dictionary = map.ToDictionary((KeyValuePair<AmdPboControl, int> keyValuePair3) => keyValuePair3.Key, (KeyValuePair<AmdPboControl, int> keyValuePair4) => keyValuePair4.Value);
			if (dictionary != null)
			{
				goto IL_0069;
			}
		}
		dictionary = new Dictionary<AmdPboControl, int>();
		goto IL_0069;
		IL_0069:
		_readOnlyDictionary = new ReadOnlyDictionary<AmdPboControl, int>(dictionary);
		_uInt32 = count2;
		_text = text3;
	}

	internal CpuNameModel GetCpuNameModel()
	{
		return _cpuNameModel;
	}

	internal string GetTxId()
	{
		return _txId;
	}

	internal IReadOnlyDictionary<AmdPboControl, int> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	internal uint GetUInt32()
	{
		return _uInt32;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		if (GetReadOnlyDictionary().Count != 0)
		{
			return string.Join(", ", GetReadOnlyDictionary().OrderBy((KeyValuePair<AmdPboControl, int> keyValuePair5) => keyValuePair5.Key).Select((KeyValuePair<AmdPboControl, int> keyValuePair6) => $"{keyValuePair6.Key}={keyValuePair6.Value}"));
		}
		return LocalizationService.GetString("AmdPboApplyNothingSelected");
	}
}
