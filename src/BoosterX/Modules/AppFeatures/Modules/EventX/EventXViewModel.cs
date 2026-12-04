using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.EventX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.EventX;

internal sealed class EventXViewModel : ObservableViewModelBase
{
	private readonly XmlService2 _xmlService2;

	private readonly DateTimeOffset _periodText;

	private CancellationTokenSource _cts;

	private bool _isEnabled;

	private bool _hasNoResults;

	private bool _isBusy;

	private bool _hasError;

	private string _statusText;

	private string _errorMessage;

	private string _partialWarning;

	private int _criticalCount;

	private int _attentionCount;

	private int _informationalCount;

	private string _knowledgeSearch;

	private readonly TitleModel[] _knowledgeEntries = EventXHelper.GetCategoryModel().Select((CategoryModel categoryModel7) => new TitleModel(categoryModel7)).ToArray();

	public ObservableCollection<KnowledgeModel> Incidents { get; } = new ObservableCollection<KnowledgeModel>();


	public string KnowledgeSearch
	{
		get
		{
			return _knowledgeSearch;
		}
		set
		{
			SetProperty(ref _knowledgeSearch, value, "KnowledgeSearch", null, new string[2] { "KnowledgeEntries", "HasNoKnowledgeMatches" });
		}
	}

	public IEnumerable<TitleModel> KnowledgeEntries => _knowledgeEntries.Where(IsValidTitleModel);

	public bool HasNoKnowledgeMatches => !KnowledgeEntries.Any();

	public bool KnowledgeUnavailable => _knowledgeEntries.Length == 0;

