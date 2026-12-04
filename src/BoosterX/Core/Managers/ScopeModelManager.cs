using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class ScopeModelManager
{
	private BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.ScopeModel _scopeModel = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.ScopeModel.GetInstance();

	private BoosterXCurrentBootJournalService _boosterXCurrentBootJournalService;

	private SourceModel3 _sourceModel3;

	private SingleManager2 _singleManager2;

	public BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.ScopeModel GetScopeModel()
	{
		return _scopeModel;
	}

	public void SetScopeModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.ScopeModel scopeModel)
	{
		_scopeModel = scopeModel;
	}

	public BoosterXCurrentBootJournalService GetBoosterXCurrentBootJournalService()
	{
		return _boosterXCurrentBootJournalService;
	}

	public void SetBoosterXCurrentBootJournalService(BoosterXCurrentBootJournalService input)
	{
		_boosterXCurrentBootJournalService = input;
	}

	public SourceModel3 GetSourceModel3()
	{
		return _sourceModel3;
	}

	public void SetSourceModel3(SourceModel3 sourceModel3)
	{
		_sourceModel3 = sourceModel3;
	}

	public SingleManager2 GetSingleManager2()
	{
		return _singleManager2;
	}

	public void SetSingleManager2(SingleManager2 singleManager2)
	{
		_singleManager2 = singleManager2;
	}
}
