using System;
using System.Collections.Generic;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class ScopeModel
{
	private string _text = "UnavailableNoReliableReader";

	private DateTime? _timestamp;

	private string _text2 = "EntireFirmwareConfigurationUnknown";

	private BoosterX.Core.ScopeModel _scopeModel = BoosterX.Core.ScopeModel.Create("UnavailableNoReliableReader", "PboModeNotRead", null);

	private BoosterX.Core.ScopeModel _scopeModel2 = BoosterX.Core.ScopeModel.Create("UnavailableNoReliableReader", "CurveOptimizerNotRead", null);

	private IReadOnlyDictionary<AmdPboControl, BoosterX.Core.ScopeModel> _readOnlyDictionary = new Dictionary<AmdPboControl, BoosterX.Core.ScopeModel>();

	private IReadOnlyDictionary<string, BoosterX.Core.ScopeModel> _readOnlyDictionary2 = new Dictionary<string, BoosterX.Core.ScopeModel>();

	private static readonly ScopeModel _scopeModel3 = new ScopeModel();

	public string Scope { get; set; } = "UnknownBoardBiosToolIdentity";


	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public DateTime? GetNullable()
	{
		return _timestamp;
	}

	public void SetDateTime(DateTime? timestamp)
	{
		_timestamp = timestamp;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public BoosterX.Core.ScopeModel GetScopeModel()
	{
		return _scopeModel;
	}

	public void SetScopeModel(BoosterX.Core.ScopeModel scopeModel)
	{
		_scopeModel = scopeModel;
	}

	public BoosterX.Core.ScopeModel GetScopeModel2()
	{
		return _scopeModel2;
	}

	public void SetScopeModel2(BoosterX.Core.ScopeModel scopeModel)
	{
		_scopeModel2 = scopeModel;
	}

	public IReadOnlyDictionary<AmdPboControl, BoosterX.Core.ScopeModel> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<AmdPboControl, BoosterX.Core.ScopeModel> map)
	{
		_readOnlyDictionary = map;
	}

	public IReadOnlyDictionary<string, BoosterX.Core.ScopeModel> GetReadOnlyDictionary2()
	{
		return _readOnlyDictionary2;
	}

	public void SetReadOnlyDictionary2(IReadOnlyDictionary<string, BoosterX.Core.ScopeModel> map)
	{
		_readOnlyDictionary2 = map;
	}

	internal bool Validate()
	{
		return GetText() != "UnavailableNoReliableReader";
	}

	internal static ScopeModel GetInstance()
	{
		return _scopeModel3;
	}
}
