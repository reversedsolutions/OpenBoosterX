using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CanRunSmokeModel
{
	private Guid _guid;

	private NameModel19 _nameModel19;

	private NormalizedCoreIndexModelManager _normalizedCoreIndexModelManager;

	private BaselineModel _baselineModel;

	private SingleManager3 _singleManager3;

	private IReadOnlyList<CommandModelManager> _items = Array.Empty<CommandModelManager>();

	private string _text;

	public BoosterX.UI.PassedMode Status { get; set; }

	public bool CanRunSmoke
	{
		get
		{
			if (Status == BoosterX.UI.PassedMode.Passed)
			{
				BaselineModel baselineModel = GetBaselineModel();
				if (baselineModel != null && baselineModel.Validate() && GetSingleManager3() != null)
				{
					NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = GetNormalizedCoreIndexModelManager();
					if (normalizedCoreIndexModelManager == null)
					{
						return false;
					}
					return normalizedCoreIndexModelManager.GetReadOnlyList().Count > 0;
				}
			}
			return false;
		}
	}

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public NameModel19 GetNameModel19()
	{
		return _nameModel19;
	}

	public void SetNameModel19(NameModel19 nameModel19)
	{
		_nameModel19 = nameModel19;
	}

	public NormalizedCoreIndexModelManager GetNormalizedCoreIndexModelManager()
	{
		return _normalizedCoreIndexModelManager;
	}

	public void SetNormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input)
	{
		_normalizedCoreIndexModelManager = input;
	}

	public BaselineModel GetBaselineModel()
	{
		return _baselineModel;
	}

	public void SetBaselineModel(BaselineModel baselineModel)
	{
		_baselineModel = baselineModel;
	}

	public SingleManager3 GetSingleManager3()
	{
		return _singleManager3;
	}

	public void SetSingleManager3(SingleManager3 singleManager3)
	{
		_singleManager3 = singleManager3;
	}

	public IReadOnlyList<CommandModelManager> GetReadOnlyList()
	{
		return _items;
	}

	public void SetCommandModelManager(IReadOnlyList<CommandModelManager> items)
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

	public int CalculateValue()
	{
		return GetNormalizedCoreIndexModelManager()?.CreateGroupModel().Select((GroupModel groupModel3) => groupModel3.Group).Distinct()
			.Count() ?? 0;
	}

	public int CalculateValue2()
	{
		NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = GetNormalizedCoreIndexModelManager();
		if (normalizedCoreIndexModelManager == null || !normalizedCoreIndexModelManager.GetReadOnlyList().All((NormalizedCoreIndexModel normalizedCore4) => normalizedCore4.CcdIndex.HasValue))
		{
			return 0;
		}
		return GetNormalizedCoreIndexModelManager().GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore5) => normalizedCore5.CcdIndex.Value).Distinct()
			.Count();
	}

	public int CalculateValue3()
	{
		return GetReadOnlyList().Count;
	}
}
