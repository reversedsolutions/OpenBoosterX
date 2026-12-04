using System;
using System.Collections.ObjectModel;

namespace BoosterX.Core;

public sealed class ParentIdModel : ObservableViewModelBase
{
	private string _id = string.Empty;

	private string _parentId = string.Empty;

	private string _title = string.Empty;

	private string _fullPath = string.Empty;

	private string _icon = string.Empty;

	private int _level;

	private string _nodeType = string.Empty;

	private int _settingsCount;

	private int _changedCount;

	private bool _isExpanded;

	private bool _isSelected;

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			SetProperty(ref _id, value, "Id", null, Array.Empty<string>());
		}
	}

	public string ParentId
	{
		get
		{
			return _parentId;
		}
		set
		{
			SetProperty(ref _parentId, value, "ParentId", null, Array.Empty<string>());
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			SetProperty(ref _title, value, "Title", null, Array.Empty<string>());
		}
	}

	public string FullPath
	{
		get
		{
			return _fullPath;
		}
		set
		{
			SetProperty(ref _fullPath, value, "FullPath", null, Array.Empty<string>());
		}
	}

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

	public int Level
	{
		get
		{
			return _level;
		}
		set
		{
			SetProperty(ref _level, value, "Level", null, Array.Empty<string>());
		}
	}

	public string NodeType
	{
		get
		{
			return _nodeType;
		}
		set
		{
			SetProperty(ref _nodeType, value, "NodeType", null, Array.Empty<string>());
		}
	}

	public int SettingsCount
	{
		get
		{
			return _settingsCount;
		}
		set
		{
			SetProperty(ref _settingsCount, value, "SettingsCount", null, Array.Empty<string>());
		}
	}

	public int ChangedCount
	{
		get
		{
			return _changedCount;
		}
		set
		{
			SetProperty(ref _changedCount, value, "ChangedCount", null, Array.Empty<string>());
		}
	}

	public bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			SetProperty(ref _isExpanded, value, "IsExpanded", null, Array.Empty<string>());
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			SetProperty(ref _isSelected, value, "IsSelected", null, Array.Empty<string>());
		}
	}

	public ObservableCollection<ParentIdModel> Children { get; }

	public ParentIdModel()
	{
		Children = new ObservableCollection<ParentIdModel>();
	}
}