	public string KnowledgeCountText => string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("EventXKbCatalogCount"), _knowledgeEntries.Length, EventXHelper.GetCategoryModel().Count((CategoryModel categoryModel8) => categoryModel8.Rule != null));

	public ICommand AnalyzeCommand { get; }

	public ICommand CancelCommand { get; }

	public string PeriodText => string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("EventXPeriodSinceBoot"), _periodText.LocalDateTime.ToString("g", CultureInfo.CurrentCulture));

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		private set
		{
			SetProperty(ref _isBusy, value, "IsBusy", CommandManager.InvalidateRequerySuggested, new string[3] { "HasResults", "HasNoResults", "ShowInitialState" });
		}
	}

	public bool HasError
	{
		get
		{
			return _hasError;
		}
		private set
		{
			SetProperty(ref _hasError, value, "HasError", null, new string[1] { "ShowInitialState" });
		}
	}

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		private set
		{
			SetProperty(ref _statusText, value, "StatusText", null, Array.Empty<string>());
		}
	}

	public string ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		private set
		{
			SetProperty(ref _errorMessage, value, "ErrorMessage", null, Array.Empty<string>());
		}
	}

	public string PartialWarning
	{
		get
		{
			return _partialWarning;
		}
		private set
		{
			SetProperty(ref _partialWarning, value, "PartialWarning", null, new string[1] { "HasPartialWarning" });
		}
	}

	public bool HasPartialWarning => !string.IsNullOrWhiteSpace(PartialWarning);

	public int CriticalCount
	{
		get
		{
			return _criticalCount;
		}
		private set
		{
			SetProperty(ref _criticalCount, value, "CriticalCount", null, Array.Empty<string>());
		}
	}

	public int AttentionCount
	{
		get
		{
			return _attentionCount;
		}
		private set
		{
			SetProperty(ref _attentionCount, value, "AttentionCount", null, Array.Empty<string>());
		}
	}

	public int InformationalCount
	{
		get
		{
			return _informationalCount;
		}
		private set
		{
			SetProperty(ref _informationalCount, value, "InformationalCount", null, Array.Empty<string>());
		}
	}

	public bool HasResults
	{
		get
		{
			if (!IsBusy && !HasError)
			{
				return Incidents.Count > 0;
			}
			return false;
		}
	}

	public bool HasNoResults
	{
		get
		{
			if (!IsBusy && _hasNoResults && !HasError)
			{
				return Incidents.Count == 0;
			}
			return false;
		}
	}

	public bool ShowInitialState
	{
		get
		{
			if (!IsBusy && !_hasNoResults)
			{
				return !HasError;
			}
			return false;
		}
	}

	internal EventXViewModel()
		: this(new XmlService2(), SystemManagerHelper10.GetDateTimeOffset())
	{
	}

	internal EventXViewModel(XmlService2 xmlService2, DateTimeOffset timestamp)
	{
		_xmlService2 = xmlService2 ?? throw new ArgumentNullException("reader");
		_periodText = timestamp;
		AnalyzeCommand = new RelayCommand(ExecuteAnalyze, CanExecuteAnalyze);
		CancelCommand = new RelayCommand(ExecuteCancel, CanExecuteCancel);
		StatusText = LocalizationService.GetString("EventXReadyStatus");
	}

	internal async Task UpdateAsync3()
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			await AnalyzeAsync();
		}
	}

	internal async Task AnalyzeAsync()
	{
		if (IsBusy)
		{
			return;
		}
		_cts?.Dispose();
		_cts = new CancellationTokenSource();
		CancellationToken cancellationToken = _cts.Token;
		IsBusy = true;
		HasError = false;
		ErrorMessage = null;
		PartialWarning = null;
		StatusText = LocalizationService.GetString("EventXReadingStatus");
		try
		{
			ByteManager3Manager byteManager3Manager = await Task.Run(() => _xmlService2.ResolveByteManager3Manager(_periodText, cancellationToken), cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			StatusText = LocalizationService.GetString("EventXAnalyzingStatus");
			IncidentsModel incidentsModel = await Task.Run(() => ModuleNameHelper.ResolveIncidentsModel(byteManager3Manager.GetReadOnlyList()), cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			Incidents.Clear();
			foreach (BoosterX.Core.KnowledgeModel incident in incidentsModel.Incidents)
			{
				Incidents.Add(new KnowledgeModel(incident));
			}
			_hasNoResults = true;
			RunAction2();
			StatusText = ((Incidents.Count == 0) ? LocalizationService.GetString("EventXNoEventsStatus") : string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("EventXCompletedStatus"), incidentsModel.GetNumber(), Incidents.Count));
			if (byteManager3Manager.GetReadOnlyList2().Count > 0)
			{
				PartialWarning = string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("EventXPartialWarning"), string.Join(", ", byteManager3Manager.GetReadOnlyList2().Select(KnowledgeModel.FormatText)));
			}
			if (byteManager3Manager.GetNumber() > 0)
			{
				string text = string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("EventXSkippedRecords"), byteManager3Manager.GetNumber());
				PartialWarning = (string.IsNullOrWhiteSpace(PartialWarning) ? text : (PartialWarning + " " + text));
			}
		}
		catch (OperationCanceledException)
		{
			StatusText = LocalizationService.GetString("EventXCancelledStatus");
		}
		catch (Exception exception)
		{
			_hasNoResults = false;
			HasError = true;
			ErrorMessage = LocalizationService.GetString("EventXReadError");
			StatusText = LocalizationService.GetString("EventXFailedStatus");
			AppLogger.Error("[EventX] Event analysis failed", exception);
		}
		finally
		{
			IsBusy = false;
			RunActionString(new string[3] { "HasResults", "HasNoResults", "ShowInitialState" });
		}
	}

	internal void Cancel()
	{
		_cts?.Cancel();
	}

	private void RunAction2()
	{
		CriticalCount = Incidents.Count((KnowledgeModel knowledgeModel9) => knowledgeModel9.GetEventXSeverity() == EventXSeverity.Critical);
		AttentionCount = Incidents.Count((KnowledgeModel knowledgeModel10) => knowledgeModel10.GetEventXSeverity() == EventXSeverity.Attention);
		InformationalCount = Incidents.Count((KnowledgeModel knowledgeModel11) => knowledgeModel11.GetEventXSeverity() == EventXSeverity.Informational);
		RunActionString(new string[2] { "HasResults", "HasNoResults" });
	}

	private void ExecuteAnalyze(object value)
	{
		AnalyzeAsync();
	}

	private bool CanExecuteAnalyze(object value)
	{
		return !IsBusy;
	}

	private void ExecuteCancel(object value)
	{
		Cancel();
	}

	private bool CanExecuteCancel(object value)
	{
		return IsBusy;
	}

	private bool IsValidTitleModel(TitleModel titleModel)
	{
		return titleModel.Validate(KnowledgeSearch);
	}
}
