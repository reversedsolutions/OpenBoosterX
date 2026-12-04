using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CurveOptimizer;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdAutoCoService
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LocalClosure
	{
		public AmdAutoCoService AmdAutoCoService;

		public CoresItem CoresItem;

		public Dictionary<string, int> Cache;

		public NormalizedCoreIndexModel NormalizedCoreIndexModel;

		public int Count;
	}

	internal sealed class ValueItem
	{
		private readonly Func<string> _factory;

		private readonly string _name;

		public string Value { get; }

		private ValueItem(Func<string> selector, string text, string text2)
		{
			_factory = selector;
			_name = text;
			Value = text2;
		}

		public static ValueItem Create(Func<string> selector)
		{
			string text = selector();
			if (string.IsNullOrWhiteSpace(text))
			{
				throw ResolveStateItem("AutoCoConditionsFingerprintUnavailable");
			}
			return new ValueItem(selector, text, text);
		}

		public void RunAction()
		{
			string text = _factory();
			if (string.IsNullOrWhiteSpace(text) || !string.Equals(text, _name, StringComparison.Ordinal))
			{
				throw ResolveStateItem("AutoCoConditionsChanged");
			}
		}

		private static StateItem ResolveStateItem(string value)
		{
			return AmdAutoCoService.ResolveStateItem(NotStartedMode.Blocked, value, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
		}
	}

	private sealed class StateItem : Exception
	{
		private string _text;

		private bool _flag;

		private bool _flag2;

		private bool _flag3;

		public NotStartedMode State { get; set; }

		public BeforeDispatchMode Scope { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public bool GetFlag2()
		{
			return _flag2;
		}

		public void SetFlagBoolean(bool enabled)
		{
			_flag2 = enabled;
		}

		public bool GetFlag3()
		{
			return _flag3;
		}

		public void SetFlag2(bool enabled)
		{
			_flag3 = enabled;
		}
	}

	internal sealed class SubEntry
	{
		private ClassificationModel _classificationModel;

		private ClassificationModel _classificationModel2;

		private IReadOnlyList<ClassificationModel> _readOnlyList = Array.Empty<ClassificationModel>();

		public ClassificationModel GetClassificationModel()
		{
			return _classificationModel;
		}

		public void SetClassificationModel(ClassificationModel classificationModel)
		{
			_classificationModel = classificationModel;
		}

		public ClassificationModel GetClassificationModel2()
		{
			return _classificationModel2;
		}

		public void SetClassificationModel2(ClassificationModel classificationModel)
		{
			_classificationModel2 = classificationModel;
		}

		public IReadOnlyList<ClassificationModel> GetReadOnlyList()
		{
			return _readOnlyList;
		}

		public void SetClassificationModel3(IReadOnlyList<ClassificationModel> items)
		{
			_readOnlyList = items;
		}
	}

	internal sealed class SubEntry2
	{
		private SubEntry _subEntry;

		private Kind _kind;

		public SubEntry GetSubEntry()
		{
			return _subEntry;
		}

		public void SetSubEntry(SubEntry subEntry)
		{
			_subEntry = subEntry;
		}

		public Kind GetKind()
		{
			return _kind;
		}

		public void SetKind(Kind kind)
		{
			_kind = kind;
		}
	}

	internal sealed class ProgressItem
	{
		private CpuNameModel _cpuNameModel;

		private NormalizedCoreIndexModelManager _normalizedCoreIndexModelManager;

		private AmdAutoCoOption _amdAutoCoOption;

		private bool _flag;

		private bool _flag2;

		private bool _flag3;

		private ProgressEntry _progressEntry;

		public IProgress<StateModel9> Progress { get; set; }

		public CpuNameModel GetCpuNameModel()
		{
			return _cpuNameModel;
		}

		public void SetCpuNameModel(CpuNameModel cpuNameModel)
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

		public AmdAutoCoOption GetAmdAutoCoOption()
		{
			return _amdAutoCoOption;
		}

		public void SetAmdAutoCoOption(AmdAutoCoOption amdAutoCoOption)
		{
			_amdAutoCoOption = amdAutoCoOption;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public bool GetFlag2()
		{
			return _flag2;
		}

		public void SetFlagBoolean(bool enabled)
		{
			_flag2 = enabled;
		}

		public bool GetFlag3()
		{
			return _flag3;
		}

		public void SetFlag2(bool enabled)
		{
			_flag3 = enabled;
		}

		public ProgressEntry GetProgressEntry()
		{
			return _progressEntry;
		}

		public void SetProgressEntry(ProgressEntry progressEntry)
		{
			_progressEntry = progressEntry;
		}
	}

	internal enum Kind
	{
		MeaningfulGain,
		Indistinguishable,
		Regression,
		EvidenceInsufficient
	}

	internal sealed class CoresItem
	{
		private AmdAutoCoOption _amdAutoCoOption;

		private bool _flag;

		private bool _flag2;

		private readonly HashSet<LegacyMode> _hashSet = new HashSet<LegacyMode>();

		private bool _flag3;

		private UInt32Entry2 _uInt32Entry2;

		private readonly CoreItem16 _coreItem16 = new CoreItem16();

		private ClassificationModel _classificationModel;

		private Guid _guid;

		private CpuNameModel _cpuNameModel;

		private NormalizedCoreIndexModelManager _normalizedCoreIndexModelManager;

		private List<NormalizedCoreIndexModel> _list = new List<NormalizedCoreIndexModel>();

		private Zen3Mode _zen3Mode;

		private string _text;

		private string _text2;

		private bool _flag4;

		private AmdAutoCoOption _amdAutoCoOption2;

		private VerifiedComputationFailuModel _verifiedComputationFailuModel;

		private ProgressEntry _progressEntry;

		private DateTime _dateTime;

		private DateTime _dateTime2;

		private int? _nullable;

		private bool _flag5;

		private StagesModel _stagesModel;

		private Dictionary<string, int> _dictionary = new Dictionary<string, int>();

		private Dictionary<string, int> _dictionary2 = new Dictionary<string, int>();

		private Dictionary<string, int> _dictionary3 = new Dictionary<string, int>();

		private List<int> _list2 = new List<int>();

		private IReadOnlyList<int> _readOnlyList = Array.Empty<int>();

		private Dictionary<int, int> _dictionary4 = new Dictionary<int, int>();

		private List<int> _list3 = new List<int>();

		private int _number;

		private string _text3;

		private bool _flag6;

		private List<int> _list4 = new List<int>();

		private Dictionary<string, int> _dictionary5 = new Dictionary<string, int>();

		private Dictionary<int, int> _dictionary6 = new Dictionary<int, int>();

		private List<int> _list5 = new List<int>();

		private int _number2;

		private string _text4;

		private HashSet<int> _hashSet2 = new HashSet<int>();

		private readonly List<CandidateModel> _list6 = new List<CandidateModel>();

		private readonly List<Dictionary<string, int>> _list7 = new List<Dictionary<string, int>>();

		private readonly Dictionary<string, IReadOnlyList<ClassificationModel>> _dictionary7 = new Dictionary<string, IReadOnlyList<ClassificationModel>>();

		private readonly Dictionary<string, IReadOnlyList<ClassificationModel>> _dictionary8 = new Dictionary<string, IReadOnlyList<ClassificationModel>>();

		private readonly Dictionary<string, IReadOnlyList<ClassificationModel>> _dictionary9 = new Dictionary<string, IReadOnlyList<ClassificationModel>>();

		private int _number3;

		private double _amount;

		private LegacyMode _legacyMode;

		private int _number4;

		private Dictionary<string, int> _dictionary10 = new Dictionary<string, int>();

		private ValueItem _valueItem;

		private string _text5;

		private bool _flag7;

		private bool _flag8;

		private int _number5;

		private int _number6;

		private bool _flag9;

		private bool _flag10;

		private bool _flag11;

		private bool _flag12;

		private double? _nullable2;

		private DateTime _dateTime3;

		private bool _flag13;

		private bool _flag14;

		private Dictionary<string, int> _dictionary11 = new Dictionary<string, int>();

		private Dictionary<string, int> _dictionary12 = new Dictionary<string, int>();

		private readonly List<int> _list8 = new List<int>();

		private List<int> _list9 = new List<int>();

		private readonly Dictionary<int, StagesModel> _dictionary13 = new Dictionary<int, StagesModel>();

		private StagesModel _stagesModel2;

		public List<RecommendedValueModel> Cores { get; set; } = new List<RecommendedValueModel>();


		public IProgress<StateModel9> Progress { get; set; }

		public AmdAutoCoOption GetAmdAutoCoOption()
		{
			return _amdAutoCoOption;
		}

		public void SetAmdAutoCoOption(AmdAutoCoOption amdAutoCoOption)
		{
			_amdAutoCoOption = amdAutoCoOption;
		}

		public int CalculateValue()
		{
			return BitConverter.ToInt32(GetGuid().ToByteArray(), 0) & 0x7FFFFFFF;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public bool GetFlag2()
		{
			return _flag2;
		}

		public void SetFlagBoolean(bool enabled)
		{
			_flag2 = enabled;
		}

		public HashSet<LegacyMode> GetHashSet()
		{
			return _hashSet;
		}

		public bool GetFlag3()
		{
			return _flag3;
		}

		public void SetFlag2(bool enabled)
		{
			_flag3 = enabled;
		}

		public UInt32Entry2 GetUInt32Entry2()
		{
			return _uInt32Entry2;
		}

		public void SetUInt32Entry2(UInt32Entry2 uInt32Entry2)
		{
			_uInt32Entry2 = uInt32Entry2;
		}

		public CoreItem16 GetCoreItem16()
		{
			return _coreItem16;
		}

		public ClassificationModel GetClassificationModel()
		{
			return _classificationModel;
		}

		public void SetClassificationModel(ClassificationModel classificationModel)
		{
			_classificationModel = classificationModel;
		}

		public Guid GetGuid()
		{
			return _guid;
		}

		public void SetGuid(Guid id)
		{
			_guid = id;
		}

		public CpuNameModel GetCpuNameModel()
		{
			return _cpuNameModel;
		}

		public void SetCpuNameModel(CpuNameModel cpuNameModel)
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

		public List<NormalizedCoreIndexModel> GetList()
		{
			return _list;
		}

		public void SetNormalizedCoreIndexModel(List<NormalizedCoreIndexModel> items)
		{
			_list = items;
		}

		public Zen3Mode GetZen3Mode()
		{
			return _zen3Mode;
		}

		public void SetZen3Mode(Zen3Mode zen3Mode)
		{
			_zen3Mode = zen3Mode;
		}

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public bool GetFlag4()
		{
			return _flag4;
		}

		public void SetFlag3(bool enabled)
		{
			_flag4 = enabled;
		}

		public AmdAutoCoOption GetAmdAutoCoOption2()
		{
			return _amdAutoCoOption2;
		}

		public void SetAmdAutoCoOption2(AmdAutoCoOption amdAutoCoOption)
		{
			_amdAutoCoOption2 = amdAutoCoOption;
		}

		public VerifiedComputationFailuModel GetVerifiedComputationFailuModel()
		{
			return _verifiedComputationFailuModel;
		}

		public void SetVerifiedComputationFailuModel(VerifiedComputationFailuModel input)
		{
			_verifiedComputationFailuModel = input;
		}

		public ProgressEntry GetProgressEntry()
		{
			return _progressEntry;
		}

		public void SetProgressEntry(ProgressEntry progressEntry)
		{
			_progressEntry = progressEntry;
		}

		public DateTime GetDateTime()
		{
			return _dateTime;
		}

		public void SetDateTime(DateTime timestamp)
		{
			_dateTime = timestamp;
		}

		public DateTime GetDateTime2()
		{
			return _dateTime2;
		}

		public void SetDateTime2(DateTime timestamp)
		{
			_dateTime2 = timestamp;
		}

		public int? GetNullable()
		{
			return _nullable;
		}

		public void SetNullable(int? value)
		{
			_nullable = value;
		}

		public bool GetFlag5()
		{
			return _flag5;
		}

		public void SetFlag4(bool enabled)
		{
			_flag5 = enabled;
		}

		public StagesModel GetStagesModel()
		{
			return _stagesModel;
		}

		public void SetStagesModel(StagesModel stagesModel)
		{
			_stagesModel = stagesModel;
		}

		public Dictionary<string, int> GetDictionary()
		{
			return _dictionary;
		}

		public void SetDictionary(Dictionary<string, int> map)
		{
			_dictionary = map;
		}

		public Dictionary<string, int> GetDictionary2()
		{
			return _dictionary2;
		}

		public void SetDictionary2(Dictionary<string, int> map)
		{
			_dictionary2 = map;
		}

		public Dictionary<string, int> GetDictionary3()
		{
			return _dictionary3;
		}

		public void SetDictionary3(Dictionary<string, int> map)
		{
			_dictionary3 = map;
		}

		public List<int> GetList2()
		{
			return _list2;
		}

		public void SetList(List<int> items)
		{
			_list2 = items;
		}

		public IReadOnlyList<int> GetReadOnlyList()
		{
			return _readOnlyList;
		}

		public void SetReadOnlyList(IReadOnlyList<int> items)
		{
			_readOnlyList = items;
		}

		public Dictionary<int, int> GetDictionary4()
		{
			return _dictionary4;
		}

		public void SetDictionary4(Dictionary<int, int> map)
		{
			_dictionary4 = map;
		}

		public List<int> GetList3()
		{
			return _list3;
		}

		public void SetListInt32(List<int> items)
		{
			_list3 = items;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}

		public bool GetFlag6()
		{
			return _flag6;
		}

		public void SetFlag5(bool enabled)
		{
			_flag6 = enabled;
		}

		public List<int> GetList4()
		{
			return _list4;
		}

		public void SetList2(List<int> items)
		{
			_list4 = items;
		}

		public Dictionary<string, int> GetDictionary5()
		{
			return _dictionary5;
		}

		public void SetDictionary5(Dictionary<string, int> map)
		{
			_dictionary5 = map;
		}

		public Dictionary<int, int> GetDictionary6()
		{
			return _dictionary6;
		}

		public void SetDictionary6(Dictionary<int, int> map)
		{
			_dictionary6 = map;
		}

		public List<int> GetList5()
		{
			return _list5;
		}

		public void SetList3(List<int> items)
		{
			_list5 = items;
		}

		public int GetNumber2()
		{
			return _number2;
		}

		public void SetNumberInt32(int value)
		{
			_number2 = value;
		}

		public string GetText4()
		{
			return _text4;
		}

		public void SetText3(string value)
		{
			_text4 = value;
		}

		public HashSet<int> GetHashSet2()
		{
			return _hashSet2;
		}

		public void SetHashSet(HashSet<int> set)
		{
			_hashSet2 = set;
		}

		public List<CandidateModel> GetList6()
		{
			return _list6;
		}

		public List<Dictionary<string, int>> GetList7()
		{
			return _list7;
		}

		public Dictionary<string, IReadOnlyList<ClassificationModel>> GetDictionary7()
		{
			return _dictionary7;
		}

		public Dictionary<string, IReadOnlyList<ClassificationModel>> GetDictionary8()
		{
			return _dictionary8;
		}

		public Dictionary<string, IReadOnlyList<ClassificationModel>> GetDictionary9()
		{
			return _dictionary9;
		}

		public int GetNumber3()
		{
			return _number3;
		}

		public void SetNumber2(int value)
		{
			_number3 = value;
		}

		public double GetAmount()
		{
			return _amount;
		}

		public void SetAmount(double value)
		{
			_amount = value;
		}

		public LegacyMode GetLegacyMode()
		{
			return _legacyMode;
		}

		public void SetLegacyMode(LegacyMode legacyMode)
		{
			_legacyMode = legacyMode;
		}

		public int GetNumber4()
		{
			return _number4;
		}

		public void SetNumber3(int value)
		{
			_number4 = value;
		}

		public Dictionary<string, int> GetDictionary10()
		{
			return _dictionary10;
		}

		public void SetDictionary7(Dictionary<string, int> map)
		{
			_dictionary10 = map;
		}

		public ValueItem GetValueItem()
		{
			return _valueItem;
		}

		public void SetValueItem(ValueItem valueItem)
		{
			_valueItem = valueItem;
		}

		public string GetText5()
		{
			return _text5;
		}

		public void SetText4(string value)
		{
			_text5 = value;
		}

		public bool GetFlag7()
		{
			return _flag7;
		}

		public void SetFlag6(bool enabled)
		{
			_flag7 = enabled;
		}

		public bool GetFlag8()
		{
			return _flag8;
		}

		public void SetFlag7(bool enabled)
		{
			_flag8 = enabled;
		}

		public int GetNumber5()
		{
			return _number5;
		}

		public void SetNumber4(int value)
		{
			_number5 = value;
		}

		public int GetNumber6()
		{
			return _number6;
		}

		public void SetNumber5(int value)
		{
			_number6 = value;
		}

		public bool GetFlag9()
		{
			return _flag9;
		}

		public void SetFlag8(bool enabled)
		{
			_flag9 = enabled;
		}

		public bool GetFlag10()
		{
			return _flag10;
		}

		public void SetFlag9(bool enabled)
		{
			_flag10 = enabled;
		}

		public bool GetFlag11()
		{
			return _flag11;
		}

		public void SetFlag10(bool enabled)
		{
			_flag11 = enabled;
		}

		public bool GetFlag12()
		{
			return _flag12;
		}

		public void SetFlag11(bool enabled)
		{
			_flag12 = enabled;
		}

		public double? GetNullable2()
		{
			return _nullable2;
		}

		public void SetNullableDouble(double? value)
		{
			_nullable2 = value;
		}

		public DateTime GetDateTime3()
		{
			return _dateTime3;
		}

		public void SetDateTime3(DateTime timestamp)
		{
			_dateTime3 = timestamp;
		}

		public bool GetFlag13()
		{
			return _flag13;
		}

		public void SetFlag12(bool enabled)
		{
			_flag13 = enabled;
		}

		public bool GetFlag14()
		{
			return _flag14;
		}

		public void SetFlag13(bool enabled)
		{
			_flag14 = enabled;
		}

		public Dictionary<string, int> GetDictionary11()
		{
			return _dictionary11;
		}

		public void SetDictionary8(Dictionary<string, int> map)
		{
			_dictionary11 = map;
		}

		public Dictionary<string, int> GetDictionary12()
		{
			return _dictionary12;
		}

		public void SetDictionary9(Dictionary<string, int> map)
		{
			_dictionary12 = map;
		}

		public List<int> GetList8()
		{
			return _list8;
		}

		public List<int> GetList9()
		{
			return _list9;
		}

		public void SetList4(List<int> items)
		{
			_list9 = items;
		}

		public Dictionary<int, StagesModel> GetDictionary13()
		{
			return _dictionary13;
		}

		public StagesModel GetStagesModel2()
		{
			return _stagesModel2;
		}

		public void SetStagesModel2(StagesModel stagesModel)
		{
			_stagesModel2 = stagesModel;
		}
	}

	private readonly ScreenPassedService _screenPassedService;

	private readonly AlgorithmVersionModel _algorithmVersionModel;

	private readonly Func<IReadOnlyList<ControlModel>, CancellationToken, Task<GuidManager>> _factory;

	private readonly Func<IReadOnlyList<ControlModel>, CancellationToken, Task<GuidManager>> _factory2;

	private readonly Func<CoreModel2, CancellationToken, Task<ClassificationModel>> _factory3;

	private readonly SessionService _sessionService;

	private readonly Func<string> _factory4;

	private readonly Func<ValidationEnvironmentModel> _factory5;

	private readonly AmdProfileService _amdProfileService;

	private readonly string _name;

	private readonly Func<BootIdentityModel2> _factory6;

	private readonly VersionModel15 _versionModel15;

	private readonly Func<string> _factory7;

	private readonly Func<CpuNameModel, NormalizedCoreIndexModelManager, CSummitCPUModeManager> _factory8;

	private readonly Func<string> _factory9;

	private readonly DictionaryEntry4 _dictionaryEntry4 = new DictionaryEntry4();

	private int _count;

	private string _text;

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	internal AmdAutoCoService(ScreenPassedService screenPassedService, Func<IReadOnlyList<ControlModel>, CancellationToken, Task<GuidManager>> selector, Func<CoreModel2, CancellationToken, Task<ClassificationModel>> selector2, SessionService sessionService, Func<string> selector3, Func<ValidationEnvironmentModel> selector4, AmdProfileService amdProfileService = null, string text7 = null, Func<BootIdentityModel2> selector5 = null, VersionModel15 versionModel15 = null, Func<string> selector6 = null, Func<CpuNameModel, NormalizedCoreIndexModelManager, CSummitCPUModeManager> selector7 = null, AlgorithmVersionModel algorithmVersionModel = null, Func<string> selector8 = null, Func<IReadOnlyList<ControlModel>, CancellationToken, Task<GuidManager>> selector9 = null)
	{
		_screenPassedService = screenPassedService ?? throw new ArgumentNullException("planner");
		_factory = selector ?? throw new ArgumentNullException("apply");
		_factory2 = selector9 ?? _factory;
		_factory3 = selector2 ?? throw new ArgumentNullException("validate");
		_sessionService = sessionService ?? throw new ArgumentNullException("journal");
		_factory4 = selector3 ?? throw new ArgumentNullException("getBootIdentity");
		_factory5 = selector4 ?? throw new ArgumentNullException("getEnvironment");
		_amdProfileService = amdProfileService;
		_name = text7;
		_factory6 = selector5;
		_factory7 = selector6;
		_factory8 = selector7 ?? ((Func<CpuNameModel, NormalizedCoreIndexModelManager, CSummitCPUModeManager>)((CpuNameModel cpuNameModel130, NormalizedCoreIndexModelManager input1130P1) => AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel130, input1130P1, null).First((CSummitCPUModeManager cSummitCPUMode131) => cSummitCPUMode131.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore)));
		_factory9 = selector8;
		_versionModel15 = versionModel15 ?? VersionModel15.GetInstance();
		_versionModel15.RunAction();
		algorithmVersionModel?.RunAction();
		_algorithmVersionModel = algorithmVersionModel;
		if (algorithmVersionModel != null)
		{
			_screenPassedService = new ScreenPassedService(algorithmVersionModel.ResolveAmdAutoCoSearchPolicyService(_versionModel15.GetFlag5()));
		}
	}

	private AlgorithmVersionModel GetAlgorithmVersionModel()
	{
		return _algorithmVersionModel ?? AlgorithmVersionModelHelper.ResolveAlgorithmVersionModel(AmdAutoCoPreset.Recommended);
	}

	internal Task<CoresModel> ResolveCoresModelAsync(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, AmdAutoCoOption amdAutoCoOption, bool flag3, IProgress<StateModel9> progress, CancellationToken cancellationToken, ProgressEntry progressEntry)
	{
		ProgressItem progressItem = new ProgressItem();
		progressItem.SetCpuNameModel(cpuNameModel);
		progressItem.SetNormalizedCoreIndexModelManager(input1);
		progressItem.SetAmdAutoCoOption(amdAutoCoOption);
		progressItem.SetFlag(flag3);
		progressItem.Progress = progress;
		progressItem.SetProgressEntry(progressEntry);
		progressItem.SetFlagBoolean(enabled: false);
		return RunSynchronizedAsync(progressItem, cancellationToken);
	}

	internal Task<CoresModel> ResolveCoresModelAsyncCpuNameModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, AmdAutoCoOption amdAutoCoOption, bool flag3, bool flag4, IProgress<StateModel9> progress, CancellationToken cancellationToken)
	{
		ProgressItem progressItem = new ProgressItem();
		progressItem.SetCpuNameModel(cpuNameModel);
		progressItem.SetNormalizedCoreIndexModelManager(input1);
		progressItem.SetAmdAutoCoOption(amdAutoCoOption);
		progressItem.SetFlag(flag4);
		progressItem.Progress = progress;
		progressItem.SetFlagBoolean(enabled: true);
		progressItem.SetFlag2(flag3);
		return RunSynchronizedAsync(progressItem, cancellationToken);
	}

	private async Task<CoresModel> RunSynchronizedAsync(ProgressItem progressItem, CancellationToken cancellationToken)
	{
		bool flag = false;
		Guid? value = AmdOperationHelper._asyncLocal.Value;
		try
		{
			try
			{
				if (!(await _semaphore.WaitAsync(0, cancellationToken)))
				{
					return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AnotherAutoCoSessionIsRunning", progressItem.GetFlag());
				}
				flag = true;
				_count = 0;
			}
			catch (OperationCanceledException)
			{
				CoresModel coresModel = new CoresModel();
				coresModel.State = NotStartedMode.Cancelled;
				coresModel.SetText2("CancelledBeforeDispatch");
				coresModel.SetBeforeDispatchMode(BeforeDispatchMode.BeforeDispatch);
				coresModel.SetAmdWindowsValidationScope(AmdWindowsValidationScope.Incomplete);
				coresModel.SetFlag4(progressItem.GetFlag());
				return coresModel;
			}
			return await CancelOperationAsync(progressItem, cancellationToken);
		}
		finally
		{
			AmdOperationHelper._asyncLocal.Value = value;
			if (flag)
			{
				_semaphore.Release();
			}
		}
	}

	private async Task<CoresModel> CancelOperationAsync(ProgressItem progressItem, CancellationToken cancellationToken)
	{
		if (progressItem.GetCpuNameModel() != null)
		{
			NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = progressItem.GetNormalizedCoreIndexModelManager();
			if (normalizedCoreIndexModelManager == null || normalizedCoreIndexModelManager.GetReadOnlyList().Count != 0)
			{
				if (progressItem.GetFlag() && !AmdPboHardwareQualificationService.Validate())
				{
					return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoSimulationNotAllowedInReleaseBuild", flag2: true);
				}
				if (!progressItem.GetFlag())
				{
					string text = _versionModel15.GetFunc()?.Invoke();
					if (text != null)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, text, flag2: false);
					}
					if (!_versionModel15.GetFlag4() && _versionModel15.GetFunc() == null)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoSessionPolicyActivationClosed", flag2: false);
					}
					CSummitCPUModeManager cSummitCPUModeManager = _factory8(progressItem.GetCpuNameModel(), progressItem.GetNormalizedCoreIndexModelManager());
					if (!cSummitCPUModeManager.GetFlag7() && _versionModel15.GetFunc() == null)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, cSummitCPUModeManager.GetText2() ?? "AmdPboProductCoRuntimeUnqualified", flag2: false);
					}
				}
				if (progressItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore132) => !normalizedCore132.CcdIndex.HasValue || !normalizedCore132.CoreIndexWithinCcd.HasValue || !normalizedCore132.SmuCoreSelector.HasValue))
				{
					return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoCoreSelectorIncomplete", progressItem.GetFlag());
				}
				if (progressItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Count > _versionModel15.GetNumber2())
				{
					return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoSessionCoreBudgetExceeded", progressItem.GetFlag());
				}
				string text2;
				try
				{
					text2 = _factory4();
				}
				catch (Exception ex)
				{
					return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "BootIdentityUnavailable:" + ex.GetType().Name, progressItem.GetFlag());
				}
				if (!string.IsNullOrWhiteSpace(text2) && !string.Equals(text2, "unknown", StringComparison.OrdinalIgnoreCase))
				{
					string text3 = BoosterX.Core.CpuNameModelHelper2.FormatText(progressItem.GetCpuNameModel());
					IDisposable disposable = ((_versionModel15.GetFunc() == null) ? (await AmdOperationHelper.RunSynchronizedAsync(cancellationToken)) : AmdOperationHelper.RunSynchronized("AmdActionAutoCoSession", _versionModel15.GetText()));
					using IDisposable disposable2 = disposable;
					if (disposable2 == null)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AnotherAmdOperationIsRunning", progressItem.GetFlag());
					}
					VerifiedComputationFailuModel verifiedComputationFailuModel;
					try
					{
						verifiedComputationFailuModel = _sessionService.GetVerifiedComputationFailuModel();
					}
					catch (Exception ex2)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, (!(ex2 is BoosterXException2 boosterXException) || boosterXException.GetCurrentMode() != CurrentMode.SchemaUnknown) ? ("AutoCoJournalUnreadable:" + ex2.GetType().Name) : "AutoCoJournalSchemaUnsupported", progressItem.GetFlag());
					}
					if (verifiedComputationFailuModel != null && !verifiedComputationFailuModel.IsSchemaSupported)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoJournalSchemaUnsupported", progressItem.GetFlag());
					}
					if (progressItem.GetFlag2() && verifiedComputationFailuModel != null && verifiedComputationFailuModel.Version != 10)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoJournalSchemaUnsupported", progressItem.GetFlag());
					}
					bool flag;
					if (flag = progressItem.GetFlag2())
					{
						bool flag2;
						switch (verifiedComputationFailuModel?.RestoreStatus)
						{
						case (RestoreStatus)1:
						case (RestoreStatus)3:
							flag2 = true;
							break;
						default:
							flag2 = false;
							break;
						}
						flag = flag2;
					}
					if (flag)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoRestoreRecoveryRequired", progressItem.GetFlag());
					}
					if (progressItem.GetFlag2() && verifiedComputationFailuModel?.Configuration != null && !string.IsNullOrEmpty(verifiedComputationFailuModel.ConfigurationHash) && verifiedComputationFailuModel.ConfigurationHash != verifiedComputationFailuModel.Configuration.Name)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoResumeValidationEvidenceUnavailable", progressItem.GetFlag());
					}
					if (progressItem.GetFlag2() && !string.Equals(verifiedComputationFailuModel?.Configuration?.Name, _algorithmVersionModel?.Name, StringComparison.Ordinal))
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoConfigurationMismatch", progressItem.GetFlag());
					}
					if (verifiedComputationFailuModel != null && verifiedComputationFailuModel.Active)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoSessionAlreadyActive", progressItem.GetFlag());
					}
					if (verifiedComputationFailuModel != null && verifiedComputationFailuModel.ResumeRequired && !progressItem.GetFlag2())
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoExplicitResumeRequired", progressItem.GetFlag());
					}
					_dictionaryEntry4.ResetState(progressItem.GetFlag());
					BootIdentityModel2 bootIdentityModel2 = GetBootIdentityModel2();
					if (_versionModel15.GetFunc() != null && (bootIdentityModel2.BootIdentity != text2 || bootIdentityModel2.CpuKey != text3 || bootIdentityModel2.Values.Count != progressItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Count || progressItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore262) => !bootIdentityModel2.Values.ContainsKey(BootIdentityModel2.FormatTextInt32(normalizedCore262.CcdIndex, normalizedCore262.CoreIndexWithinCcd)))))
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoBaselineVectorIncomplete", progressItem.GetFlag());
					}
					if (bootIdentityModel2.PendingTransaction && !progressItem.GetFlag2())
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoPendingRuntimeTransaction", progressItem.GetFlag());
					}
					if (!progressItem.GetFlag() && _factory6 == null)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoAppliedVectorSourceUnavailable", progressItem.GetFlag());
					}
					if (progressItem.GetFlag2())
					{
						CpuNameModel cpuNameModel = progressItem.GetCpuNameModel();
						NormalizedCoreIndexModelManager normalizedCoreIndexModelManager2 = progressItem.GetNormalizedCoreIndexModelManager();
						VersionModelManager2 versionModelManager = new VersionModelManager2();
						versionModelManager.SetFlag(progressItem.GetFlag3());
						versionModelManager.SetFlagBoolean(progressItem.GetFlag());
						versionModelManager.SetAmdAutoCoOption(progressItem.GetAmdAutoCoOption());
						versionModelManager.SetText(text2);
						versionModelManager.SetVersionModel15(_versionModel15);
						versionModelManager.SetBootIdentityModel2(bootIdentityModel2);
						versionModelManager.SetFlag2(!progressItem.GetFlag() && _factory6 != null);
						versionModelManager.SetCSummitCPUModeManager(_factory8(progressItem.GetCpuNameModel(), progressItem.GetNormalizedCoreIndexModelManager()));
						CanResumeModel canResumeModel = AmdAutoCoRecoveryHelper.ResolveCanResumeModelVerifiedComputationFailuModel(verifiedComputationFailuModel, cpuNameModel, normalizedCoreIndexModelManager2, versionModelManager);
						if (!canResumeModel.CanResume)
						{
							return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, canResumeModel.GetText(), progressItem.GetFlag());
						}
						if (!string.Equals(verifiedComputationFailuModel.BootIdentity, text2, StringComparison.Ordinal))
						{
							string bootIdentity = verifiedComputationFailuModel.BootIdentity;
							_sessionService.EnsureDirectory(new
							{
								SessionId = verifiedComputationFailuModel.SessionId,
								Phase = "ResumeRebasedToSafeD5",
								PreviousBootIdentity = bootIdentity,
								CurrentBootIdentity = text2,
								CandidateCoreIndices = verifiedComputationFailuModel.CandidateCoreIndices,
								CandidateVector = verifiedComputationFailuModel.CandidateVector,
								KnownGoodVector = verifiedComputationFailuModel.KnownGoodVector,
								AppliedVector = bootIdentityModel2.Values,
								ParameterWrites = 0
							});
							verifiedComputationFailuModel.BootIdentity = text2;
							verifiedComputationFailuModel.PreSessionAppliedVector = new BootIdentityModel2
							{
								CpuKey = text3,
								BootIdentity = text2,
								Source = bootIdentityModel2.Source,
								PendingTransaction = false,
								Values = new Dictionary<string, int>(bootIdentityModel2.Values)
							};
							verifiedComputationFailuModel.PreSessionTopology = FormatTextNormalizedCoreIndexModelManager(progressItem.GetNormalizedCoreIndexModelManager());
							verifiedComputationFailuModel.ExpectedAppliedVector = new Dictionary<string, int>(bootIdentityModel2.Values);
							verifiedComputationFailuModel.AppliedVectorFingerprint = bootIdentityModel2.GetText();
							verifiedComputationFailuModel.RecoveryClassification = "CandidateGroupFailedAfterRebootSafeD5Matched";
							verifiedComputationFailuModel.RebootRequired = false;
							verifiedComputationFailuModel.PendingVector.Clear();
							_sessionService.ApplyVerifiedComputationFailuModel(verifiedComputationFailuModel);
						}
					}
					else if (bootIdentityModel2.Values.Count > 0 && _versionModel15.GetFunc() == null && (bootIdentityModel2.BootIdentity != text2 || bootIdentityModel2.CpuKey != text3 || bootIdentityModel2.Values.Count != progressItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Count || progressItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore263) => !bootIdentityModel2.Values.ContainsKey(BootIdentityModel2.FormatTextInt32(normalizedCore263.CcdIndex, normalizedCore263.CoreIndexWithinCcd)))))
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoPreExistingRuntimeVector", progressItem.GetFlag());
					}
					List<NormalizedCoreIndexModel> list = progressItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Where((NormalizedCoreIndexModel normalizedCore264) => _versionModel15.GetReadOnlyList().Count == 0 || _versionModel15.GetReadOnlyList().Contains(normalizedCore264.NormalizedCoreIndex))
						.OrderBy((NormalizedCoreIndexModel normalizedCore133) => normalizedCore133.NormalizedCoreIndex)
						.ToList();
					if (list.Count == 0)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoSelectedCoresMissing", progressItem.GetFlag());
					}
					CoresItem coresItem = new CoresItem();
					coresItem.SetGuid(progressItem.GetFlag2() ? verifiedComputationFailuModel.SessionId : Guid.NewGuid());
					coresItem.SetCpuNameModel(progressItem.GetCpuNameModel());
					coresItem.SetNormalizedCoreIndexModelManager(progressItem.GetNormalizedCoreIndexModelManager());
					coresItem.SetNormalizedCoreIndexModel(list);
					coresItem.SetZen3Mode(AmdSingleCoreQualificationHelper.ResolveZen3Mode(progressItem.GetCpuNameModel().GetNullable5()));
					coresItem.SetText(text2);
					coresItem.SetTextString(text3);
					coresItem.SetFlag3(progressItem.GetFlag());
					coresItem.SetAmdAutoCoOption2(progressItem.GetAmdAutoCoOption());
					coresItem.SetVerifiedComputationFailuModel(progressItem.GetFlag2() ? verifiedComputationFailuModel : null);
					coresItem.Cores = list.Select(_screenPassedService.ResolveRecommendedValueModel).ToList();
					coresItem.Progress = progressItem.Progress;
					coresItem.SetProgressEntry(progressItem.GetProgressEntry());
					coresItem.SetDateTime(_versionModel15.GetFunc2()());
					coresItem.SetDictionary(new Dictionary<string, int>(progressItem.GetFlag2() ? verifiedComputationFailuModel.PreSessionAppliedVector.Values : bootIdentityModel2.Values));
					coresItem.SetFlag6(progressItem.GetFlag2());
					coresItem.SetText4(HighBoostHelper.ResolveAmdAutoCoOptionManager(progressItem.GetAmdAutoCoOption(), 0, null, null, null, _algorithmVersionModel, flag6: false, LegacyMode.Legacy, 0).GetText());
					CoresItem coresItem2 = coresItem;
					AmdOperationHelper._asyncLocal.Value = coresItem2.GetGuid();
					if (_algorithmVersionModel != null)
					{
						AppLogger.Info($"[AmdAutoCoConfiguration] session={coresItem2.GetGuid()}; mode={_algorithmVersionModel.Mode}; " + $"configuration_hash={_algorithmVersionModel.Name}; core_count={list.Count}; " + $"search_range={_algorithmVersionModel.MinimumCo}..{_algorithmVersionModel.MaximumCo}; search_strategy=AdaptiveVectorDescent+HierarchicalFaultIsolation; " + $"candidate_stress={_algorithmVersionModel.CandidateSeconds}s; confirmation_rounds={_algorithmVersionModel.ConfirmationRounds}; " + $"workloads={coresItem2.GetText5()}; final_validation={_algorithmVersionModel.FinalPerCoreSeconds}s/{_algorithmVersionModel.CombinedSeconds}s/{_algorithmVersionModel.CombinedRounds}; " + $"thermal_policy=mandatory,cap={_algorithmVersionModel.MaximumTemperatureCelsius}; estimated_duration={_algorithmVersionModel.ResolveValueTuple(list.Count, null)}");
					}
					string text4;
					try
					{
						text4 = _factory7?.Invoke();
					}
					catch (Exception ex3)
					{
						text4 = "RecoveryUnreadable:" + ex3.GetType().Name;
					}
					if (text4 != null)
					{
						return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, text4, progressItem.GetFlag());
					}
					if (progressItem.GetFlag2())
					{
						CoresModel coresModel = ResolveCoresModel(coresItem2, verifiedComputationFailuModel);
						if (coresModel != null)
						{
							return coresModel;
						}
					}
					else
					{
						coresItem2.SetVerifiedComputationFailuModel(new VerifiedComputationFailuModel
						{
							Phase = coresItem2.GetLegacyMode(),
							Configuration = _algorithmVersionModel,
							SessionId = coresItem2.GetGuid(),
							BootIdentity = text2,
							CpuKey = text3,
							State = NotStartedMode.Preflight,
							Tier = progressItem.GetAmdAutoCoOption(),
							Active = true,
							SessionPolicyVersion = _versionModel15.Version,
							WorkloadSignature = coresItem2.GetText5(),
							PreSessionAppliedVector = ResolveBootIdentityModel2(coresItem2, bootIdentityModel2),
							PreSessionTopology = FormatTextNormalizedCoreIndexModelManager(coresItem2.GetNormalizedCoreIndexModelManager()),
							UpdatedUtc = DateTime.UtcNow
						});
						_sessionService.ApplyVerifiedComputationFailuModel(coresItem2.GetVerifiedComputationFailuModel());
						ApplyCoresItem5(coresItem2, NotStartedMode.Preflight, list[0], null, "Preflight", null, null, flag7: true);
					}
					if (_versionModel15.GetFunc() == null)
					{
						disposable2.Dispose();
					}
					using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
					DateTime dateTime = coresItem2.GetDateTime() + _versionModel15.GetTimeSpan();
					if (_versionModel15.GetNullable().HasValue && _versionModel15.GetNullable().Value < dateTime)
					{
						dateTime = _versionModel15.GetNullable().Value;
					}
					coresItem2.SetDateTime2(dateTime);
					TimeSpan timeSpan = dateTime - _versionModel15.GetFunc2()();
					cancellationTokenSource.CancelAfter((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero);
					try
					{
						return await ResolveCoresModelAsyncCoresItem(coresItem2, cancellationTokenSource.Token);
					}
					catch (StateItem stateItem)
					{
						bool flag3 = !cancellationToken.IsCancellationRequested && (cancellationTokenSource.IsCancellationRequested || _versionModel15.GetFunc2()() >= dateTime);
						return await ResolveCoresModelAsync4(coresItem2, flag3 ? NotStartedMode.Aborted : stateItem.State, flag3 ? "AutoCoTimeBudgetExhausted" : stateItem.GetText(), stateItem.Scope, stateItem.GetFlag(), stateItem.GetFlag2(), stateItem.GetFlag3());
					}
					catch (OperationCanceledException)
					{
						return await ResolveCoresModelAsync4(coresItem2, cancellationToken.IsCancellationRequested ? NotStartedMode.Cancelled : NotStartedMode.Aborted, cancellationToken.IsCancellationRequested ? "AutoCoCancelled" : "AutoCoTimeBudgetExhausted", BeforeDispatchMode.DuringValidation, flag4: false, flag5: false, coresItem2.GetFlag14());
					}
					catch (Exception ex5)
					{
						AppLogger.WarnString("[AmdAutoCo] session=" + coresItem2.GetGuid().ToString() + "; unexpected failure", ex5);
						return await ResolveCoresModelAsync4(coresItem2, NotStartedMode.Aborted, "AutoCoFailure:" + ex5, BeforeDispatchMode.None, coresItem2.GetFlag14(), flag5: false, coresItem2.GetFlag14());
					}
				}
				return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "BootIdentityUnavailable", progressItem.GetFlag());
			}
		}
		return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "CpuCapabilityOrTopologyUnavailable", progressItem.GetFlag());
	}

	private async Task<CoresModel> ResolveCoresModelAsyncCoresItem(CoresItem coresItem, CancellationToken cancellationToken)
	{
		if (_factory9 != null)
		{
			coresItem.SetValueItem(ValueItem.Create(_factory9));
			if (coresItem.GetFlag7() && coresItem.GetVerifiedComputationFailuModel().ConditionsFingerprint != coresItem.GetValueItem().Value)
			{
				throw ResolveStateItem(NotStartedMode.Blocked, "AutoCoConditionsChanged", BeforeDispatchMode.None, flag3: false, flag4: false, coresItem.GetFlag14());
			}
			coresItem.GetVerifiedComputationFailuModel().ConditionsFingerprint = coresItem.GetValueItem().Value;
			_sessionService.ApplyVerifiedComputationFailuModel(coresItem.GetVerifiedComputationFailuModel());
		}
		AlgorithmVersionModel algorithmVersionModel = _algorithmVersionModel;
		if (algorithmVersionModel != null && algorithmVersionModel.StartStrategy == AmdAutoCoStartStrategy.PreviousValidated)
		{
			if (coresItem.Cores.Any((RecommendedValueModel recommendedVal321) => !_algorithmVersionModel.PreviousValidatedVector.ContainsKey(FormatTextRecommendedValueModel(recommendedVal321))))
			{
				throw ResolveStateItem(NotStartedMode.Blocked, "PreviousValidatedVectorIncomplete", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
			}
			foreach (RecommendedValueModel core in coresItem.Cores)
			{
				core.SetNullableInt32(_algorithmVersionModel.PreviousValidatedVector[FormatTextRecommendedValueModel(core)]);
			}
		}
		if (coresItem.GetFlag7())
		{
			coresItem.GetVerifiedComputationFailuModel().ResumeAttempts++;
			coresItem.GetVerifiedComputationFailuModel().Active = true;
			coresItem.GetVerifiedComputationFailuModel().ResumeRequired = false;
			coresItem.GetVerifiedComputationFailuModel().State = NotStartedMode.Resuming;
			coresItem.GetVerifiedComputationFailuModel().UpdatedUtc = DateTime.UtcNow;
			_sessionService.ApplyVerifiedComputationFailuModel(coresItem.GetVerifiedComputationFailuModel());
			ApplyCoresItem5(coresItem, NotStartedMode.Resuming, coresItem.GetList()[Math.Min(coresItem.GetNumber5(), coresItem.GetList().Count - 1)], null, "Resuming", null, null, flag7: true);
		}
		if (!coresItem.GetFlag8())
		{
			if (coresItem.GetFlag7() && !coresItem.GetFlag6())
			{
				for (int i = coresItem.GetNumber5(); i < coresItem.Cores.Count; i++)
				{
					RecommendedValueModel recommendedValueModel = coresItem.Cores[i];
					if (recommendedValueModel.State == NotStartedMode2.CoreQualified)
					{
						continue;
					}
					NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList()[i];
					if (recommendedValueModel.State == NotStartedMode2.BaselineRequired)
					{
						_screenPassedService.ApplyRecommendedValueModel(recommendedValueModel, coresItem.GetDictionary().TryGetValue(FormatTextRecommendedValueModel(recommendedValueModel), out var value) ? value : 0);
					}
					int num = 0;
					string text = null;
					while (recommendedValueModel.State != NotStartedMode2.CoreQualified)
					{
						ApplyCancellationToken(cancellationToken);
						ApplyCoresItem3(coresItem, cancellationToken);
						if (coresItem.GetNumber6() < _versionModel15.GetNumber())
						{
							int? count = _screenPassedService.ResolveInt32(recommendedValueModel, coresItem.GetZen3Mode());
							if (count.HasValue)
							{
								coresItem.SetLegacyMode(recommendedValueModel.GetNullable8().HasValue ? LegacyMode.Refinement : LegacyMode.Search);
								AppLogger.Info($"[AutoCoSearch] session={coresItem.GetGuid()}; core={recommendedValueModel.GetNumber()}; known_pass={recommendedValueModel.GetNullable7()}; known_fail={recommendedValueModel.GetNullable8()}; next={count}");
								num++;
								coresItem.SetNullable(count);
								ApplyCoresItem4(coresItem, NotStartedMode.ApplyingCandidate, recommendedValueModel, count, num, "ApplyCandidate", null);
								ApplyCoresItem5(coresItem, NotStartedMode.ApplyingCandidate, normalizedCoreIndexModel, count, "Apply", null, null, flag7: true);
								ControlModel item = ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), recommendedValueModel, count.Value, coresItem.GetFlag4() ? "Simulation" : "AutoTune");
								await ResolveGuidManagerAsync(coresItem, new BoosterX.Core.SingleItemReadOnlyList<ControlModel>(item), cancellationToken, flag3: false, flag4: false);
								BootIdentityModel bootIdentityModel = BootIdentityModelHelper2.ResolveBootIdentityModel(GetBootIdentityModel2(), normalizedCoreIndexModel, count.Value, coresItem.GetText5());
								coresItem.SetFlag13(enabled: true);
								ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, recommendedValueModel, count, num, "ValidateCandidate", null);
								ApplyCoresItem5(coresItem, NotStartedMode.ValidatingCandidate, normalizedCoreIndexModel, count, "Validation", null, null, flag7: true);
								ApplyCoresItem3(coresItem, cancellationToken);
								(ClassificationModel, ResultModel) tuple = await ResolveValueTupleAsync(classificationModel: await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, count.Value, flag3: false, flag4: false, flag5: false, cancellationToken, null, null, null, null), coresItem: coresItem, recommendedValueModel: recommendedValueModel, normalizedCoreIndexModel: normalizedCoreIndexModel, count3: count.Value, cancellationToken: cancellationToken);
								ClassificationModel classificationModel2 = tuple.Item1;
								ClassificationModel classificationModel3 = null;
								if (classificationModel2.Classification == BoosterX.Core.PassedMode.Passed && count == _algorithmVersionModel?.MinimumCo && !recommendedValueModel.GetNullable8().HasValue)
								{
									coresItem.SetLegacyMode(LegacyMode.RangeFloorValidation);
									AppLogger.Info($"[AutoCoRangeFloor] core={recommendedValueModel.GetNumber()}; floor={count}; boundary_found=false; validation=Escalated");
									ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, recommendedValueModel, count, num, "RangeFloorValidation", null);
									classificationModel3 = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, count.Value, flag3: false, flag4: true, flag5: false, cancellationToken, null, null, null, null);
									recommendedValueModel.SetFlagBoolean(classificationModel3.Classification == BoosterX.Core.PassedMode.Passed);
									ApplyCoresItem2(coresItem, recommendedValueModel, count.Value, classificationModel3);
									if (!recommendedValueModel.GetFlag2())
									{
										classificationModel2 = classificationModel3;
									}
								}
								ResultModel item2 = tuple.Item2;
								NoRegressionDetectedMode result = item2.Result;
								bool flag = tuple.Item1.Classification == BoosterX.Core.PassedMode.InfrastructureFailure && (tuple.Item1.Reason?.StartsWith("PerformanceEvidenceInsufficient", StringComparison.Ordinal) ?? false) && result == NoRegressionDetectedMode.EvidenceInsufficient;
								AppLogger.Info($"[AmdAutoCo] phase=CandidateDecision; session={coresItem.GetGuid()}; core={recommendedValueModel.GetNumber()}; candidate={count}; " + $"worker_validation={classificationModel2.Status}; classification={classificationModel2.Classification}; reason={classificationModel2.Reason}; comparison={result}; " + "performance=" + JsonConvert.SerializeObject2(item2) + "; workload_signature=" + coresItem.GetText5());
								text = classificationModel2.Reason ?? classificationModel2.Classification.ToString();
								if (classificationModel2.Classification != BoosterX.Core.PassedMode.Cancelled)
								{
									if (!(_versionModel15.GetFlag() && flag))
									{
										ApplyCoresItem(coresItem, classificationModel2);
										bool flag2;
										if (flag2 = _versionModel15.GetFunc() != null)
										{
											BoosterX.Core.PassedMode classification = classificationModel2.Classification;
											bool flag3 = (uint)(classification - 2) <= 2u;
											flag2 = flag3;
										}
										if (!flag2)
										{
											ValidationTierModel validationTierModel = ResolveValidationTierModel(coresItem, recommendedValueModel, count.Value, classificationModel2, result, bootIdentityModel, tuple.Item1.Performance, classificationModel3);
											_screenPassedService.AddEntry(recommendedValueModel, validationTierModel);
											if (!coresItem.GetVerifiedComputationFailuModel().QualifiedEvidence.TryGetValue(FormatTextRecommendedValueModel(recommendedValueModel), out var value2))
											{
												value2 = (coresItem.GetVerifiedComputationFailuModel().QualifiedEvidence[FormatTextRecommendedValueModel(recommendedValueModel)] = new List<ValidationTierModel>());
											}
											value2.Add(validationTierModel);
											ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, recommendedValueModel, count, num, "ValidationResult", null);
											if (classificationModel2.Classification == BoosterX.Core.PassedMode.Passed && recommendedValueModel.GetList().Single((CandidateModeManager candidateModeM36) => candidateModeM36.GetNumber() == count).GetCandidateMode2() == CandidateMode2.ScreenPassed)
											{
												coresItem.GetDictionary10()[FormatTextRecommendedValueModel(recommendedValueModel)] = count.Value;
											}
											else if (classificationModel2.Classification == BoosterX.Core.PassedMode.CandidateInstability || (classificationModel2.Classification == BoosterX.Core.PassedMode.Passed && recommendedValueModel.GetFlag6()))
											{
												await ResolveGuidManagerAsync(coresItem, new BoosterX.Core.SingleItemReadOnlyList<ControlModel>(ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), recommendedValueModel, recommendedValueModel.GetNullable7() ?? coresItem.GetDictionary()[FormatTextRecommendedValueModel(recommendedValueModel)], "AutoTuneRestoreScreenPassed")), cancellationToken, flag3: false, flag4: false);
											}
											coresItem.SetFlag13(enabled: true);
											ApplyCoresItem5(coresItem, NotStartedMode.ValidatingCandidate, normalizedCoreIndexModel, count, "ValidationResult", classificationModel2, null, flag7: true);
											continue;
										}
										throw ResolveStateItem(NotStartedMode.Aborted, text, BeforeDispatchMode.None, flag3: true, flag4: false, flag5: true);
									}
									throw ResolveStateItem(NotStartedMode.Aborted, text + ":" + item2.Reason, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
								}
								throw ResolveStateItem(NotStartedMode.Cancelled, text, BeforeDispatchMode.DuringValidation, flag3: false, flag4: false, flag5: true);
							}
							if (recommendedValueModel.State == NotStartedMode2.CoreQualified)
							{
								break;
							}
							throw ResolveStateItem(NotStartedMode.Aborted, "CandidateSearchExhausted:" + (text ?? recommendedValueModel.State.ToString()), BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
						}
						throw ResolveStateItem(NotStartedMode.Aborted, "AutoCoSessionApplyBudgetExhausted", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
					}
					await ApplyCoresItemAsync8(coresItem, recommendedValueModel, normalizedCoreIndexModel, num, cancellationToken);
					coresItem.GetDictionary11()[FormatTextRecommendedValueModel(recommendedValueModel)] = recommendedValueModel.GetNullable9().Value;
					if (!coresItem.GetList8().Contains(recommendedValueModel.GetNumber()))
					{
						coresItem.GetList8().Add(recommendedValueModel.GetNumber());
					}
					coresItem.SetFlag13(enabled: false);
					ApplyCoresItem4(coresItem, NotStartedMode.CoreQualified, recommendedValueModel, recommendedValueModel.GetNullable9(), num, "ScreenPassed", null);
					ApplyCoresItem5(coresItem, NotStartedMode.CoreQualified, normalizedCoreIndexModel, recommendedValueModel.GetNullable9(), "ScreenPassed", null, null, flag7: true);
				}
				Dictionary<string, int> dictionary = new Dictionary<string, int>(coresItem.GetDictionary());
				foreach (RecommendedValueModel core2 in coresItem.Cores)
				{
					dictionary[FormatTextRecommendedValueModel(core2)] = core2.GetNullable9().Value;
				}
				coresItem.SetDictionary9(dictionary);
				coresItem.SetFlag12(enabled: false);
				ApplyCoresItem4(coresItem, NotStartedMode.ApplyingFinalVector, coresItem.Cores[0], null, 0, "ApplyFinalVector", (AmdAutoCoOption)3);
				ApplyCoresItem5(coresItem, NotStartedMode.ApplyingFinalVector, coresItem.GetList()[0], null, "ApplyFinalVector", null, null, flag7: true);
				IReadOnlyList<ControlModel> items = coresItem.Cores.Select((RecommendedValueModel recommendedVal322) => ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), recommendedVal322, recommendedVal322.GetNullable9().Value, coresItem.GetFlag4() ? "SimulationFinal" : "AutoTuneFinal")).ToArray();
				await ResolveGuidManagerAsync(coresItem, items, cancellationToken, flag3: true, flag4: false);
				coresItem.SetFlag12(enabled: true);
				coresItem.SetFlag13(enabled: true);
				ApplyCoresItem4(coresItem, NotStartedMode.FinalValidation, coresItem.Cores[0], null, 0, "FinalVectorApplied", (AmdAutoCoOption)3);
				ApplyCoresItem5(coresItem, NotStartedMode.FinalValidation, coresItem.GetList()[0], null, "FinalVectorApplied", null, null, flag7: true);
				return await ResolveCoresModelAsync3(coresItem, cancellationToken);
			}
			return await ResolveCoresModelAsync2(coresItem, cancellationToken);
		}
		return await ResolveCoresModelAsync3(coresItem, cancellationToken);
	}

	private async Task<CoresModel> ResolveCoresModelAsync2(CoresItem coresItem, CancellationToken cancellationToken)
	{
		if (!coresItem.GetFlag6())
		{
			await AddEntryAsyncCoresItem(coresItem, cancellationToken);
		}
		else
		{
			await AddEntryAsync(coresItem, cancellationToken);
		}
		List<RecommendedValueModel> list = coresItem.Cores.Where((RecommendedValueModel recommendedVal134) => !recommendedVal134.GetFlag5()).ToList();
		int num = Math.Max(8, coresItem.Cores.Count * 8);
		while (true)
		{
			if (list.Count > 0)
			{
				int num2 = num - 1;
				num = num2;
				if (num2 < 0)
				{
					break;
				}
				ApplyCoresItem3(coresItem, cancellationToken);
				Dictionary<int, int> cache = new Dictionary<int, int>();
				RecommendedValueModel[] array = list.ToArray();
				foreach (RecommendedValueModel recommendedValueModel in array)
				{
					int num3 = coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedValueModel)];
					int num4 = CalculateValue(recommendedValueModel, num3);
					if (num4 == num3)
					{
						recommendedValueModel.SetFlag(num3 == GetAlgorithmVersionModel().MinimumCo);
						AddEntry(coresItem, recommendedValueModel, num3, recommendedValueModel.GetFlag() ? "RangeFloorValidated" : "NoFurtherCandidate");
						list.Remove(recommendedValueModel);
					}
					else
					{
						cache[recommendedValueModel.GetNumber()] = num4;
					}
				}
				if (list.Count != 0)
				{
					await ApplyCoresItemAsync(coresItem, list, cancellationToken);
					SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, list, cache, LegacyMode.VectorScreening, "AutoTuneVectorProbe", flag5: true, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: false, null, 0, null);
					ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
					if (subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.CandidateInstability)
					{
						AddEntryCoresItem(coresItem, list, cache, subEntry, NoRegressionDetectedMode.EvidenceInsufficient, null);
						await ApplyCoresItemAsyncCoresItem(coresItem, list, cache, cancellationToken, 0, null, null, subEntry.GetClassificationModel().FailureCoreIndices);
						list = coresItem.Cores.Where((RecommendedValueModel recommendedVal272) => !recommendedVal272.GetFlag5() && coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedVal272)] > GetAlgorithmVersionModel().MinimumCo).ToList();
						continue;
					}
					bool flag = list.All((RecommendedValueModel recommendedVal38) => cache[recommendedVal38.GetNumber()] == GetAlgorithmVersionModel().MinimumCo);
					SubEntry subEntry2 = subEntry;
					Kind kind = ResolveKind(coresItem, list, coresItem.GetDictionary7()[FormatTextCoresItem(coresItem, list)], subEntry.GetReadOnlyList());
					if (kind == Kind.EvidenceInsufficient && _versionModel15.GetFlag())
					{
						SubEntry subEntry3 = await ResolveSubEntryAsyncCoresItem(coresItem, list, cache, LegacyMode.VectorScreening, "AutoTuneVectorRemeasure", flag5: false, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: false, null, 0, null);
						ApplyCoresItem(coresItem, subEntry3.GetClassificationModel());
						if (subEntry3.GetClassificationModel().Classification == BoosterX.Core.PassedMode.CandidateInstability)
						{
							AddEntryCoresItem(coresItem, list, cache, subEntry3, NoRegressionDetectedMode.EvidenceInsufficient, null);
							throw ResolveStateItem(NotStartedMode.Aborted, "ContradictoryCandidateEvidence", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
						}
						subEntry2 = subEntry3;
						kind = ResolveKind(coresItem, list, coresItem.GetDictionary7()[FormatTextCoresItem(coresItem, list)], subEntry3.GetReadOnlyList());
					}
					AddEntryCoresItem(coresItem, list, cache, subEntry2, ResolveNoRegressionDetectedMode(kind), null);
					if (kind == Kind.EvidenceInsufficient && _versionModel15.GetFlag())
					{
						throw ResolveStateItem(NotStartedMode.Aborted, "PerformanceEvidenceInsufficient:VectorProbe", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
					}
					if ((uint)(kind - 1) > 1u)
					{
						if (flag)
						{
							coresItem.SetLegacyMode(LegacyMode.RangeFloorValidation);
							SubEntry subEntry4 = await ResolveSubEntryAsync2(coresItem, list, cache, subEntry2, GetAlgorithmVersionModel().Count8, cancellationToken);
							ApplyCoresItem(coresItem, subEntry4.GetClassificationModel());
							AddEntryCoresItem(coresItem, list, cache, subEntry4, NoRegressionDetectedMode.NoRegressionDetected, subEntry4.GetClassificationModel());
							if (subEntry4.GetClassificationModel().Classification == BoosterX.Core.PassedMode.CandidateInstability)
							{
								await ApplyCoresItemAsyncCoresItem(coresItem, list, cache, cancellationToken, 0, null, null, subEntry4.GetClassificationModel().FailureCoreIndices);
								list = coresItem.Cores.Where((RecommendedValueModel recommendedVal273) => !recommendedVal273.GetFlag5() && coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedVal273)] > GetAlgorithmVersionModel().MinimumCo).ToList();
								continue;
							}
						}
						CleanupResources(coresItem, list, cache, flag3: true);
						coresItem.GetDictionary7()[FormatTextCoresItem(coresItem, list)] = subEntry2.GetReadOnlyList();
						coresItem.GetDictionary9()[FormatText(list)] = subEntry2.GetReadOnlyList();
						if (flag)
						{
							array = list.ToArray();
							foreach (RecommendedValueModel recommendedValueModel2 in array)
							{
								recommendedValueModel2.SetFlag(enabled: true);
								recommendedValueModel2.SetFlagBoolean(enabled: true);
								AddEntry(coresItem, recommendedValueModel2, cache[recommendedValueModel2.GetNumber()], "RangeFloorValidated");
							}
							list.Clear();
						}
						continue;
					}
					if (kind == Kind.Regression)
					{
						CleanupResourcesRecommendedValueModel(list, cache);
					}
					await ApplyCoresItemAsync4(coresItem, "AutoTuneSweetSpotRestore", cancellationToken);
					array = list.ToArray();
					foreach (RecommendedValueModel recommendedValueModel3 in array)
					{
						AddEntry(coresItem, recommendedValueModel3, coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedValueModel3)], (kind == Kind.Regression) ? "PerformanceRegression" : "PerformanceIndistinguishable");
					}
					list.Clear();
				}
			}
			foreach (RecommendedValueModel core in coresItem.Cores)
			{
				if (!core.GetFlag5())
				{
					AddEntry(coresItem, core, coresItem.GetDictionary2()[FormatTextRecommendedValueModel(core)], "SearchCompleted");
				}
			}
			coresItem.SetDictionary9(new Dictionary<string, int>(coresItem.GetDictionary2()));
			coresItem.SetFlag12(enabled: false);
			coresItem.SetLegacyMode(LegacyMode.FinalVectorValidation);
			ApplyCoresItem4(coresItem, NotStartedMode.ApplyingFinalVector, coresItem.Cores[0], null, 0, "ApplyFinalVector", (AmdAutoCoOption)3);
			await ApplyCoresItemAsync6(coresItem, coresItem.GetDictionary12(), "AutoTuneFinal", cancellationToken);
			coresItem.SetFlag12(enabled: true);
			coresItem.SetFlag13(enabled: true);
			ApplyCoresItem4(coresItem, NotStartedMode.FinalValidation, coresItem.Cores[0], null, 0, "FinalVectorApplied", (AmdAutoCoOption)3);
			return await ResolveCoresModelAsync3(coresItem, cancellationToken);
		}
		throw ResolveStateItem(NotStartedMode.Aborted, "AdaptiveVectorSearchBudgetExhausted", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
	}

	private async Task AddEntryAsync(CoresItem coresItem, CancellationToken cancellationToken)
	{
		Dictionary<string, int> cache = new Dictionary<string, int>(coresItem.GetDictionary2());
		List<int> list = new List<int>(coresItem.GetList4());
		Dictionary<int, int> dictionary = new Dictionary<int, int>(coresItem.GetDictionary6());
		HashSet<int> hashSet = new HashSet<int>(coresItem.GetHashSet2());
		if (coresItem.GetVerifiedComputationFailuModel().RecoveryClassification == "CandidateGroupInstabilityTemporalRebootEvidence" && coresItem.GetDictionary5().Count == cache.Count && coresItem.GetDictionary5().Keys.All(cache.ContainsKey) && coresItem.GetDictionary5().Any((KeyValuePair<string, int> keyValuePair301) => cache[keyValuePair301.Key] != keyValuePair301.Value) && !coresItem.GetList6().Any((CandidateModel candidateModel302) => IsValidReadOnlyDictionary(candidateModel302.FailVector, coresItem.GetDictionary5())))
		{
			coresItem.GetList6().Add(new CandidateModel
			{
				Classification = "RebootAttributedFailedVector",
				CoreIndices = list.ToArray(),
				FailVector = new Dictionary<string, int>(coresItem.GetDictionary5()),
				ValidatedVector = new Dictionary<string, int>(cache),
				Confidence = "TemporalRebootEvidence"
			});
		}
		await ApplyCoresItemAsync6(coresItem, cache, "AutoTuneResumeKnownGood", cancellationToken);
		coresItem.SetDictionary2(cache);
		ResetState(coresItem);
		coresItem.SetLegacyMode(LegacyMode.BaselineSanity);
		NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList()[0];
		ClassificationModel classificationModel = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, cache[FormatTextRecommendedValueModel(coresItem.Cores[0])], flag3: true, flag4: false, flag5: false, cancellationToken, null, null, null, null);
		ApplyCoresItem(coresItem, classificationModel);
		if (classificationModel.Classification != 0)
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "RecoveredKnownGoodSanityFailed:" + classificationModel.Reason, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		Dictionary<int, int> map = coresItem.Cores.ToDictionary((RecommendedValueModel recommendedVal135) => recommendedVal135.GetNumber(), (RecommendedValueModel recommendedVal303) => cache[FormatTextRecommendedValueModel(recommendedVal303)]);
		SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, coresItem.Cores, map, LegacyMode.VectorScreening, "AutoTuneResumeKnownGoodScreen", flag5: false, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: true, null, 0, null);
		ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
		if (subEntry.GetClassificationModel().Classification != 0)
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "RecoveredKnownGoodVectorFailed:" + subEntry.GetClassificationModel().Reason, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		coresItem.GetDictionary7()[FormatTextCoresItem(coresItem, coresItem.Cores)] = subEntry.GetReadOnlyList();
		CoresItem coresItem2 = coresItem;
		StagesModel performance;
		if (coresItem2.GetStagesModel2() == null)
		{
			ClassificationModel classificationModel2 = subEntry.GetReadOnlyList().LastOrDefault();
			if (classificationModel2 != null)
			{
				performance = classificationModel2.Performance;
				if (performance != null)
				{
					goto IL_056d;
				}
			}
			performance = classificationModel.Performance;
			goto IL_056d;
		}
		goto IL_0572;
		IL_0572:
		foreach (RecommendedValueModel core in coresItem.Cores)
		{
			int num = cache[FormatTextRecommendedValueModel(core)];
			core.SetNullable3(num);
			core.SetNullable(num);
			core.SetFlag3(enabled: true);
			coresItem.GetDictionary10()[FormatTextRecommendedValueModel(core)] = num;
			coresItem.GetDictionary13()[core.GetNumber()] = coresItem.GetStagesModel2();
			if (hashSet.Contains(core.GetNumber()))
			{
				AddEntry(coresItem, core, num, "RecoveredFrozen");
			}
		}
		ResetState(coresItem);
		if (list.Count == 0)
		{
			ApplyCoresItem4(coresItem, NotStartedMode.Resuming, coresItem.Cores[0], null, 0, "RecoveredKnownGoodVectorValidated", null);
			return;
		}
		RecommendedValueModel[] array = list.Select((int value304) => coresItem.Cores.Single((RecommendedValueModel recommendedVal315) => recommendedVal315.GetNumber() == value304)).ToArray();
		coresItem.SetList(new List<int>(list));
		coresItem.SetDictionary4(new Dictionary<int, int>(dictionary));
		coresItem.SetDictionary3(new Dictionary<string, int>(coresItem.GetDictionary5()));
		coresItem.SetListInt32(new List<int>(coresItem.GetList5()));
		coresItem.SetNumber(coresItem.GetNumber2());
		coresItem.SetText2(coresItem.GetText4());
		coresItem.SetLegacyMode(LegacyMode.FaultIsolation);
		_sessionService.EnsureDirectory(new
		{
			SessionId = coresItem.GetGuid(),
			Phase = "RecoveredCandidateGroupClassifiedFailed",
			CandidateCoreIndices = list,
			CandidateParentCoreIndices = coresItem.GetList5(),
			CandidateDepth = coresItem.GetNumber2(),
			CandidateRelationship = coresItem.GetText4(),
			CandidateVector = coresItem.GetDictionary5(),
			PreviousKnownGoodVector = cache,
			ParentCandidateRepeated = false,
			HardwareWrites = (coresItem.GetFlag4() ? new int?(0) : null)
		});
		ApplyCoresItem4(coresItem, NotStartedMode.Resuming, array[0], dictionary.Values.Min(), 0, "RecoveredCandidateGroupClassifiedFailed", null);
		await ApplyCoresItemAsyncCoresItem(coresItem, array, dictionary, cancellationToken, coresItem.GetNumber2(), null, null, null);
		await ApplyCoresItemAsync4(coresItem, "AutoTuneResumeIsolationComplete", cancellationToken);
		return;
		IL_056d:
		coresItem2.SetStagesModel2(performance);
		goto IL_0572;
	}

	private async Task AddEntryAsyncCoresItem(CoresItem coresItem, CancellationToken cancellationToken)
	{
		foreach (RecommendedValueModel core in coresItem.Cores)
		{
			if (!coresItem.GetDictionary().ContainsKey(FormatTextRecommendedValueModel(core)))
			{
				if (GetBootIdentityModel2().Source != BoosterX.UI.UnavailableMode.Simulation)
				{
					throw ResolveStateItem(NotStartedMode.Blocked, "AutoCoBaselineVectorIncomplete", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
				}
				coresItem.GetDictionary()[FormatTextRecommendedValueModel(core)] = 0;
			}
		}
		coresItem.SetDictionary2(new Dictionary<string, int>(coresItem.GetDictionary()));
		coresItem.SetLegacyMode(LegacyMode.BaselineSanity);
		NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList()[0];
		ClassificationModel classificationModel = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, coresItem.GetDictionary()[FormatTextRecommendedValueModel(coresItem.Cores[0])], flag3: true, flag4: false, flag5: false, cancellationToken, null, null, null, null);
		ApplyCoresItem(coresItem, classificationModel);
		if (classificationModel.Classification != 0)
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "BaselineUnstableOrEnvironmentInvalid:" + classificationModel.Reason, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
		}
		foreach (RecommendedValueModel core2 in coresItem.Cores)
		{
			int num = coresItem.GetDictionary()[FormatTextRecommendedValueModel(core2)];
			_screenPassedService.ApplyRecommendedValueModel(core2, num);
			core2.SetNullable3(num);
			coresItem.GetDictionary10()[FormatTextRecommendedValueModel(core2)] = num;
		}
		Dictionary<int, int> map = coresItem.Cores.ToDictionary((RecommendedValueModel recommendedVal136) => recommendedVal136.GetNumber(), (RecommendedValueModel recommendedVal107) => coresItem.GetDictionary()[FormatTextRecommendedValueModel(recommendedVal107)]);
		SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, coresItem.Cores, map, LegacyMode.VectorScreening, "AutoTuneBaselineVector", flag5: false, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: true, null, 0, null);
		ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
		if (subEntry.GetClassificationModel().Classification != 0)
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "BaselineVectorScreeningFailed:" + subEntry.GetClassificationModel().Reason, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
		}
		coresItem.GetDictionary7()[FormatTextCoresItem(coresItem, coresItem.Cores)] = subEntry.GetReadOnlyList();
		coresItem.GetDictionary8()[FormatText(coresItem.Cores)] = subEntry.GetReadOnlyList();
		CoresItem coresItem2 = coresItem;
		ClassificationModel classificationModel2 = subEntry.GetReadOnlyList().LastOrDefault();
		StagesModel performance;
		if (classificationModel2 != null)
		{
			performance = classificationModel2.Performance;
			if (performance != null)
			{
				goto IL_047f;
			}
		}
		performance = classificationModel.Performance;
		goto IL_047f;
		IL_047f:
		coresItem2.SetStagesModel2(performance);
		foreach (RecommendedValueModel core3 in coresItem.Cores)
		{
			coresItem.GetDictionary13()[core3.GetNumber()] = coresItem.GetStagesModel2();
		}
		if (coresItem.GetStagesModel2()?.Stages != null)
		{
			coresItem.SetLegacyMode(LegacyMode.Search);
			foreach (RecommendedValueModel recommendedValueModel in coresItem.Cores)
			{
				List<ClassificationModel> list = new List<ClassificationModel>();
				NormalizedCoreIndexModel normalizedCoreIndexModel2 = coresItem.GetList().Single((NormalizedCoreIndexModel normalizedCore87) => normalizedCore87.NormalizedCoreIndex == recommendedValueModel.GetNumber());
				for (int i = 0; i < GetHighBoostService().GetNumber2(); i++)
				{
					coresItem.SetNumber3(0);
					ClassificationModel classificationModel3 = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel2, coresItem.GetDictionary()[FormatTextRecommendedValueModel(recommendedValueModel)], flag3: true, flag4: false, flag5: false, cancellationToken, null, null, null, null);
					ApplyCoresItem(coresItem, classificationModel3);
					if (classificationModel3.Classification == BoosterX.Core.PassedMode.Passed)
					{
						list.Add(classificationModel3);
						continue;
					}
					throw ResolveStateItem(NotStartedMode.Aborted, "OriginalCoreReferenceFailed:" + classificationModel3.Reason, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
				}
				coresItem.GetDictionary8()["core:" + recommendedValueModel.GetNumber()] = list;
				coresItem.GetDictionary13()[recommendedValueModel.GetNumber()] = list[0].Performance;
			}
			coresItem.SetLegacyMode(LegacyMode.VectorScreening);
		}
		ApplyCoresItem4(coresItem, NotStartedMode.Baseline, coresItem.Cores[0], null, 0, "BaselineVectorKnownGood", null);
	}

	private int CalculateValue(RecommendedValueModel recommendedValueModel, int count)
	{
		int minimumCo = GetAlgorithmVersionModel().MinimumCo;
		int backendStep = GetAlgorithmVersionModel().BackendStep;
		if (count <= minimumCo)
		{
			return count;
		}
		int num;
		if (!recommendedValueModel.GetFlag4() && recommendedValueModel.GetNullable2().HasValue)
		{
			num = Math.Max(minimumCo, Math.Min(count, recommendedValueModel.GetNullable2().Value));
		}
		else
		{
			num = (recommendedValueModel.GetFlag4() ? minimumCo : (minimumCo + (count - minimumCo) / (2 * backendStep) * backendStep));
			if (GetAlgorithmVersionModel().Mode == AmdAutoCoPreset.Recommended)
			{
				int num2 = Math.Max(backendStep, Math.Min(10, GetAlgorithmVersionModel().InitialStep * 2) / backendStep * backendStep);
				num = Math.Max(num, count - num2);
			}
		}
		recommendedValueModel.SetFlag3(enabled: true);
		if (num >= count)
		{
			num = minimumCo;
		}
		return Math.Max(minimumCo, num);
	}

	private async Task ApplyCoresItemAsync(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, CancellationToken cancellationToken)
	{
		string key = FormatTextCoresItem(coresItem, items);
		if (!coresItem.GetDictionary7().ContainsKey(key))
		{
			Dictionary<int, int> map = items.ToDictionary((RecommendedValueModel recommendedVal137) => recommendedVal137.GetNumber(), (RecommendedValueModel recommendedVal24) => coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedVal24)]);
			await ApplyCoresItemAsync4(coresItem, "AutoTuneGroupBaselineRestore", cancellationToken);
			SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, items, map, LegacyMode.VectorScreening, "AutoTuneGroupBaseline", flag5: false, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: true, null, 0, null);
			ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
			if (subEntry.GetClassificationModel().Classification != 0)
			{
				throw ResolveStateItem(NotStartedMode.Aborted, "KnownGoodVectorScreeningFailed:" + subEntry.GetClassificationModel().Reason, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
			}
			coresItem.GetDictionary7()[key] = subEntry.GetReadOnlyList();
		}
	}

	private async Task ApplyCoresItemAsyncCoresItem(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map, CancellationToken cancellationToken, int count4, IReadOnlyList<int> items2, string text6, IReadOnlyList<int> items3)
	{
		if (items.Count == 0)
		{
			return;
		}
		if (items.Count == 1)
		{
			RecommendedValueModel recommendedValueModel = items[0];
			await ApplyCoresItemAsync3(coresItem, recommendedValueModel, map[recommendedValueModel.GetNumber()], cancellationToken);
			return;
		}
		RecommendedValueModel[] array = items.OrderBy((RecommendedValueModel recommendedVal138) => recommendedVal138.GetNullable3()).ThenBy((RecommendedValueModel recommendedVal139) => recommendedVal139.GetNullable4()).ToArray();
		int count5 = (array.Length + 1) / 2;
		RecommendedValueModel[] array2 = array.Where((RecommendedValueModel recommendedVal91) => items3?.Contains(recommendedVal91.GetNumber()) ?? false).ToArray();
		bool flag = array2.Length != 0 && array2.Length < array.Length;
		RecommendedValueModel[] array3 = (flag ? array2 : array.Take(count5).ToArray());
		RecommendedValueModel[] array4 = array.Except(array3).ToArray();
		if (flag)
		{
			AppLogger.Info($"[AutoCoIsolation] session={coresItem.GetGuid()}; observed_failure_cores=" + string.Join(",", array3.Select((RecommendedValueModel recommendedVal140) => recommendedVal140.GetNumber())) + "; action=PrioritizeObservedSubset; cause=Unknown");
		}
		SubEntry subEntry = await ResolveSubEntryAsync(coresItem, array, array3, map, cancellationToken, count4);
		SubEntry subEntry2 = await ResolveSubEntryAsync(coresItem, array, array4, map, cancellationToken, count4);
		bool flag2 = subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.Passed;
		bool flag3 = subEntry2.GetClassificationModel().Classification == BoosterX.Core.PassedMode.Passed;
		ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
		ApplyCoresItem(coresItem, subEntry2.GetClassificationModel());
		if (!(flag2 && flag3))
		{
			Dictionary<string, int> source = new Dictionary<string, int>(coresItem.GetDictionary2());
			if (!flag2)
			{
				await ApplyCoresItemAsyncCoresItem(coresItem, array3, map, cancellationToken, count4 + 1, array.Select((RecommendedValueModel recommendedVal143) => recommendedVal143.GetNumber()).ToArray(), "FaultIsolationChild", subEntry.GetClassificationModel().FailureCoreIndices);
			}
			else
			{
				CleanupResources(coresItem, array3, array3.ToDictionary((RecommendedValueModel recommendedVal142) => recommendedVal142.GetNumber(), (RecommendedValueModel recommendedVal92) => map[recommendedVal92.GetNumber()]), flag3: false);
			}
			if (source.Any((KeyValuePair<string, int> keyValuePair93) => coresItem.GetDictionary2()[keyValuePair93.Key] != keyValuePair93.Value))
			{
				subEntry2 = await ResolveSubEntryAsync(coresItem, array, array4, map, cancellationToken, count4);
				ApplyCoresItem(coresItem, subEntry2.GetClassificationModel());
				flag3 = subEntry2.GetClassificationModel().Classification == BoosterX.Core.PassedMode.Passed;
			}
			if (flag3)
			{
				CleanupResources(coresItem, array4, array4.ToDictionary((RecommendedValueModel recommendedVal144) => recommendedVal144.GetNumber(), (RecommendedValueModel recommendedVal94) => map[recommendedVal94.GetNumber()]), flag3: true);
			}
			else
			{
				await ApplyCoresItemAsyncCoresItem(coresItem, array4, map, cancellationToken, count4 + 1, array.Select((RecommendedValueModel recommendedVal145) => recommendedVal145.GetNumber()).ToArray(), "FaultIsolationChild", subEntry2.GetClassificationModel().FailureCoreIndices);
			}
			return;
		}
		await ApplyCoresItemAsync2(coresItem, array, map, cancellationToken);
		CandidateModel candidateModel = await ResolveCandidateModelAsync(coresItem, array, map, array3, array4, cancellationToken, count4, items2, text6 ?? "ParentInteraction");
		if (candidateModel.PerformanceImproved && count4 < GetAlgorithmVersionModel().Count11)
		{
			await AddEntryAsync2(coresItem, array, map, cancellationToken, count4 + 1);
		}
		await ApplyCoresItemAsync4(coresItem, "AutoTuneInteractionRefinedRestore", cancellationToken);
		coresItem.SetLegacyMode(LegacyMode.GroupInteractionRefinement);
		AppLogger.Info($"[AutoCoInteraction] session={coresItem.GetGuid()}; candidate={map.Values.Min()}; " + "parent=" + string.Join(",", array.Select((RecommendedValueModel recommendedVal141) => recommendedVal141.GetNumber())) + "; children=Passed,Passed; pass=" + candidateModel.PassVectorFingerprint + "; fail=" + candidateModel.FailVectorFingerprint + "; validated=" + candidateModel.ValidatedVectorFingerprint + "; action=RefineAndDeepen");
		RecommendedValueModel[] array5 = array;
		foreach (RecommendedValueModel recommendedValueModel2 in array5)
		{
			AddEntry(coresItem, recommendedValueModel2, coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedValueModel2)], "GroupInteractionRefined");
		}
		ApplyCoresItem4(coresItem, NotStartedMode.CoreQualified, array[0], map.Values.Min(), count4, "GroupInteractionRefined", null);
	}

	private async Task ApplyCoresItemAsync2(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map, CancellationToken cancellationToken)
	{
		int num = Math.Min(GetAlgorithmVersionModel().Count9, Math.Max(0, items.Count - 2));
		int count;
		for (count = 0; count < num; count++)
		{
			RecommendedValueModel[] array = items.Where((RecommendedValueModel recommendedVal310, int count310P1) => ((count310P1 + count) & 1) == 0).ToArray();
			if (array.Length != 0 && array.Length != items.Count)
			{
				Dictionary<int, int> map2 = array.ToDictionary((RecommendedValueModel recommendedVal146) => recommendedVal146.GetNumber(), (RecommendedValueModel recommendedVal266) => map[recommendedVal266.GetNumber()]);
				SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, array, map2, LegacyMode.InteractionValidation, "AutoTuneInteractionProbe", flag5: true, 1, cancellationToken, flag8: false, items.Select((RecommendedValueModel recommendedVal147) => recommendedVal147.GetNumber()).ToArray(), 0, "AlternatingInteractionProbe");
				ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
				AddEntryCoresItem(coresItem, array, map2, subEntry, NoRegressionDetectedMode.NoRegressionDetected, null);
			}
		}
	}

	private async Task<CandidateModel> ResolveCandidateModelAsync(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map, IReadOnlyList<RecommendedValueModel> items2, IReadOnlyList<RecommendedValueModel> items3, CancellationToken cancellationToken, int count6, IReadOnlyList<int> items4, string text8)
	{
		RecommendedValueModel[] array = items.OrderBy((RecommendedValueModel recommendedVal148) => recommendedVal148.GetNullable3()).ThenBy((RecommendedValueModel recommendedVal149) => recommendedVal149.GetNullable4()).ToArray();
		Dictionary<string, int> cache3 = new Dictionary<string, int>(coresItem.GetDictionary2());
		Dictionary<int, int> cache6 = array.ToDictionary((RecommendedValueModel recommendedVal150) => recommendedVal150.GetNumber(), (RecommendedValueModel recommendedVal286) => cache3[FormatTextRecommendedValueModel(recommendedVal286)]);
		Dictionary<int, int> cache4 = new Dictionary<int, int>(cache6);
		Dictionary<int, int> cache5 = array.ToDictionary((RecommendedValueModel recommendedVal151) => recommendedVal151.GetNumber(), (RecommendedValueModel recommendedVal287) => map[recommendedVal287.GetNumber()]);
		Dictionary<string, int> dictionary = new Dictionary<string, int>(cache3);
		Dictionary<string, int> dictionary2 = ResolveDictionary(cache3, array, cache5);
		int count7 = Math.Max(GetAlgorithmVersionModel().BackendStep, GetAlgorithmVersionModel().RefinementStep);
		IReadOnlyList<ClassificationModel> readOnlyList = await ResolveReadOnlyListAsync(coresItem, array, LegacyMode.GroupInteractionRefinement, cancellationToken, items4, count6, text8 + ":Baseline");
		IReadOnlyList<ClassificationModel> items5 = readOnlyList;
		Dictionary<int, int> cache7 = new Dictionary<int, int>(cache6);
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		while (num++ < GetAlgorithmVersionModel().Count10 && array.Any((RecommendedValueModel recommendedVal289) => Math.Abs(cache4[recommendedVal289.GetNumber()] - cache5[recommendedVal289.GetNumber()]) > count7))
		{
			Dictionary<int, int> cache2 = array.ToDictionary((RecommendedValueModel recommendedVal152) => recommendedVal152.GetNumber(), delegate(RecommendedValueModel recommendedVal288)
			{
				int num2 = cache4[recommendedVal288.GetNumber()];
				int num3 = cache5[recommendedVal288.GetNumber()];
				return num3 + (num2 - num3) / (2 * GetAlgorithmVersionModel().BackendStep) * GetAlgorithmVersionModel().BackendStep;
			});
			if (array.All((RecommendedValueModel recommendedVal55) => cache2[recommendedVal55.GetNumber()] == cache4[recommendedVal55.GetNumber()] || cache2[recommendedVal55.GetNumber()] == cache5[recommendedVal55.GetNumber()]))
			{
				break;
			}
			SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, array, cache2, LegacyMode.GroupInteractionRefinement, "AutoTuneGroupInteractionRefinement", flag5: true, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: false, items4, count6, text8);
			ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
			if (subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.CandidateInstability)
			{
				AddEntryCoresItem(coresItem, array, cache2, subEntry, NoRegressionDetectedMode.EvidenceInsufficient, null);
				cache5 = cache2;
				dictionary2 = new Dictionary<string, int>(coresItem.GetDictionary3());
				continue;
			}
			SubEntry2 subEntry2 = await ResolveSubEntry2Async(coresItem, array, cache2, subEntry, items5, LegacyMode.GroupInteractionRefinement, "AutoTuneGroupInteractionRemeasure", cancellationToken, items4, count6, text8);
			AddEntryCoresItem(coresItem, array, cache2, subEntry2.GetSubEntry(), ResolveNoRegressionDetectedMode(subEntry2.GetKind()), null);
			if (subEntry2.GetKind() != Kind.EvidenceInsufficient || !_versionModel15.GetFlag())
			{
				Kind kind = subEntry2.GetKind();
				if ((uint)(kind - 1) > 1u)
				{
					cache4 = cache2;
					dictionary = new Dictionary<string, int>(coresItem.GetDictionary3());
					CleanupResources(coresItem, array, cache2, flag3: true);
					if (subEntry2.GetKind() == Kind.MeaningfulGain)
					{
						cache7 = new Dictionary<int, int>(cache2);
						items5 = subEntry2.GetSubEntry().GetReadOnlyList();
						flag = true;
					}
					continue;
				}
				if (subEntry2.GetKind() == Kind.Regression)
				{
					CleanupResourcesRecommendedValueModel(array, cache2);
				}
				cache5 = cache2;
				dictionary2 = new Dictionary<string, int>(coresItem.GetDictionary3());
				flag2 = true;
				await ApplyCoresItemAsync4(coresItem, "AutoTuneGroupPerformanceBoundaryRestore", cancellationToken);
				break;
			}
			throw ResolveStateItem(NotStartedMode.Aborted, "PerformanceEvidenceInsufficient:GroupInteractionRefinement", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		Dictionary<int, int> dictionary3 = new Dictionary<int, int>(cache6);
		if (!flag)
		{
			await CleanupResourcesAsync(coresItem, cache3, array, "AutoTuneGroupInteractionKnownGoodRestore", cancellationToken);
		}
		else
		{
			await ApplyCoresItemAsync4(coresItem, "AutoTuneGroupInteractionPassRestore", cancellationToken);
			Dictionary<int, int> cache = array.ToDictionary((RecommendedValueModel recommendedVal153) => recommendedVal153.GetNumber(), (RecommendedValueModel recommendedVal290) => Math.Max(CalculateValueInt32(cache4[recommendedVal290.GetNumber()], cache6[recommendedVal290.GetNumber()]), cache7[recommendedVal290.GetNumber()]));
			SubEntry subEntry3;
			while (true)
			{
				subEntry3 = await ResolveSubEntryAsyncCoresItem(coresItem, array, cache, LegacyMode.GroupInteractionRefinement, "AutoTuneGroupInteractionSafety", flag5: true, Math.Max(1, GetAlgorithmVersionModel().ConfirmationRounds), cancellationToken, flag8: false, items4, count6, text8 + ":Safety");
				ApplyCoresItem(coresItem, subEntry3.GetClassificationModel());
				if (subEntry3.GetClassificationModel().Classification != BoosterX.Core.PassedMode.CandidateInstability)
				{
					break;
				}
				AddEntryCoresItem(coresItem, array, cache, subEntry3, NoRegressionDetectedMode.EvidenceInsufficient, null);
				if (!array.All((RecommendedValueModel recommendedVal51) => cache[recommendedVal51.GetNumber()] >= cache6[recommendedVal51.GetNumber()]))
				{
					cache = array.ToDictionary((RecommendedValueModel recommendedVal154) => recommendedVal154.GetNumber(), (RecommendedValueModel recommendedVal52) => CalculateValue2(cache[recommendedVal52.GetNumber()], cache6[recommendedVal52.GetNumber()]));
					continue;
				}
				throw ResolveStateItem(NotStartedMode.Aborted, "GroupInteractionSafetyValidationFailed", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
			}
			SubEntry2 subEntry4 = await ResolveSubEntry2Async(coresItem, array, cache, subEntry3, readOnlyList, LegacyMode.GroupInteractionRefinement, "AutoTuneGroupInteractionSafetyRemeasure", cancellationToken, items4, count6, text8 + ":Safety");
			AddEntryCoresItem(coresItem, array, cache, subEntry4.GetSubEntry(), ResolveNoRegressionDetectedMode(subEntry4.GetKind()), null);
			if (subEntry4.GetKind() == Kind.EvidenceInsufficient && _versionModel15.GetFlag())
			{
				throw ResolveStateItem(NotStartedMode.Aborted, "PerformanceEvidenceInsufficient:GroupInteractionSafety", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
			}
			Kind kind = subEntry4.GetKind();
			if ((uint)(kind - 1) <= 1u)
			{
				if (subEntry4.GetKind() == Kind.Regression)
				{
					CleanupResourcesRecommendedValueModel(array, cache);
				}
				await CleanupResourcesAsync(coresItem, cache3, array, "AutoTuneGroupInteractionNoGainRestore", cancellationToken);
				flag = false;
			}
			else
			{
				CleanupResources(coresItem, array, cache, flag3: true);
				coresItem.GetDictionary9()[FormatText(array)] = subEntry4.GetSubEntry().GetReadOnlyList();
				dictionary3 = cache;
				flag = array.Any((RecommendedValueModel recommendedVal53) => cache[recommendedVal53.GetNumber()] < cache6[recommendedVal53.GetNumber()]);
			}
		}
		Dictionary<string, int> dictionary4 = new Dictionary<string, int>(coresItem.GetDictionary2());
		CandidateModel obj = new CandidateModel
		{
			Candidate = map.Values.Min(),
			CoreIndices = array.Select((RecommendedValueModel recommendedVal155) => recommendedVal155.GetNumber()).ToArray(),
			LeftCoreIndices = items2.Select((RecommendedValueModel recommendedVal156) => recommendedVal156.GetNumber()).ToArray(),
			RightCoreIndices = items3.Select((RecommendedValueModel recommendedVal157) => recommendedVal157.GetNumber()).ToArray(),
			Classification = (flag2 ? "GroupPerformanceBoundary" : "InteractionSuspected"),
			Depth = count6
		};
		int[] array2;
		if (items4 != null)
		{
			array2 = items4.ToArray();
			if (array2 != null)
			{
				goto IL_0e11;
			}
		}
		array2 = Array.Empty<int>();
		goto IL_0e11;
		IL_0e11:
		obj.ParentCoreIndices = array2;
		obj.Relationship = text8;
		obj.PassValuesByCore = new Dictionary<int, int>(cache4);
		obj.FailValuesByCore = new Dictionary<int, int>(cache5);
		obj.PerformancePreferredValuesByCore = new Dictionary<int, int>(cache7);
		obj.ValidatedValuesByCore = new Dictionary<int, int>(dictionary3);
		obj.PassVector = dictionary;
		obj.FailVector = dictionary2;
		obj.ValidatedVector = dictionary4;
		obj.PassVectorFingerprint = BootIdentityModel2.FormatText(dictionary);
		obj.FailVectorFingerprint = BootIdentityModel2.FormatText(dictionary2);
		obj.ValidatedVectorFingerprint = BootIdentityModel2.FormatText(dictionary4);
		obj.PerformanceImproved = flag;
		obj.Confidence = (flag ? "ScreenPassedWithSafetyMargin" : "KnownGoodRetained");
		CandidateModel candidateModel = obj;
		coresItem.GetList6().Add(candidateModel);
		_sessionService.EnsureDirectory(new
		{
			SessionId = coresItem.GetGuid(),
			Phase = "GroupInteractionBoundary",
			CoreIndices = candidateModel.CoreIndices,
			ParentCoreIndices = candidateModel.ParentCoreIndices,
			Depth = candidateModel.Depth,
			Relationship = candidateModel.Relationship,
			PassValuesByCore = candidateModel.PassValuesByCore,
			FailValuesByCore = candidateModel.FailValuesByCore,
			PerformancePreferredValuesByCore = candidateModel.PerformancePreferredValuesByCore,
			ValidatedValuesByCore = candidateModel.ValidatedValuesByCore,
			PassVector = candidateModel.PassVector,
			FailVector = candidateModel.FailVector,
			ValidatedVector = candidateModel.ValidatedVector,
			PassVectorFingerprint = candidateModel.PassVectorFingerprint,
			FailVectorFingerprint = candidateModel.FailVectorFingerprint,
			ValidatedVectorFingerprint = candidateModel.ValidatedVectorFingerprint,
			PerformanceImproved = candidateModel.PerformanceImproved,
			Confidence = candidateModel.Confidence,
			WorkloadSignature = coresItem.GetText5(),
			ConfigurationHash = _algorithmVersionModel?.Name,
			HardwareWrites = (coresItem.GetFlag4() ? new int?(0) : null)
		});
		ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, array[0], map.Values.Min(), count6, "GroupInteractionBoundary", null);
		return candidateModel;
	}

	private async Task AddEntryAsync2(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map, CancellationToken cancellationToken, int count4)
	{
		if (count4 > GetAlgorithmVersionModel().Count11 || items.Count < 2)
		{
			return;
		}
		RecommendedValueModel[] array = items.OrderBy((RecommendedValueModel recommendedVal158) => recommendedVal158.GetNullable3()).ThenBy((RecommendedValueModel recommendedVal159) => recommendedVal159.GetNullable4()).ToArray();
		int count5 = (array.Length + 1) / 2;
		IReadOnlyList<RecommendedValueModel>[] source = new IReadOnlyList<RecommendedValueModel>[2]
		{
			array.Take(count5).ToArray(),
			array.Skip(count5).ToArray()
		};
		int[] array2 = array.Select((RecommendedValueModel recommendedVal160) => recommendedVal160.GetNumber()).ToArray();
		Dictionary<string, int> map2 = new Dictionary<string, int>(coresItem.GetDictionary2());
		IReadOnlyList<ClassificationModel> items166 = await ResolveReadOnlyListAsync(coresItem, array, LegacyMode.SubgroupDeepening, cancellationToken, array2, count4, "SubgroupDeepeningParentBaseline");
		IReadOnlyList<ClassificationModel> readOnlyList = null;
		IReadOnlyList<RecommendedValueModel> list = null;
		Dictionary<int, int> cache3 = null;
		Dictionary<string, int> dictionary = null;
		List<(IReadOnlyList<RecommendedValueModel>, Dictionary<int, int>)> list2 = new List<(IReadOnlyList<RecommendedValueModel>, Dictionary<int, int>)>();
		foreach (IReadOnlyList<RecommendedValueModel> item in source.Where((IReadOnlyList<RecommendedValueModel> items161) => items161.Count > 0))
		{
			await CleanupResourcesAsync(coresItem, map2, array, "AutoTuneSubgroupParentRestore", cancellationToken);
			Dictionary<int, int> cache2 = item.ToDictionary((RecommendedValueModel recommendedVal162) => recommendedVal162.GetNumber(), (RecommendedValueModel recommendedVal14) => map[recommendedVal14.GetNumber()]);
			if (item.All((RecommendedValueModel recommendedVal259) => cache2[recommendedVal259.GetNumber()] >= coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedVal259)]))
			{
				continue;
			}
			Dictionary<string, int> cache4 = ResolveDictionary(map2, item, cache2);
			if (IsValidCoresItem(coresItem, cache4))
			{
				continue;
			}
			IReadOnlyList<ClassificationModel> items167 = await ResolveReadOnlyListAsync(coresItem, item, LegacyMode.SubgroupDeepening, cancellationToken, array2, count4, "SubgroupDeepeningBaseline");
			SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, item, cache2, LegacyMode.SubgroupDeepening, "AutoTuneSubgroupDeepening", flag5: true, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: false, array2, count4, "SubgroupDeepeningChild");
			ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
			if (subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.CandidateInstability)
			{
				AddEntryCoresItem(coresItem, item, cache2, subEntry, NoRegressionDetectedMode.EvidenceInsufficient, null);
				await ApplyCoresItemAsyncCoresItem(coresItem, item, cache2, cancellationToken, count4, array2, "SubgroupDeepeningChild", subEntry.GetClassificationModel().FailureCoreIndices);
				continue;
			}
			SubEntry2 subEntry2 = await ResolveSubEntry2Async(coresItem, item, cache2, subEntry, items167, LegacyMode.SubgroupDeepening, "AutoTuneSubgroupDeepeningRemeasure", cancellationToken, array2, count4, "SubgroupDeepeningChild");
			AddEntryCoresItem(coresItem, item, cache2, subEntry2.GetSubEntry(), ResolveNoRegressionDetectedMode(subEntry2.GetKind()), null);
			if (subEntry2.GetKind() != Kind.EvidenceInsufficient || !_versionModel15.GetFlag())
			{
				Kind kind = subEntry2.GetKind();
				if ((uint)(kind - 1) <= 1u)
				{
					if (subEntry2.GetKind() == Kind.Regression)
					{
						CleanupResourcesRecommendedValueModel(item, cache2);
					}
					continue;
				}
				Dictionary<int, int> map3 = array.ToDictionary((RecommendedValueModel recommendedVal163) => recommendedVal163.GetNumber(), (RecommendedValueModel recommendedVal260) => cache4[FormatTextRecommendedValueModel(recommendedVal260)]);
				SubEntry subEntry3 = await ResolveSubEntryAsyncCoresItem(coresItem, array, map3, LegacyMode.SubgroupDeepening, "AutoTuneSubgroupWholeVector", flag5: false, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: false, array2, count4, "SubgroupDeepeningWholeVector");
				ApplyCoresItem(coresItem, subEntry3.GetClassificationModel());
				if (subEntry3.GetClassificationModel().Classification != 0)
				{
					continue;
				}
				SubEntry2 subEntry4 = await ResolveSubEntry2Async(coresItem, array, map3, subEntry3, items166, LegacyMode.SubgroupDeepening, "AutoTuneSubgroupWholeVectorRemeasure", cancellationToken, array2, count4, "SubgroupDeepeningWholeVector");
				if (subEntry4.GetKind() != Kind.EvidenceInsufficient || !_versionModel15.GetFlag())
				{
					if (subEntry4.GetKind() == Kind.MeaningfulGain)
					{
						list2.Add((item, cache2));
						if (readOnlyList == null || ResolveKindClassificationModel(readOnlyList, subEntry4.GetSubEntry().GetReadOnlyList()) == Kind.MeaningfulGain)
						{
							readOnlyList = subEntry4.GetSubEntry().GetReadOnlyList();
							list = item;
							cache3 = cache2;
							dictionary = cache4;
						}
					}
					continue;
				}
				throw ResolveStateItem(NotStartedMode.Aborted, "PerformanceEvidenceInsufficient:SubgroupWholeVector", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
			}
			throw ResolveStateItem(NotStartedMode.Aborted, "PerformanceEvidenceInsufficient:SubgroupDeepening", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		await CleanupResourcesAsync(coresItem, map2, array, "AutoTuneSubgroupSelectionRestore", cancellationToken);
		if (dictionary == null)
		{
			return;
		}
		await ApplyCoresItemAsync6(coresItem, dictionary, "AutoTuneSubgroupPreferred", cancellationToken);
		CleanupResources(coresItem, list, cache3, flag3: true);
		foreach (RecommendedValueModel item2 in list.Where((RecommendedValueModel recommendedVal15) => cache3[recommendedVal15.GetNumber()] == GetAlgorithmVersionModel().MinimumCo))
		{
			item2.SetFlag(enabled: true);
			item2.SetFlagBoolean(enabled: true);
		}
		foreach (var valueTuple17 in list2.Where(((IReadOnlyList<RecommendedValueModel>, Dictionary<int, int>) valueTuple16) => valueTuple16.Item1 != list))
		{
			for (int i = 0; i < GetAlgorithmVersionModel().Count10; i++)
			{
				Dictionary<int, int> cache = valueTuple17.Item1.ToDictionary((RecommendedValueModel recommendedVal164) => recommendedVal164.GetNumber(), delegate(RecommendedValueModel recommendedVal42)
				{
					int num = coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedVal42)];
					int num2 = valueTuple17.Item2[recommendedVal42.GetNumber()];
					return num2 + (num - num2) / (2 * GetAlgorithmVersionModel().BackendStep) * GetAlgorithmVersionModel().BackendStep;
				});
				if (valueTuple17.Item1.All((RecommendedValueModel recommendedVal312) => cache[recommendedVal312.GetNumber()] == coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedVal312)]))
				{
					break;
				}
				Dictionary<string, int> map4 = ResolveDictionary(coresItem.GetDictionary2(), valueTuple17.Item1, cache);
				if (!IsValidCoresItem(coresItem, map4))
				{
					IReadOnlyList<ClassificationModel> items167 = await ResolveReadOnlyListAsync(coresItem, valueTuple17.Item1, LegacyMode.SubgroupDeepening, cancellationToken, array2, count4, "SubgroupCombinationBaseline");
					SubEntry subEntry5 = await ResolveSubEntryAsyncCoresItem(coresItem, valueTuple17.Item1, cache, LegacyMode.SubgroupDeepening, "AutoTuneSubgroupCombinationProbe", flag5: true, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: false, array2, count4, "SubgroupCombinationChild");
					ApplyCoresItem(coresItem, subEntry5.GetClassificationModel());
					if (subEntry5.GetClassificationModel().Classification != BoosterX.Core.PassedMode.CandidateInstability)
					{
						SubEntry2 subEntry6 = await ResolveSubEntry2Async(coresItem, valueTuple17.Item1, cache, subEntry5, items167, LegacyMode.SubgroupDeepening, "AutoTuneSubgroupCombinationRemeasure", cancellationToken, array2, count4, "SubgroupCombinationChild");
						AddEntryCoresItem(coresItem, valueTuple17.Item1, cache, subEntry6.GetSubEntry(), ResolveNoRegressionDetectedMode(subEntry6.GetKind()), null);
						if (subEntry6.GetKind() != Kind.EvidenceInsufficient || !_versionModel15.GetFlag())
						{
							if (subEntry6.GetKind() == Kind.MeaningfulGain)
							{
								CleanupResources(coresItem, valueTuple17.Item1, cache, flag3: true);
								if (valueTuple17.Item1.All((RecommendedValueModel recommendedVal313) => cache[recommendedVal313.GetNumber()] == valueTuple17.Item2[recommendedVal313.GetNumber()]))
								{
									break;
								}
								continue;
							}
							if (subEntry6.GetKind() == Kind.Regression)
							{
								CleanupResourcesRecommendedValueModel(valueTuple17.Item1, cache);
							}
							await ApplyCoresItemAsync4(coresItem, "AutoTuneSubgroupCombinationNoGain", cancellationToken);
							break;
						}
						throw ResolveStateItem(NotStartedMode.Aborted, "PerformanceEvidenceInsufficient:SubgroupCombination", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
					}
					AddEntryCoresItem(coresItem, valueTuple17.Item1, cache, subEntry5, NoRegressionDetectedMode.EvidenceInsufficient, null);
					await ApplyCoresItemAsyncCoresItem(coresItem, valueTuple17.Item1, cache, cancellationToken, count4, array2, "SubgroupCombinationChild", subEntry5.GetClassificationModel().FailureCoreIndices);
					break;
				}
				if (valueTuple17.Item1.Count <= 1)
				{
					break;
				}
				int count6 = (valueTuple17.Item1.Count + 1) / 2;
				foreach (RecommendedValueModel[] item3 in new RecommendedValueModel[2][]
				{
					valueTuple17.Item1.Take(count6).ToArray(),
					valueTuple17.Item1.Skip(count6).ToArray()
				}.Where((RecommendedValueModel[] items165) => items165.Length != 0))
				{
					Dictionary<int, int> map3 = item3.ToDictionary((RecommendedValueModel recommendedVal166) => recommendedVal166.GetNumber(), (RecommendedValueModel recommendedVal43) => valueTuple17.Item2[recommendedVal43.GetNumber()]);
					if (IsValidCoresItem(coresItem, ResolveDictionary(coresItem.GetDictionary2(), item3, map3)))
					{
						continue;
					}
					IReadOnlyList<ClassificationModel> items168 = await ResolveReadOnlyListAsync(coresItem, item3, LegacyMode.SubgroupDeepening, cancellationToken, array2, count4 + 1, "SubgroupCombinationSplitBaseline");
					SubEntry subEntry7 = await ResolveSubEntryAsyncCoresItem(coresItem, item3, map3, LegacyMode.SubgroupDeepening, "AutoTuneSubgroupCombinationSplit", flag5: true, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: false, valueTuple17.Item1.Select((RecommendedValueModel recommendedVal167) => recommendedVal167.GetNumber()).ToArray(), count4 + 1, "SubgroupCombinationSplitChild");
					ApplyCoresItem(coresItem, subEntry7.GetClassificationModel());
					if (subEntry7.GetClassificationModel().Classification == BoosterX.Core.PassedMode.CandidateInstability)
					{
						AddEntryCoresItem(coresItem, item3, map3, subEntry7, NoRegressionDetectedMode.EvidenceInsufficient, null);
						await ApplyCoresItemAsyncCoresItem(coresItem, item3, map3, cancellationToken, count4 + 1, valueTuple17.Item1.Select((RecommendedValueModel recommendedVal168) => recommendedVal168.GetNumber()).ToArray(), "SubgroupCombinationSplitChild", subEntry7.GetClassificationModel().FailureCoreIndices);
						continue;
					}
					SubEntry2 subEntry8 = await ResolveSubEntry2Async(coresItem, item3, map3, subEntry7, items168, LegacyMode.SubgroupDeepening, "AutoTuneSubgroupCombinationSplitRemeasure", cancellationToken, array2, count4 + 1, "SubgroupCombinationSplitChild");
					AddEntryCoresItem(coresItem, item3, map3, subEntry8.GetSubEntry(), ResolveNoRegressionDetectedMode(subEntry8.GetKind()), null);
					if (subEntry8.GetKind() != Kind.EvidenceInsufficient || !_versionModel15.GetFlag())
					{
						if (subEntry8.GetKind() == Kind.MeaningfulGain)
						{
							CleanupResources(coresItem, item3, map3, flag3: true);
							continue;
						}
						if (subEntry8.GetKind() == Kind.Regression)
						{
							CleanupResourcesRecommendedValueModel(item3, map3);
						}
						await ApplyCoresItemAsync4(coresItem, "AutoTuneSubgroupCombinationSplitRestore", cancellationToken);
						continue;
					}
					throw ResolveStateItem(NotStartedMode.Aborted, "PerformanceEvidenceInsufficient:SubgroupCombinationSplit", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
				}
				break;
			}
		}
		AppLogger.Info($"[AutoCoSubgroupDeepening] session={coresItem.GetGuid()}; depth={count4}; " + "parent=" + string.Join(",", array2) + "; accepted=" + string.Join(",", list.Select((RecommendedValueModel recommendedVal169) => recommendedVal169.GetNumber())) + "; vector=" + BootIdentityModel2.FormatText(coresItem.GetDictionary2()));
	}

	private async Task<IReadOnlyList<ClassificationModel>> ResolveReadOnlyListAsync(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, LegacyMode legacyMode, CancellationToken cancellationToken, IReadOnlyList<int> items2, int count5, string text6)
	{
		await ApplyCoresItemAsync4(coresItem, "AutoTuneInteractionBaselineRestore", cancellationToken);
		Dictionary<int, int> map = items.ToDictionary((RecommendedValueModel recommendedVal170) => recommendedVal170.GetNumber(), (RecommendedValueModel recommendedVal74) => coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedVal74)]);
		SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, items, map, legacyMode, "AutoTuneInteractionBaseline", flag5: false, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: true, items2, count5, text6);
		ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
		if (subEntry.GetClassificationModel().Classification != 0)
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "KnownGoodInteractionBaselineFailed:" + subEntry.GetClassificationModel().Reason, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		coresItem.GetDictionary7()[FormatTextCoresItem(coresItem, items)] = subEntry.GetReadOnlyList();
		ResetState(coresItem);
		return subEntry.GetReadOnlyList();
	}

	private async Task<SubEntry2> ResolveSubEntry2Async(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map, SubEntry subEntry, IReadOnlyList<ClassificationModel> items2, LegacyMode legacyMode, string text6, CancellationToken cancellationToken, IReadOnlyList<int> items3, int count9, string text10)
	{
		Kind kind = ResolveKind(coresItem, items, items2, subEntry.GetReadOnlyList());
		if (kind != Kind.EvidenceInsufficient || !_versionModel15.GetFlag())
		{
			SubEntry2 subEntry2 = new SubEntry2();
			subEntry2.SetSubEntry(subEntry);
			subEntry2.SetKind(kind);
			return subEntry2;
		}
		SubEntry subEntry3 = await ResolveSubEntryAsyncCoresItem(coresItem, items, map, legacyMode, text6, flag5: false, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: false, items3, count9, text10 + ":Remeasure");
		ApplyCoresItem(coresItem, subEntry3.GetClassificationModel());
		if (subEntry3.GetClassificationModel().Classification == BoosterX.Core.PassedMode.CandidateInstability)
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "ContradictoryCandidateEvidence", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		SubEntry2 subEntry4 = new SubEntry2();
		subEntry4.SetSubEntry(subEntry3);
		subEntry4.SetKind(ResolveKind(coresItem, items, items2, subEntry3.GetReadOnlyList()));
		return subEntry4;
	}

	private async Task CleanupResourcesAsync(CoresItem coresItem, IReadOnlyDictionary<string, int> map, IReadOnlyList<RecommendedValueModel> items, string text3, CancellationToken cancellationToken)
	{
		coresItem.SetDictionary2(map.ToDictionary((KeyValuePair<string, int> keyValuePair171) => keyValuePair171.Key, (KeyValuePair<string, int> keyValuePair172) => keyValuePair172.Value));
		foreach (RecommendedValueModel item in items)
		{
			int value = map[FormatTextRecommendedValueModel(item)];
			coresItem.GetDictionary10()[FormatTextRecommendedValueModel(item)] = value;
			item.SetNullable3(value);
		}
		await ApplyCoresItemAsync6(coresItem, coresItem.GetDictionary2(), text3, cancellationToken);
		ResetState(coresItem);
	}

	private Dictionary<string, int> ResolveDictionary(IReadOnlyDictionary<string, int> map, IEnumerable<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map2)
	{
		Dictionary<string, int> dictionary = map.ToDictionary((KeyValuePair<string, int> keyValuePair173) => keyValuePair173.Key, (KeyValuePair<string, int> keyValuePair174) => keyValuePair174.Value);
		foreach (RecommendedValueModel item in items)
		{
			dictionary[FormatTextRecommendedValueModel(item)] = map2[item.GetNumber()];
		}
		return dictionary;
	}

	private int CalculateValueInt32(int value, int count)
	{
		int value2 = Math.Min(count, Math.Min(GetAlgorithmVersionModel().MaximumCo, value + GetAlgorithmVersionModel().SafetyMargin));
		return CalculateValue3(value2);
	}

	private int CalculateValue2(int value, int count)
	{
		return CalculateValue3(Math.Min(count, value + Math.Max(GetAlgorithmVersionModel().BackendStep, GetAlgorithmVersionModel().SafetyMargin)));
	}

	private int CalculateValue3(int value)
	{
		int num = Math.Max(GetAlgorithmVersionModel().MinimumCo, Math.Min(GetAlgorithmVersionModel().MaximumCo, value)) - GetAlgorithmVersionModel().MinimumCo;
		return Math.Min(GetAlgorithmVersionModel().MaximumCo, GetAlgorithmVersionModel().MinimumCo + (num + GetAlgorithmVersionModel().BackendStep - 1) / GetAlgorithmVersionModel().BackendStep * GetAlgorithmVersionModel().BackendStep);
	}

	private async Task<SubEntry> ResolveSubEntryAsync(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyList<RecommendedValueModel> items2, IReadOnlyDictionary<int, int> map, CancellationToken cancellationToken, int count5)
	{
		Dictionary<int, int> dictionary = items2.ToDictionary((RecommendedValueModel recommendedVal175) => recommendedVal175.GetNumber(), (RecommendedValueModel recommendedVal248) => map[recommendedVal248.GetNumber()]);
		SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, items2, dictionary, LegacyMode.FaultIsolation, "AutoTuneFaultIsolation", flag5: true, (GetAlgorithmVersionModel().Mode != AmdAutoCoPreset.Thorough) ? 1 : 2, cancellationToken, flag8: false, items.Select((RecommendedValueModel recommendedVal176) => recommendedVal176.GetNumber()).ToArray(), count5, "FaultIsolationChild");
		AddEntryCoresItem(coresItem, items2, dictionary, subEntry, NoRegressionDetectedMode.NoRegressionDetected, null);
		ApplyCoresItem5(coresItem, NotStartedMode.ValidatingCandidate, coresItem.GetList().Single((NormalizedCoreIndexModel normalizedCore249) => normalizedCore249.NormalizedCoreIndex == items2[0].GetNumber()), dictionary.Values.Min(), $"FaultIsolation:{items2.Count}", subEntry.GetClassificationModel(), null, flag7: true);
		return subEntry;
	}

	private async Task ApplyCoresItemAsync3(CoresItem coresItem, RecommendedValueModel recommendedValueModel, int count2, CancellationToken cancellationToken)
	{
		int num = coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedValueModel)];
		int num2 = count2;
		recommendedValueModel.SetNullable4(num2);
		int num3;
		while (Math.Abs(num - num2) > Math.Max(GetAlgorithmVersionModel().BackendStep, GetAlgorithmVersionModel().RefinementStep))
		{
			num3 = num2 + (num - num2) / (2 * GetAlgorithmVersionModel().BackendStep) * GetAlgorithmVersionModel().BackendStep;
			if (num3 == num || num3 == num2)
			{
				break;
			}
			Dictionary<int, int> map = new Dictionary<int, int> { [recommendedValueModel.GetNumber()] = num3 };
			SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, new BoosterX.Core.SingleItemReadOnlyList<RecommendedValueModel>(recommendedValueModel), map, LegacyMode.NumericRefinement, "AutoTuneNumericRefinement", flag5: true, Math.Max(1, GetAlgorithmVersionModel().ConfirmationRounds), cancellationToken, flag8: false, null, 0, null);
			ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
			AddEntryCoresItem(coresItem, new BoosterX.Core.SingleItemReadOnlyList<RecommendedValueModel>(recommendedValueModel), map, subEntry, NoRegressionDetectedMode.NoRegressionDetected, null);
			if (subEntry.GetClassificationModel().Classification != 0)
			{
				num2 = num3;
				continue;
			}
			num = num3;
			coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedValueModel)] = num3;
			coresItem.GetDictionary10()[FormatTextRecommendedValueModel(recommendedValueModel)] = num3;
			ResetState(coresItem);
		}
		int num4 = Math.Min(GetAlgorithmVersionModel().MaximumCo, num + GetAlgorithmVersionModel().SafetyMargin);
		num4 -= (num4 - GetAlgorithmVersionModel().MinimumCo) % GetAlgorithmVersionModel().BackendStep;
		num3 = 0;
		while (true)
		{
			Dictionary<int, int> map2 = new Dictionary<int, int> { [recommendedValueModel.GetNumber()] = num4 };
			SubEntry subEntry2 = await ResolveSubEntryAsyncCoresItem(coresItem, new BoosterX.Core.SingleItemReadOnlyList<RecommendedValueModel>(recommendedValueModel), map2, LegacyMode.CoreValidation, "AutoTuneWeakCoreValidation", flag5: true, Math.Max(1, GetAlgorithmVersionModel().ConfirmationRounds), cancellationToken, flag8: false, null, 0, null);
			ApplyCoresItem(coresItem, subEntry2.GetClassificationModel());
			if (subEntry2.GetClassificationModel().Classification == BoosterX.Core.PassedMode.Passed)
			{
				break;
			}
			if (num4 < GetAlgorithmVersionModel().MaximumCo && num3 < GetAlgorithmVersionModel().Count)
			{
				num4 = Math.Min(GetAlgorithmVersionModel().MaximumCo, num4 + Math.Max(GetAlgorithmVersionModel().BackendStep, GetAlgorithmVersionModel().SafetyMargin));
				num4 -= (num4 - GetAlgorithmVersionModel().MinimumCo) % GetAlgorithmVersionModel().BackendStep;
				num3++;
				continue;
			}
			throw ResolveStateItem(NotStartedMode.Aborted, "WeakCoreFinalValidationFailed:" + recommendedValueModel.GetNumber(), BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedValueModel)] = num4;
		ResetState(coresItem);
		recommendedValueModel.SetNullable3(num);
		recommendedValueModel.SetNullable4(num2);
		AddEntry(coresItem, recommendedValueModel, num4, "WeakCoreRefined");
		AppLogger.Info($"[AutoCoWeakCore] core={recommendedValueModel.GetNumber()}; pass={num}; fail={num2}; validated={num4}; frozen=true");
	}

	private async Task<SubEntry> ResolveSubEntryAsyncCoresItem(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map, LegacyMode legacyMode, string text4, bool flag5, int count6, CancellationToken cancellationToken, bool flag8, IReadOnlyList<int> items2, int count10, string text11)
	{
		coresItem.SetLegacyMode(legacyMode);
		coresItem.SetList(items.Select((RecommendedValueModel recommendedVal177) => recommendedVal177.GetNumber()).OrderBy((int value178) => value178).ToList());
		CoresItem coresItem2 = coresItem;
		List<int> list;
		if (items2 != null)
		{
			list = items2.OrderBy((int value179) => value179).ToList();
			if (list != null)
			{
				goto IL_00ff;
			}
		}
		list = new List<int>();
		goto IL_00ff;
		IL_00ff:
		coresItem2.SetListInt32(list);
		coresItem.SetNumber(count10);
		coresItem.SetText2(text11);
		coresItem.SetDictionary4(map.ToDictionary((KeyValuePair<int, int> keyValuePair180) => keyValuePair180.Key, (KeyValuePair<int, int> keyValuePair181) => keyValuePair181.Value));
		Dictionary<string, int> cache = new Dictionary<string, int>(coresItem.GetDictionary2());
		foreach (RecommendedValueModel item in items)
		{
			cache[FormatTextRecommendedValueModel(item)] = map[item.GetNumber()];
		}
		coresItem.SetDictionary3(cache);
		if (coresItem.GetList7().Any((Dictionary<string, int> map68) => IsValidReadOnlyDictionary(map68, cache)))
		{
			ClassificationModel classificationModel = new ClassificationModel
			{
				Classification = BoosterX.Core.PassedMode.CandidateInstability,
				Status = PassedMode2.CalculationMismatch,
				Reason = "RetainedVerifiedComputationFailure",
				Synthetic = coresItem.GetFlag4()
			};
			SubEntry subEntry = new SubEntry();
			subEntry.SetClassificationModel(classificationModel);
			subEntry.SetClassificationModel3(new BoosterX.Core.SingleItemReadOnlyList<ClassificationModel>(classificationModel));
			return subEntry;
		}
		if ((uint)(legacyMode - 19) <= 1u)
		{
			Dictionary<string, int> value180 = coresItem.Cores.Where((RecommendedValueModel recommendedVal69) => !coresItem.GetList2().Contains(recommendedVal69.GetNumber())).ToDictionary((RecommendedValueModel recommendedVal182) => FormatTextRecommendedValueModel(recommendedVal182), (RecommendedValueModel recommendedVal70) => cache[FormatTextRecommendedValueModel(recommendedVal70)]);
			AppLogger.Info($"[AutoCoInteractionCandidate] session={coresItem.GetGuid()}; phase={legacyMode}; " + "subset=" + string.Join(",", coresItem.GetList2()) + "; values=" + JsonConvert.SerializeObject2(map) + "; rest=" + JsonConvert.SerializeObject2(value180) + "; exact=" + JsonConvert.SerializeObject2(cache) + "; parent=" + string.Join(",", coresItem.GetList3()) + "; " + $"depth={count10}; relationship={text11}");
		}
		int value181 = map.Values.Min();
		coresItem.SetNullable(value181);
		if (flag5)
		{
			await ApplyCoresItemAsync6(coresItem, cache, text4, cancellationToken);
		}
		List<ClassificationModel> list2 = new List<ClassificationModel>();
		int number = GetHighBoostService().GetNumber2();
		int num = number;
		int num2 = num;
		int num3 = 0;
		SubEntry subEntry3;
		while (true)
		{
			if (num3 < num2)
			{
				ApplyCoresItem3(coresItem, cancellationToken);
				coresItem.SetNumber3(0);
				RecommendedValueModel recommendedValueModel = items[coresItem.GetNumber4() % items.Count];
				NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList().Single((NormalizedCoreIndexModel normalizedCore308) => normalizedCore308.NormalizedCoreIndex == recommendedValueModel.GetNumber());
				ClassificationModel classificationModel2 = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, map[recommendedValueModel.GetNumber()], flag8, flag4: false, flag5: false, cancellationToken, coresItem.GetList2(), cache, map, (AmdAutoCoOption)4);
				list2.Add(classificationModel2);
				if (classificationModel2.Status.GetValueOrDefault() != PassedMode2.CalculationMismatch)
				{
					if (classificationModel2.Classification == BoosterX.Core.PassedMode.Passed)
					{
						if (list2.Count < num)
						{
							num3++;
							continue;
						}
						SubEntry subEntry2 = new SubEntry();
						subEntry2.SetClassificationModel(classificationModel2);
						subEntry2.SetClassificationModel3(list2);
						subEntry3 = subEntry2;
						if (!flag8 && IsValidLegacyMode(legacyMode, text11))
						{
							break;
						}
						return subEntry3;
					}
					SubEntry subEntry4 = new SubEntry();
					subEntry4.SetClassificationModel(classificationModel2);
					subEntry4.SetClassificationModel3(list2);
					return subEntry4;
				}
				if (list2.Any((ClassificationModel classification183) => classification183.Classification == BoosterX.Core.PassedMode.Passed))
				{
					throw ResolveStateItem(NotStartedMode.Aborted, "VerifiedComputationFailureAfterPass", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
				}
				SubEntry subEntry5 = new SubEntry();
				subEntry5.SetClassificationModel(classificationModel2);
				subEntry5.SetClassificationModel3(list2);
				return subEntry5;
			}
			SubEntry subEntry6 = new SubEntry();
			subEntry6.SetClassificationModel(list2.Last());
			subEntry6.SetClassificationModel3(list2);
			return subEntry6;
		}
		return await ResolveSubEntryAsync2(coresItem, items, map, subEntry3, Math.Max(count6, GetAlgorithmVersionModel().Count8), cancellationToken);
	}

	private async Task<SubEntry> ResolveSubEntryAsync2(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map, SubEntry subEntry, int count4, CancellationToken cancellationToken)
	{
		ApplyCoresItem3(coresItem, cancellationToken);
		if (subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.Passed && BootIdentityModelHelper.IsValidBootIdentityModel2(GetBootIdentityModel2(), coresItem.GetDictionary3()))
		{
			ClassificationModel classificationModel = null;
			for (int i = 0; i < count4; i++)
			{
				coresItem.SetNumber3(i);
				RecommendedValueModel recommendedValueModel = items[i % items.Count];
				NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList().Single((NormalizedCoreIndexModel normalizedCore22) => normalizedCore22.NormalizedCoreIndex == recommendedValueModel.GetNumber());
				classificationModel = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, map[recommendedValueModel.GetNumber()], flag3: false, flag4: false, flag5: false, cancellationToken, coresItem.GetList2(), coresItem.GetDictionary3(), map, (AmdAutoCoOption)5);
				if (classificationModel.Classification != 0)
				{
					SubEntry subEntry2 = new SubEntry();
					subEntry2.SetClassificationModel(classificationModel);
					subEntry2.SetClassificationModel3(subEntry.GetReadOnlyList());
					subEntry2.SetClassificationModel2(classificationModel);
					return subEntry2;
				}
			}
			SubEntry subEntry3 = new SubEntry();
			subEntry3.SetClassificationModel(subEntry.GetClassificationModel());
			subEntry3.SetClassificationModel3(subEntry.GetReadOnlyList());
			subEntry3.SetClassificationModel2(classificationModel);
			return subEntry3;
		}
		throw ResolveStateItem(NotStartedMode.Aborted, "PerformanceMeasurementAppliedVectorMismatch", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
	}

	internal static bool IsValidLegacyMode(LegacyMode legacyMode, string text)
	{
		if (((uint)(legacyMode - 6) > 1u && legacyMode != LegacyMode.RangeFloorValidation && (uint)(legacyMode - 18) > 1u) || 1 == 0)
		{
			if (text == null)
			{
				return false;
			}
			return text.IndexOf(":Safety", StringComparison.Ordinal) >= 0;
		}
		return true;
	}

	private async Task ApplyCoresItemAsync4(CoresItem coresItem, string text, CancellationToken cancellationToken)
	{
		await ApplyCoresItemAsync5(coresItem, text, cancellationToken);
	}

	private async Task ApplyCoresItemAsync5(CoresItem coresItem, string text, CancellationToken cancellationToken)
	{
		await ApplyCoresItemAsync6(coresItem, coresItem.GetDictionary2(), text, cancellationToken);
		ResetState(coresItem);
	}

	private async Task ApplyCoresItemAsync6(CoresItem coresItem, IReadOnlyDictionary<string, int> map, string text2, CancellationToken cancellationToken)
	{
		if (IsValidCoresItem(coresItem, map))
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "KnownFailedVectorReapplicationBlocked", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		IReadOnlyList<ControlModel> items = coresItem.Cores.Select((RecommendedValueModel recommendedVal34) => ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), recommendedVal34, map[FormatTextRecommendedValueModel(recommendedVal34)], coresItem.GetFlag4() ? ("Simulation" + text2) : text2)).ToArray();
		await ResolveGuidManagerAsync(coresItem, items, cancellationToken, flag3: true, flag4: false);
	}

	private static bool IsValidReadOnlyDictionary(IReadOnlyDictionary<string, int> map, IReadOnlyDictionary<string, int> map2)
	{
		int value;
		if (map != null && map2 != null && map.Count == map2.Count)
		{
			return map.All((KeyValuePair<string, int> keyValuePair2) => map2.TryGetValue(keyValuePair2.Key, out value) && value == keyValuePair2.Value);
		}
		return false;
	}

	private static bool IsValidCoresItem(CoresItem coresItem, IReadOnlyDictionary<string, int> map)
	{
		int value;
		if (!coresItem.GetList7().Any((Dictionary<string, int> map119) => IsValidReadOnlyDictionary(map119, map)))
		{
			return coresItem.GetList6().Any((CandidateModel candidateModel120) => candidateModel120.FailVector?.Count == map.Count && candidateModel120.FailVector.All((KeyValuePair<string, int> keyValuePair121) => map.TryGetValue(keyValuePair121.Key, out value) && value <= keyValuePair121.Value));
		}
		return true;
	}

	private void CleanupResources(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map, bool flag3)
	{
		foreach (RecommendedValueModel item in items)
		{
			int value = map[item.GetNumber()];
			coresItem.GetDictionary2()[FormatTextRecommendedValueModel(item)] = value;
			coresItem.GetDictionary10()[FormatTextRecommendedValueModel(item)] = value;
			item.SetNullable(item.GetNullable7());
			item.SetNullable3(value);
			item.SetCandidateMode2(CandidateMode2.ScreenPassed);
			item.State = NotStartedMode2.Searching;
		}
		if (flag3)
		{
			ResetState(coresItem);
		}
	}

	private static void ResetState(CoresItem coresItem)
	{
		coresItem.SetFlag13(enabled: false);
		coresItem.SetDictionary3(new Dictionary<string, int>(coresItem.GetDictionary2()));
		coresItem.GetList2().Clear();
		coresItem.GetDictionary4().Clear();
		coresItem.GetList3().Clear();
		coresItem.SetNumber(0);
		coresItem.SetText2(null);
	}

	private void AddEntry(CoresItem coresItem, RecommendedValueModel recommendedValueModel, int count2, string text3)
	{
		coresItem.GetDictionary2()[FormatTextRecommendedValueModel(recommendedValueModel)] = count2;
		coresItem.GetDictionary10()[FormatTextRecommendedValueModel(recommendedValueModel)] = count2;
		coresItem.GetDictionary11()[FormatTextRecommendedValueModel(recommendedValueModel)] = count2;
		recommendedValueModel.RecommendedValue = recommendedValueModel.GetNullable7().GetValueOrDefault(count2);
		recommendedValueModel.SetNullable5(count2);
		RecommendedValueModel recommendedValueModel2 = recommendedValueModel;
		int? nullable = recommendedValueModel2.GetNullable7();
		int valueOrDefault = nullable.GetValueOrDefault();
		if (!nullable.HasValue)
		{
			valueOrDefault = count2;
			RecommendedValueModel recommendedValueModel3 = recommendedValueModel2;
			int? nullable2 = valueOrDefault;
			recommendedValueModel3.SetNullable3(nullable2);
		}
		recommendedValueModel.SetFlag4(enabled: true);
		recommendedValueModel.SetText(text3);
		recommendedValueModel.SetTextString(text3);
		recommendedValueModel2 = recommendedValueModel;
		recommendedValueModel2.SetCandidateMode2(text3 switch
		{
			"PerformanceRegression" => (_text == "ClockStretchSuspected") ? CandidateMode2.ClockStretchDetected : CandidateMode2.PerformanceRegression, 
			"PerformanceIndistinguishable" => CandidateMode2.StableButNoBenefit, 
			"GroupInteractionFailure" => CandidateMode2.GroupInteractionFailure, 
			_ => CandidateMode2.ScreenPassed, 
		});
		recommendedValueModel.State = NotStartedMode2.CoreQualified;
		if (!coresItem.GetList8().Contains(recommendedValueModel.GetNumber()))
		{
			coresItem.GetList8().Add(recommendedValueModel.GetNumber());
		}
	}

	private void AddEntryCoresItem(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map, SubEntry subEntry, NoRegressionDetectedMode noRegressionDetectedMode, ClassificationModel classificationModel)
	{
		BootIdentityModel2 bootIdentityModel = GetBootIdentityModel2();
		foreach (RecommendedValueModel recommendedValueModel in items)
		{
			int count = map[recommendedValueModel.GetNumber()];
			CandidateModeManager candidateModeManager = recommendedValueModel.GetList().FirstOrDefault((CandidateModeManager candidateModeM61) => candidateModeM61.GetNumber() == count);
			if (candidateModeManager == null)
			{
				CandidateModeManager candidateModeManager2 = new CandidateModeManager();
				candidateModeManager2.SetNumber(count);
				candidateModeManager = candidateModeManager2;
				recommendedValueModel.GetList().Add(candidateModeManager);
			}
			if (subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.Passed)
			{
				CandidateModeManager candidateModeManager3 = candidateModeManager;
				int number = candidateModeManager3.GetNumber2();
				candidateModeManager3.SetNumberInt32(number + 1);
			}
			else if (subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.CandidateInstability)
			{
				CandidateModeManager candidateModeManager4 = candidateModeManager;
				int number = candidateModeManager4.GetNumber3();
				candidateModeManager4.SetNumber2(number + 1);
			}
			else
			{
				CandidateModeManager candidateModeManager5 = candidateModeManager;
				int number = candidateModeManager5.GetNumber4();
				candidateModeManager5.SetNumber3(number + 1);
			}
			candidateModeManager.SetCandidateMode2((subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.Passed) ? CandidateMode2.ScreenPassed : ((subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.CandidateInstability) ? CandidateMode2.Failed : CandidateMode2.Inconclusive));
			candidateModeManager.SetText((subEntry.GetClassificationModel().Classification == BoosterX.Core.PassedMode.Passed) ? null : subEntry.GetClassificationModel().Reason);
			candidateModeManager.SetTextString(bootIdentityModel.GetText());
			candidateModeManager.SetUnavailableMode(bootIdentityModel.Source);
			candidateModeManager.SetText2(coresItem.GetText5());
			candidateModeManager.SetNoRegressionDetectedMode(noRegressionDetectedMode);
			if (!coresItem.GetVerifiedComputationFailuModel().QualifiedEvidence.TryGetValue(FormatTextRecommendedValueModel(recommendedValueModel), out var value))
			{
				value = (coresItem.GetVerifiedComputationFailuModel().QualifiedEvidence[FormatTextRecommendedValueModel(recommendedValueModel)] = new List<ValidationTierModel>());
			}
			NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList().Single((NormalizedCoreIndexModel normalizedCore254) => normalizedCore254.NormalizedCoreIndex == recommendedValueModel.GetNumber());
			value.Add(ResolveValidationTierModel(coresItem, recommendedValueModel, count, subEntry.GetClassificationModel(), noRegressionDetectedMode, BootIdentityModelHelper2.ResolveBootIdentityModel(bootIdentityModel, normalizedCoreIndexModel, count, coresItem.GetText5()), subEntry.GetClassificationModel().Performance, subEntry.GetClassificationModel2() ?? classificationModel));
		}
		ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, items[0], map.Values.Min(), coresItem.GetNumber3(), coresItem.GetLegacyMode().ToString(), null);
	}

	private Kind ResolveKind(CoresItem coresItem, IReadOnlyList<RecommendedValueModel> items, IReadOnlyList<ClassificationModel> items2, IReadOnlyList<ClassificationModel> items3)
	{
		string key = FormatText(items);
		if (!coresItem.GetDictionary8().TryGetValue(key, out var value))
		{
			value = (coresItem.GetDictionary8()[key] = items2);
		}
		Kind kind = ResolveKindClassificationModel(items2, items3);
		if (kind != 0)
		{
			return kind;
		}
		Kind kind2 = ResolveKindClassificationModel(value, items3);
		if ((uint)(kind2 - 2) <= 1u)
		{
			return kind2;
		}
		if (!coresItem.GetDictionary9().TryGetValue(key, out var value2))
		{
			return kind;
		}
		return ResolveKindClassificationModel(value2, items3);
	}

	private static string FormatText(IEnumerable<RecommendedValueModel> items)
	{
		return string.Join(",", items.Select((RecommendedValueModel recommendedVal184) => recommendedVal184.GetNumber()).OrderBy((int value185) => value185));
	}

	private Kind ResolveKindClassificationModel(IReadOnlyList<ClassificationModel> items, IReadOnlyList<ClassificationModel> items2)
	{
		_text = null;
		if (items != null && items2 != null && items.Count != 0 && items2.Count != 0)
		{
			int num = Math.Min(items.Count, items2.Count);
			bool flag = items.Any((ClassificationModel classification186) => classification186.Performance?.Stages != null) || items2.Any((ClassificationModel classification187) => classification187.Performance?.Stages != null);
			HighBoostService highBoostService = GetHighBoostService();
			if (flag && (items.Count != items2.Count || num < highBoostService.GetNumber2()))
			{
				_text = "IndependentRunsInsufficient";
				return Kind.EvidenceInsufficient;
			}
			bool flag2 = true;
			List<ResultModel> list = new List<ResultModel>();
			int num2 = 0;
			while (true)
			{
				if (num2 < num)
				{
					StagesModel performance = items[num2].Performance;
					StagesModel performance2 = items2[num2].Performance;
					ResultModel resultModel189 = AutoCoClockStretchHelper.ResolveResultModel(performance, performance2, highBoostService);
					list.Add(resultModel189);
					if (resultModel189.Result != NoRegressionDetectedMode.EvidenceInsufficient)
					{
						if (resultModel189.Result != NoRegressionDetectedMode.RegressionSuspected)
						{
							double amount = GetAlgorithmVersionModel().Amount;
							bool flag3 = ((resultModel189.Metrics.Count > 0) ? resultModel189.Metrics.Any((StageModel stageModel125) => stageModel125.Metric == "VerifiedBlocksPerNativeWallSecond" && stageModel125.ChangePercent >= amount) : (performance != null && performance.BlocksPerSecond > 0.0 && performance2 != null && performance2.BlocksPerSecond > 0.0 && 100.0 * (performance2.BlocksPerSecond.Value / performance.BlocksPerSecond.Value - 1.0) >= amount));
							if (GetAlgorithmVersionModel().Objective == AmdOptimizationObjective.Efficiency)
							{
								if (resultModel189.EfficiencyBenefit == (AutoCoClockStretchResult)0)
								{
									break;
								}
								flag3 = resultModel189.EfficiencyBenefit == (AutoCoClockStretchResult)2;
							}
							flag2 = flag2 && flag3;
							num2++;
							continue;
						}
						_text = resultModel189.Reason;
						return Kind.Regression;
					}
					_text = resultModel189.Reason;
					return Kind.EvidenceInsufficient;
				}
				if (flag2 && flag && GetAlgorithmVersionModel().Objective == AmdOptimizationObjective.Performance)
				{
					flag2 = list.SelectMany((ResultModel resultModel188) => resultModel188.Metrics).Where((StageModel stageModel189) => stageModel189.Metric == "VerifiedBlocksPerNativeWallSecond").GroupBy((StageModel stageModel190) => (stageModel190.Stage, stageModel190.WorkloadSignature))
						.Any(delegate(IGrouping<(string, string), StageModel> grouping47)
						{
							double[] doubleArray = grouping47.Select((StageModel stageModel191) => stageModel191.Baseline).ToArray();
							double num3 = Math.Max(val2: CalculateValueDouble(grouping47.Select((StageModel stageModel192) => stageModel192.Candidate).ToArray()), val1: CalculateValueDouble(doubleArray));
							return grouping47.Count() >= highBoostService.GetNumber2() && grouping47.Min((StageModel stageModel193) => stageModel193.ChangePercent) > Math.Max(GetAlgorithmVersionModel().Amount, 2.0 * num3);
						});
				}
				if (!flag2)
				{
					return Kind.Indistinguishable;
				}
				return Kind.MeaningfulGain;
			}
			_text = "EfficiencyBenefitUnknown";
			return Kind.EvidenceInsufficient;
		}
		return Kind.EvidenceInsufficient;
	}

	private static double CalculateValueDouble(double[] doubleArray)
	{
		if (doubleArray.Length != 0 && !(doubleArray.Average() <= 0.0))
		{
			return 100.0 * (doubleArray.Max() - doubleArray.Min()) / doubleArray.Average();
		}
		return double.PositiveInfinity;
	}

	private bool IsValidClassificationModel(IReadOnlyList<ClassificationModel> items, IReadOnlyList<ClassificationModel> items2)
	{
		HighBoostService highBoostService = GetHighBoostService();
		if (items.Count == items2.Count && items.Count >= highBoostService.GetNumber2())
		{
			ResultModel[] source = items.Select((ClassificationModel classification251, int count251P1) => AutoCoClockStretchHelper.ResolveResultModel(classification251.Performance, items2[count251P1].Performance, highBoostService)).ToArray();
			if (source.Any((ResultModel resultModel194) => !resultModel194.Comparable || resultModel194.Result == NoRegressionDetectedMode.RegressionSuspected))
			{
				return false;
			}
			StageModel[] array = source.SelectMany((ResultModel resultModel195) => resultModel195.Metrics).ToArray();
			if (array.Length != 0)
			{
				return array.GroupBy((StageModel stageModel196) => (stageModel196.Stage, stageModel196.WorkloadSignature, stageModel196.Metric)).All(delegate(IGrouping<(string, string, string), StageModel> grouping252)
				{
					double num = Math.Max(CalculateValueDouble(grouping252.Select((StageModel stageModel197) => stageModel197.Baseline).ToArray()), CalculateValueDouble(grouping252.Select((StageModel stageModel198) => stageModel198.Candidate).ToArray()));
					double amount = Math.Max(GetAlgorithmVersionModel().Amount, 2.0 * num);
					return grouping252.All((StageModel stageModel10) => Math.Abs(stageModel10.ChangePercent) <= amount);
				});
			}
			return false;
		}
		return false;
	}

	private static string FormatTextCoresItem(CoresItem coresItem, IEnumerable<RecommendedValueModel> items)
	{
		return string.Join(",", items.Select((RecommendedValueModel recommendedVal199) => recommendedVal199.GetNumber()).OrderBy((int value200) => value200)) + "|" + string.Join(",", coresItem.GetDictionary2().OrderBy((KeyValuePair<string, int> keyValuePair201) => keyValuePair201.Key, StringComparer.Ordinal).Select((KeyValuePair<string, int> keyValuePair202) => keyValuePair202.Key + "=" + keyValuePair202.Value.ToString(CultureInfo.InvariantCulture)));
	}

	private static NoRegressionDetectedMode ResolveNoRegressionDetectedMode(Kind kind)
	{
		return kind switch
		{
			Kind.EvidenceInsufficient => NoRegressionDetectedMode.EvidenceInsufficient, 
			Kind.Regression => NoRegressionDetectedMode.RegressionSuspected, 
			_ => NoRegressionDetectedMode.NoRegressionDetected, 
		};
	}

	private void CleanupResourcesRecommendedValueModel(IEnumerable<RecommendedValueModel> items, IReadOnlyDictionary<int, int> map)
	{
		foreach (RecommendedValueModel item in items)
		{
			int count = map[item.GetNumber()];
			CandidateModeManager candidateModeManager = item.GetList().First((CandidateModeManager candidateModeM117) => candidateModeM117.GetNumber() == count);
			candidateModeManager.SetNumberInt32(Math.Max(0, candidateModeManager.GetNumber2() - 1));
			int number = candidateModeManager.GetNumber3();
			candidateModeManager.SetNumber2(number + 1);
			candidateModeManager.SetCandidateMode2((_text == "ClockStretchSuspected") ? CandidateMode2.ClockStretchDetected : CandidateMode2.PerformanceRegression);
			candidateModeManager.SetNoRegressionDetectedMode(NoRegressionDetectedMode.RegressionSuspected);
			candidateModeManager.SetText((_text == "ClockStretchSuspected") ? "ClockStretchSuspected" : "PerformanceRegression");
			item.SetCandidateMode2((_text == "ClockStretchSuspected") ? CandidateMode2.ClockStretchDetected : CandidateMode2.PerformanceRegression);
		}
	}

	private async Task AddEntryAsync3(CoresItem coresItem, CancellationToken cancellationToken)
	{
		foreach (RecommendedValueModel core in coresItem.Cores)
		{
			if (!coresItem.GetDictionary().ContainsKey(FormatTextRecommendedValueModel(core)))
			{
				if (GetBootIdentityModel2().Source != BoosterX.UI.UnavailableMode.Simulation)
				{
					throw ResolveStateItem(NotStartedMode.Blocked, "AutoCoBaselineVectorIncomplete", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
				}
				coresItem.GetDictionary()[FormatTextRecommendedValueModel(core)] = 0;
			}
		}
		coresItem.SetLegacyMode(LegacyMode.BaselineSanity);
		NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList()[0];
		ClassificationModel classificationModel = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, coresItem.GetDictionary()[FormatTextRecommendedValueModel(coresItem.Cores[0])], flag3: true, flag4: false, flag5: false, cancellationToken, null, null, null, null);
		ApplyCoresItem(coresItem, classificationModel);
		if (classificationModel.Classification != 0)
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "BaselineUnstableOrEnvironmentInvalid", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
		}
		coresItem.SetStagesModel2(classificationModel.Performance);
		Dictionary<string, int> cache = new Dictionary<string, int>(coresItem.GetDictionary());
		foreach (RecommendedValueModel core2 in coresItem.Cores)
		{
			_screenPassedService.ApplyRecommendedValueModel(core2, coresItem.GetDictionary()[FormatTextRecommendedValueModel(core2)]);
			cache[FormatTextRecommendedValueModel(core2)] = _screenPassedService.CalculateValueRecommendedValueModel(core2, coresItem.GetZen3Mode());
		}
		int num = _algorithmVersionModel?.Count ?? 6;
		int num2 = 0;
		while (true)
		{
			coresItem.SetLegacyMode(LegacyMode.SeedApply);
			await ResolveGuidManagerAsync(coresItem, coresItem.Cores.Select((RecommendedValueModel recommendedVal326) => ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), recommendedVal326, cache[FormatTextRecommendedValueModel(recommendedVal326)], "AutoTuneSeed")).ToArray(), cancellationToken, flag3: false, flag4: false);
			coresItem.SetLegacyMode(LegacyMode.GlobalSanity);
			ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, coresItem.Cores[0], cache[FormatTextRecommendedValueModel(coresItem.Cores[0])], num2, "GlobalSanity", null);
			ClassificationModel classificationModel2 = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, cache[FormatTextRecommendedValueModel(coresItem.Cores[0])], flag3: false, flag4: false, flag5: false, cancellationToken, null, null, null, null);
			classificationModel2 = ResolveClassificationModel(coresItem, classificationModel2);
			AppLogger.Info($"[AutoCoSeedSanity] session={coresItem.GetGuid()}; attempt={num2}; result={classificationModel2.Classification}; vector={JsonConvert.SerializeObject2(cache)}");
			ApplyCoresItem(coresItem, classificationModel2);
			if (classificationModel2.Classification == BoosterX.Core.PassedMode.Passed)
			{
				break;
			}
			if (num2 < num && !coresItem.Cores.All((RecommendedValueModel recommendedVal327) => _screenPassedService.CalculateValue(cache[FormatTextRecommendedValueModel(recommendedVal327)]) == cache[FormatTextRecommendedValueModel(recommendedVal327)]))
			{
				foreach (RecommendedValueModel core3 in coresItem.Cores)
				{
					cache[FormatTextRecommendedValueModel(core3)] = _screenPassedService.CalculateValue(cache[FormatTextRecommendedValueModel(core3)]);
				}
				num2++;
				continue;
			}
			throw ResolveStateItem(NotStartedMode.Aborted, "BaselineUnstableOrEnvironmentInvalid: " + classificationModel2.Reason, BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		coresItem.SetLegacyMode(LegacyMode.SeedSweep);
		foreach (RecommendedValueModel recommendedValueModel in coresItem.Cores)
		{
			NormalizedCoreIndexModel normalizedCoreIndexModel2 = coresItem.GetList().Single((NormalizedCoreIndexModel normalizedCore270) => normalizedCore270.NormalizedCoreIndex == recommendedValueModel.GetNumber());
			num2 = cache[FormatTextRecommendedValueModel(recommendedValueModel)];
			int num3 = 0;
			ClassificationModel classificationModel4;
			StagesModel performance;
			while (true)
			{
				ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, recommendedValueModel, num2, num3, "SeedSweep", null);
				classificationModel4 = ResolveClassificationModel(classificationModel: await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel2, num2, flag3: false, flag4: false, flag5: false, cancellationToken, null, null, null, null), coresItem: coresItem);
				performance = classificationModel4.Performance;
				ClassificationModel classificationModel5 = null;
				if (classificationModel4.Classification == BoosterX.Core.PassedMode.Passed && num2 == _algorithmVersionModel?.MinimumCo)
				{
					coresItem.SetLegacyMode(LegacyMode.RangeFloorValidation);
					ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, recommendedValueModel, num2, num3, "RangeFloorValidation", null);
					classificationModel5 = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel2, num2, flag3: false, flag4: true, flag5: false, cancellationToken, null, null, null, null);
					recommendedValueModel.SetFlagBoolean(classificationModel5.Classification == BoosterX.Core.PassedMode.Passed);
					ApplyCoresItem2(coresItem, recommendedValueModel, num2, classificationModel5);
					if (!recommendedValueModel.GetFlag2())
					{
						classificationModel4 = classificationModel5;
					}
					coresItem.SetLegacyMode(LegacyMode.SeedSweep);
				}
				ValidationTierModel validationTierModel = ResolveValidationTierModel(coresItem, recommendedValueModel, num2, classificationModel4, NoRegressionDetectedMode.EvidenceInsufficient, BootIdentityModelHelper2.ResolveBootIdentityModel(GetBootIdentityModel2(), normalizedCoreIndexModel2, num2, coresItem.GetText5()), performance, classificationModel5);
				_screenPassedService.ApplyRecommendedValueModel2(recommendedValueModel, validationTierModel);
				if (!coresItem.GetVerifiedComputationFailuModel().QualifiedEvidence.TryGetValue(FormatTextRecommendedValueModel(recommendedValueModel), out var value))
				{
					value = (coresItem.GetVerifiedComputationFailuModel().QualifiedEvidence[FormatTextRecommendedValueModel(recommendedValueModel)] = new List<ValidationTierModel>());
				}
				value.Add(validationTierModel);
				ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, recommendedValueModel, num2, num3, "SeedSweep", null);
				ApplyCoresItem(coresItem, classificationModel4);
				AppLogger.Info($"[AutoCoSeedSweep] session={coresItem.GetGuid()}; core={recommendedValueModel.GetNumber()}; candidate={num2}; result={classificationModel4.Classification}; reason={classificationModel4.Reason}");
				if (classificationModel4.Classification == BoosterX.Core.PassedMode.Passed)
				{
					break;
				}
				int num4 = _screenPassedService.CalculateValue(num2);
				if (num3 < num && num4 != num2)
				{
					AppLogger.Info($"[AutoCoSeedBackoff] session={coresItem.GetGuid()}; core={recommendedValueModel.GetNumber()}; from={num2}; to={num4}");
					num2 = num4;
					await ResolveGuidManagerAsync(coresItem, new BoosterX.Core.SingleItemReadOnlyList<ControlModel>(ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), recommendedValueModel, num2, "AutoTuneSeedBackoff")), cancellationToken, flag3: false, flag4: false);
					num3++;
					continue;
				}
				throw ResolveStateItem(NotStartedMode.Aborted, "SeedSweepNoScreenPassedValue", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
			}
			coresItem.GetDictionary10()[FormatTextRecommendedValueModel(recommendedValueModel)] = num2;
			coresItem.GetDictionary13()[recommendedValueModel.GetNumber()] = performance;
			CoresItem coresItem2 = coresItem;
			if (coresItem2.GetStagesModel2() == null)
			{
				coresItem2.SetStagesModel2(classificationModel4.Performance);
			}
			ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, recommendedValueModel, num2, num3, "SeedSweep", null);
		}
		coresItem.SetFlag13(enabled: false);
	}

	private void ApplyCoresItem(CoresItem coresItem, ClassificationModel classificationModel)
	{
		if (classificationModel.Classification == BoosterX.Core.PassedMode.Cancelled)
		{
			throw ResolveStateItem(NotStartedMode.Cancelled, classificationModel.Reason ?? "Cancelled", BeforeDispatchMode.DuringValidation, flag3: false, flag4: false, flag5: true);
		}
		BoosterX.Core.PassedMode classification = classificationModel.Classification;
		if ((uint)classification <= 1u)
		{
			return;
		}
		int notStartedMode;
		if (coresItem.GetNumber6() == 0 && classificationModel.Classification == BoosterX.Core.PassedMode.InfrastructureFailure)
		{
			string reason = classificationModel.Reason;
			if (reason == null || !reason.Contains("PerformanceEvidenceInsufficient"))
			{
				notStartedMode = 9;
				goto IL_006f;
			}
		}
		notStartedMode = 10;
		goto IL_006f;
		IL_006f:
		throw ResolveStateItem((NotStartedMode)notStartedMode, classificationModel.Reason ?? classificationModel.Classification.ToString(), BeforeDispatchMode.None, coresItem.GetNumber6() > 0 && _versionModel15.GetFunc() != null, flag4: false, coresItem.GetNumber6() > 0);
	}

	private HighBoostService GetHighBoostService()
	{
		HighBoostService highBoostService = new HighBoostService();
		highBoostService.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "HighBoost", "CalculationA" }));
		highBoostService.SetAmdOptimizationObjective(GetAlgorithmVersionModel().Objective);
		DoubleHandler8 doubleHandler = new DoubleHandler8();
		doubleHandler.SetFlag(_versionModel15.GetFunc() != null && !_versionModel15.GetFlag5());
		highBoostService.SetDoubleHandler8(doubleHandler);
		return highBoostService;
	}

	private async Task<(ClassificationModel, ResultModel)> ResolveValueTupleAsync(CoresItem coresItem, RecommendedValueModel recommendedValueModel, NormalizedCoreIndexModel normalizedCoreIndexModel, int count3, ClassificationModel classificationModel, CancellationToken cancellationToken)
	{
		StagesModel stagesModel = ResolveStagesModelCoresItem(coresItem, recommendedValueModel);
		ResultModel resultModel = AutoCoClockStretchHelper.ResolveResultModel(stagesModel, classificationModel.Performance, GetHighBoostService());
		if (_versionModel15.GetFlag() && classificationModel.Classification == BoosterX.Core.PassedMode.Passed && resultModel.Result == NoRegressionDetectedMode.EvidenceInsufficient)
		{
			classificationModel = await ResolveClassificationModelAsync(coresItem, normalizedCoreIndexModel, count3, cancellationToken);
			resultModel = AutoCoClockStretchHelper.ResolveResultModel(stagesModel, classificationModel.Performance, GetHighBoostService());
		}
		_sessionService.EnsureDirectory(new
		{
			SessionId = coresItem.GetGuid(),
			Kind = "SearchPerformance",
			Core = recommendedValueModel.GetNumber(),
			Candidate = count3,
			Evidence = classificationModel.Performance,
			Assessment = resultModel
		});
		AppLogger.Info($"[AutoCoEvidence] kind=SearchPerformance; core={recommendedValueModel.GetNumber()}; candidate={count3}; stored=true; " + "signature=" + SetBaselineSignature(classificationModel.Performance));
		AppLogger.Info("[AutoCoPerformance] baseline_signature=" + SetBaselineSignature(stagesModel) + "; " + $"candidate_signature={SetBaselineSignature(classificationModel.Performance)}; comparable={resultModel.Comparable}; result={resultModel.Result}; reason={resultModel.Reason}");
		ClassificationModel classificationModel2 = PerformanceRegressionHelper.ResolveClassificationModel(classificationModel, stagesModel, resultModel.Result, _versionModel15);
		coresItem.SetClassificationModel(classificationModel2);
		return (classificationModel2, resultModel);
	}

	private async Task<ClassificationModel> ResolveClassificationModelAsync(CoresItem coresItem, NormalizedCoreIndexModel normalizedCoreIndexModel, int count2, CancellationToken cancellationToken)
	{
		LocalClosure localClosure = default(LocalClosure);
		localClosure.AmdAutoCoService = this;
		localClosure.CoresItem = coresItem;
		localClosure.NormalizedCoreIndexModel = normalizedCoreIndexModel;
		localClosure.Count = count2;
		localClosure.Cache = new Dictionary<string, int>(localClosure.CoresItem.GetVerifiedComputationFailuModel().ExpectedAppliedVector);
		ApplyLocalClosure(ref localClosure);
		LegacyMode legacyMode = localClosure.CoresItem.GetLegacyMode();
		int number = localClosure.CoresItem.GetNumber4();
		try
		{
			localClosure.CoresItem.SetLegacyMode(LegacyMode.Search);
			localClosure.CoresItem.SetNumber3(0);
			ClassificationModel result = await ResolveClassificationModelAsyncCoresItem(localClosure.CoresItem, localClosure.NormalizedCoreIndexModel, localClosure.Count, flag3: false, flag4: false, flag5: false, cancellationToken, null, null, null, null);
			ApplyLocalClosure(ref localClosure);
			return result;
		}
		finally
		{
			localClosure.CoresItem.SetLegacyMode(legacyMode);
			localClosure.CoresItem.SetNumber3(number);
		}
	}

	private static string SetBaselineSignature(StagesModel stagesModel)
	{
		if (stagesModel?.Stages != null)
		{
			return string.Join("|", stagesModel.Stages.Select((StageModel2 stageModel2203) => stageModel2203.Stage + ":" + stageModel2203.WorkloadSignature));
		}
		return "LegacySummary";
	}

	private void ApplyCoresItem2(CoresItem coresItem, RecommendedValueModel recommendedValueModel, int count2, ClassificationModel classificationModel)
	{
		_sessionService.EnsureDirectory(new
		{
			SessionId = coresItem.GetGuid(),
			Kind = "EscalatedStability",
			Core = recommendedValueModel.GetNumber(),
			Candidate = count2,
			Phase = coresItem.GetLegacyMode(),
			Evidence = classificationModel
		});
		AppLogger.Info($"[AutoCoEvidence] kind=EscalatedStability; core={recommendedValueModel.GetNumber()}; candidate={count2}; stage={coresItem.GetLegacyMode()}; result={classificationModel.Classification}");
	}

	private ClassificationModel ResolveClassificationModel(CoresItem coresItem, ClassificationModel classificationModel)
	{
		if (coresItem.GetLegacyMode() == LegacyMode.GlobalSanity && classificationModel.Performance?.Stages != null)
		{
			return classificationModel;
		}
		StagesModel stagesModel = ResolveStagesModel(coresItem.GetStagesModel2());
		StagesModel stagesModel2 = ResolveStagesModel(classificationModel.Performance);
		StagesModel stagesModel3 = stagesModel;
		return PerformanceRegressionHelper.ResolveClassificationModel(classificationModel, stagesModel3, AutoCoClockStretchHelper.ResolveNoRegressionDetectedMode(stagesModel3, stagesModel2, GetHighBoostService()), _versionModel15);
	}

	private ClassificationModel ResolveClassificationModelCoresItem(CoresItem coresItem, RecommendedValueModel recommendedValueModel, ClassificationModel classificationModel)
	{
		StagesModel stagesModel = ResolveStagesModel(ResolveStagesModelCoresItem(coresItem, recommendedValueModel));
		StagesModel stagesModel2 = ResolveStagesModel(classificationModel.Performance);
		bool comparableToSearchBaseline = IsValidStagesModel(stagesModel, stagesModel2);
		StagesModel stagesModel3 = stagesModel;
		ResultModel resultModel = AutoCoClockStretchHelper.ResolveResultModel(stagesModel3, stagesModel2, GetHighBoostService());
		_sessionService.EnsureDirectory(new
		{
			SessionId = coresItem.GetGuid(),
			Kind = "FinalCorePerformance",
			Core = recommendedValueModel.GetNumber(),
			ComparableToSearchBaseline = comparableToSearchBaseline,
			Evidence = stagesModel2,
			Assessment = resultModel
		});
		return PerformanceRegressionHelper.ResolveClassificationModel(classificationModel, stagesModel3, resultModel.Result, _versionModel15);
	}

	private static bool IsValidStagesModel(StagesModel stagesModel, StagesModel stagesModel2)
	{
		if (stagesModel?.Stages != null && stagesModel2?.Stages != null)
		{
			return stagesModel.Stages.Select((StageModel2 stageModel2204) => (stageModel2204.Stage, stageModel2204.WorkloadSignature)).SequenceEqual(stagesModel2.Stages.Select((StageModel2 stageModel2205) => (stageModel2205.Stage, stageModel2205.WorkloadSignature)));
		}
		return false;
	}

	private async Task ApplyCoresItemAsync7(CoresItem coresItem, CancellationToken cancellationToken)
	{
		if (coresItem.GetStagesModel2()?.Stages == null)
		{
			return;
		}
		string key = FormatText(coresItem.Cores);
		if (!coresItem.GetDictionary8().TryGetValue(key, out var value))
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "OriginalPerformanceReferenceUnavailable", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		Dictionary<int, int> map = coresItem.Cores.ToDictionary((RecommendedValueModel recommendedVal206) => recommendedVal206.GetNumber(), (RecommendedValueModel recommendedVal84) => coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedVal84)]);
		IReadOnlyList<ClassificationModel> readOnlyList = value;
		bool flag = !IsValidReadOnlyDictionary(coresItem.GetDictionary(), coresItem.GetDictionary12());
		if (flag)
		{
			Dictionary<int, int> map2 = coresItem.Cores.ToDictionary((RecommendedValueModel recommendedVal207) => recommendedVal207.GetNumber(), (RecommendedValueModel recommendedVal85) => coresItem.GetDictionary()[FormatTextRecommendedValueModel(recommendedVal85)]);
			SubEntry subEntry = await ResolveSubEntryAsyncCoresItem(coresItem, coresItem.Cores, map2, LegacyMode.VectorScreening, "AutoTuneFinalOriginalReference", flag5: true, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: true, null, 0, null);
			ApplyCoresItem(coresItem, subEntry.GetClassificationModel());
			if (subEntry.GetClassificationModel().Classification != 0)
			{
				throw ResolveStateItem(NotStartedMode.Aborted, "OriginalReferenceWorkFailed", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
			}
			readOnlyList = subEntry.GetReadOnlyList();
			if (!IsValidClassificationModel(value, readOnlyList))
			{
				throw ResolveStateItem(NotStartedMode.Aborted, "OriginalReferenceDriftOrIncomplete", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
			}
		}
		SubEntry subEntry2 = await ResolveSubEntryAsyncCoresItem(coresItem, coresItem.Cores, map, LegacyMode.VectorScreening, "AutoTuneFinalPerformance", flag, GetAlgorithmVersionModel().Count7, cancellationToken, flag8: false, null, 0, null);
		ApplyCoresItem(coresItem, subEntry2.GetClassificationModel());
		if (subEntry2.GetClassificationModel().Classification != 0)
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "FinalPerformanceWorkFailed", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		IReadOnlyList<ClassificationModel> value2;
		IReadOnlyList<ClassificationModel>[] array = new IReadOnlyList<ClassificationModel>[3]
		{
			value,
			readOnlyList,
			coresItem.GetDictionary9().TryGetValue(key, out value2) ? value2 : value
		};
		int num = 0;
		Kind kind;
		while (true)
		{
			if (num < array.Length)
			{
				IReadOnlyList<ClassificationModel> items = array[num];
				kind = ResolveKindClassificationModel(items, subEntry2.GetReadOnlyList());
				if ((uint)(kind - 2) <= 1u)
				{
					break;
				}
				num++;
				continue;
			}
			_sessionService.EnsureDirectory(new
			{
				SessionId = coresItem.GetGuid(),
				Kind = "FinalOriginalAndBestPerformanceCheck",
				Outcome = "NoRegressionDetected",
				ReferenceRemeasured = flag,
				IndependentRuns = subEntry2.GetReadOnlyList().Count
			});
			return;
		}
		throw ResolveStateItem(NotStartedMode.Aborted, "FinalPerformanceReferenceRejected:" + (_text ?? kind.ToString()), BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
	}

	private async Task<CoresModel> ResolveCoresModelAsync3(CoresItem coresItem, CancellationToken cancellationToken)
	{
		int num;
		foreach (RecommendedValueModel recommendedValueModel in coresItem.Cores.Where((RecommendedValueModel recommendedVal256) => !coresItem.GetList9().Contains(recommendedVal256.GetNumber())))
		{
			ApplyCoresItem3(coresItem, cancellationToken);
			NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList().Single((NormalizedCoreIndexModel normalizedCore49) => normalizedCore49.NormalizedCoreIndex == recommendedValueModel.GetNumber());
			coresItem.SetLegacyMode(LegacyMode.CoreValidation);
			ClassificationModel classificationModel = null;
			num = 0;
			while (true)
			{
				bool flag = true;
				for (int i = 0; i < (_algorithmVersionModel?.ConfirmationRounds ?? 1); i++)
				{
					coresItem.SetNumber3(i);
					ClassificationModel classificationModel2 = ((ResolveStagesModelCoresItem(coresItem, recommendedValueModel)?.Stages == null) ? null : (await ResolveClassificationModelAsync(coresItem, normalizedCoreIndexModel, coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedValueModel)], cancellationToken)));
					ClassificationModel classificationModel3 = classificationModel2;
					if (classificationModel3 != null)
					{
						classificationModel = ResolveClassificationModelCoresItem(coresItem, recommendedValueModel, classificationModel3);
						ApplyCoresItem(coresItem, classificationModel);
						if (classificationModel.Classification == BoosterX.Core.PassedMode.Passed)
						{
							classificationModel = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedValueModel)], flag3: false, flag4: true, flag5: false, cancellationToken, null, null, null, null);
						}
					}
					else
					{
						classificationModel = ResolveClassificationModelCoresItem(classificationModel: await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedValueModel)], flag3: false, flag4: true, flag5: false, cancellationToken, null, null, null, null), coresItem: coresItem, recommendedValueModel: recommendedValueModel);
					}
					coresItem.SetClassificationModel(classificationModel);
					ApplyCoresItem(coresItem, classificationModel);
					if (classificationModel.Classification != 0)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					break;
				}
				int num2 = _screenPassedService.CalculateValue(coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedValueModel)]);
				if (num < (_algorithmVersionModel?.Count ?? 6) && num2 != coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedValueModel)])
				{
					coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedValueModel)] = num2;
					recommendedValueModel.SetNullable5(num2);
					coresItem.GetDictionary11()[FormatTextRecommendedValueModel(recommendedValueModel)] = num2;
					await ResolveGuidManagerAsync(coresItem, new BoosterX.Core.SingleItemReadOnlyList<ControlModel>(ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), recommendedValueModel, num2, "AutoTuneFinalBackoff")), cancellationToken, flag3: false, flag4: false);
					num++;
					continue;
				}
				throw ResolveStateItem(NotStartedMode.Aborted, "FinalCoreValidationFailed", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
			}
			coresItem.GetDictionary10()[FormatTextRecommendedValueModel(recommendedValueModel)] = coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedValueModel)];
			AppLogger.Info($"[AutoCoFinalCore] session={coresItem.GetGuid()}; core={recommendedValueModel.GetNumber()}; candidate={coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedValueModel)]}; result=CoreValidated");
			recommendedValueModel.SetCandidateMode2(CandidateMode2.CoreValidated);
			recommendedValueModel.SetTextString("CoreValidated");
			coresItem.GetList9().Add(recommendedValueModel.GetNumber());
			ApplyCoresItem4(coresItem, NotStartedMode.FinalValidation, recommendedValueModel, null, 0, "FinalVectorValidated", (AmdAutoCoOption)3);
			ApplyCoresItem5(coresItem, NotStartedMode.FinalValidation, normalizedCoreIndexModel, null, "FinalVectorValidated", classificationModel, null, flag7: true);
		}
		coresItem.SetLegacyMode(LegacyMode.FinalVectorValidation);
		await ResolveGuidManagerAsync(coresItem, coresItem.Cores.Select((RecommendedValueModel recommendedVal257) => ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), recommendedVal257, coresItem.GetDictionary12()[FormatTextRecommendedValueModel(recommendedVal257)], "AutoTuneFinalExact")).ToArray(), cancellationToken, flag3: true, flag4: false);
		await ApplyCoresItemAsync7(coresItem, cancellationToken);
		coresItem.SetFlag11(enabled: true);
		coresItem.SetUInt32Entry2(new UInt32Entry2(coresItem.CalculateValue()));
		await AddEntryAsync4(coresItem, LegacyMode.PartialVectorValidation, cancellationToken);
		await AddEntryAsync4(coresItem, LegacyMode.SchedulerValidation, cancellationToken);
		coresItem.SetLegacyMode(LegacyMode.FinalVectorValidation);
		num = 0;
		while (!coresItem.GetFlag11() && num < (_algorithmVersionModel?.CombinedRounds ?? 1))
		{
			coresItem.SetNumber3(num);
			ApplyCoresItem3(coresItem, cancellationToken);
			coresItem.SetFlag4(enabled: true);
			NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList()[0];
			ClassificationModel classificationModel5 = await ResolveClassificationModelAsyncCoresItem(coresItem, normalizedCoreIndexModel, 0, flag3: false, flag4: true, flag5: true, cancellationToken, null, null, null, null);
			if (classificationModel5.Classification != BoosterX.Core.PassedMode.Cancelled)
			{
				if (classificationModel5.Classification == BoosterX.Core.PassedMode.Passed)
				{
					coresItem.SetFlag10(num + 1 == (_algorithmVersionModel?.CombinedRounds ?? 1));
					if (coresItem.GetFlag11())
					{
						coresItem.GetVerifiedComputationFailuModel().ResultState = CandidateMode2.CombinedValidated;
					}
					ApplyCoresItem4(coresItem, NotStartedMode.FinalValidation, coresItem.Cores[0], null, 0, "CombinedValidated", (AmdAutoCoOption)3);
					ApplyCoresItem5(coresItem, NotStartedMode.FinalValidation, normalizedCoreIndexModel, null, "CombinedValidated", classificationModel5, null, flag7: true);
					num++;
					continue;
				}
				throw ResolveStateItem(NotStartedMode.Aborted, "Combined final-vector validation failed: " + (classificationModel5.Reason ?? classificationModel5.Classification.ToString()), BeforeDispatchMode.None, _versionModel15.GetFunc() != null, flag4: false, flag5: true);
			}
			throw ResolveStateItem(NotStartedMode.Cancelled, classificationModel5.Reason ?? "CombinedValidationCancelled", BeforeDispatchMode.DuringValidation, flag3: false, flag4: false, flag5: true);
		}
		await AddEntryAsync4(coresItem, LegacyMode.PostLoadTransition, cancellationToken);
		await AddEntryAsync4(coresItem, LegacyMode.MemoryValidation, cancellationToken);
		coresItem.SetFlag(enabled: true);
		coresItem.GetVerifiedComputationFailuModel().ResultState = CandidateMode2.TransitionValidated;
		coresItem.SetLegacyMode(LegacyMode.Probation);
		coresItem.GetVerifiedComputationFailuModel().ValidationSeed = coresItem.CalculateValue();
		coresItem.GetVerifiedComputationFailuModel().ValidationContractVersion = 7;
		coresItem.GetVerifiedComputationFailuModel().ProbationStartedUtc = _versionModel15.GetFunc2()();
		coresItem.GetVerifiedComputationFailuModel().ProbationDeadlineUtc = _versionModel15.GetFunc2()().AddSeconds((_algorithmVersionModel ?? new AlgorithmVersionModel()).Count6);
		coresItem.GetVerifiedComputationFailuModel().ResultState = CandidateMode2.ProvisionallyValidated;
		ApplyCoresItem4(coresItem, NotStartedMode.FinalValidation, coresItem.Cores[0], null, 0, "Probation", null);
		AppLogger.Info($"[AutoCoProbation] state=Started; boot={coresItem.GetText()}; seed={coresItem.CalculateValue()}; vector_hash={GetBootIdentityModel2().GetText()}");
		await AddEntryAsync4(coresItem, LegacyMode.Probation, cancellationToken);
		coresItem.SetFlagBoolean(enabled: true);
		coresItem.GetVerifiedComputationFailuModel().ResultState = CandidateMode2.ProbationValidated;
		ApplyCoresItem3(coresItem, cancellationToken);
		return ResolveCoresModel2(coresItem);
	}

	private async Task AddEntryAsync4(CoresItem coresItem, LegacyMode legacyMode, CancellationToken cancellationToken)
	{
		coresItem.SetLegacyMode(legacyMode);
		ApplyCoresItem4(coresItem, NotStartedMode.FinalValidation, coresItem.Cores[0], null, 0, legacyMode.ToString(), null);
		ClassificationModel classificationModel = await ResolveClassificationModelAsyncCoresItem(coresItem, coresItem.GetList()[0], 0, flag3: false, flag4: true, flag5: false, cancellationToken, null, null, null, null);
		UInt32Entry2 uInt32Entry = coresItem.GetUInt32Entry2();
		bool flag = uInt32Entry != null && !uInt32Entry.Validate();
		if (classificationModel.Classification != BoosterX.Core.PassedMode.Passed || flag)
		{
			LegacyMode legacyMode2 = legacyMode;
			bool flag2 = (uint)(legacyMode2 - 12) <= 2u;
			bool flag3 = flag2;
			coresItem.SetFlag2(flag3);
			coresItem.SetFlag10(enabled: false);
			throw ResolveStateItem((classificationModel.Classification == BoosterX.Core.PassedMode.Cancelled) ? NotStartedMode.Cancelled : NotStartedMode.Aborted, (flag3 ? "PostValidationFailure:" : "VectorValidationFailure:") + legacyMode.ToString() + ":" + (flag ? "DataCorruptionDetected:PersistentCanary" : classificationModel.Reason), BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		coresItem.GetHashSet().Add(legacyMode);
		ApplyCoresItem4(coresItem, NotStartedMode.FinalValidation, coresItem.Cores[0], null, 0, legacyMode.ToString(), null);
	}

	private static StagesModel ResolveStagesModel(StagesModel stagesModel)
	{
		if (stagesModel?.Stages == null)
		{
			return stagesModel;
		}
		return new StagesModel
		{
			Stages = stagesModel.Stages.Where(delegate(StageModel2 stageModel2208)
			{
				string stage = stageModel2208.Stage;
				return (stage == "HighBoost" || stage == "CalculationA") ? true : false;
			}).ToArray(),
			ConfigurationFingerprint = stagesModel.ConfigurationFingerprint,
			RepeatedSamples = stagesModel.RepeatedSamples,
			WheaCount = stagesModel.WheaCount,
			CalculationMismatches = stagesModel.CalculationMismatches,
			MaximumTemperatureCelsius = stagesModel.MaximumTemperatureCelsius
		};
	}

	private async Task ApplyCoresItemAsync8(CoresItem coresItem, RecommendedValueModel recommendedValueModel, NormalizedCoreIndexModel normalizedCoreIndexModel, int count3, CancellationToken cancellationToken)
	{
		ApplyCancellationToken(cancellationToken);
		if (coresItem.GetNumber6() >= _versionModel15.GetNumber())
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "AutoCoSessionApplyBudgetExhausted", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
		}
		ApplyCoresItem4(coresItem, NotStartedMode.ApplyingCandidate, recommendedValueModel, recommendedValueModel.GetNullable9(), count3, "ApplyCoreSafetyBackoff", null);
		ApplyCoresItem5(coresItem, NotStartedMode.ApplyingCandidate, normalizedCoreIndexModel, recommendedValueModel.GetNullable9(), "SafetyBackoff", null, null, flag7: true);
		ControlModel item = ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), recommendedValueModel, recommendedValueModel.GetNullable9().Value, coresItem.GetFlag4() ? "SimulationCoreBackoff" : "AutoTuneCoreBackoff");
		await ResolveGuidManagerAsync(coresItem, new BoosterX.Core.SingleItemReadOnlyList<ControlModel>(item), cancellationToken, flag3: false, flag4: false);
	}

	private async Task<GuidManager> ResolveGuidManagerAsync(CoresItem coresItem, IReadOnlyList<ControlModel> items, CancellationToken cancellationToken, bool flag3, bool flag4)
	{
		if (!flag4 && !coresItem.GetFlag14() && coresItem.GetProgressEntry() != null)
		{
			await ApplyCoresItemAsync9(coresItem, cancellationToken);
		}
		ApplyCancellationToken(cancellationToken);
		if (!flag4)
		{
			ApplyCoresItem3(coresItem, cancellationToken);
		}
		coresItem.GetValueItem()?.RunAction();
		if (!flag4 && coresItem.GetNumber6() >= _versionModel15.GetNumber())
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "AutoCoSessionApplyBudgetExhausted", BeforeDispatchMode.None, flag3: false, flag4: false, coresItem.GetFlag14());
		}
		BootIdentityModel2 bootIdentityModel = GetBootIdentityModel2();
		if (!bootIdentityModel.Validate())
		{
			throw ResolveStateItem(NotStartedMode.Blocked, "AutoCoAppliedVectorMismatch", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
		}
		Dictionary<string, int> cache = new Dictionary<string, int>(bootIdentityModel.Values);
		foreach (ControlModel item in items)
		{
			cache[BootIdentityModel2.FormatTextInt32(item.CcdIndex, item.CoreWithinCcd)] = item.Margin;
		}
		if (!flag4 && coresItem.GetList7().Any((Dictionary<string, int> map89) => IsValidReadOnlyDictionary(map89, cache)))
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "KnownFailedVectorReapplicationBlocked", BeforeDispatchMode.None, flag3: false, flag4: false, coresItem.GetFlag14());
		}
		ApplyCoresItem4(coresItem, NotStartedMode.ApplyingCandidate, coresItem.Cores[0], items[0].Margin, coresItem.GetNumber6(), coresItem.GetLegacyMode().ToString(), null);
		coresItem.GetVerifiedComputationFailuModel().PendingVector = new Dictionary<string, int>(cache);
		coresItem.GetVerifiedComputationFailuModel().PartialStateApplied = true;
		_sessionService.ApplyVerifiedComputationFailuModel(coresItem.GetVerifiedComputationFailuModel());
		ApplyCoresItem5(coresItem, NotStartedMode.ApplyingCandidate, coresItem.GetList()[0], items[0].Margin, coresItem.GetLegacyMode().ToString(), null, null, flag7: true);
		coresItem.SetFlag13(enabled: true);
		int number = coresItem.GetNumber6();
		coresItem.SetNumber5(number + 1);
		bool flag5 = coresItem.GetFlag9();
		coresItem.SetFlag8(enabled: true);
		GuidManager guidManager;
		try
		{
			guidManager = await (flag4 ? _factory2 : _factory)(items, cancellationToken);
		}
		catch (OperationCanceledException)
		{
			throw ResolveStateItem(NotStartedMode.ResumeRequired, "AutoCoAmbiguousApplyRequiresReboot", BeforeDispatchMode.DuringApply, flag3: true, flag4: true, flag5: true);
		}
		catch (Exception ex2)
		{
			throw ResolveStateItem(NotStartedMode.ResumeRequired, "AutoCoAmbiguousApplyRequiresReboot:" + ex2.GetType().Name, BeforeDispatchMode.DuringApply, flag3: true, flag4: true, flag5: true);
		}
		coresItem.SetFlag9(coresItem.GetFlag7());
		_dictionaryEntry4.CleanupResources(guidManager);
		object obj;
		if (guidManager != null && guidManager.GetFlag() && !guidManager.Validate())
		{
			_dictionaryEntry4.RunAction();
			StatusModel2 statusModel2210 = guidManager.GetReadOnlyList().FirstOrDefault((StatusModel2 statusModel2209) => statusModel2209.Status != BoosterX.UI.BlockedMode.Accepted);
			if (statusModel2210 != null)
			{
				obj = statusModel2210.GetText();
				if (obj != null)
				{
					goto IL_047e;
				}
			}
			obj = "PartialVector";
			goto IL_047e;
		}
		if (guidManager == null || !guidManager.Validate())
		{
			if (guidManager != null && !guidManager.GetFlag())
			{
				coresItem.SetFlag8(flag5);
				coresItem.SetFlag13(flag5 || coresItem.GetFlag7());
				coresItem.GetVerifiedComputationFailuModel().PendingVector.Clear();
				_sessionService.ApplyVerifiedComputationFailuModel(coresItem.GetVerifiedComputationFailuModel());
			}
			throw ResolveStateItem(NotStartedMode.Blocked, flag3 ? "FinalVectorApplyBlocked" : "AutoCoApplyDispatchNotAttempted", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: false);
		}
		BootIdentityModel2 bootIdentityModel2 = GetBootIdentityModel2();
		if (bootIdentityModel2.PendingTransaction)
		{
			throw ResolveStateItem(NotStartedMode.ResumeRequired, "AutoCoPendingRuntimeTransaction", BeforeDispatchMode.DuringApply, flag3: true, flag4: true, flag5: true);
		}
		if (!BootIdentityModelHelper.IsValidBootIdentityModel2(bootIdentityModel2, cache))
		{
			throw ResolveStateItem(NotStartedMode.Blocked, "AutoCoAppliedVectorMismatch", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
		coresItem.GetVerifiedComputationFailuModel().PendingVector.Clear();
		coresItem.GetVerifiedComputationFailuModel().ExpectedAppliedVector = new Dictionary<string, int>(cache);
		_sessionService.ApplyVerifiedComputationFailuModel(coresItem.GetVerifiedComputationFailuModel());
		AppLogger.Info($"[AutoCoWrite] session={coresItem.GetGuid()}; phase={coresItem.GetLegacyMode()}; d5=Matched; vector={JsonConvert.SerializeObject2(cache)}");
		return guidManager;
		IL_047e:
		throw ResolveStateItem(NotStartedMode.ResumeRequired, "AutoCoAmbiguousApplyRequiresReboot:" + (string)obj, BeforeDispatchMode.DuringApply, flag3: true, flag4: true, flag5: true);
	}

	private async Task<ClassificationModel> ResolveClassificationModelAsyncCoresItem(CoresItem coresItem, NormalizedCoreIndexModel normalizedCoreIndexModel, int count2, bool flag3, bool flag4, bool flag5, CancellationToken cancellationToken, IReadOnlyList<int> items, IReadOnlyDictionary<string, int> map, IReadOnlyDictionary<int, int> map2, AmdAutoCoOption? amdAutoCoOption)
	{
		ApplyCoresItem3(coresItem, cancellationToken);
		if (!coresItem.GetFlag14() && coresItem.GetProgressEntry() != null)
		{
			await ApplyCoresItemAsync9(coresItem, cancellationToken);
		}
		BootIdentityModel2 bootIdentityModel2 = GetBootIdentityModel2();
		coresItem.GetValueItem()?.RunAction();
		if (coresItem.GetList7().Any((Dictionary<string, int> map275) => IsValidReadOnlyDictionary(map275, bootIdentityModel2.Values)))
		{
			return new ClassificationModel
			{
				Classification = BoosterX.Core.PassedMode.CandidateInstability,
				Status = PassedMode2.CalculationMismatch,
				Reason = "RetainedVerifiedComputationFailure",
				Synthetic = coresItem.GetFlag4()
			};
		}
		coresItem.SetAmdAutoCoOption((AmdAutoCoOption)(((int?)amdAutoCoOption) ?? ((coresItem.GetLegacyMode() == LegacyMode.Legacy) ? ((int)coresItem.GetAmdAutoCoOption2()) : ((flag4 || flag5) ? 6 : 4))));
		ApplyCoresItem4(coresItem, flag4 ? NotStartedMode.FinalValidation : NotStartedMode.ValidatingCandidate, coresItem.Cores.First((RecommendedValueModel recommendedVal276) => recommendedVal276.GetNumber() == normalizedCoreIndexModel.NormalizedCoreIndex), count2, coresItem.GetNumber4(), coresItem.GetLegacyMode().ToString(), coresItem.GetAmdAutoCoOption());
		ClassificationModel classificationModel;
		try
		{
			CoresItem coresItem2 = coresItem;
			int number = coresItem2.GetNumber3();
			coresItem2.SetNumber2(number + 1);
			CoresItem coresItem3 = coresItem;
			coresItem3.SetAmount(coresItem3.GetAmount() + CalculateValueLegacyMode(coresItem.GetLegacyMode(), flag4, flag5, items?.Count ?? 1, coresItem.GetAmdAutoCoOption()));
			coresItem.SetFlag9(coresItem.GetFlag7());
			ApplyCoresItem5(coresItem, flag3 ? NotStartedMode.Baseline : NotStartedMode.ValidatingCandidate, normalizedCoreIndexModel, count2, coresItem.GetLegacyMode().ToString(), null, null, flag7: true);
			Func<CoreModel2, CancellationToken, Task<ClassificationModel>> factory = _factory3;
			CoreModel2 coreModel = new CoreModel2();
			coreModel.SetNumberInt32(coresItem.GetNumber4());
			coreModel.SetNumber(coresItem.CalculateValue());
			coreModel.SetUInt32Entry2(coresItem.GetUInt32Entry2());
			coreModel.SetCoreItem16((coresItem.GetUInt32Entry2() == null) ? null : coresItem.GetCoreItem16());
			coreModel.SetLegacyMode(coresItem.GetLegacyMode());
			coreModel.SetAlgorithmVersionModel(GetAlgorithmVersionModel());
			coreModel.SetGuid(coresItem.GetGuid());
			coreModel.Core = normalizedCoreIndexModel;
			coreModel.SetNumber2(count2);
			int[] array;
			if (items != null)
			{
				array = items.ToArray();
				if (array != null)
				{
					goto IL_04d6;
				}
			}
			array = Array.Empty<int>();
			goto IL_04d6;
			IL_04d6:
			coreModel.SetInt32(array);
			coreModel.SetReadOnlyDictionary(map?.ToDictionary((KeyValuePair<string, int> keyValuePair210) => keyValuePair210.Key, (KeyValuePair<string, int> keyValuePair211) => keyValuePair211.Value));
			coreModel.SetReadOnlyDictionary2(map2?.ToDictionary((KeyValuePair<int, int> keyValuePair212) => keyValuePair212.Key, (KeyValuePair<int, int> keyValuePair213) => keyValuePair213.Value));
			coreModel.SetReadOnlyDictionary3(coresItem.Cores.All((RecommendedValueModel recommendedVal277) => bootIdentityModel2.Values.ContainsKey(FormatTextRecommendedValueModel(recommendedVal277))) ? coresItem.Cores.ToDictionary((RecommendedValueModel recommendedVal214) => recommendedVal214.GetNumber(), (RecommendedValueModel recommendedVal278) => bootIdentityModel2.Values[FormatTextRecommendedValueModel(recommendedVal278)]) : null);
			coreModel.SetAmdAutoCoOption(coresItem.GetAmdAutoCoOption());
			coreModel.Baseline = flag3;
			coreModel.SetFlag(flag4);
			coreModel.SetFlagBoolean(flag5);
			coreModel.SetText(coresItem.GetText5());
			coreModel.SetTextString(coresItem.GetValueItem()?.Value);
			coreModel.SetString2(delegate(string value279, IReadOnlyList<int> items279P1)
			{
				coresItem.SetReadOnlyList(items279P1);
				ApplyCoresItem5(coresItem, flag3 ? NotStartedMode.Baseline : ((flag4 || flag5) ? NotStartedMode.FinalValidation : NotStartedMode.ValidatingCandidate), normalizedCoreIndexModel, count2, coresItem.GetLegacyMode().ToString(), null, value279, flag7: false);
			});
			coreModel.SetString(delegate(string value280)
			{
				ApplyCoresItem5(coresItem, flag3 ? NotStartedMode.Baseline : ((flag4 || flag5) ? NotStartedMode.FinalValidation : NotStartedMode.ValidatingCandidate), normalizedCoreIndexModel, count2, (coresItem.GetLegacyMode() != 0) ? coresItem.GetLegacyMode().ToString() : ((!flag3) ? (flag5 ? "CombinedValidationStage" : (flag4 ? "FinalValidationStage" : "Validation")) : (flag4 ? "FinalBaselineStage" : "BaselineStage")), null, value280, flag7: false);
			});
			coreModel.SetBootIdentityModel(BootIdentityModelHelper2.ResolveBootIdentityModel(bootIdentityModel2, normalizedCoreIndexModel, count2, coresItem.GetText5()));
			classificationModel = await factory(coreModel, cancellationToken);
		}
		catch (OperationCanceledException)
		{
			throw ResolveStateItem(NotStartedMode.Cancelled, "ValidationCancelled", BeforeDispatchMode.DuringValidation, flag3: false, flag4: false, coresItem.GetFlag14());
		}
		catch (Exception arg)
		{
			classificationModel = new ClassificationModel
			{
				Classification = BoosterX.Core.PassedMode.InfrastructureFailure,
				Status = PassedMode2.EvidenceInsufficient,
				Reason = $"ValidatorFailure:{arg}"
			};
		}
		if (classificationModel == null || classificationModel.Classification != 0)
		{
			_sessionService.EnsureDirectory(new
			{
				SessionId = coresItem.GetGuid(),
				Phase = coresItem.GetLegacyMode(),
				Tier = coresItem.GetAmdAutoCoOption(),
				ValidationRound = coresItem.GetNumber4(),
				ExactVector = bootIdentityModel2.Values,
				Outcome = classificationModel
			});
		}
		if (classificationModel != null && classificationModel.Status.GetValueOrDefault() == PassedMode2.CalculationMismatch && bootIdentityModel2.Validate() && !coresItem.GetList7().Any((Dictionary<string, int> map281) => IsValidReadOnlyDictionary(map281, bootIdentityModel2.Values)))
		{
			coresItem.GetList7().Add(new Dictionary<string, int>(bootIdentityModel2.Values));
			ApplyCoresItem4(coresItem, NotStartedMode.ValidatingCandidate, coresItem.Cores.First((RecommendedValueModel recommendedVal282) => recommendedVal282.GetNumber() == normalizedCoreIndexModel.NormalizedCoreIndex), count2, coresItem.GetNumber4(), "VerifiedComputationFailureRetained", null);
		}
		ApplyCoresItem3(coresItem, cancellationToken);
		if (flag5)
		{
			coresItem.SetStagesModel(classificationModel?.Performance);
		}
		coresItem.SetClassificationModel(classificationModel ?? new ClassificationModel
		{
			Classification = BoosterX.Core.PassedMode.InfrastructureFailure,
			Status = PassedMode2.EvidenceInsufficient,
			Reason = "ValidatorReturnedNoOutcome"
		});
		return coresItem.GetClassificationModel();
	}

	private CoresModel ResolveCoresModel(CoresItem coresItem, VerifiedComputationFailuModel input1)
	{
		if (input1.Phase != 0 && !input1.FinalVectorApplied)
		{
			return ResolveCoresModelCoresItem(coresItem, input1);
		}
		coresItem.SetDictionary7(new Dictionary<string, int>(input1.WorkingScreenPassedVector));
		foreach (RecommendedValueModel core in coresItem.Cores)
		{
			core.SetFlag(input1.RangeFloorCores?.Contains(core.GetNumber()) ?? false);
		}
		foreach (KeyValuePair<string, int> item in input1.QualifiedBackoff ?? new Dictionary<string, int>())
		{
			string[] array = item.Key.Split(':');
			if (array.Length == 2 && int.TryParse(array[0], out var count) && int.TryParse(array[1], out var count2))
			{
				RecommendedValueModel recommendedValueModel = coresItem.Cores.FirstOrDefault((RecommendedValueModel recommendedVal59) => recommendedVal59.GetNullable3() == count && recommendedVal59.GetNullable4() == count2);
				if (recommendedValueModel != null)
				{
					recommendedValueModel.State = NotStartedMode2.CoreQualified;
					recommendedValueModel.RecommendedValue = item.Value;
					recommendedValueModel.SetNullable5(item.Value);
					recommendedValueModel.SetTextString("RecoveredAfterInterruption");
					if (!coresItem.GetList8().Contains(recommendedValueModel.GetNumber()))
					{
						coresItem.GetList8().Add(recommendedValueModel.GetNumber());
					}
					continue;
				}
				return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "RecoveredCoreTopologyMismatch", coresItem.GetFlag4());
			}
			return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoResumeAppliedVectorMismatch", coresItem.GetFlag4());
		}
		coresItem.SetDictionary8(new Dictionary<string, int>(input1.QualifiedBackoff ?? new Dictionary<string, int>()));
		coresItem.SetDictionary9(new Dictionary<string, int>(input1.FinalVector ?? new Dictionary<string, int>()));
		coresItem.SetList4(new List<int>());
		coresItem.SetFlag10(enabled: false);
		foreach (KeyValuePair<int, StagesModel> item2 in input1.BaselineByCore ?? new Dictionary<int, StagesModel>())
		{
			coresItem.GetDictionary13()[item2.Key] = item2.Value;
		}
		coresItem.SetStagesModel2(input1.BaselinePerformance);
		if (input1.FinalVectorApplied && coresItem.GetDictionary12().Count > 0)
		{
			if (!coresItem.Cores.Any((RecommendedValueModel recommendedVal215) => recommendedVal215.State != NotStartedMode2.CoreQualified) && !coresItem.Cores.Any((RecommendedValueModel recommendedVal63) => !coresItem.GetDictionary12().ContainsKey(FormatTextRecommendedValueModel(recommendedVal63))))
			{
				coresItem.SetFlag12(enabled: true);
				coresItem.SetFlag7(enabled: true);
				coresItem.SetNumber4(coresItem.Cores.Count);
				coresItem.SetFlag13(enabled: true);
				return null;
			}
			return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoResumeAppliedVectorUnknown", coresItem.GetFlag4());
		}
		if (coresItem.Cores.All((RecommendedValueModel recommendedVal216) => recommendedVal216.State == NotStartedMode2.CoreQualified))
		{
			if (coresItem.GetDictionary12().Count == ((_versionModel15.GetFunc() == null) ? coresItem.Cores.Count : coresItem.GetDictionary().Count) && !coresItem.Cores.Any((RecommendedValueModel recommendedVal64) => !coresItem.GetDictionary12().ContainsKey(FormatTextRecommendedValueModel(recommendedVal64))))
			{
				coresItem.SetNumber4(coresItem.Cores.Count);
				coresItem.SetFlag13(enabled: true);
				return null;
			}
			return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoResumeAppliedVectorUnknown", coresItem.GetFlag4());
		}
		NormalizedCoreIndexModel normalizedCoreIndexModel = coresItem.GetList().FirstOrDefault((NormalizedCoreIndexModel normalizedCore65) => normalizedCore65.NormalizedCoreIndex == input1.TargetCore);
		if (normalizedCoreIndexModel == null)
		{
			return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "RecoveredCoreTopologyMismatch", coresItem.GetFlag4());
		}
		int num = coresItem.Cores.FindIndex((RecommendedValueModel recommendedVal66) => recommendedVal66.GetNumber() == input1.TargetCore);
		if (num >= 0 && !coresItem.Cores.Take(num).Any((RecommendedValueModel recommendedVal217) => recommendedVal217.State != NotStartedMode2.CoreQualified))
		{
			coresItem.Cores[num] = AmdAutoCoRecoveryHelper.ResolveRecommendedValueModel(input1, normalizedCoreIndexModel);
			coresItem.SetNumber4(num);
			coresItem.SetFlag13(enabled: true);
			return null;
		}
		return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoResumeAppliedVectorUnknown", coresItem.GetFlag4());
	}

	private CoresModel ResolveCoresModelCoresItem(CoresItem coresItem, VerifiedComputationFailuModel input1)
	{
		string[] source = coresItem.Cores.Select(FormatTextRecommendedValueModel).ToArray();
		if (input1.KnownGoodVector != null && !source.Any((string value98) => !input1.KnownGoodVector.ContainsKey(value98)) && input1.CandidateCoreIndices != null && input1.CandidateVector != null && !input1.CandidateCoreIndices.Any((int value99) => coresItem.Cores.All((RecommendedValueModel recommendedVal40) => recommendedVal40.GetNumber() != value99)) && !input1.CandidateCoreIndices.Any(delegate(int value100)
		{
			RecommendedValueModel recommendedValueModel2 = coresItem.Cores.Single((RecommendedValueModel recommendedVal123) => recommendedVal123.GetNumber() == value100);
			return !input1.CandidateVector.ContainsKey(FormatTextRecommendedValueModel(recommendedValueModel2));
		}))
		{
			coresItem.SetDictionary2(new Dictionary<string, int>(input1.KnownGoodVector));
			coresItem.SetDictionary7(new Dictionary<string, int>(input1.WorkingScreenPassedVector ?? new Dictionary<string, int>()));
			coresItem.SetDictionary8(new Dictionary<string, int>(input1.QualifiedBackoff ?? new Dictionary<string, int>()));
			coresItem.SetNumber2(input1.StressEvaluations);
			coresItem.SetAmount(input1.EstimatedStressSeconds);
			coresItem.GetList6().AddRange(input1.InteractionFailures ?? new List<CandidateModel>());
			coresItem.GetList7().AddRange(input1.VerifiedComputationFailureVectors ?? new List<Dictionary<string, int>>());
			foreach (KeyValuePair<string, List<ClassificationModel>> item in input1.OriginalPerformanceReferences ?? new Dictionary<string, List<ClassificationModel>>())
			{
				coresItem.GetDictionary8()[item.Key] = item.Value;
			}
			foreach (KeyValuePair<string, List<ClassificationModel>> item2 in input1.BestPerformanceReferences ?? new Dictionary<string, List<ClassificationModel>>())
			{
				coresItem.GetDictionary9()[item2.Key] = item2.Value;
			}
			coresItem.SetFlag5(enabled: true);
			coresItem.SetList2(new List<int>(input1.CandidateCoreIndices));
			coresItem.SetDictionary5(new Dictionary<string, int>(input1.CandidateVector));
			coresItem.SetDictionary6(input1.CandidateCoreIndices.ToDictionary((int value218) => value218, delegate(int value101)
			{
				RecommendedValueModel recommendedValueModel = coresItem.Cores.Single((RecommendedValueModel recommendedVal76) => recommendedVal76.GetNumber() == value101);
				return input1.CandidateVector[FormatTextRecommendedValueModel(recommendedValueModel)];
			}));
			coresItem.SetList3(new List<int>(input1.CandidateParentCoreIndices ?? new List<int>()));
			coresItem.SetNumberInt32(input1.CandidateDepth);
			coresItem.SetText3(input1.CandidateRelationship);
			coresItem.SetHashSet(new HashSet<int>(input1.FrozenCoreIndices ?? new List<int>()));
			coresItem.SetFlag13(input1.PartialStateApplied);
			foreach (RecommendedValueModel core in coresItem.Cores)
			{
				core.SetNullable3(coresItem.GetDictionary2()[FormatTextRecommendedValueModel(core)]);
				core.SetNullable(core.GetNullable7());
				core.SetFlag3(enabled: true);
			}
			return null;
		}
		return ResolveCoresModelNotStartedMode(NotStartedMode.Blocked, "AutoCoResumeAppliedVectorUnknown", coresItem.GetFlag4());
	}

	private CoresModel ResolveCoresModel2(CoresItem coresItem)
	{
		coresItem.GetValueItem()?.RunAction();
		if (coresItem.GetFlag11() && coresItem.GetFlag() && coresItem.GetFlag2() && coresItem.GetList9().Count == coresItem.Cores.Count)
		{
			Dictionary<string, int> dictionary = coresItem.GetDictionary12();
			VersionModel17 obj = new VersionModel17
			{
				ExtensionData = ((_algorithmVersionModel == null) ? new Dictionary<string, ParentModel>() : new Dictionary<string, ParentModel>
				{
					["AutoCoConfiguration"] = ParentModel.Create2(_algorithmVersionModel),
					["AutoCoConfigurationHash"] = _algorithmVersionModel.Name,
					["AutoCoDurationSeconds"] = (_versionModel15.GetFunc2()() - coresItem.GetDateTime()).TotalSeconds
				}),
				Name = (coresItem.GetFlag4() ? "SIMULATION Auto CO" : "Auto CO"),
				CpuName = coresItem.GetCpuNameModel().CpuName,
				Family = coresItem.GetCpuNameModel().GetNullable(),
				Model = coresItem.GetCpuNameModel().GetNullable2(),
				Stepping = coresItem.GetCpuNameModel().GetNullable3(),
				PackageType = coresItem.GetCpuNameModel().GetNullable4(),
				IsX3D = coresItem.GetCpuNameModel().GetFlag5(),
				SmuVersion = coresItem.GetCpuNameModel().GetUInt32Manager()?.GetNullable6(),
				CodeName = coresItem.GetCpuNameModel().GetMatisseMode(),
				ProtocolGroup = coresItem.GetCpuNameModel().GetAm4V2Mode(),
				Topology = PhysicalCoreCountModel.Create(coresItem.GetNormalizedCoreIndexModelManager()),
				CurveOptimizer = new Dictionary<string, int>(dictionary),
				AutoCoSessionId = coresItem.GetGuid(),
				WorkloadSignature = coresItem.GetText5(),
				TunedCoreIndices = coresItem.GetList8().ToArray(),
				CombinedValidated = coresItem.GetFlag11(),
				FinalValidationEvidence = coresItem.GetStagesModel(),
				ValidationScope = (_versionModel15.GetFlag5() ? AmdWindowsValidationScope.Incomplete : ((coresItem.GetAmdAutoCoOption2() != (AmdAutoCoOption)2) ? AmdWindowsValidationScope.WindowsRuntimeValidated : AmdWindowsValidationScope.WindowsConservativeValidated)),
				ValidatedUtc = DateTime.UtcNow,
				Environment = _factory5()
			};
			object confidence;
			if (!_versionModel15.GetFlag5())
			{
				AlgorithmVersionModel algorithmVersionModel = _algorithmVersionModel;
				confidence = ((algorithmVersionModel != null && algorithmVersionModel.Mode == AmdAutoCoPreset.Fast) ? "FastPreliminary" : ((coresItem.GetList6().Count > 0) ? "GroupInteractionConservative" : (coresItem.Cores.Any((RecommendedValueModel recommendedVal219) => recommendedVal219.GetFlag6()) ? "ConservativeAfterRetest" : "ConfirmedWithBackoff")));
			}
			else
			{
				confidence = "FunctionalSmokeOnly";
			}
			obj.Confidence = (string)confidence;
			obj.Source = AmdTuningProfileSource.AutoTuned;
			IReadOnlyList<AmdPboControl> qualifiedControls;
			if (!_versionModel15.GetFlag5())
			{
				IReadOnlyList<AmdPboControl> readOnlyList = new BoosterX.Core.SingleItemReadOnlyList<AmdPboControl>(AmdPboControl.CurveOptimizerPerCore);
				qualifiedControls = readOnlyList;
			}
			else
			{
				IReadOnlyList<AmdPboControl> readOnlyList = Array.Empty<AmdPboControl>();
				qualifiedControls = readOnlyList;
			}
			obj.QualifiedControls = qualifiedControls;
			obj.SyntheticEvidence = coresItem.GetFlag4();
			VersionModel17 versionModel = obj;
			BootIdentityModel2 bootIdentityModel = GetBootIdentityModel2();
			if (!bootIdentityModel.PendingTransaction && bootIdentityModel.Validate() && BootIdentityModelHelper.IsValidBootIdentityModel2(bootIdentityModel, dictionary))
			{
				if (coresItem.GetValueItem() != null)
				{
					versionModel.ExtensionData["AutoCoConditionsFingerprint"] = coresItem.GetValueItem().Value;
				}
				AlgorithmVersionModel algorithmVersionModel2 = _algorithmVersionModel;
				CandidateMode2 candidateMode = (((algorithmVersionModel2 != null && algorithmVersionModel2.Mode == AmdAutoCoPreset.Fast) || _versionModel15.GetFlag5()) ? CandidateMode2.ProvisionallyValidated : CandidateMode2.VectorValidated);
				versionModel.ExtensionData["AutoCoResultState"] = candidateMode.ToString();
				versionModel.ExtensionData["AutoCoValidationContractVersion"] = 7;
				versionModel.ExtensionData["AutoCoProbationValidated"] = true;
				versionModel.ExtensionData["AutoCoValidationSeed"] = coresItem.CalculateValue();
				versionModel.ExtensionData["AutoCoRangeFloorCores"] = ParentModel.Create2(coresItem.Cores.Where((RecommendedValueModel recommendedVal220) => recommendedVal220.GetFlag()).Select((RecommendedValueModel recommendedVal221) => recommendedVal221.GetNumber()).ToArray());
				versionModel.ExtensionData["AutoCoInteractionFailures"] = ParentModel.Create2(coresItem.GetList6());
				versionModel.ExtensionData["AutoCoVerifiedComputationFailureVectors"] = ParentModel.Create2(coresItem.GetList7());
				versionModel.ExtensionData["AutoCoOriginalPerformanceReferences"] = ParentModel.Create2(coresItem.GetDictionary8());
				versionModel.ExtensionData["AutoCoBestPerformanceReferences"] = ParentModel.Create2(coresItem.GetDictionary9());
				foreach (RecommendedValueModel core in coresItem.Cores)
				{
					core.SetCandidateMode2(candidateMode);
				}
				if (!coresItem.GetFlag4() && _amdProfileService != null && !string.IsNullOrWhiteSpace(_name))
				{
					try
					{
						_amdProfileService.RunActionString(_name, versionModel);
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("[AmdAutoCo] Completed result remains available; automatic profile save failed", exception);
					}
				}
				coresItem.GetVerifiedComputationFailuModel().Active = false;
				coresItem.GetVerifiedComputationFailuModel().State = NotStartedMode.Completed;
				coresItem.GetVerifiedComputationFailuModel().RebootRequired = false;
				coresItem.GetVerifiedComputationFailuModel().ResumeRequired = false;
				coresItem.GetVerifiedComputationFailuModel().PartialStateApplied = false;
				coresItem.GetVerifiedComputationFailuModel().FinalVector = dictionary;
				coresItem.GetVerifiedComputationFailuModel().FinalVectorApplied = true;
				coresItem.GetVerifiedComputationFailuModel().Failure = null;
				coresItem.GetVerifiedComputationFailuModel().UpdatedUtc = DateTime.UtcNow;
				_sessionService.EnsureDirectory(new
				{
					SessionId = coresItem.GetGuid(),
					State = "Completed",
					Vector = dictionary,
					Synthetic = coresItem.GetFlag4(),
					Resumed = coresItem.GetFlag7(),
					AppliedVectorSource = bootIdentityModel.Source.ToString(),
					AppliedVectorFingerprint = (bootIdentityModel.Validate() ? bootIdentityModel.GetText() : null),
					HardwareWrites = (coresItem.GetFlag4() ? new int?(0) : null)
				});
				_sessionService.DeletePath();
				CoresModel coresModel = new CoresModel();
				coresModel.SetGuid(coresItem.GetGuid());
				coresModel.State = NotStartedMode.Completed;
				coresModel.SetBoolean(ResolveBoolean(coresItem, bootIdentityModel));
				coresModel.SetCandidateMode2(candidateMode);
				coresModel.SetFlag(coresItem.GetFlag());
				coresModel.SetFlagBoolean(coresItem.GetFlag2());
				coresModel.SetNumber(coresItem.GetNumber6());
				coresModel.SetNumberInt32(coresItem.GetNumber3());
				coresModel.SetNumber2(_count);
				coresModel.SetAmount(coresItem.GetAmount());
				coresModel.SetCandidateModel(coresItem.GetList6().ToArray());
				coresModel.SetInt32(coresItem.GetNullable() ?? coresItem.GetVerifiedComputationFailuModel().Candidate);
				coresModel.SetFlag2(coresItem.GetFlag5());
				coresModel.SetFlag3(coresItem.GetFlag11());
				coresModel.Cores = coresItem.Cores;
				coresModel.SetReadOnlyDictionary(dictionary);
				coresModel.SetAmdWindowsValidationScope(versionModel.ValidationScope);
				coresModel.SetFlag4(coresItem.GetFlag4());
				coresModel.SetVersionModel17(versionModel);
				coresModel.SetText3(coresItem.GetText());
				coresModel.SetText4(coresItem.GetText2());
				coresModel.SetUnavailableMode(bootIdentityModel.Source);
				coresModel.SetText5(bootIdentityModel.Validate() ? bootIdentityModel.GetText() : null);
				coresModel.SetFlag8(coresItem.GetFlag7());
				return coresModel;
			}
			throw ResolveStateItem(NotStartedMode.Aborted, "FinalReadbackLostBeforeProfileSave", BeforeDispatchMode.None, flag3: true, flag4: false, flag5: true);
		}
		throw ResolveStateItem(NotStartedMode.Blocked, "FinalVectorValidationIncomplete", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
	}

	private static string FormatTextNormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input)
	{
		return string.Join(";", input.GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore222) => normalizedCore222.NormalizedCoreIndex).Select((NormalizedCoreIndexModel normalizedCore223) => $"{normalizedCore223.NormalizedCoreIndex}:{normalizedCore223.CcdIndex}:{normalizedCore223.CoreIndexWithinCcd}:{normalizedCore223.SmuCoreSelector}:" + string.Join(",", normalizedCore223.LogicalProcessors.Select((GroupModel groupModel224) => groupModel224.Label))));
	}

	private static BootIdentityModel2 ResolveBootIdentityModel2(CoresItem coresItem, BootIdentityModel2 bootIdentityModel2)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(bootIdentityModel2.Values);
		if (coresItem.GetFlag4() && bootIdentityModel2.Source == BoosterX.UI.UnavailableMode.Simulation && dictionary.Count == 0)
		{
			foreach (NormalizedCoreIndexModel readOnly in coresItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList())
			{
				dictionary[BootIdentityModel2.FormatTextInt32(readOnly.CcdIndex, readOnly.CoreIndexWithinCcd)] = 0;
			}
		}
		return new BootIdentityModel2
		{
			CpuKey = (coresItem.GetFlag4() ? coresItem.GetText2() : bootIdentityModel2.CpuKey),
			BootIdentity = (coresItem.GetFlag4() ? coresItem.GetText() : bootIdentityModel2.BootIdentity),
			Source = bootIdentityModel2.Source,
			Reason = bootIdentityModel2.Reason,
			PendingTransaction = bootIdentityModel2.PendingTransaction,
			Values = dictionary
		};
	}

	private bool? ResolveBoolean(CoresItem coresItem, BootIdentityModel2 bootIdentityModel2)
	{
		BootIdentityModel2 preSessionAppliedVector = coresItem.GetVerifiedComputationFailuModel().PreSessionAppliedVector;
		if (preSessionAppliedVector?.Values.Count == coresItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Count && bootIdentityModel2 != null && bootIdentityModel2.Validate() && !preSessionAppliedVector.PendingTransaction && preSessionAppliedVector.Validate() && !bootIdentityModel2.PendingTransaction && bootIdentityModel2.Values.Count == preSessionAppliedVector.Values.Count && !(_factory4() != coresItem.GetText()) && !(preSessionAppliedVector.CpuKey != coresItem.GetText2()) && !(preSessionAppliedVector.BootIdentity != coresItem.GetText()) && (coresItem.GetFlag4() || (!(bootIdentityModel2.CpuKey != coresItem.GetText2()) && !(bootIdentityModel2.BootIdentity != coresItem.GetText()))))
		{
			return !BootIdentityModelHelper.IsValidBootIdentityModel2(bootIdentityModel2, preSessionAppliedVector.Values);
		}
		return null;
	}

	private async Task ResetStateAsync(CoresItem coresItem, string text)
	{
		VerifiedComputationFailuModel verifiedComputationFailuModel = coresItem.GetVerifiedComputationFailuModel();
		verifiedComputationFailuModel.PrimaryFailure = text;
		if (!coresItem.GetFlag9() && !coresItem.GetFlag7())
		{
			return;
		}
		try
		{
			BootIdentityModel2 bootIdentityModel2 = verifiedComputationFailuModel.PreSessionAppliedVector;
			BootIdentityModel2 bootIdentityModel3 = GetBootIdentityModel2();
			if (!(_factory4() != coresItem.GetText()) && !(bootIdentityModel2?.BootIdentity != coresItem.GetText()) && !(bootIdentityModel2.CpuKey != coresItem.GetText2()) && !(verifiedComputationFailuModel.PreSessionTopology != FormatTextNormalizedCoreIndexModelManager(coresItem.GetNormalizedCoreIndexModelManager())))
			{
				if (!bootIdentityModel2.PendingTransaction && bootIdentityModel2.Validate() && bootIdentityModel2.Values.Count == coresItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Count && !coresItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore298) => !bootIdentityModel2.Values.ContainsKey(BootIdentityModel2.FormatTextInt32(normalizedCore298.CcdIndex, normalizedCore298.CoreIndexWithinCcd))))
				{
					if (!bootIdentityModel3.PendingTransaction && verifiedComputationFailuModel.PendingVector.Count <= 0)
					{
						if (bootIdentityModel3.Validate() && (coresItem.GetFlag4() || (!(bootIdentityModel3.CpuKey != coresItem.GetText2()) && !(bootIdentityModel3.BootIdentity != coresItem.GetText()))))
						{
							if (!BootIdentityModelHelper.IsValidBootIdentityModel2(bootIdentityModel3, bootIdentityModel2.Values))
							{
								verifiedComputationFailuModel.RestoreStatus = (RestoreStatus)1;
								verifiedComputationFailuModel.Active = true;
								verifiedComputationFailuModel.ResumeRequired = true;
								_sessionService.ApplyVerifiedComputationFailuModel(verifiedComputationFailuModel);
								AppLogger.Info("[AutoCoRestore] reason=" + text + "; target=PreSessionAppliedVector; vector=" + bootIdentityModel2.GetText() + "; dispatch=Pending");
								using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30.0));
								ControlModel[] items = coresItem.GetNormalizedCoreIndexModelManager().GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore299) => ResolveControlModel(coresItem.GetGuid(), coresItem.GetZen3Mode(), _screenPassedService.ResolveRecommendedValueModel(normalizedCore299), bootIdentityModel2.Values[BootIdentityModel2.FormatTextInt32(normalizedCore299.CcdIndex, normalizedCore299.CoreIndexWithinCcd)], "AutoTuneRestorePreSession"))
									.ToArray();
								await ResolveGuidManagerAsync(coresItem, items, cancellationTokenSource.Token, flag3: true, flag4: true);
							}
							if (_factory4() != coresItem.GetText() || !BootIdentityModelHelper.IsValidBootIdentityModel2(GetBootIdentityModel2(), bootIdentityModel2.Values))
							{
								throw new InvalidOperationException("RestoreReadbackMismatch");
							}
							verifiedComputationFailuModel.RestoreStatus = (RestoreStatus)2;
							verifiedComputationFailuModel.RestoreFailure = null;
							verifiedComputationFailuModel.PendingVector.Clear();
							_sessionService.ApplyVerifiedComputationFailuModel(verifiedComputationFailuModel);
							AppLogger.Info("[AutoCoRestore] target=PreSessionAppliedVector; d5=Matched; vector=" + bootIdentityModel2.GetText());
							return;
						}
						throw new InvalidOperationException("RestoreReadbackUnavailableOrChanged");
					}
					throw new InvalidOperationException("PendingApplyAcceptanceUnknown");
				}
				throw new InvalidOperationException("PreSessionAppliedVectorIncomplete");
			}
			throw new InvalidOperationException("RestoreIdentityUnknownOrChanged");
		}
		catch (Exception ex)
		{
			verifiedComputationFailuModel.RestoreStatus = (RestoreStatus)3;
			verifiedComputationFailuModel.RestoreFailure = ((ex is StateItem stateItem) ? stateItem.GetText() : ex.Message);
			AppLogger.WarnString("[AutoCoRestore] target=PreSessionAppliedVector; restore=Uncertain; primary=" + text, ex);
		}
	}

	private async Task<CoresModel> ResolveCoresModelAsync4(CoresItem coresItem, NotStartedMode notStartedMode, string text2, BeforeDispatchMode beforeDispatchMode, bool flag4, bool flag5, bool flag6)
	{
		string text3 = text2;
		await ResetStateAsync(coresItem, text3);
		if (coresItem.GetVerifiedComputationFailuModel().RestoreStatus == (RestoreStatus)2)
		{
			coresItem.SetFlag13(enabled: false);
			flag6 = false;
			flag5 = false;
			coresItem.SetFlag12(enabled: false);
		}
		else if (coresItem.GetVerifiedComputationFailuModel().RestoreStatus == (RestoreStatus)3)
		{
			text2 = text2 + ";RestoreUncertain:" + coresItem.GetVerifiedComputationFailuModel().RestoreFailure;
			notStartedMode = NotStartedMode.ResumeRequired;
			flag6 = true;
			flag5 = true;
			flag4 = true;
		}
		coresItem.SetFlag10(enabled: false);
		coresItem.SetFlag(enabled: false);
		coresItem.SetFlagBoolean(enabled: false);
		if (notStartedMode == NotStartedMode.Aborted)
		{
			foreach (RecommendedValueModel item in coresItem.Cores.Where((RecommendedValueModel recommendedVal225) => recommendedVal225.State != NotStartedMode2.CoreQualified))
			{
				item.State = NotStartedMode2.Aborted;
			}
		}
		bool flag7 = flag6 || coresItem.GetFlag14();
		bool flag8 = flag5 || flag7;
		BootIdentityModel2 bootIdentityModel;
		try
		{
			bootIdentityModel = GetBootIdentityModel2();
		}
		catch (Exception ex)
		{
			AppLogger.WarnString("[AmdAutoCo] Terminal readback unavailable; session=" + coresItem.GetGuid().ToString(), ex);
			bootIdentityModel = new BootIdentityModel2();
			text2 = text2 + ";TerminalReadbackUnavailable:" + ex.Message;
			flag4 = flag4 || flag7;
		}
		coresItem.GetVerifiedComputationFailuModel().Active = false;
		coresItem.GetVerifiedComputationFailuModel().State = notStartedMode;
		if (coresItem.GetLegacyMode() == LegacyMode.Probation)
		{
			coresItem.GetVerifiedComputationFailuModel().ResultState = ((notStartedMode == NotStartedMode.Cancelled) ? CandidateMode2.NeedsRevalidation : CandidateMode2.PostValidationFailure);
			coresItem.SetFlag10(enabled: false);
		}
		coresItem.GetVerifiedComputationFailuModel().RebootRequired = flag4;
		coresItem.GetVerifiedComputationFailuModel().ResumeRequired = flag8;
		coresItem.GetVerifiedComputationFailuModel().PartialStateApplied = flag7;
		coresItem.GetVerifiedComputationFailuModel().Failure = text2;
		coresItem.GetVerifiedComputationFailuModel().QualifiedBackoff = new Dictionary<string, int>(coresItem.GetDictionary11());
		coresItem.GetVerifiedComputationFailuModel().CompletedCores = new List<int>(coresItem.GetList8());
		coresItem.GetVerifiedComputationFailuModel().FinalValidatedCores = new List<int>(coresItem.GetList9());
		coresItem.GetVerifiedComputationFailuModel().CombinedValidated = coresItem.GetFlag11();
		coresItem.GetVerifiedComputationFailuModel().FinalVector = new Dictionary<string, int>(coresItem.GetDictionary12());
		coresItem.GetVerifiedComputationFailuModel().FinalVectorApplied = coresItem.GetFlag13();
		coresItem.GetVerifiedComputationFailuModel().RecoveryClassification = ((coresItem.GetVerifiedComputationFailuModel().RestoreStatus == (RestoreStatus)2) ? "PreSessionVectorRestored" : ((notStartedMode == NotStartedMode.ResumeRequired) ? "AmbiguousApplyRequiresExplicitResume" : (flag7 ? (notStartedMode.ToString() + "WithPartialAppliedVector") : "BoundedStopNoPartialWrite")));
		if (coresItem.GetFlag7() && !coresItem.GetFlag10())
		{
			coresItem.GetVerifiedComputationFailuModel().ResumeAttempts = Math.Max(0, coresItem.GetVerifiedComputationFailuModel().ResumeAttempts - 1);
		}
		coresItem.GetVerifiedComputationFailuModel().UpdatedUtc = DateTime.UtcNow;
		if (bootIdentityModel.Validate())
		{
			coresItem.GetVerifiedComputationFailuModel().ExpectedAppliedVector = new Dictionary<string, int>(bootIdentityModel.Values);
			coresItem.GetVerifiedComputationFailuModel().AppliedVectorFingerprint = bootIdentityModel.GetText();
		}
		_sessionService.ApplyVerifiedComputationFailuModel(coresItem.GetVerifiedComputationFailuModel());
		_sessionService.EnsureDirectory(new
		{
			SessionId = coresItem.GetGuid(),
			State = notStartedMode.ToString(),
			Failure = text2,
			CancellationScope = beforeDispatchMode.ToString(),
			RebootRequired = flag4,
			ResumeRequired = flag8,
			PartialStateApplied = flag7,
			Synthetic = coresItem.GetFlag4(),
			Resumed = coresItem.GetFlag7(),
			AppliedVectorSource = bootIdentityModel.Source.ToString(),
			AppliedVectorFingerprint = (bootIdentityModel.Validate() ? bootIdentityModel.GetText() : null),
			HardwareWrites = (coresItem.GetFlag4() ? new int?(0) : null)
		});
		CoresModel coresModel = new CoresModel();
		coresModel.SetGuid(coresItem.GetGuid());
		coresModel.State = notStartedMode;
		coresModel.SetText(text3);
		coresModel.SetRestoreStatus(coresItem.GetVerifiedComputationFailuModel().RestoreStatus);
		coresModel.SetTextString(coresItem.GetVerifiedComputationFailuModel().RestoreFailure);
		coresModel.SetBoolean(ResolveBoolean(coresItem, bootIdentityModel));
		coresModel.SetInt32(coresItem.GetNullable() ?? coresItem.GetVerifiedComputationFailuModel().Candidate);
		coresModel.SetNumber(coresItem.GetNumber6());
		coresModel.SetNumberInt32(coresItem.GetNumber3());
		coresModel.SetNumber2(_count);
		coresModel.SetAmount(coresItem.GetAmount());
		coresModel.SetCandidateModel(coresItem.GetList6().ToArray());
		int candidateMode;
		if (!coresItem.GetFlag3())
		{
			if (coresItem.GetLegacyMode() != LegacyMode.Probation)
			{
				if (notStartedMode != NotStartedMode.Cancelled)
				{
					if (!(coresItem.GetClassificationModel()?.Reason == "ExternalInterference"))
					{
						ClassificationModel classificationModel = coresItem.GetClassificationModel();
						if (classificationModel == null || classificationModel.Status.GetValueOrDefault() != PassedMode2.ThermalAbort)
						{
							ClassificationModel classificationModel2 = coresItem.GetClassificationModel();
							candidateMode = ((classificationModel2 != null && classificationModel2.Classification == BoosterX.Core.PassedMode.InfrastructureFailure) ? 12 : 5);
						}
						else
						{
							candidateMode = 11;
						}
					}
					else
					{
						candidateMode = 10;
					}
				}
				else
				{
					candidateMode = 13;
				}
			}
			else
			{
				candidateMode = 16;
			}
		}
		else
		{
			candidateMode = 14;
		}
		coresModel.SetCandidateMode2((CandidateMode2)candidateMode);
		coresModel.SetFlag2(coresItem.GetFlag5());
		coresModel.SetFlag3(coresItem.GetFlag11());
		coresModel.Cores = coresItem.Cores;
		coresModel.SetReadOnlyDictionary(coresItem.GetDictionary11());
		coresModel.SetAmdWindowsValidationScope(AmdWindowsValidationScope.Incomplete);
		coresModel.SetText2(text2);
		coresModel.SetFlag4(coresItem.GetFlag4());
		coresModel.SetText3(coresItem.GetText());
		coresModel.SetText4(coresItem.GetText2());
		coresModel.SetBeforeDispatchMode(beforeDispatchMode);
		coresModel.SetFlag5(flag4);
		coresModel.SetFlag6(flag8);
		coresModel.SetFlag7(flag7);
		coresModel.SetUnavailableMode(bootIdentityModel.Source);
		coresModel.SetText5(bootIdentityModel.Validate() ? bootIdentityModel.GetText() : null);
		coresModel.SetFlag8(coresItem.GetFlag7());
		return coresModel;
	}

	private BootIdentityModel2 GetBootIdentityModel2()
	{
		Interlocked.Increment(ref _count);
		Func<BootIdentityModel2> factory = _factory6;
		BootIdentityModel2 bootIdentityModel;
		if (factory != null)
		{
			bootIdentityModel = factory();
			if (bootIdentityModel != null)
			{
				goto IL_002d;
			}
		}
		bootIdentityModel = _dictionaryEntry4.GetBootIdentityModel2();
		goto IL_002d;
		IL_002d:
		return bootIdentityModel;
	}

	private static StagesModel ResolveStagesModelCoresItem(CoresItem coresItem, RecommendedValueModel recommendedValueModel)
	{
		if (coresItem.GetDictionary8().TryGetValue("core:" + recommendedValueModel.GetNumber(), out var value) && value.Count > 0)
		{
			return value[coresItem.GetNumber4() % value.Count].Performance;
		}
		if (!coresItem.GetDictionary13().TryGetValue(recommendedValueModel.GetNumber(), out var value2))
		{
			return coresItem.GetStagesModel2();
		}
		return value2;
	}

	private static ValidationTierModel ResolveValidationTierModel(CoresItem coresItem, RecommendedValueModel recommendedValueModel, int count2, ClassificationModel classificationModel, NoRegressionDetectedMode noRegressionDetectedMode, BootIdentityModel bootIdentityModel, StagesModel stagesModel, ClassificationModel classificationModel2)
	{
		return new ValidationTierModel
		{
			SearchPerformanceEvidence = stagesModel,
			EscalatedStabilityEvidence = classificationModel2,
			Candidate = count2,
			Phase = coresItem.GetLegacyMode(),
			ConfigurationHash = coresItem.GetVerifiedComputationFailuModel().Configuration?.Name,
			ScreeningSeconds = (coresItem.GetVerifiedComputationFailuModel().Configuration?.CandidateSeconds ?? 4),
			Classification = (classificationModel?.Classification ?? BoosterX.Core.PassedMode.InfrastructureFailure),
			StabilityStatus = classificationModel?.Status,
			Reason = classificationModel?.Reason,
			Tier = coresItem.GetAmdAutoCoOption2(),
			ValidationTier = coresItem.GetAmdAutoCoOption(),
			Synthetic = (classificationModel?.Synthetic ?? false),
			PerformanceComparison = noRegressionDetectedMode,
			Applied = bootIdentityModel
		};
	}

	private static void ApplyCancellationToken(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			throw ResolveStateItem(NotStartedMode.Cancelled, "CancelledBeforeDispatch", BeforeDispatchMode.BeforeDispatch, flag3: false, flag4: false, flag5: false);
		}
	}

	private void ApplyCoresItem3(CoresItem coresItem, CancellationToken cancellationToken)
	{
		if (_versionModel15.GetFunc2()() >= coresItem.GetDateTime2())
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "AutoCoTimeBudgetExhausted", BeforeDispatchMode.None, flag3: false, flag4: false, coresItem.GetFlag14());
		}
		if (cancellationToken.IsCancellationRequested)
		{
			throw ResolveStateItem(NotStartedMode.Cancelled, "CancelledBeforeNextValidation", BeforeDispatchMode.DuringValidation, flag3: false, flag4: false, coresItem.GetFlag14());
		}
	}

	private static StateItem ResolveStateItem(NotStartedMode notStartedMode, string text, BeforeDispatchMode beforeDispatchMode, bool flag3, bool flag4, bool flag5)
	{
		StateItem stateItem = new StateItem();
		stateItem.State = notStartedMode;
		stateItem.SetText(text);
		stateItem.Scope = beforeDispatchMode;
		stateItem.SetFlag(flag3);
		stateItem.SetFlagBoolean(flag4);
		stateItem.SetFlag2(flag5);
		return stateItem;
	}

	private void ApplyCoresItem4(CoresItem coresItem, NotStartedMode notStartedMode, RecommendedValueModel recommendedValueModel, int? count3, int count4, string text5, AmdAutoCoOption? amdAutoCoOption)
	{
		VerifiedComputationFailuModel verifiedComputationFailuModel = coresItem.GetVerifiedComputationFailuModel();
		verifiedComputationFailuModel.State = notStartedMode;
		verifiedComputationFailuModel.TargetCore = recommendedValueModel?.GetNumber() ?? verifiedComputationFailuModel.TargetCore;
		verifiedComputationFailuModel.Candidate = count3;
		verifiedComputationFailuModel.Iteration = count4;
		verifiedComputationFailuModel.Tier = amdAutoCoOption ?? coresItem.GetAmdAutoCoOption();
		verifiedComputationFailuModel.SearchTier = coresItem.GetAmdAutoCoOption2();
		verifiedComputationFailuModel.Stage = text5;
		verifiedComputationFailuModel.Phase = coresItem.GetLegacyMode();
		verifiedComputationFailuModel.ValidationSeed = coresItem.CalculateValue();
		verifiedComputationFailuModel.RangeFloorCores = coresItem.Cores.Where((RecommendedValueModel recommendedVal226) => recommendedVal226.GetFlag()).Select((RecommendedValueModel recommendedVal227) => recommendedVal227.GetNumber()).ToList();
		verifiedComputationFailuModel.ConfigurationHash = _algorithmVersionModel?.Name;
		verifiedComputationFailuModel.WorkingScreenPassedVector = new Dictionary<string, int>(coresItem.GetDictionary10());
		verifiedComputationFailuModel.KnownGoodVector = new Dictionary<string, int>(coresItem.GetDictionary2());
		verifiedComputationFailuModel.CandidateVector = new Dictionary<string, int>(coresItem.GetDictionary3());
		verifiedComputationFailuModel.CandidateCoreIndices = new List<int>(coresItem.GetList2());
		verifiedComputationFailuModel.CandidateParentCoreIndices = new List<int>(coresItem.GetList3());
		verifiedComputationFailuModel.CandidateDepth = coresItem.GetNumber();
		verifiedComputationFailuModel.CandidateRelationship = coresItem.GetText3();
		verifiedComputationFailuModel.FrozenCoreIndices = coresItem.Cores.Where((RecommendedValueModel recommendedVal228) => recommendedVal228.GetFlag5()).Select((RecommendedValueModel recommendedVal229) => recommendedVal229.GetNumber()).ToList();
		verifiedComputationFailuModel.InteractionFailures = new List<CandidateModel>(coresItem.GetList6());
		verifiedComputationFailuModel.VerifiedComputationFailureVectors = coresItem.GetList7().Select((Dictionary<string, int> map230) => new Dictionary<string, int>(map230)).ToList();
		verifiedComputationFailuModel.OriginalPerformanceReferences = coresItem.GetDictionary8().ToDictionary((KeyValuePair<string, IReadOnlyList<ClassificationModel>> keyValuePair231) => keyValuePair231.Key, (KeyValuePair<string, IReadOnlyList<ClassificationModel>> keyValuePair232) => keyValuePair232.Value.ToList());
		verifiedComputationFailuModel.BestPerformanceReferences = coresItem.GetDictionary9().ToDictionary((KeyValuePair<string, IReadOnlyList<ClassificationModel>> keyValuePair233) => keyValuePair233.Key, (KeyValuePair<string, IReadOnlyList<ClassificationModel>> keyValuePair234) => keyValuePair234.Value.ToList());
		verifiedComputationFailuModel.StressEvaluations = coresItem.GetNumber3();
		verifiedComputationFailuModel.EstimatedStressSeconds = coresItem.GetAmount();
		verifiedComputationFailuModel.StableBound = recommendedValueModel?.GetNullable7();
		verifiedComputationFailuModel.UnstableBound = recommendedValueModel?.GetNullable8();
		verifiedComputationFailuModel.QualifiedBackoff = new Dictionary<string, int>(coresItem.GetDictionary11());
		verifiedComputationFailuModel.CompletedCores = new List<int>(coresItem.GetList8());
		verifiedComputationFailuModel.FinalValidatedCores = new List<int>(coresItem.GetList9());
		verifiedComputationFailuModel.CombinedValidated = coresItem.GetFlag11();
		verifiedComputationFailuModel.FinalVector = new Dictionary<string, int>(coresItem.GetDictionary12());
		verifiedComputationFailuModel.FinalVectorApplied = coresItem.GetFlag13();
		verifiedComputationFailuModel.PartialStateApplied = coresItem.GetFlag14();
		verifiedComputationFailuModel.BaselinePerformance = coresItem.GetStagesModel2();
		verifiedComputationFailuModel.BaselineByCore = new Dictionary<int, StagesModel>(coresItem.GetDictionary13());
		verifiedComputationFailuModel.WorkloadSignature = coresItem.GetText5();
		verifiedComputationFailuModel.UpdatedUtc = DateTime.UtcNow;
		BootIdentityModel2 bootIdentityModel = GetBootIdentityModel2();
		verifiedComputationFailuModel.ExpectedAppliedVector = new Dictionary<string, int>(bootIdentityModel.Values);
		verifiedComputationFailuModel.AppliedVectorFingerprint = bootIdentityModel.GetText();
		_sessionService.ApplyVerifiedComputationFailuModel(verifiedComputationFailuModel);
	}

	private void ApplyCoresItem5(CoresItem coresItem, NotStartedMode notStartedMode, NormalizedCoreIndexModel normalizedCoreIndexModel, int? count3, string text4, ClassificationModel classificationModel, string text6, bool flag7)
	{
		if (coresItem.Progress == null)
		{
			return;
		}
		BootIdentityModel2 bootIdentityModel = (flag7 ? GetBootIdentityModel2() : null);
		IProgress<StateModel9> progress = coresItem.Progress;
		StateModel9 stateModel = new StateModel9();
		stateModel.SetGuid(coresItem.GetGuid());
		stateModel.State = notStartedMode;
		stateModel.SetLegacyMode(coresItem.GetLegacyMode());
		stateModel.SetNumber(coresItem.Cores.FindIndex((RecommendedValueModel recommendedVal18) => recommendedVal18.GetNumber() == (normalizedCoreIndexModel?.NormalizedCoreIndex ?? 0)));
		stateModel.SetNumberInt32(normalizedCoreIndexModel?.NormalizedCoreIndex ?? 0);
		stateModel.SetInt322(coresItem.GetReadOnlyList());
		StateModel9 stateModel2 = stateModel;
		LegacyMode legacyMode = coresItem.GetLegacyMode();
		bool flag8 = ((legacyMode == LegacyMode.FinalVectorValidation || (uint)(legacyMode - 10) <= 4u) ? true : false);
		stateModel2.SetInt32(flag8 ? coresItem.Cores.Select((RecommendedValueModel recommendedVal235) => recommendedVal235.GetNumber()).ToArray() : ((coresItem.GetList2().Count > 0) ? coresItem.GetList2().ToArray() : ((normalizedCoreIndexModel == null) ? Array.Empty<int>() : new int[1] { normalizedCoreIndexModel.NormalizedCoreIndex })));
		stateModel.SetReadOnlyDictionary(coresItem.Cores.ToDictionary((RecommendedValueModel recommendedVal236) => recommendedVal236.GetNumber(), (RecommendedValueModel recommendedVal237) => recommendedVal237.GetCandidateMode2()));
		stateModel.SetInt323(coresItem.Cores.Where((RecommendedValueModel recommendedVal238) => recommendedVal238.GetFlag5()).Select((RecommendedValueModel recommendedVal239) => recommendedVal239.GetNumber()).ToArray());
		stateModel.SetNumber2(coresItem.Cores.Count);
		StateModel9 stateModel3 = stateModel;
		LegacyMode legacyMode2 = coresItem.GetLegacyMode();
		bool flag9 = (((uint)(legacyMode2 - 1) <= 2u || legacyMode2 == LegacyMode.FinalVectorValidation) ? true : false);
		stateModel3.SetInt324(flag9 ? null : count3);
		stateModel.SetText((notStartedMode != NotStartedMode.ValidatingCandidate || coresItem.GetLegacyMode() == LegacyMode.Legacy) ? text4 : ((coresItem.GetAmdAutoCoOption() == (AmdAutoCoOption)4) ? "CandidateScreen" : ((coresItem.GetAmdAutoCoOption() == (AmdAutoCoOption)5) ? "BoundaryValidation" : text4)));
		stateModel.SetTextString(text6);
		stateModel.SetTimeSpan(_versionModel15.GetFunc2()() - coresItem.GetDateTime());
		stateModel.SetTimeSpan2(ResolveTimeSpan(coresItem));
		stateModel.SetInt325(classificationModel?.Performance?.WheaCount);
		stateModel.SetInt326(classificationModel?.Performance?.CalculationMismatches);
		stateModel.SetSingle(classificationModel?.Performance?.MaximumTemperatureCelsius);
		object obj;
		if (classificationModel != null)
		{
			PassedMode2? status = classificationModel.Status;
			if (status.HasValue)
			{
				obj = status.GetValueOrDefault().ToString();
				if (obj != null)
				{
					goto IL_0383;
				}
			}
		}
		obj = classificationModel?.Classification.ToString();
		goto IL_0383;
		IL_0383:
		stateModel.SetText2((string)obj);
		stateModel.SetUnavailableMode(bootIdentityModel?.Source ?? BoosterX.UI.UnavailableMode.Unavailable);
		stateModel.SetText3((bootIdentityModel == null || !bootIdentityModel.Validate()) ? null : bootIdentityModel.GetText());
		stateModel.SetReadOnlyDictionary2((bootIdentityModel == null || !bootIdentityModel.Validate()) ? null : new Dictionary<string, int>(bootIdentityModel.Values));
		stateModel.SetFlag(coresItem.GetVerifiedComputationFailuModel()?.RebootRequired ?? false);
		progress.Report(stateModel);
	}

	private async Task ApplyCoresItemAsync9(CoresItem coresItem, CancellationToken cancellationToken)
	{
		DateTime dateTime = _versionModel15.GetFunc2()();
		await coresItem.GetProgressEntry().CleanupResourcesAsync(cancellationToken);
		if (coresItem.GetNullable2().HasValue)
		{
			coresItem.SetDateTime3(coresItem.GetDateTime3() + (_versionModel15.GetFunc2()() - dateTime));
		}
	}

	private TimeSpan ResolveTimeSpan(CoresItem coresItem)
	{
		AlgorithmVersionModel algorithmVersionModel = _algorithmVersionModel ?? AlgorithmVersionModelHelper.ResolveAlgorithmVersionModel(AmdAutoCoPreset.Recommended);
		if (coresItem.GetLegacyMode() == LegacyMode.Probation)
		{
			return TimeSpan.FromSeconds(Math.Max(0.0, (coresItem.GetVerifiedComputationFailuModel().ProbationDeadlineUtc.GetValueOrDefault(_versionModel15.GetFunc2()()) - _versionModel15.GetFunc2()()).TotalSeconds));
		}
		RecommendedValueModel[] array = coresItem.Cores.Where((RecommendedValueModel recommendedVal240) => !recommendedVal240.GetFlag5() && recommendedVal240.State != NotStartedMode2.CoreQualified).ToArray();
		int num = coresItem.Cores.Count((RecommendedValueModel recommendedVal329) => !coresItem.GetDictionary10().ContainsKey(FormatTextRecommendedValueModel(recommendedVal329)));
		int num2 = coresItem.Cores.Count - coresItem.GetList9().Count;
		double num3 = ((array.Length == 0) ? 0.0 : algorithmVersionModel.CalculateValueNormalizedCoreIndexModelManager(coresItem.GetNormalizedCoreIndexModelManager(), array.Length, array.All((RecommendedValueModel recommendedVal241) => recommendedVal241.GetNullable7().HasValue) ? array.Max((RecommendedValueModel recommendedVal242) => recommendedVal242.GetNullable7()) : null, array.All((RecommendedValueModel recommendedVal243) => recommendedVal243.GetNullable8().HasValue) ? array.Min((RecommendedValueModel recommendedVal244) => recommendedVal244.GetNullable8()) : null)) + (double)(num * 4 * algorithmVersionModel.CandidateSeconds) + (double)num2 * (HighBoostHelper.CalculateValueAlgorithmVersionModel(algorithmVersionModel) + (double)(algorithmVersionModel.ConfirmationRounds * 2 * algorithmVersionModel.CandidateSeconds)) + (coresItem.GetFlag11() ? 0.0 : HighBoostHelper.CalculateValueNormalizedCoreIndexModelManager(coresItem.GetNormalizedCoreIndexModelManager(), algorithmVersionModel)) + (double)((!coresItem.GetFlag12()) ? (8 * algorithmVersionModel.CandidateSeconds) : 0);
		if (coresItem.GetLegacyMode() <= LegacyMode.GlobalSanity)
		{
			num3 += (double)(2 * algorithmVersionModel.Count2);
		}
		LegacyMode[] array2 = new LegacyMode[4]
		{
			LegacyMode.PartialVectorValidation,
			LegacyMode.SchedulerValidation,
			LegacyMode.PostLoadTransition,
			LegacyMode.MemoryValidation
		};
		foreach (LegacyMode legacyMode in array2)
		{
			if (!coresItem.GetHashSet().Contains(legacyMode))
			{
				num3 += HighBoostHelper.CalculateValue2(coresItem.GetNormalizedCoreIndexModelManager(), algorithmVersionModel, legacyMode);
			}
		}
		num3 += (double)algorithmVersionModel.Count6;
		DateTime dateTime = _versionModel15.GetFunc2()();
		if (!coresItem.GetNullable2().HasValue || Math.Abs(coresItem.GetNullable2().Value - num3) > 0.001)
		{
			coresItem.SetNullableDouble(num3);
			coresItem.SetDateTime3(dateTime);
		}
		return TimeSpan.FromSeconds(Math.Max(0.0, num3 - Math.Max(0.0, (dateTime - coresItem.GetDateTime3()).TotalSeconds)));
	}

	private double CalculateValueLegacyMode(LegacyMode legacyMode, bool flag, bool flag2, int count3, AmdAutoCoOption amdAutoCoOption)
	{
		AlgorithmVersionModel algorithmVersionModel = GetAlgorithmVersionModel();
		if (!flag2)
		{
			switch (legacyMode)
			{
			default:
				switch (amdAutoCoOption)
				{
				case (AmdAutoCoOption)4:
					return 2 * algorithmVersionModel.CandidateSeconds;
				case (AmdAutoCoOption)5:
					return 5 * algorithmVersionModel.CandidateSeconds;
				default:
					if ((legacyMode == LegacyMode.RangeFloorValidation || (uint)(legacyMode - 15) <= 2u || (uint)(legacyMode - 19) <= 1u) ? true : false)
					{
						return (8 + ((count3 > 1) ? 1 : 0)) * ((legacyMode == LegacyMode.RangeFloorValidation) ? algorithmVersionModel.FinalPerCoreSeconds : algorithmVersionModel.CandidateSeconds);
					}
					if ((uint)(legacyMode - 10) <= 3u)
					{
						return algorithmVersionModel.Count4 * Math.Max(1, count3);
					}
					return (flag ? algorithmVersionModel.FinalPerCoreSeconds : algorithmVersionModel.CandidateSeconds) * (5 + (algorithmVersionModel.IncludeMixed ? 1 : 0) + (algorithmVersionModel.IncludeHeavy ? 1 : 0));
				}
			case LegacyMode.BaselineSanity:
			case LegacyMode.GlobalSanity:
				return algorithmVersionModel.Count2;
			case LegacyMode.FinalVectorValidation:
				break;
			}
		}
		return algorithmVersionModel.CombinedSeconds * (algorithmVersionModel.IncludeHeavy ? 3 : 2);
	}

	private static ControlModel ResolveControlModel(Guid id, Zen3Mode zen3Mode, RecommendedValueModel recommendedValueModel, int count3, string text4)
	{
		return new ControlModel
		{
			Control = (MarginKind)1,
			Family = zen3Mode,
			NormalizedCoreIndex = recommendedValueModel.GetNumber(),
			CcdIndex = recommendedValueModel.GetNullable3(),
			CoreWithinCcd = recommendedValueModel.GetNullable4(),
			SmuCoreSelector = recommendedValueModel.GetNullable5(),
			Margin = count3,
			Source = text4,
			SessionId = id
		};
	}

	private static string FormatTextRecommendedValueModel(RecommendedValueModel recommendedValueModel)
	{
		return BootIdentityModel2.FormatTextInt32(recommendedValueModel.GetNullable3(), recommendedValueModel.GetNullable4());
	}

	private static CoresModel ResolveCoresModelNotStartedMode(NotStartedMode notStartedMode, string text, bool flag2)
	{
		CoresModel coresModel = new CoresModel();
		coresModel.State = notStartedMode;
		coresModel.SetCandidateMode2(CandidateMode2.Inconclusive);
		coresModel.SetText2(text);
		coresModel.SetAmdWindowsValidationScope(AmdWindowsValidationScope.Incomplete);
		coresModel.SetFlag4(flag2);
		return coresModel;
	}

	private void ApplyLocalClosure(ref LocalClosure localClosure)
	{
		BootIdentityModel2 bootIdentityModel = GetBootIdentityModel2();
		if (_factory4() != localClosure.CoresItem.GetText() || bootIdentityModel.PendingTransaction || (!localClosure.CoresItem.GetFlag4() && (bootIdentityModel.CpuKey != localClosure.CoresItem.GetText2() || bootIdentityModel.BootIdentity != localClosure.CoresItem.GetText())) || !BootIdentityModelHelper.IsValidBootIdentityModel2(bootIdentityModel, localClosure.Cache) || !BootIdentityModelHelper.IsValidBootIdentityModel22(bootIdentityModel, localClosure.NormalizedCoreIndexModel, localClosure.Count))
		{
			throw ResolveStateItem(NotStartedMode.Aborted, "PerformanceMeasurementAppliedVectorMismatch", BeforeDispatchMode.None, flag3: false, flag4: false, flag5: true);
		}
	}
}
