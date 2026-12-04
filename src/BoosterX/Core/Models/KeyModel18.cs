using System;
using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class KeyModel18 : ObservableViewModelBase
{
	private string _key = string.Empty;

	private string _token = string.Empty;

	private string _displayName = string.Empty;

	private string _uiDisplayName = string.Empty;

	private string _description = string.Empty;

	private string _icon = "Cog";

	private string _contextSuffix = string.Empty;

	private string _duplicateGroupKey = string.Empty;

	private string _stableId = string.Empty;

	private string _biosShownValue = string.Empty;

	private string _currentValue = string.Empty;

	private string _pendingValue = string.Empty;

	private bool _hasKnownCurrentValue = true;

	private string _currentValueSource = string.Empty;

	private string _biosDefaultValue = string.Empty;

	private bool _hasKnownBiosDefault;

	private string _offsetRaw = string.Empty;

	private string _widthRaw = string.Empty;

	private bool _isPendingChange;

	private string _changeStatusText = string.Empty;

	private List<string> _allowedValues = new List<string>();

	private Dictionary<string, string> _valueDisplayToRawMap = new Dictionary<string, string>();

	private Dictionary<string, string> _valueRawToDisplayMap = new Dictionary<string, string>();

	private MatchStageKind _matchStage = (MatchStageKind)2;

	private string _matchedCategoryNodePath = string.Empty;

	private double _matchConfidence;

	private string _formSetTitle = string.Empty;

	private string _formTitle = string.Empty;

	private string _subtitle = string.Empty;

	private string _categoryPath = string.Empty;

	private string _categoryNodePath = string.Empty;

	private int _orderIndex;

	private string _schemaQuestionKey = string.Empty;

	private string _schemaQuestionId = string.Empty;

	private string _schemaMatchStatus = string.Empty;

	private double _schemaMatchConfidence;

	private string _schemaToolTip = string.Empty;

	private bool _isSchemaEditable = true;

	private bool _isSchemaVisible = true;

	private bool _isSchemaSynthetic;

	public string Key
	{
		get
		{
			return _key;
		}
		set
		{
			SetProperty(ref _key, value, "Key", null, Array.Empty<string>());
		}
	}

	public string Token
	{
		get
		{
			return _token;
		}
		set
		{
			SetProperty(ref _token, value, "Token", null, Array.Empty<string>());
		}
	}

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			SetProperty(ref _displayName, value, "DisplayName", null, Array.Empty<string>());
		}
	}

	public string UiDisplayName
	{
		get
		{
			return _uiDisplayName;
		}
		set
		{
			SetProperty(ref _uiDisplayName, value, "UiDisplayName", null, Array.Empty<string>());
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			SetProperty(ref _description, value, "Description", null, new string[1] { "HasDescription" });
		}
	}

	public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

	public string Icon
	{
		get
		{
			return _icon;
		}
		set
		{
			SetProperty(ref _icon, value, "Icon", null, Array.Empty<string>());
		}
	}

	public string ContextSuffix
	{
		get
		{
			return _contextSuffix;
		}
		set
		{
			SetProperty(ref _contextSuffix, value, "ContextSuffix", null, Array.Empty<string>());
		}
	}

	public string DuplicateGroupKey
	{
		get
		{
			return _duplicateGroupKey;
		}
		set
		{
			SetProperty(ref _duplicateGroupKey, value, "DuplicateGroupKey", null, Array.Empty<string>());
		}
	}

	public string StableId
	{
		get
		{
			return _stableId;
		}
		set
		{
			SetProperty(ref _stableId, value, "StableId", null, Array.Empty<string>());
		}
	}

	public string BiosShownValue
	{
		get
		{
			return _biosShownValue;
		}
		set
		{
			SetProperty(ref _biosShownValue, value, "BiosShownValue", null, new string[1] { "HasBiosShownValue" });
		}
	}

	public bool HasBiosShownValue => !string.IsNullOrWhiteSpace(BiosShownValue);

	public string CurrentValue
	{
		get
		{
			return _currentValue;
		}
		set
		{
			SetProperty(ref _currentValue, value, "CurrentValue", null, new string[1] { "EffectiveValue" });
		}
	}

	public string PendingValue
	{
		get
		{
			return _pendingValue;
		}
		set
		{
			SetProperty(ref _pendingValue, value, "PendingValue", null, new string[1] { "EffectiveValue" });
		}
	}

	public string EffectiveValue
	{
		get
		{
			if (IsPendingChange && !string.IsNullOrWhiteSpace(PendingValue))
			{
				return PendingValue;
			}
			return CurrentValue;
		}
	}

	public bool HasKnownCurrentValue
	{
		get
		{
			return _hasKnownCurrentValue;
		}
		set
		{
			SetProperty(ref _hasKnownCurrentValue, value, "HasKnownCurrentValue", null, Array.Empty<string>());
		}
	}

	public string CurrentValueSource
	{
		get
		{
			return _currentValueSource;
		}
		set
		{
			SetProperty(ref _currentValueSource, value, "CurrentValueSource", null, Array.Empty<string>());
		}
	}

	public string BiosDefaultValue
	{
		get
		{
			return _biosDefaultValue;
		}
		set
		{
			SetProperty(ref _biosDefaultValue, value, "BiosDefaultValue", null, Array.Empty<string>());
		}
	}

	public bool HasKnownBiosDefault
	{
		get
		{
			return _hasKnownBiosDefault;
		}
		set
		{
			SetProperty(ref _hasKnownBiosDefault, value, "HasKnownBiosDefault", null, Array.Empty<string>());
		}
	}

	public string OffsetRaw
	{
		get
		{
			return _offsetRaw;
		}
		set
		{
			SetProperty(ref _offsetRaw, value, "OffsetRaw", null, Array.Empty<string>());
		}
	}

	public string WidthRaw
	{
		get
		{
			return _widthRaw;
		}
		set
		{
			SetProperty(ref _widthRaw, value, "WidthRaw", null, Array.Empty<string>());
		}
	}

	public bool IsPendingChange
	{
		get
		{
			return _isPendingChange;
		}
		set
		{
			SetProperty(ref _isPendingChange, value, "IsPendingChange", null, new string[1] { "EffectiveValue" });
		}
	}

	public string ChangeStatusText
	{
		get
		{
			return _changeStatusText;
		}
		set
		{
			SetProperty(ref _changeStatusText, value, "ChangeStatusText", null, Array.Empty<string>());
		}
	}

	public List<string> AllowedValues
	{
		get
		{
			return _allowedValues;
		}
		set
		{
			SetProperty(ref _allowedValues, value, "AllowedValues", null, Array.Empty<string>());
		}
	}

	public Dictionary<string, string> ValueDisplayToRawMap
	{
		get
		{
			return _valueDisplayToRawMap;
		}
		set
		{
			SetProperty(ref _valueDisplayToRawMap, value, "ValueDisplayToRawMap", null, Array.Empty<string>());
		}
	}

	public Dictionary<string, string> ValueRawToDisplayMap
	{
		get
		{
			return _valueRawToDisplayMap;
		}
		set
		{
			SetProperty(ref _valueRawToDisplayMap, value, "ValueRawToDisplayMap", null, Array.Empty<string>());
		}
	}

	public MatchStageKind MatchStage
	{
		get
		{
			return _matchStage;
		}
		set
		{
			SetProperty(ref _matchStage, value, "MatchStage", null, Array.Empty<string>());
		}
	}

	public string MatchedCategoryNodePath
	{
		get
		{
			return _matchedCategoryNodePath;
		}
		set
		{
			SetProperty(ref _matchedCategoryNodePath, value, "MatchedCategoryNodePath", null, Array.Empty<string>());
		}
	}

	public double MatchConfidence
	{
		get
		{
			return _matchConfidence;
		}
		set
		{
			SetProperty(ref _matchConfidence, value, "MatchConfidence", null, Array.Empty<string>());
		}
	}

	public string FormSetTitle
	{
		get
		{
			return _formSetTitle;
		}
		set
		{
			SetProperty(ref _formSetTitle, value, "FormSetTitle", null, Array.Empty<string>());
		}
	}

	public string FormTitle
	{
		get
		{
			return _formTitle;
		}
		set
		{
			SetProperty(ref _formTitle, value, "FormTitle", null, Array.Empty<string>());
		}
	}

	public string Subtitle
	{
		get
		{
			return _subtitle;
		}
		set
		{
			SetProperty(ref _subtitle, value, "Subtitle", null, Array.Empty<string>());
		}
	}

	public string CategoryPath
	{
		get
		{
			return _categoryPath;
		}
		set
		{
			SetProperty(ref _categoryPath, value, "CategoryPath", null, Array.Empty<string>());
		}
	}

	public string CategoryNodePath
	{
		get
		{
			return _categoryNodePath;
		}
		set
		{
			SetProperty(ref _categoryNodePath, value, "CategoryNodePath", null, Array.Empty<string>());
		}
	}

	public int OrderIndex
	{
		get
		{
			return _orderIndex;
		}
		set
		{
			SetProperty(ref _orderIndex, value, "OrderIndex", null, Array.Empty<string>());
		}
	}

	public string SchemaQuestionKey
	{
		get
		{
			return _schemaQuestionKey;
		}
		set
		{
			SetProperty(ref _schemaQuestionKey, value, "SchemaQuestionKey", null, Array.Empty<string>());
		}
	}

	public string SchemaQuestionId
	{
		get
		{
			return _schemaQuestionId;
		}
		set
		{
			SetProperty(ref _schemaQuestionId, value, "SchemaQuestionId", null, Array.Empty<string>());
		}
	}

	public string SchemaMatchStatus
	{
		get
		{
			return _schemaMatchStatus;
		}
		set
		{
			SetProperty(ref _schemaMatchStatus, value, "SchemaMatchStatus", null, Array.Empty<string>());
		}
	}

	public double SchemaMatchConfidence
	{
		get
		{
			return _schemaMatchConfidence;
		}
		set
		{
			SetProperty(ref _schemaMatchConfidence, value, "SchemaMatchConfidence", null, Array.Empty<string>());
		}
	}

	public string SchemaToolTip
	{
		get
		{
			return _schemaToolTip;
		}
		set
		{
			SetProperty(ref _schemaToolTip, value, "SchemaToolTip", null, Array.Empty<string>());
		}
	}

	public bool IsSchemaEditable
	{
		get
		{
			return _isSchemaEditable;
		}
		set
		{
			SetProperty(ref _isSchemaEditable, value, "IsSchemaEditable", null, Array.Empty<string>());
		}
	}

	public bool IsSchemaVisible
	{
		get
		{
			return _isSchemaVisible;
		}
		set
		{
			SetProperty(ref _isSchemaVisible, value, "IsSchemaVisible", null, Array.Empty<string>());
		}
	}

	public bool IsSchemaSynthetic
	{
		get
		{
			return _isSchemaSynthetic;
		}
		set
		{
			SetProperty(ref _isSchemaSynthetic, value, "IsSchemaSynthetic", null, Array.Empty<string>());
		}
	}
}
