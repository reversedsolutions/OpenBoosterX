using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.GameModeX;

internal sealed class OnOffShortcutModel : RegistryStorageService
{
	public sealed class NameItem
	{
		public string Name { get; set; }

		public string Guid { get; set; }
	}

	private string _onOffShortcut = "GameModeX";

	private List<NameItem> _list;

	public string OnOffShortcut
	{
		get
		{
			string text = "CTRL+SHIFT+O";
			return RegistryStorageService.ReadString("OnOffShortcut", _onOffShortcut) ?? text;
		}
		set
		{
			RegistryStorageService.WriteString("OnOffShortcut", value.ToString(), _onOffShortcut);
		}
	}

	public bool? DisableDWM
	{
		get
		{
			return new bool?(Convert.ToBoolean(RegistryStorageService.ReadString("DisableDWM", _onOffShortcut))).GetValueOrDefault();
		}
		set
		{
			RegistryStorageService.WriteString("DisableDWM", value.ToString(), _onOffShortcut);
		}
	}

	public bool? DisableMouseHooks
	{
		get
		{
			return new bool?(Convert.ToBoolean(RegistryStorageService.ReadString("DisableMouseHooks", _onOffShortcut))).GetValueOrDefault();
		}
		set
		{
			RegistryStorageService.WriteString("DisableMouseHooks", value.ToString(), _onOffShortcut);
		}
	}

	public bool? DisableExplorer
	{
		get
		{
			return new bool?(Convert.ToBoolean(RegistryStorageService.ReadString("DisableExplorer", _onOffShortcut))).GetValueOrDefault(true);
		}
		set
		{
			RegistryStorageService.WriteString("DisableExplorer", value.ToString(), _onOffShortcut);
		}
	}

	public string CleanCacheShortcut
	{
		get
		{
			return RegistryStorageService.ReadString("CleanCacheShortcut", _onOffShortcut) ?? "CTRL+SHIFT+P";
		}
		set
		{
			RegistryStorageService.WriteString("CleanCacheShortcut", value.ToString(), _onOffShortcut);
		}
	}

	public bool? CleanCacheAtStart
	{
		get
		{
			return new bool?(Convert.ToBoolean(RegistryStorageService.ReadString("CleanCacheAtStart", _onOffShortcut))).GetValueOrDefault(true);
		}
		set
		{
			RegistryStorageService.WriteString("CleanCacheAtStart", value.ToString(), _onOffShortcut);
		}
	}

	public bool? SnapTap
	{
		get
		{
			return new bool?(Convert.ToBoolean(RegistryStorageService.ReadString("SnapTap", _onOffShortcut))).GetValueOrDefault();
		}
		set
		{
			RegistryStorageService.WriteString("SnapTap", value.ToString(), _onOffShortcut);
		}
	}

	public List<NameItem> PowerSchemes
	{
		get
		{
			if (GetList() != null)
			{
				return GetList();
			}
			SetList(new List<NameItem>());
			try
			{
				RegistryHelper2.CreateGuid().ToList().ForEach(AddEntry);
			}
			catch
			{
			}
			finally
			{
				GetList().Add(new NameItem
				{
					Name = LocalizationService.GetString("disabled"),
					Guid = string.Empty
				});
			}
			return GetList();
		}
	}

	public NameItem PSGaming
	{
		get
		{
			if (PowerSchemes.Any(IsValidNameItem))
			{
				return PowerSchemes.First(IsValidNameItem2);
			}
			return PowerSchemes.Last();
		}
		set
		{
			RegistryStorageService.WriteString("PSGaming", value.Guid.ToString(), _onOffShortcut);
		}
	}

	public NameItem PSGameOff
	{
		get
		{
			if (PowerSchemes.Any(IsValidNameItem3))
			{
				return PowerSchemes.First(IsValidNameItem4);
			}
			return PowerSchemes.Last();
		}
		set
		{
			RegistryStorageService.WriteString("PSGameOff", value.Guid.ToString(), _onOffShortcut);
		}
	}

	public ObservableCollection<DisableCore0Model> GetDisableCore0Model()
	{
		ObservableCollection<DisableCore0Model> items = new ObservableCollection<DisableCore0Model>();
		RegistryStorageService.ReadStringList("Games", "GameModeX")?.ForEach(delegate(string value2)
		{
			items.Add(new DisableCore0Model(value2));
		});
		return items;
	}

	public ObservableCollection<DeleteCommandModel> GetDeleteCommandModel()
	{
		ObservableCollection<DeleteCommandModel> items = new ObservableCollection<DeleteCommandModel>();
		RegistryStorageService.ReadStringList("Apps", "GameModeX")?.ForEach(delegate(string value4)
		{
			items.Add(new DeleteCommandModel(value4));
		});
		return items;
	}

	public string GetText()
	{
		return RegistryStorageService.ReadString("SnapTapKeys", _onOffShortcut) ?? "A+D";
	}

	public void RunAction(string value)
	{
		RegistryStorageService.WriteString("SnapTapKeys", value.ToString(), _onOffShortcut);
	}

	private List<NameItem> GetList()
	{
		return _list;
	}

	private void SetList(List<NameItem> items)
	{
		_list = items;
	}

	private void AddEntry(Guid id)
	{
		GetList().Add(new NameItem
		{
			Name = RegistryHelper2.FormatText(id),
			Guid = id.ToString()
		});
	}

	private bool IsValidNameItem(NameItem nameItem)
	{
		return nameItem.Guid == RegistryStorageService.ReadString("PSGaming", _onOffShortcut);
	}

	private bool IsValidNameItem2(NameItem nameItem)
	{
		return nameItem.Guid == RegistryStorageService.ReadString("PSGaming", _onOffShortcut);
	}

	private bool IsValidNameItem3(NameItem nameItem)
	{
		return nameItem.Guid == RegistryStorageService.ReadString("PSGameOff", _onOffShortcut);
	}

	private bool IsValidNameItem4(NameItem nameItem)
	{
		return nameItem.Guid == RegistryStorageService.ReadString("PSGameOff", _onOffShortcut);
	}
}
