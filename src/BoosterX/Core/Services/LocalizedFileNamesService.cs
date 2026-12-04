using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

public sealed class LocalizedFileNamesService
{
	internal sealed class ValuesItem
	{
		private RegistryHive _registryHive;

		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private int _number;

		public IReadOnlyDictionary<string, KindModel2> Values { get; set; } = new Dictionary<string, KindModel2>(StringComparer.OrdinalIgnoreCase);


		public string Mode { get; set; } = string.Empty;


		public bool IsDisabled { get; set; }

		public RegistryHive GetRegistryHive()
		{
			return _registryHive;
		}

		public void SetRegistryHive(RegistryHive hive)
		{
			_registryHive = hive;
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

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public bool Validate()
		{
			return ContainsItem(Values);
		}
	}

	internal sealed class SubEntry
	{
		public DisplayNameModel5 DisplayNameModel5;

		public string Text;

		public string Text2;
	}

	private sealed class SubEntry2
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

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
	}

	internal sealed class SubEntry3
	{
		public string Text;

		public DisplayNameModel5 DisplayNameModel5;

		public string Text2;

		public string Text3;

		public bool IsEnabled;
	}

	internal sealed class PathItem
	{
		private readonly SnapshotIdModel _snapshotIdModel;

		public string Path { get; }

		public PathItem(string value, SnapshotIdModel snapshotIdModel)
		{
			Path = value;
			_snapshotIdModel = snapshotIdModel;
		}

		public SnapshotIdModel GetSnapshotIdModel()
		{
			return _snapshotIdModel;
		}
	}

	internal sealed class SubEntry4
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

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
	}

	internal sealed class SubEntry5
	{
		public RegistryHive RegistryHive;
	}

	internal sealed class SubEntry6
	{
		public DisplayNameModel5 DisplayNameModel5;

		public LocalizedFileNamesService LocalizedFileNamesService;

		public string Text;
	}

	private static readonly RegistryHive[] _registryHiveArray = new RegistryHive[2]
	{
		RegistryHive.CurrentUser,
		RegistryHive.LocalMachine
	};

	private static readonly RegistryHive[] _registryHiveArray2 = new RegistryHive[2]
	{
		RegistryHive.CurrentUser,
		RegistryHive.LocalMachine
	};

	private static readonly IReadOnlyList<DisplayNameModel5> _list;

	private readonly IBoosterXService6 _boosterXService6;

	private readonly Func<bool> _factory;

	private readonly Func<bool> _factory2;

	private readonly Func<DateTime> _factory3;

	private readonly string _name;

	private readonly string _name2;

	private readonly string _name3;

	private readonly ISystemManager _systemManager;

	private readonly Func<string, string> _factory4;

	private readonly object _syncRoot = new object();

	private readonly object _syncRoot2 = new object();

	private List<PathItem> _list2;

	public LocalizedFileNamesService(IBoosterXService6 boosterXService6 = null, Func<bool> selector = null, Func<bool> selector2 = null, Func<DateTime> selector3 = null, string text4 = null, string text5 = null, string text6 = null, ISystemManager systemManager = null)
		: this(boosterXService6, selector, selector2, selector3, text4, text5, text6, systemManager, PManagerX.GetStagedPackagePath)
	{
	}

	internal LocalizedFileNamesService(IBoosterXService6 boosterXService6, Func<bool> selector, Func<bool> selector2, Func<DateTime> selector3, string text4, string text5, string text6, ISystemManager systemManager, Func<string, string> selector4)
	{
		_boosterXService6 = boosterXService6 ?? new RegistryHiveHandler();
		_factory = selector ?? new Func<bool>(CreateBoolean);
		_factory2 = selector2 ?? new Func<bool>(Validate11);
		_factory3 = selector3 ?? ((Func<DateTime>)(() => DateTime.UtcNow));
		_name = text4 ?? CoreUtility3.GetString2();
		_name2 = text5 ?? CoreUtility3.GetString4();
		_name3 = text6 ?? GetText();
		_systemManager = systemManager ?? ((_boosterXService6 is RegistryHiveHandler) ? new SystemManagerService() : null);
		_factory4 = selector4 ?? new Func<string, string>(PManagerX.GetStagedPackagePath);
		Directory.CreateDirectory(_name);
		Directory.CreateDirectory(_name2);
	}

	static LocalizedFileNamesService()
	{
		DisplayNameModel5[] array = new DisplayNameModel5[7];
		DisplayNameModel5 displayNameModel = new DisplayNameModel5();
		displayNameModel.Id = "desktop";
		displayNameModel.DisplayName = SettingsModel2.FormatTextDesktopBackgroundMode(DesktopBackgroundMode.DesktopBackground);
		displayNameModel.Kind = DesktopBackgroundMode.DesktopBackground;
		displayNameModel.SetText("DesktopBackground");
		displayNameModel.SetTextString("desktop");
		displayNameModel.SetDisplayNameKind2((DisplayNameKind2)0);
		array[0] = displayNameModel;
		DisplayNameModel5 displayNameModel2 = new DisplayNameModel5();
		displayNameModel2.Id = "directory";
		displayNameModel2.DisplayName = SettingsModel2.FormatTextDesktopBackgroundMode(DesktopBackgroundMode.Directory);
		displayNameModel2.Kind = DesktopBackgroundMode.Directory;
		displayNameModel2.SetText("Directory");
		displayNameModel2.SetTextString("directory");
		displayNameModel2.SetDisplayNameKind2((DisplayNameKind2)0);
		array[1] = displayNameModel2;
		DisplayNameModel5 displayNameModel3 = new DisplayNameModel5();
		displayNameModel3.Id = "directory-background";
		displayNameModel3.DisplayName = SettingsModel2.FormatTextDesktopBackgroundMode(DesktopBackgroundMode.DirectoryBackground);
		displayNameModel3.Kind = DesktopBackgroundMode.DirectoryBackground;
		displayNameModel3.SetText("Directory\\Background");
		displayNameModel3.SetTextString("background");
		displayNameModel3.SetDisplayNameKind2((DisplayNameKind2)0);
		array[2] = displayNameModel3;
		DisplayNameModel5 displayNameModel4 = new DisplayNameModel5();
		displayNameModel4.Id = "drive";
		displayNameModel4.DisplayName = SettingsModel2.FormatTextDesktopBackgroundMode(DesktopBackgroundMode.Drive);
		displayNameModel4.Kind = DesktopBackgroundMode.Drive;
		displayNameModel4.SetText("Drive");
		displayNameModel4.SetTextString("drive");
		displayNameModel4.SetDisplayNameKind2((DisplayNameKind2)0);
		array[3] = displayNameModel4;
		DisplayNameModel5 displayNameModel5 = new DisplayNameModel5();
		displayNameModel5.Id = "all-files";
		displayNameModel5.DisplayName = SettingsModel2.FormatTextDesktopBackgroundMode(DesktopBackgroundMode.AllFiles);
		displayNameModel5.Kind = DesktopBackgroundMode.AllFiles;
		displayNameModel5.SetText("*");
		displayNameModel5.SetTextString("*");
		displayNameModel5.SetDisplayNameKind2((DisplayNameKind2)0);
		array[4] = displayNameModel5;
		DisplayNameModel5 displayNameModel6 = new DisplayNameModel5();
		displayNameModel6.Id = "new";
		displayNameModel6.DisplayName = SettingsModel2.FormatTextDesktopBackgroundMode(DesktopBackgroundMode.New);
		displayNameModel6.Kind = DesktopBackgroundMode.New;
		displayNameModel6.SetTextString("new create создать");
		displayNameModel6.SetDisplayNameKind2((DisplayNameKind2)0);
		array[5] = displayNameModel6;
		DisplayNameModel5 displayNameModel7 = new DisplayNameModel5();
		displayNameModel7.Id = "send-to";
		displayNameModel7.DisplayName = SettingsModel2.FormatTextDesktopBackgroundMode(DesktopBackgroundMode.SendTo);
		displayNameModel7.Kind = DesktopBackgroundMode.SendTo;
		displayNameModel7.SetTextString("sendto send to отправить");
		displayNameModel7.SetDisplayNameKind2((DisplayNameKind2)0);
		array[6] = displayNameModel7;
		_list = array;
	}

	public static IReadOnlyList<DisplayNameModel5> CreateDisplayNameModel5()
	{
		return _list.Select(ResolveDisplayNameModel55).ToList();
	}

	public IReadOnlyList<DisplayNameModel5> ResolveDisplayNameModel5(string value)
	{
		return ResolveDisplayNameModel5String(value, (ContextMenuEditorKind)0);
	}

	public IReadOnlyList<DisplayNameModel5> ResolveDisplayNameModel5String(string value, ContextMenuEditorKind contextMenuEditorKind)
	{
		string text = (value ?? string.Empty).Trim();
		List<DisplayNameModel5> list = _list.Select(ResolveDisplayNameModel55).Where((DisplayNameModel5 displayNameMod54) => contextMenuEditorKind != (ContextMenuEditorKind)1 || displayNameMod54.Kind != DesktopBackgroundMode.SendTo).Where((DisplayNameModel5 displayNameMod55) => string.IsNullOrWhiteSpace(text) || displayNameMod55.DisplayName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || displayNameMod55.GetText2().IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
			.ToList();
		if (!string.IsNullOrWhiteSpace(text))
		{
			string value2 = FormatText25(text);
			if (!string.IsNullOrWhiteSpace(value2) && Validate8(text))
			{
				list.Add(ResolveDisplayNameModel52(value2));
			}
			if (!text.StartsWith(".", StringComparison.Ordinal) && (_boosterXService6.IsValidRegistryHive(RegistryHive.CurrentUser, FormatText24(new string[1] { text }), RegistryView.Default) || _boosterXService6.IsValidRegistryHive(RegistryHive.LocalMachine, FormatText24(new string[1] { text }), RegistryView.Default)))
			{
				list.Add(ResolveDisplayNameModel53(text));
			}
		}
		return list.GroupBy((DisplayNameModel5 displayNameMod70) => displayNameMod70.Id, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, DisplayNameModel5> grouping71) => grouping71.First()).OrderBy((DisplayNameModel5 displayNameMod72) => displayNameMod72.GetDisplayNameKind2())
			.ThenBy((DisplayNameModel5 displayNameMod73) => displayNameMod73.DisplayName, StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	public Task<IReadOnlyList<KindModel11>> ResolveReadOnlyListAsync(DisplayNameModel5 displayNameModel5, CancellationToken cancellationToken)
	{
		return ResolveReadOnlyListAsyncDisplayNameModel5(displayNameModel5, (ContextMenuEditorKind)0, cancellationToken);
	}

	public Task<IReadOnlyList<KindModel11>> ResolveReadOnlyListAsyncDisplayNameModel5(DisplayNameModel5 displayNameModel5, ContextMenuEditorKind contextMenuEditorKind, CancellationToken cancellationToken)
	{
		if (displayNameModel5 == null)
		{
			throw new ArgumentNullException("target");
		}
		return Task.Run((Func<IReadOnlyList<KindModel11>>)delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			Dictionary<string, KindModel11> dictionary = new Dictionary<string, KindModel11>(StringComparer.OrdinalIgnoreCase);
			if (contextMenuEditorKind == (ContextMenuEditorKind)1)
			{
				ApplyDictionary(dictionary, displayNameModel5);
				foreach (string item in ResolveString(displayNameModel5))
				{
					cancellationToken.ThrowIfCancellationRequested();
					ApplyDictionary16(dictionary, displayNameModel5, item, flag3: true);
				}
				ReadFile(dictionary, displayNameModel5, cancellationToken);
				AddEntry2(dictionary, displayNameModel5);
				ErrorModel4 errorModel = _systemManager?.ResolveErrorModel4(displayNameModel5, cancellationToken);
				if (errorModel != null && errorModel.Validate())
				{
					ApplyKindModel112(dictionary.Values, errorModel);
				}
				else if (!string.IsNullOrWhiteSpace(errorModel?.Error))
				{
					EnsureDirectory("Native Windows 11 command presentation unavailable for " + displayNameModel5.Id + ": " + errorModel.Error);
				}
				if (displayNameModel5.Kind == DesktopBackgroundMode.DesktopBackground || displayNameModel5.Kind == DesktopBackgroundMode.DirectoryBackground || displayNameModel5.Kind == DesktopBackgroundMode.New)
				{
					AddEntry6(dictionary, displayNameModel5, cancellationToken, (displayNameModel5.Kind == DesktopBackgroundMode.DesktopBackground) ? 200 : 500);
				}
				ApplyDictionary14(dictionary, displayNameModel5);
				RemoveEntryDictionary(dictionary);
			}
			else
			{
				foreach (string item2 in ResolveString(displayNameModel5))
				{
					cancellationToken.ThrowIfCancellationRequested();
					ApplyDictionary16(dictionary, displayNameModel5, item2, flag3: false);
					AddEntry5(dictionary, displayNameModel5, item2);
				}
				if (displayNameModel5.Kind == DesktopBackgroundMode.DesktopBackground || displayNameModel5.Kind == DesktopBackgroundMode.DirectoryBackground || displayNameModel5.Kind == DesktopBackgroundMode.New)
				{
					AddEntry6(dictionary, displayNameModel5, cancellationToken, 500);
				}
				if (displayNameModel5.Kind == DesktopBackgroundMode.SendTo || displayNameModel5.Kind == DesktopBackgroundMode.AllFiles || displayNameModel5.Kind == DesktopBackgroundMode.Directory || displayNameModel5.Kind == DesktopBackgroundMode.Drive || displayNameModel5.Kind == DesktopBackgroundMode.Extension || displayNameModel5.Kind == DesktopBackgroundMode.ProgId)
				{
					CleanupResourcesDictionary(dictionary, displayNameModel5);
				}
				CleanupResources3(dictionary.Values, displayNameModel5, cancellationToken);
				ReadFile(dictionary, displayNameModel5, cancellationToken);
				CleanupResources2(dictionary.Values);
				ErrorModel4 errorModel2 = _systemManager?.ResolveErrorModel4(displayNameModel5, cancellationToken);
				if (errorModel2 != null && errorModel2.Validate())
				{
					ResetState(dictionary, displayNameModel5, errorModel2);
				}
				else
				{
					if (!string.IsNullOrWhiteSpace(errorModel2?.Error))
					{
						EnsureDirectory("Native context menu unavailable for " + displayNameModel5.Id + ": " + errorModel2.Error);
					}
					ApplyDictionary2(dictionary, displayNameModel5);
				}
			}
			IReadOnlyDictionary<string, PathItem> readOnlyDictionary = ResolveReadOnlyDictionaryDisplayNameModel5(displayNameModel5);
			List<KindModel11> list = dictionary.Values.Select((KindModel11 kindModel11170) => ResolveKindModel112(kindModel11170, displayNameModel5, readOnlyDictionary)).OrderBy((KindModel11 kindModel1174) => kindModel1174.GetNumber()).ThenBy((KindModel11 kindModel1175) => kindModel1175.Title, StringComparer.OrdinalIgnoreCase)
				.ToList();
			AddEntryDisplayNameModel5(displayNameModel5, list, readOnlyDictionary, contextMenuEditorKind);
			return list;
		}, cancellationToken);
	}

	public Task ApplyKindModel11Async(KindModel11 kindModel11, CancellationToken cancellationToken)
	{
		return ApplyKindModel11AsyncKindModel11(kindModel11, flag: false, cancellationToken);
	}

	public Task ApplyKindModel11AsyncKindModel11(KindModel11 kindModel11, bool flag, CancellationToken cancellationToken)
	{
		if (kindModel11 == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!IsValidShellVerbMode(kindModel11.Kind))
		{
			throw new InvalidOperationException("Safe disable is not supported for this item type.");
		}
		return Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (kindModel11.Kind == ShellVerbMode.SendToEntry)
			{
				DeletePath(kindModel11);
				EnsureDirectory("Disabled SendTo entry " + kindModel11.GetText4());
			}
			else
			{
				List<IsDisabledModel> list = (flag ? ResolveIsDisabledModelKindModel11(kindModel11) : CreateIsDisabledModel(kindModel11)).ToList();
				if (list.Count == 0)
				{
					throw new InvalidOperationException("No active registration was found for the selected item.");
				}
				ApplyReadOnlyCollection(list);
				FormatTextKindModel11(kindModel11, list, flag2: false);
				foreach (IsDisabledModel item in list)
				{
					ApplyKindModel113(kindModel11, item);
				}
				EnsureDirectory("Disabled " + (flag ? "all scopes" : "current scope") + " for " + kindModel11.GetText4());
			}
		}, cancellationToken);
	}

	public Task ApplyKindModel11Async2(KindModel11 kindModel11, CancellationToken cancellationToken)
	{
		return ApplyKindModel11Async3(kindModel11, flag: false, cancellationToken);
	}

	public Task ApplyKindModel11Async3(KindModel11 kindModel11, bool flag, CancellationToken cancellationToken)
	{
		if (kindModel11 == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!IsValidShellVerbMode(kindModel11.Kind))
		{
			throw new InvalidOperationException("Safe enable is not supported for this item type.");
		}
		return Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (kindModel11.Kind != ShellVerbMode.SendToEntry && (kindModel11.Kind != ShellVerbMode.NewMenuEntry || !IsValidKindModel11(kindModel11)))
			{
				List<IsDisabledModel> list = (flag ? ResolveIsDisabledModelKindModel11(kindModel11) : CreateIsDisabledModel(kindModel11)).ToList();
				if (list.Count == 0)
				{
					throw new InvalidOperationException("No active registration was found for the selected item.");
				}
				ApplyReadOnlyCollection(list);
				foreach (IsDisabledModel item in list)
				{
					ApplyKindModel114(kindModel11, item);
				}
				EnsureDirectory("Enabled " + (flag ? "all scopes" : "current scope") + " for " + kindModel11.GetText4());
			}
			else
			{
				CleanupResources(kindModel11);
				EnsureDirectory("Enabled snapshot-backed entry " + kindModel11.GetText4());
			}
		}, cancellationToken);
	}

	public Task ApplyKindModel11Async4(KindModel11 kindModel11, CancellationToken cancellationToken)
	{
		if (kindModel11 == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!kindModel11.GetFlag7() || kindModel11.GetIsDisabledModel() == null)
		{
			throw new InvalidOperationException("The selected command does not have a compatible Windows 11 IExplorerCommand registration.");
		}
		return Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			IsDisabledModel isDisabledModel = kindModel11.GetIsDisabledModel();
			ApplyReadOnlyCollection((IReadOnlyCollection<IsDisabledModel>)(object)new IsDisabledModel[1] { isDisabledModel });
			_boosterXService6.ApplyRegistryHive2(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), isDisabledModel.GetText2(), RegistryView.Default);
			kindModel11.SetFlag7(enabled: true);
			isDisabledModel.IsDisabled = false;
			EnsureDirectory("Enabled Windows 11 Explorer command " + kindModel11.GetText10() + " for " + kindModel11.GetText4());
		}, cancellationToken);
	}

	public Task ApplyKindModel11Async5(KindModel11 kindModel11, bool flag, CancellationToken cancellationToken)
	{
		if (kindModel11 == null)
		{
			throw new ArgumentNullException("item");
		}
		return Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (kindModel11.Kind == ShellVerbMode.SendToEntry)
			{
				DeletePath(kindModel11);
				EnsureDirectory("Deleted SendTo entry " + kindModel11.GetText4());
			}
			else
			{
				List<IsDisabledModel> list = (flag ? ResolveIsDisabledModelKindModel11(kindModel11) : CreateIsDisabledModel(kindModel11)).ToList();
				if (list.Count == 0)
				{
					throw new InvalidOperationException("No matching registrations were found for deletion.");
				}
				ApplyReadOnlyCollection(list);
				CleanupResources4(kindModel11, list, flag2: true);
				EnsureDirectory("Deleted " + (flag ? "all scopes" : "current scope") + " for " + kindModel11.GetText4());
			}
		}, cancellationToken);
	}

	public Task ApplyKindModel11Async6(KindModel11 kindModel11, CancellationToken cancellationToken)
	{
		if (kindModel11 == null)
		{
			throw new ArgumentNullException("item");
		}
		return Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			CleanupResources(kindModel11);
		}, cancellationToken);
	}

	private bool IsValidKindModel11(KindModel11 kindModel11)
	{
		if (!string.IsNullOrWhiteSpace(kindModel11.GetText16()))
		{
			return File.Exists(kindModel11.GetText16());
		}
		return false;
	}

	private void CleanupResources(KindModel11 kindModel11)
	{
		string text = ((!string.IsNullOrWhiteSpace(kindModel11.GetText16())) ? kindModel11.GetText16() : FormatText(kindModel11.GetText3(), kindModel11.GetText4()));
		if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
		{
			SnapshotIdModel snapshotIdModel = ReadFileString(text);
			ApplySnapshotIdModel(snapshotIdModel);
			foreach (HiveModel2 tree in snapshotIdModel.Trees)
			{
				_boosterXService6.ApplyRegistryHive5(tree.Hive, tree.SubKeyPath, tree.Tree, RegistryView.Default);
			}
			foreach (HiveModel item in snapshotIdModel.Values ?? new List<HiveModel>())
			{
				if (item.Exists)
				{
					_boosterXService6.ApplyRegistryHive(item.Hive, item.SubKeyPath, item.Name, item.Value, item.Kind, RegistryView.Default);
				}
				else
				{
					_boosterXService6.ApplyRegistryHive2(item.Hive, item.SubKeyPath, item.Name, RegistryView.Default);
				}
			}
			foreach (PathModel13 file in snapshotIdModel.Files)
			{
				WriteFile(file);
			}
			ReadFileSnapshotIdModel(snapshotIdModel);
			CopyFile(text);
			EnsureDirectory("Restored and validated " + snapshotIdModel.CanonicalId + " from " + text);
			return;
		}
		throw new FileNotFoundException("Snapshot was not found.", text);
	}

	public Task ApplyKindModel11Async7(KindModel11 kindModel11, string text, string text2, string text3, string text4, CancellationToken cancellationToken)
	{
		if (kindModel11 == null)
		{
			throw new ArgumentNullException("item");
		}
		if (kindModel11.Kind != 0)
		{
			throw new InvalidOperationException("Only shell verbs can be edited.");
		}
		return Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			IsDisabledModel isDisabledModel = ResolveIsDisabledModel(kindModel11);
			if (isDisabledModel == null)
			{
				throw new InvalidOperationException("No active registration was found for the selected shell verb.");
			}
			ApplyReadOnlyCollection(new BoosterX.Core.SingleItemReadOnlyList<IsDisabledModel>(isDisabledModel));
			string obj = (string.IsNullOrWhiteSpace(text) ? isDisabledModel.GetText2() : text.Trim());
			string text5 = text2;
			string text6;
			if (text5 != null)
			{
				text6 = text5.Trim();
				if (text6 != null)
				{
					goto IL_0079;
				}
			}
			text6 = string.Empty;
			goto IL_0079;
			IL_0079:
			string text7 = text6;
			string text8 = text3;
			string text9;
			if (text8 != null)
			{
				text9 = text8.Trim();
				if (text9 != null)
				{
					goto IL_0095;
				}
			}
			text9 = string.Empty;
			goto IL_0095;
			IL_0095:
			string text10 = text4;
			string text11;
			if (text10 != null)
			{
				text11 = text10.Trim();
				if (text11 != null)
				{
					goto IL_00b0;
				}
			}
			text11 = string.Empty;
			goto IL_00b0;
			IL_00b0:
			string text12 = text11;
			string text13 = isDisabledModel.GetText();
			string text14 = text13 + "\\command";
			FormatTextKindModel11(kindModel11, new BoosterX.Core.SingleItemReadOnlyList<IsDisabledModel>(isDisabledModel), flag2: false);
			_boosterXService6.ApplyRegistryHive(isDisabledModel.GetRegistryHive(), text13, "MUIVerb", obj, RegistryValueKind.String, RegistryView.Default);
			if (string.IsNullOrWhiteSpace(text7))
			{
				_boosterXService6.ApplyRegistryHive2(isDisabledModel.GetRegistryHive(), text13, "Icon", RegistryView.Default);
			}
			else
			{
				_boosterXService6.ApplyRegistryHive(isDisabledModel.GetRegistryHive(), text13, "Icon", text7, RegistryValueKind.String, RegistryView.Default);
			}
			string text15 = FormatText23(text9, text12);
			if (!string.IsNullOrWhiteSpace(text15))
			{
				_boosterXService6.ApplyRegistryHive4(isDisabledModel.GetRegistryHive(), text14, RegistryView.Default);
				_boosterXService6.ApplyRegistryHive(isDisabledModel.GetRegistryHive(), text14, string.Empty, text15, RegistryValueKind.String, RegistryView.Default);
			}
			else
			{
				_boosterXService6.ApplyRegistryHive2(isDisabledModel.GetRegistryHive(), text14, string.Empty, RegistryView.Default);
			}
			EnsureDirectory("Updated shell verb " + kindModel11.GetText4() + " at " + isDisabledModel.GetText4());
		}, cancellationToken);
	}

	public Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			PManagerX.SHChangeNotify(134217728u, 0u, IntPtr.Zero, IntPtr.Zero);
		}, cancellationToken);
	}

	public bool Validate()
	{
		return _factory();
	}

	public bool Validate2()
	{
		if (_factory2())
		{
			return Validate();
		}
		return false;
	}

	public bool Validate3()
	{
		string text = FormatText27(_boosterXService6.Compute(RegistryHive.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", "CurrentBuildNumber", RegistryView.Default));
		if (string.IsNullOrWhiteSpace(text))
		{
			text = FormatText27(_boosterXService6.Compute(RegistryHive.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", "CurrentBuild", RegistryView.Default));
		}
		if (uint.TryParse(text, out var result))
		{
			return result >= 22000;
		}
		return false;
	}

	public bool Validate4()
	{
		if (Matches("Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}"))
		{
			return Matches("Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\\InprocServer32");
		}
		return false;
	}

	public string FormatText(string value, string text)
	{
		if (!ResolveReadOnlyDictionary(value).TryGetValue(text, out var value2))
		{
			return null;
		}
		return value2.Path;
	}

	private void ApplyDictionary(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		switch (displayNameModel5.Kind)
		{
		case DesktopBackgroundMode.DesktopBackground:
			ApplyDictionary5(map, displayNameModel5);
			break;
		case DesktopBackgroundMode.Directory:
			ApplyDictionary7(map, displayNameModel5);
			break;
		case DesktopBackgroundMode.DirectoryBackground:
			ApplyDictionary6(map, displayNameModel5);
			break;
		case DesktopBackgroundMode.Drive:
			ApplyDictionary8(map, displayNameModel5);
			break;
		case DesktopBackgroundMode.AllFiles:
		case DesktopBackgroundMode.Extension:
		case DesktopBackgroundMode.ProgId:
			ApplyDictionary9(map, displayNameModel5);
			break;
		case DesktopBackgroundMode.New:
		case DesktopBackgroundMode.SendTo:
			break;
		}
	}

	private void ApplyDictionary2(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		switch (displayNameModel5.Kind)
		{
		case DesktopBackgroundMode.DirectoryBackground:
			RemoveEntry(map, new string[2]
			{
				SettingsModel2.GetText44(),
				SettingsModel2.GetText46()
			});
			ApplyDictionary3(map, displayNameModel5, "view", SettingsModel2.GetText40(), "E8A9", "ViewGridOutline", 100, flag7: true, flag8: true);
			ApplyDictionary3(map, displayNameModel5, "sort-by", SettingsModel2.GetText41(), "E8CB", "SortVariant", 110, flag7: true, flag8: true);
			ApplyDictionary3(map, displayNameModel5, "group-by", SettingsModel2.GetText42(), "E902", "Group", 120, flag7: true, flag8: true);
			ApplyDictionary3(map, displayNameModel5, "refresh", SettingsModel2.GetText43(), "E72C", "Refresh", 130, flag7: false, flag8: true);
			ApplyDictionary4(map, displayNameModel5, "folder-background-primary", 150);
			ApplyDictionary3(map, displayNameModel5, "customize-folder", SettingsModel2.GetText44(), "E713", "FolderCogOutline", 200, flag7: false, flag8: true);
			ApplyDictionary4(map, displayNameModel5, "folder-background-customize", 250);
			ApplyDictionary3(map, displayNameModel5, "paste", SettingsModel2.GetText45(), "E77F", "ContentPaste", 300, flag7: false, flag8: false);
			ApplyDictionary4(map, displayNameModel5, "folder-background-paste", 350);
			ApplyKindModel11(map.Values, 400, 499);
			CleanupResourcesKindModel11(map.Values, ShellVerbMode.NewMenuGroup, 500);
			ApplyDictionary4(map, displayNameModel5, "folder-background-create", 550);
			ApplyDictionary3(map, displayNameModel5, "properties", SettingsModel2.GetText46(), "E90F", "WrenchOutline", 600, flag7: false, flag8: true);
			break;
		case DesktopBackgroundMode.DesktopBackground:
			RemoveEntry(map, new string[2]
			{
				SettingsModel2.GetText63(),
				SettingsModel2.GetText64()
			});
			ApplyDictionary3(map, displayNameModel5, "view", SettingsModel2.GetText40(), "E8A9", "ViewGridOutline", 100, flag7: true, flag8: true);
			ApplyDictionary3(map, displayNameModel5, "sort-by", SettingsModel2.GetText41(), "E8CB", "SortVariant", 110, flag7: true, flag8: true);
			ApplyDictionary3(map, displayNameModel5, "refresh", SettingsModel2.GetText43(), "E72C", "Refresh", 120, flag7: false, flag8: true);
			ApplyDictionary4(map, displayNameModel5, "desktop-primary", 150);
			ApplyDictionary3(map, displayNameModel5, "paste", SettingsModel2.GetText45(), "E77F", "ContentPaste", 200, flag7: false, flag8: false);
			ApplyKindModel11(map.Values, 300, 399);
			ApplyDictionary4(map, displayNameModel5, "desktop-apps", 400);
			CleanupResourcesKindModel11(map.Values, ShellVerbMode.NewMenuGroup, 500);
			ApplyDictionary4(map, displayNameModel5, "desktop-create", 550);
			ApplyDictionary3(map, displayNameModel5, "display-settings", SettingsModel2.GetText63(), "E7F4", "Monitor", 600, flag7: false, flag8: true);
			ApplyDictionary3(map, displayNameModel5, "personalize", SettingsModel2.GetText64(), "E771", "BrushOutline", 610, flag7: false, flag8: true);
			break;
		}
	}

	private void ApplyDictionary3(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, string text2, string text3, string text4, string text5, int count6, bool flag7, bool flag8)
	{
		string text6 = displayNameModel5.Id + "|classic-system|" + text2;
		ComputeDictionary(map, text6, delegate
		{
			KindModel11 kindModel = new KindModel11();
			kindModel.SetText(text6);
			kindModel.SetText2(displayNameModel5.Id);
			kindModel.SetText3("classic-system:" + text2);
			kindModel.Kind = ShellVerbMode.Windows11SystemCommand;
			kindModel.SetSettingsOption((SettingsOption)1);
			kindModel.Title = FormatText15(text2, text3);
			kindModel.SetText5(FormatText16(text2));
			kindModel.SetText6(Validate3() ? SystemManagerHelper5.FormatText(text4) : SystemManagerHelper5.FormatTextString(text5));
			kindModel.SetText12("Windows classic menu");
			kindModel.SetNumber(count6);
			kindModel.ShowsSubmenuIndicator = flag7;
			kindModel.IsEnabled = flag8;
			return kindModel;
		});
	}

	private static void ApplyDictionary4(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, string text2, int count3)
	{
		string text3 = displayNameModel5.Id + "|classic-separator|" + text2;
		ComputeDictionary(map, text3, delegate
		{
			KindModel11 kindModel = new KindModel11();
			kindModel.SetText(text3);
			kindModel.SetText2(displayNameModel5.Id);
			kindModel.SetText3("classic-separator:" + text2);
			kindModel.Kind = ShellVerbMode.Separator;
			kindModel.SetSettingsOption((SettingsOption)1);
			kindModel.SetText12("Windows classic menu");
			kindModel.SetNumber(count3);
			return kindModel;
		});
	}

	private static void RemoveEntry(IDictionary<string, KindModel11> map, string[] values)
	{
		HashSet<string> _set = new HashSet<string>(values.Select(SettingsModel2.BuildText), StringComparer.CurrentCultureIgnoreCase);
		foreach (string item in map.Where((KeyValuePair<string, KindModel11> keyValuePair59) => _set.Contains(SettingsModel2.BuildText(keyValuePair59.Value.Title))).Select((KeyValuePair<string, KindModel11> keyValuePair76) => keyValuePair76.Key).ToList())
		{
			map.Remove(item);
		}
	}

	private static void ApplyKindModel11(IEnumerable<KindModel11> items, int count, int count2)
	{
		List<KindModel11> list = items.Where((KindModel11 kindModel1177) => kindModel1177.Kind == ShellVerbMode.ShellVerb || kindModel1177.Kind == ShellVerbMode.ShellExtensionHandler || kindModel1177.Kind == ShellVerbMode.Windows11ExplorerCommand).Where((KindModel11 kindModel1178) => string.IsNullOrWhiteSpace(kindModel1178.GetText2())).OrderBy((KindModel11 kindModel1179) => IsValidKindModel112(kindModel1179))
			.ThenBy((KindModel11 kindModel1180) => kindModel1180.GetNumber())
			.ThenBy((KindModel11 kindModel1181) => kindModel1181.Title, StringComparer.CurrentCultureIgnoreCase)
			.ToList();
		int val = Math.Max(1, count2 - count);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].SetNumber(count + Math.Min(i, val));
		}
	}

	private static bool IsValidKindModel112(KindModel11 kindModel11)
	{
		if (!kindModel11.IsEnabled)
		{
			return true;
		}
		return ByteHelper.Compute(kindModel11.GetList())?.IsDisabled ?? false;
	}

	private void ResetState(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, ErrorModel4 errorModel4)
	{
		List<KindModel11> list = map.Values.Where((KindModel11 kindModel1182) => kindModel1182.Kind != ShellVerbMode.Separator).ToList();
		HashSet<KindModel11> _set = new HashSet<KindModel11>();
		Dictionary<string, KindModel11> dictionary = new Dictionary<string, KindModel11>(StringComparer.OrdinalIgnoreCase);
		int count = 100;
		AddEntryDictionary(dictionary, list, _set, displayNameModel5, errorModel4, errorModel4.GetList(), string.Empty, "root", ref count);
		List<KindModel11> list2 = list.Where((KindModel11 kindModel11163) => !_set.Contains(kindModel11163) && IsValidKindModel112(kindModel11163)).OrderBy((KindModel11 kindModel1183) => kindModel1183.GetNumber()).ThenBy((KindModel11 kindModel1184) => kindModel1184.Title, StringComparer.CurrentCultureIgnoreCase)
			.ToList();
		if (list2.Count > 0)
		{
			string text = displayNameModel5.Id + "|native-separator|disabled";
			KindModel11 kindModel11164 = new KindModel11();
			kindModel11164.SetText(text);
			kindModel11164.SetText2(displayNameModel5.Id);
			kindModel11164.SetText3("native-separator:disabled");
			kindModel11164.Kind = ShellVerbMode.Separator;
			kindModel11164.SetSettingsOption((SettingsOption)0);
			kindModel11164.SetText12(errorModel4.GetText());
			kindModel11164.SetNumber(count++);
			dictionary[text] = kindModel11164;
			foreach (KindModel11 item in list2)
			{
				item.SetTextString(string.Empty);
				item.SetNumber(count++);
				dictionary[item.GetText()] = item;
			}
		}
		map.Clear();
		foreach (KeyValuePair<string, KindModel11> item2 in dictionary)
		{
			map[item2.Key] = item2.Value;
		}
	}

	private static void ApplyKindModel112(IEnumerable<KindModel11> items, ErrorModel4 errorModel4)
	{
		List<KindModel11> items2 = items.Where((KindModel11 kindModel1185) => kindModel1185.GetSettingsOption() == (SettingsOption)0 && kindModel1185.Kind != ShellVerbMode.Separator).ToList();
		HashSet<KindModel11> set = new HashSet<KindModel11>();
		int count = 0;
		AddEntry(items2, set, errorModel4.GetList(), ref count);
	}

	private static void AddEntry(IReadOnlyList<KindModel11> items, ISet<KindModel11> set, IReadOnlyList<TitleModel10> items2, ref int count3)
	{
		foreach (TitleModel10 item in items2)
		{
			if (!item.IsSeparator)
			{
				KindModel11 kindModel = ResolveKindModel11(items, set, item);
				if (kindModel != null)
				{
					set.Add(kindModel);
					kindModel.Title = item.Title;
					kindModel.IsEnabled = item.IsEnabled;
					kindModel.SetNumber(kindModel.GetNumber() + count3++);
					if (!string.IsNullOrWhiteSpace(item.GetText2()))
					{
						kindModel.SetText5(item.GetText2());
					}
				}
			}
			if (item.Children.Count > 0)
			{
				AddEntry(items, set, item.Children, ref count3);
			}
		}
	}

	private static void AddEntryDictionary(IDictionary<string, KindModel11> map, IReadOnlyList<KindModel11> items, ISet<KindModel11> set, DisplayNameModel5 displayNameModel5, ErrorModel4 errorModel4, IReadOnlyList<TitleModel10> items2, string text6, string text7, ref int count8)
	{
		for (int i = 0; i < items2.Count; i++)
		{
			TitleModel10 titleModel = items2[i];
			string text8 = $"{text7}.{i}";
			if (titleModel.IsSeparator)
			{
				string text9 = displayNameModel5.Id + "|native-separator|" + text8;
				KindModel11 kindModel = new KindModel11();
				kindModel.SetText(text9);
				kindModel.SetTextString(text6);
				kindModel.SetText2(displayNameModel5.Id);
				kindModel.SetText3("native-separator:" + text8);
				kindModel.Kind = ShellVerbMode.Separator;
				kindModel.SetSettingsOption((SettingsOption)0);
				kindModel.SetText12(errorModel4.GetText());
				kindModel.SetNumber(count8++);
				map[text9] = kindModel;
				continue;
			}
			KindModel11 kindModel2 = ResolveKindModel11(items, set, titleModel) ?? ResolveKindModel11DisplayNameModel5(displayNameModel5, errorModel4, titleModel, text8);
			set.Add(kindModel2);
			kindModel2.SetTextString(text6);
			kindModel2.Title = titleModel.Title;
			kindModel2.IsEnabled = titleModel.IsEnabled;
			kindModel2.ShowsSubmenuIndicator = titleModel.Children.Count > 0;
			kindModel2.SetNumber(count8++);
			kindModel2.SetSettingsOption((SettingsOption)0);
			if (!string.IsNullOrWhiteSpace(titleModel.GetText2()))
			{
				kindModel2.SetText5(titleModel.GetText2());
			}
			map[kindModel2.GetText()] = kindModel2;
			if (titleModel.Children.Count > 0)
			{
				AddEntryDictionary(map, items, set, displayNameModel5, errorModel4, titleModel.Children, kindModel2.GetText(), text8, ref count8);
			}
		}
	}

	private static KindModel11 ResolveKindModel11(IEnumerable<KindModel11> items, ISet<KindModel11> set, TitleModel10 titleModel10)
	{
		List<KindModel11> source = items.Where((KindModel11 kindModel1128) => !set.Contains(kindModel1128) && !IsValidKindModel112(kindModel1128)).ToList();
		if (!string.IsNullOrWhiteSpace(titleModel10.GetText()))
		{
			KindModel11 kindModel1132 = source.FirstOrDefault((KindModel11 kindModel1129) => kindModel1129.GetList().Any((IsDisabledModel isDisabledMode30) => string.Equals(isDisabledMode30.GetText2(), titleModel10.GetText(), StringComparison.OrdinalIgnoreCase)) || string.Equals(kindModel1129.GetText4(), "verb:" + titleModel10.GetText(), StringComparison.OrdinalIgnoreCase));
			if (kindModel1132 != null)
			{
				return kindModel1132;
			}
		}
		string text = SettingsModel2.BuildText(titleModel10.Title);
		return source.FirstOrDefault((KindModel11 kindModel1131) => string.Equals(SettingsModel2.BuildText(kindModel1131.Title), text, StringComparison.CurrentCultureIgnoreCase));
	}

	private static KindModel11 ResolveKindModel11DisplayNameModel5(DisplayNameModel5 displayNameModel5, ErrorModel4 errorModel4, TitleModel10 titleModel10, string text3)
	{
		string text4 = (string.IsNullOrWhiteSpace(titleModel10.GetText()) ? text3 : titleModel10.GetText());
		string text5 = displayNameModel5.Id + "|native-shell|" + text3 + "|" + text4;
		KindModel11 kindModel = new KindModel11();
		kindModel.SetText(text5);
		kindModel.SetText2(displayNameModel5.Id);
		kindModel.SetText3("native-shell:" + text4 + ":" + text3);
		kindModel.Kind = ShellVerbMode.NativeShellCommand;
		kindModel.SetSettingsOption((SettingsOption)0);
		kindModel.Title = titleModel10.Title;
		kindModel.SetText5(titleModel10.GetText2());
		kindModel.SetText12(errorModel4.GetText());
		kindModel.IsEnabled = titleModel10.IsEnabled;
		return kindModel;
	}

	private static void RemoveEntryDictionary(IDictionary<string, KindModel11> map)
	{
		foreach (string item in map.Values.Where((KindModel11 kindModel1186) => kindModel1186.GetSettingsOption() == (SettingsOption)1 && kindModel1186.Kind != ShellVerbMode.Separator && !string.IsNullOrWhiteSpace(kindModel1186.Title)).Where((KindModel11 kindModel11151) => map.Values.Any((KindModel11 kindModel116) => kindModel116.GetSettingsOption() == (SettingsOption)0 && kindModel116.Kind != ShellVerbMode.Separator && string.Equals(SettingsModel2.BuildText(kindModel116.Title), SettingsModel2.BuildText(kindModel11151.Title), StringComparison.CurrentCultureIgnoreCase))).Select((KindModel11 kindModel1187) => kindModel1187.GetText())
			.ToList())
		{
			map.Remove(item);
		}
	}

	private void AddEntry2(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		Dictionary<string, int> cache = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		List<string> list = ResolveString(displayNameModel5).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (!cache.ContainsKey(list[i]))
			{
				cache[list[i]] = i;
			}
		}
		foreach (IGrouping<string, KindModel11> item in map.Values.Where((KindModel11 kindModel1188) => kindModel1188.GetSettingsOption() == (SettingsOption)0 && kindModel1188.Kind != ShellVerbMode.Separator && string.IsNullOrWhiteSpace(kindModel1188.GetText2()) && !string.IsNullOrWhiteSpace(kindModel1188.GetText4())).GroupBy((KindModel11 kindModel1189) => $"{kindModel1189.Kind}|{kindModel1189.GetText4()}", StringComparer.OrdinalIgnoreCase).Where((IGrouping<string, KindModel11> grouping90) => grouping90.Count() > 1)
			.ToList())
		{
			List<KindModel11> source = item.ToList();
			KindModel11 kindModel11156 = source.OrderBy(delegate(KindModel11 kindModel1143)
			{
				if (!string.IsNullOrWhiteSpace(displayNameModel5.GetText3()) && string.Equals(kindModel1143.GetText13(), displayNameModel5.GetText3(), StringComparison.OrdinalIgnoreCase))
				{
					return -3;
				}
				if (string.Equals(kindModel1143.GetText13(), displayNameModel5.GetText(), StringComparison.OrdinalIgnoreCase))
				{
					return -2;
				}
				string b = "SystemFileAssociations\\" + displayNameModel5.GetText();
				if (string.Equals(kindModel1143.GetText13(), b, StringComparison.OrdinalIgnoreCase))
				{
					return -1;
				}
				int value;
				return (!cache.TryGetValue(kindModel1143.GetText13(), out value)) ? int.MaxValue : value;
			}).ThenByDescending((KindModel11 kindModel1191) => kindModel1191.GetList().Any((IsDisabledModel isDisabledMode92) => isDisabledMode92.GetFlag())).ThenByDescending((KindModel11 kindModel1193) => kindModel1193.IsEnabled)
				.First();
			foreach (KindModel11 item2 in source.Where((KindModel11 kindModel11155) => kindModel11155 != kindModel11156))
			{
				foreach (IsDisabledModel isDisabledModel in item2.GetList())
				{
					if (!kindModel11156.GetList().Any((IsDisabledModel isDisabledMode14) => isDisabledMode14.GetRegistryHive() == isDisabledModel.GetRegistryHive() && string.Equals(isDisabledMode14.GetText(), isDisabledModel.GetText(), StringComparison.OrdinalIgnoreCase)))
					{
						kindModel11156.GetList().Add(isDisabledModel);
					}
				}
				kindModel11156.IsEnabled |= item2.IsEnabled;
				KindModel11 kindModel11157 = kindModel11156;
				kindModel11157.SetFlagBoolean(kindModel11157.GetFlag2() | item2.GetFlag2());
				KindModel11 kindModel11158 = kindModel11156;
				kindModel11158.SetFlag2(kindModel11158.GetFlag3() | item2.GetFlag3());
				KindModel11 kindModel11159 = kindModel11156;
				kindModel11159.SetFlag3(kindModel11159.GetFlag4() | item2.GetFlag4());
				kindModel11156.CanToggle |= item2.CanToggle;
				KindModel11 kindModel11160 = kindModel11156;
				kindModel11160.SetFlag4(kindModel11160.GetFlag5() | item2.GetFlag5());
				KindModel11 kindModel11161 = kindModel11156;
				kindModel11161.SetFlag5(kindModel11161.GetFlag6() | item2.GetFlag6());
				if (string.IsNullOrWhiteSpace(kindModel11156.GetText6()))
				{
					kindModel11156.SetText5(item2.GetText6());
				}
				map.Remove(item2.GetText());
			}
		}
	}

	private static void CleanupResourcesKindModel11(IEnumerable<KindModel11> items, ShellVerbMode shellVerbMode, int count2)
	{
		foreach (KindModel11 item in items.Where((KindModel11 kindModel11159) => kindModel11159.Kind == shellVerbMode))
		{
			item.SetNumber(count2);
		}
	}

	private void ApplyDictionary5(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		ApplyDictionary12(map, displayNameModel5, "view", SettingsModel2.GetText40(), "E8A9", "ViewGridOutline", 100, flag7: true, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "sort-by", SettingsModel2.GetText41(), "E8CB", "SortVariant", 110, flag7: true, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "refresh", SettingsModel2.GetText43(), "E72C", "Refresh", 120, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary13(map, displayNameModel5, "desktop-primary", 130);
		ApplyDictionary13(map, displayNameModel5, "desktop-create", 210);
		ApplyDictionary12(map, displayNameModel5, "display-settings", SettingsModel2.GetText63(), "E7F4", "Monitor", 300, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "personalize", SettingsModel2.GetText64(), "E771", "BrushOutline", 310, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary13(map, displayNameModel5, "desktop-apps", 320);
		ApplyDictionary12(map, displayNameModel5, "show-more-options", SettingsModel2.GetText65(), "E8A7", "OpenInNew", 500, flag7: false, flag8: true, string.Empty, string.Empty);
	}

	private void ApplyDictionary6(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		ApplyDictionary12(map, displayNameModel5, "view", SettingsModel2.GetText40(), "E8A9", "ViewGridOutline", 100, flag7: true, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "sort-by", SettingsModel2.GetText41(), "E8CB", "SortVariant", 110, flag7: true, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "group-by", SettingsModel2.GetText42(), "E902", "Group", 120, flag7: true, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "refresh", SettingsModel2.GetText43(), "E72C", "Refresh", 130, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary13(map, displayNameModel5, "folder-background-primary", 140);
		ApplyDictionary12(map, displayNameModel5, "customize-folder", SettingsModel2.GetText44(), "E713", "FolderCogOutline", 200, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary13(map, displayNameModel5, "folder-background-customize", 210);
		ApplyDictionary12(map, displayNameModel5, "paste", SettingsModel2.GetText45(), "E77F", "ContentPaste", 300, flag7: false, flag8: false, string.Empty, string.Empty);
		ApplyDictionary13(map, displayNameModel5, "folder-background-apps", 490);
		ApplyDictionary13(map, displayNameModel5, "folder-background-create", 510);
		ApplyDictionary12(map, displayNameModel5, "properties", SettingsModel2.GetText46(), "E90F", "WrenchOutline", 600, flag7: false, flag8: true, string.Empty, string.Empty);
	}

	private void ApplyDictionary7(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		ApplyDictionary10(map, displayNameModel5, flag2: false);
		ApplyDictionary13(map, displayNameModel5, "folder-command-bar", 190);
		ApplyDictionary12(map, displayNameModel5, "open", SettingsModel2.GetText52(), "E838", "FolderOpenOutline", 200, flag7: false, flag8: true, "Enter", string.Empty);
		ApplyDictionary12(map, displayNameModel5, "take-ownership", SettingsModel2.GetText58(), "E7EF", "AccountKeyOutline", 210, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "pin-quick-access", SettingsModel2.GetText61(), "E718", "PinOutline", 220, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "pin-start", SettingsModel2.GetText62(), "E840", "Pin", 230, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "compress-to", SettingsModel2.GetText59(), "F012", "FolderZipOutline", 240, flag7: true, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "copy-as-path", SettingsModel2.GetText60(), "E8C8", "ContentCopy", 250, flag7: false, flag8: true, "Ctrl+Shift+C", string.Empty);
		ApplyDictionary12(map, displayNameModel5, "properties", SettingsModel2.GetText46(), "E90F", "WrenchOutline", 260, flag7: false, flag8: true, "Alt+Enter", string.Empty);
		ApplyDictionary13(map, displayNameModel5, "folder-apps", 290);
		ApplyDictionary12(map, displayNameModel5, "show-more-options", SettingsModel2.GetText65(), "E8A7", "OpenInNew", 400, flag7: false, flag8: true, string.Empty, string.Empty);
	}

	private void ApplyDictionary8(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		ApplyDictionary12(map, displayNameModel5, "open", SettingsModel2.GetText52(), "E838", "FolderOpenOutline", 100, flag7: false, flag8: true, "Enter", string.Empty);
		ApplyDictionary12(map, displayNameModel5, "open-new-tab", SettingsModel2.GetText53(), "E8A7", "TabPlus", 110, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "open-new-window", SettingsModel2.GetText54(), "E8A7", "OpenInNew", 120, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "turn-on-bitlocker", SettingsModel2.GetText55(), "E72E", "LockOutline", 130, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "format", SettingsModel2.GetText56(), "E74A", "Harddisk", 140, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "pin-quick-access", SettingsModel2.GetText61(), "E718", "PinOutline", 150, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "pin-start", SettingsModel2.GetText62(), "E840", "Pin", 160, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "properties", SettingsModel2.GetText46(), "E90F", "WrenchOutline", 170, flag7: false, flag8: true, "Alt+Enter", string.Empty);
		ApplyDictionary13(map, displayNameModel5, "drive-show-more", 190);
		ApplyDictionary12(map, displayNameModel5, "show-more-options", SettingsModel2.GetText65(), "E8A7", "OpenInNew", 200, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary13(map, displayNameModel5, "drive-command-bar", 210);
		ApplyDictionary11(map, displayNameModel5);
	}

	private void ApplyDictionary9(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		ApplyDictionary10(map, displayNameModel5, flag2: true);
		ApplyDictionary13(map, displayNameModel5, "file-command-bar", 190);
		ApplyDictionary12(map, displayNameModel5, "open", SettingsModel2.GetText52(), "E8E5", "FileOutline", 200, flag7: false, flag8: true, "Enter", string.Empty);
		ApplyDictionary12(map, displayNameModel5, "open-with", SettingsModel2.GetText57(), "E7AC", "OpenInApp", 210, flag7: true, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "share", SettingsModel2.GetText50(), "E72D", "ShareVariantOutline", 220, flag7: true, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "take-ownership", SettingsModel2.GetText58(), "E7EF", "AccountKeyOutline", 230, flag7: false, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "compress-to", SettingsModel2.GetText59(), "F012", "FolderZipOutline", 240, flag7: true, flag8: true, string.Empty, string.Empty);
		ApplyDictionary12(map, displayNameModel5, "copy-as-path", SettingsModel2.GetText60(), "E8C8", "ContentCopy", 250, flag7: false, flag8: true, "Ctrl+Shift+C", string.Empty);
		ApplyDictionary12(map, displayNameModel5, "properties", SettingsModel2.GetText46(), "E90F", "WrenchOutline", 260, flag7: false, flag8: true, "Alt+Enter", string.Empty);
		ApplyDictionary13(map, displayNameModel5, "file-apps", 290);
		ApplyDictionary12(map, displayNameModel5, "show-more-options", SettingsModel2.GetText65(), "E8A7", "OpenInNew", 400, flag7: false, flag8: true, string.Empty, string.Empty);
	}

	private void ApplyDictionary10(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, bool flag2)
	{
		string text = displayNameModel5.Id + "|windows11-system|command-bar";
		ComputeDictionary(map, text, delegate
		{
			KindModel11 kindModel = new KindModel11();
			kindModel.SetText(text);
			kindModel.SetText2(displayNameModel5.Id);
			kindModel.SetText3("windows11-system:command-bar");
			kindModel.Kind = ShellVerbMode.Windows11SystemCommand;
			kindModel.SetSettingsOption((SettingsOption)1);
			kindModel.SetText12("Windows 11");
			kindModel.SetNumber(100);
			kindModel.IsCommandBar = true;
			return kindModel;
		});
		ApplyDictionary12(map, displayNameModel5, "cut", SettingsModel2.GetText47(), "E8C6", "ContentCut", 10, flag7: false, flag8: true, string.Empty, text);
		ApplyDictionary12(map, displayNameModel5, "copy", SettingsModel2.GetText48(), "E8C8", "ContentCopy", 20, flag7: false, flag8: true, string.Empty, text);
		ApplyDictionary12(map, displayNameModel5, "rename", SettingsModel2.GetText49(), "E8AC", "RenameBoxOutline", 30, flag7: false, flag8: true, string.Empty, text);
		if (flag2)
		{
			ApplyDictionary12(map, displayNameModel5, "share-command-bar", SettingsModel2.GetText50(), "E72D", "ShareVariantOutline", 40, flag7: false, flag8: true, string.Empty, text);
		}
		ApplyDictionary12(map, displayNameModel5, "delete", SettingsModel2.GetText51(), "E74D", "DeleteOutline", 50, flag7: false, flag8: true, string.Empty, text);
	}

	private void ApplyDictionary11(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		string text = displayNameModel5.Id + "|windows11-system|command-bar";
		ComputeDictionary(map, text, delegate
		{
			KindModel11 kindModel = new KindModel11();
			kindModel.SetText(text);
			kindModel.SetText2(displayNameModel5.Id);
			kindModel.SetText3("windows11-system:command-bar");
			kindModel.Kind = ShellVerbMode.Windows11SystemCommand;
			kindModel.SetSettingsOption((SettingsOption)1);
			kindModel.SetText12("Windows 11");
			kindModel.SetNumber(300);
			kindModel.IsCommandBar = true;
			return kindModel;
		});
		ApplyDictionary12(map, displayNameModel5, "copy", SettingsModel2.GetText48(), "E8C8", "ContentCopy", 10, flag7: false, flag8: true, string.Empty, text);
		ApplyDictionary12(map, displayNameModel5, "rename", SettingsModel2.GetText49(), "E8AC", "RenameBoxOutline", 20, flag7: false, flag8: true, string.Empty, text);
	}

	private void ApplyDictionary12(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, string text2, string text3, string text4, string text5, int count6, bool flag7, bool flag8, string text9, string text10)
	{
		string text11 = displayNameModel5.Id + "|windows11-system|" + text2;
		ComputeDictionary(map, text11, delegate
		{
			KindModel11 kindModel = new KindModel11();
			kindModel.SetText(text11);
			kindModel.SetText2(displayNameModel5.Id);
			kindModel.SetText3("windows11-system:" + text2);
			kindModel.Kind = ShellVerbMode.Windows11SystemCommand;
			kindModel.SetSettingsOption((SettingsOption)1);
			kindModel.Title = FormatText15(text2, text3);
			kindModel.SetText5(FormatText16(text2));
			kindModel.SetText6(SystemManagerHelper5.FormatText(text4));
			kindModel.SetText12("Windows 11");
			kindModel.SetNumber(count6);
			kindModel.ShowsSubmenuIndicator = flag7;
			kindModel.IsEnabled = flag8;
			kindModel.ShortcutText = text9;
			kindModel.SetTextString(text10);
			return kindModel;
		});
	}

	private static void ApplyDictionary13(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, string text2, int count3)
	{
		string text3 = displayNameModel5.Id + "|windows11-separator|" + text2;
		ComputeDictionary(map, text3, delegate
		{
			KindModel11 kindModel = new KindModel11();
			kindModel.SetText(text3);
			kindModel.SetText2(displayNameModel5.Id);
			kindModel.SetText3("windows11-separator:" + text2);
			kindModel.Kind = ShellVerbMode.Separator;
			kindModel.SetSettingsOption((SettingsOption)1);
			kindModel.SetText12("Windows 11");
			kindModel.SetNumber(count3);
			return kindModel;
		});
	}

	private static void ApplyDictionary14(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		if (map.Values.Any((KindModel11 kindModel1194) => kindModel1194.Kind == ShellVerbMode.Windows11ExplorerCommand))
		{
			switch (displayNameModel5.Kind)
			{
			case DesktopBackgroundMode.DesktopBackground:
				ApplyDictionary13(map, displayNameModel5, "desktop-show-more", 490);
				break;
			case DesktopBackgroundMode.Directory:
				ApplyDictionary13(map, displayNameModel5, "folder-show-more", 390);
				break;
			case DesktopBackgroundMode.AllFiles:
			case DesktopBackgroundMode.Extension:
			case DesktopBackgroundMode.ProgId:
				ApplyDictionary13(map, displayNameModel5, "file-show-more", 390);
				break;
			case DesktopBackgroundMode.DirectoryBackground:
			case DesktopBackgroundMode.Drive:
			case DesktopBackgroundMode.New:
			case DesktopBackgroundMode.SendTo:
				break;
			}
		}
	}

	private void ReadFile(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, CancellationToken cancellationToken)
	{
		foreach (SubEntry2 item in GetSubEntry2())
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = item.GetText2();
			if (File.Exists(text))
			{
				try
				{
					XDocument xDocument = XDocument.Parse(File.ReadAllText(text, Encoding.UTF8), LoadOptions.None);
					AddEntry3(map, displayNameModel5, item.GetText(), text, xDocument);
				}
				catch (IOException ex)
				{
					EnsureDirectory("Skipped package manifest " + text + ": " + ex.Message);
				}
				catch (UnauthorizedAccessException ex2)
				{
					EnsureDirectory("Skipped package manifest " + text + ": " + ex2.Message);
				}
				catch (XmlException ex3)
				{
					EnsureDirectory("Skipped invalid package manifest " + text + ": " + ex3.Message);
				}
			}
		}
	}

	private IEnumerable<SubEntry2> GetSubEntry2()
	{
		Dictionary<string, SubEntry2> dictionary = new Dictionary<string, SubEntry2>(StringComparer.OrdinalIgnoreCase);
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		foreach (RegistryHive hive in registryHiveArray)
		{
			foreach (string item in _boosterXService6.ResolveString(hive, "Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\AppModel\\Repository\\Packages", RegistryView.Default))
			{
				string text = "Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\AppModel\\Repository\\Packages\\" + item;
				string text2 = FormatText27(_boosterXService6.Compute(hive, text, "PackageRootFolder", RegistryView.Default));
				ApplyDictionary15(dictionary, item, text2);
			}
		}
		registryHiveArray = _registryHiveArray2;
		foreach (RegistryHive hive2 in registryHiveArray)
		{
			foreach (string item2 in _boosterXService6.ResolveString(hive2, "Software\\Classes\\PackagedCom\\Package", RegistryView.Default))
			{
				if (!dictionary.ContainsKey(item2))
				{
					string text3 = FormatTextString(item2);
					if (string.IsNullOrWhiteSpace(text3))
					{
						string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
						text3 = (string.IsNullOrWhiteSpace(folderPath) ? string.Empty : Path.Combine(folderPath, "WindowsApps", item2));
					}
					ApplyDictionary15(dictionary, item2, text3);
				}
			}
		}
		return dictionary.Values;
	}

	private string FormatTextString(string value)
	{
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		int num = 0;
		string text2;
		while (true)
		{
			if (num < registryHiveArray.Length)
			{
				RegistryHive hive = registryHiveArray[num];
				string text = "Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\AppModel\\Repository\\Packages\\" + value;
				text2 = FormatText27(_boosterXService6.Compute(hive, text, "PackageRootFolder", RegistryView.Default));
				if (!string.IsNullOrWhiteSpace(text2))
				{
					break;
				}
				num++;
				continue;
			}
			return _factory4(value);
		}
		return text2;
	}

	private static void ApplyDictionary15(IDictionary<string, SubEntry2> map, string text, string text2)
	{
		if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
		{
			string textString = Path.Combine(text2, "AppxManifest.xml");
			SubEntry2 subEntry = new SubEntry2();
			subEntry.SetText(text);
			subEntry.SetTextString(textString);
			map[text] = subEntry;
		}
	}

	private void AddEntry3(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, string text2, string text3, XDocument xDocument)
	{
		SubEntry subEntry2 = new SubEntry();
		subEntry2.DisplayNameModel5 = displayNameModel5;
		subEntry2.Text2 = text3;
		subEntry2.Text = FormatTextXDocument(xDocument, text2);
		foreach (XElement item in xDocument.Descendants().Where((XElement xElement95) => xElement95.Name.LocalName == "Extension" && string.Equals(FormatTextXElement(xElement95, "Category"), "windows.fileExplorerContextMenus", StringComparison.OrdinalIgnoreCase)))
		{
			foreach (XElement item2 in item.Descendants().Where((XElement xElement96) => xElement96.Name.LocalName == "ItemType"))
			{
				string text9 = FormatTextXElement(item2, "Type");
				if (!Matches2(text9, subEntry2.DisplayNameModel5))
				{
					continue;
				}
				foreach (XElement item3 in item2.Elements().Where((XElement xElement97) => xElement97.Name.LocalName == "Verb"))
				{
					SubEntry subEntry = subEntry2;
					string text5 = FormatText26(FormatTextXElement(item3, "Clsid"));
					if (!string.IsNullOrWhiteSpace(text5))
					{
						string text6 = FormatTextXElement(item3, "Id");
						string text7 = SystemManagerHelper8.FormatText5(text5);
						if (string.IsNullOrWhiteSpace(text7))
						{
							text7 = (MatchesString(subEntry.Text, text2) ? subEntry.Text : BuildText(text6));
						}
						if (string.IsNullOrWhiteSpace(text7))
						{
							text7 = subEntry.Text;
						}
						string text8 = SystemManagerHelper8.FormatText6(text5);
						if (string.IsNullOrWhiteSpace(text8))
						{
							text8 = FormatText2(subEntry.Text2, xDocument);
						}
						string text4 = subEntry.DisplayNameModel5.Id + "|windows11|" + text2 + "|" + text6 + "|" + text5;
						KindModel11 kindModel = ComputeDictionary(map, text4, delegate
						{
							KindModel11 kindModel2 = new KindModel11();
							kindModel2.SetText(text4);
							kindModel2.SetText2(subEntry.DisplayNameModel5.Id);
							kindModel2.SetText3("windows11:" + text5 + ":" + text6);
							kindModel2.Kind = ShellVerbMode.Windows11ExplorerCommand;
							kindModel2.Title = text7;
							kindModel2.SetText4(text8);
							kindModel2.SetText5(text8);
							kindModel2.SetText9(text5);
							kindModel2.SetText10(subEntry.Text);
							kindModel2.SetText12(subEntry.Text);
							kindModel2.SetText13(subEntry.Text2);
							kindModel2.CanToggle = true;
							kindModel2.SetNumber(CalculateValue(subEntry.DisplayNameModel5));
							return kindModel2;
						});
						if (kindModel.GetList().Count == 0)
						{
							IsDisabledModel isDisabledModel = new IsDisabledModel();
							isDisabledModel.SetRegistryHive(RegistryHive.CurrentUser);
							isDisabledModel.SetText("Software\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked");
							isDisabledModel.SetTextString(text5);
							isDisabledModel.SetText2(text9);
							isDisabledModel.IsDisabled = _boosterXService6.ResolveRegistryValueKind(RegistryHive.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked", text5, RegistryView.Default).HasValue;
							IsDisabledModel isDisabledModel2 = isDisabledModel;
							kindModel.GetList().Add(isDisabledModel2);
							kindModel.SetIsDisabledModel(isDisabledModel2);
							kindModel.SetFlag6(enabled: true);
							kindModel.SetFlag7(!isDisabledModel2.IsDisabled);
						}
					}
				}
			}
		}
	}

	private static void CleanupResources2(IEnumerable<KindModel11> items)
	{
		List<KindModel11> source = items.ToList();
		foreach (KindModel11 kindModel1199 in source.Where((KindModel11 kindModel1198) => kindModel1198.Kind == ShellVerbMode.Windows11ExplorerCommand && kindModel1198.GetIsDisabledModel() != null && !string.IsNullOrWhiteSpace(kindModel1198.GetText10())).ToList())
		{
			foreach (KindModel11 item in source.Where((KindModel11 kindModel1126) => kindModel1126 != kindModel1199 && !string.IsNullOrWhiteSpace(kindModel1126.GetText10()) && string.Equals(kindModel1126.GetText10(), kindModel1199.GetText10(), StringComparison.OrdinalIgnoreCase)))
			{
				item.SetIsDisabledModel(kindModel1199.GetIsDisabledModel());
				item.SetFlag6(enabled: true);
				item.SetFlag7(kindModel1199.GetFlag8());
			}
		}
	}

	private bool Matches(string value)
	{
		if (_boosterXService6.ResolveRegistryValueKind(RegistryHive.CurrentUser, value, string.Empty, RegistryView.Default).GetValueOrDefault() == RegistryValueKind.String)
		{
			return string.Equals(FormatText27(_boosterXService6.Compute(RegistryHive.CurrentUser, value, string.Empty, RegistryView.Default)), string.Empty, StringComparison.Ordinal);
		}
		return false;
	}

	private static string FormatTextXDocument(XDocument xDocument, string text)
	{
		string text2 = xDocument.Descendants().FirstOrDefault((XElement xElement99) => xElement99.Name.LocalName == "Properties")?.Elements().FirstOrDefault((XElement xElement100) => xElement100.Name.LocalName == "DisplayName")?.Value?.Trim();
		if (!string.IsNullOrWhiteSpace(text2) && !text2.StartsWith("ms-resource:", StringComparison.OrdinalIgnoreCase))
		{
			return text2;
		}
		XElement xElement102 = xDocument.Descendants().FirstOrDefault((XElement xElement101) => xElement101.Name.LocalName == "Identity");
		string text3 = ((xElement102 == null) ? string.Empty : FormatTextXElement(xElement102, "Name"));
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		return text;
	}

	private static bool MatchesString(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.Equals(value, text, StringComparison.OrdinalIgnoreCase) && value.IndexOf('.') < 0)
		{
			return value.IndexOf('_') < 0;
		}
		return false;
	}

	private static string FormatText2(string value, XDocument xDocument)
	{
		XElement xElement105 = xDocument.Descendants().FirstOrDefault((XElement xElement102) => xElement102.Name.LocalName == "VisualElements");
		string text = ((xElement105 == null) ? string.Empty : FormatTextXElement(xElement105, "Square44x44Logo"));
		string text2;
		if (string.IsNullOrWhiteSpace(text))
		{
			XElement xElement106 = xDocument.Descendants().FirstOrDefault((XElement xElement103) => xElement103.Name.LocalName == "Properties");
			if (xElement106 != null)
			{
				XElement xElement107 = xElement106.Elements().FirstOrDefault((XElement xElement104) => xElement104.Name.LocalName == "Logo");
				if (xElement107 != null)
				{
					string value107 = xElement107.Value;
					if (value107 != null)
					{
						text2 = value107.Trim();
						if (text2 != null)
						{
							goto IL_00c5;
						}
					}
				}
			}
			text2 = string.Empty;
			goto IL_00c5;
		}
		goto IL_00c6;
		IL_00c6:
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		string directoryName = Path.GetDirectoryName(value);
		if (string.IsNullOrWhiteSpace(directoryName))
		{
			return string.Empty;
		}
		string path = text.Replace('/', Path.DirectorySeparatorChar);
		string text3 = Path.Combine(directoryName, path);
		if (File.Exists(text3))
		{
			return text3;
		}
		string directoryName2 = Path.GetDirectoryName(text3);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text3);
		string extension = Path.GetExtension(text3);
		if (!string.IsNullOrWhiteSpace(directoryName2) && !string.IsNullOrWhiteSpace(fileNameWithoutExtension) && Directory.Exists(directoryName2))
		{
			return Directory.EnumerateFiles(directoryName2, fileNameWithoutExtension + "*" + extension, SearchOption.TopDirectoryOnly).OrderBy((string value105) => value105.IndexOf("targetsize-32", StringComparison.OrdinalIgnoreCase) < 0).ThenBy((string value106) => value106, StringComparer.OrdinalIgnoreCase)
				.FirstOrDefault() ?? string.Empty;
		}
		return string.Empty;
		IL_00c5:
		text = text2;
		goto IL_00c6;
	}

	private static bool Matches2(string value, DisplayNameModel5 displayNameModel5)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return displayNameModel5.Kind switch
		{
			DesktopBackgroundMode.DesktopBackground => value.Equals("Directory\\Background", StringComparison.OrdinalIgnoreCase) || value.Equals("DesktopBackground", StringComparison.OrdinalIgnoreCase), 
			DesktopBackgroundMode.Directory => value.Equals("Directory", StringComparison.OrdinalIgnoreCase), 
			DesktopBackgroundMode.DirectoryBackground => value.Equals("Directory\\Background", StringComparison.OrdinalIgnoreCase), 
			DesktopBackgroundMode.Drive => value.Equals("Drive", StringComparison.OrdinalIgnoreCase), 
			DesktopBackgroundMode.AllFiles => value.Equals("*", StringComparison.OrdinalIgnoreCase), 
			DesktopBackgroundMode.Extension => value.Equals("*", StringComparison.OrdinalIgnoreCase) || value.Equals(displayNameModel5.GetText2(), StringComparison.OrdinalIgnoreCase) || value.Equals(displayNameModel5.GetText(), StringComparison.OrdinalIgnoreCase) || value.Equals(displayNameModel5.GetText3(), StringComparison.OrdinalIgnoreCase), 
			DesktopBackgroundMode.ProgId => value.Equals("*", StringComparison.OrdinalIgnoreCase) || value.Equals(displayNameModel5.GetText2(), StringComparison.OrdinalIgnoreCase) || value.Equals(displayNameModel5.GetText(), StringComparison.OrdinalIgnoreCase), 
			_ => false, 
		};
	}

	private static int CalculateValue(DisplayNameModel5 displayNameModel5)
	{
		return displayNameModel5.Kind switch
		{
			DesktopBackgroundMode.DesktopBackground => 400, 
			DesktopBackgroundMode.Directory => 300, 
			DesktopBackgroundMode.DirectoryBackground => 400, 
			DesktopBackgroundMode.Drive => 180, 
			DesktopBackgroundMode.AllFiles => 300, 
			DesktopBackgroundMode.Extension => 300, 
			DesktopBackgroundMode.ProgId => 300, 
			_ => 300, 
		};
	}

	private static string FormatTextXElement(XElement xElement, string text)
	{
		XAttribute xAttribute166 = xElement.Attributes().FirstOrDefault((XAttribute xAttribute165) => xAttribute165.Name.LocalName == text);
		string text2;
		if (xAttribute166 != null)
		{
			string value = xAttribute166.Value;
			if (value != null)
			{
				text2 = value.Trim();
				if (text2 != null)
				{
					goto IL_0045;
				}
			}
		}
		text2 = string.Empty;
		goto IL_0045;
		IL_0045:
		return text2;
	}

	private static string BuildText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length + 8);
		for (int i = 0; i < value.Length; i++)
		{
			char c = value[i];
			if (i > 0 && char.IsUpper(c) && !char.IsUpper(value[i - 1]))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString().Trim();
	}

	private void ApplyDictionary16(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, string text2, bool flag3)
	{
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		foreach (RegistryHive hive in registryHiveArray)
		{
			string text3 = FormatText24(new string[2] { text2, "shell" });
			AddEntry4(map, displayNameModel5, text2, hive, text3, string.Empty, string.Empty, flag3);
		}
	}

	private void AddEntry4(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, string text2, RegistryHive hive, string text4, string text5, string text6, bool flag7)
	{
		SubEntry3 subEntry4 = new SubEntry3();
		subEntry4.Text = text5;
		subEntry4.DisplayNameModel5 = displayNameModel5;
		subEntry4.Text2 = text6;
		subEntry4.Text3 = text2;
		subEntry4.IsEnabled = flag7;
		using IEnumerator<string> enumerator = _boosterXService6.ResolveString(hive, text4, RegistryView.Default).GetEnumerator();
		while (enumerator.MoveNext())
		{
			SubEntry3 subEntry3 = subEntry4;
			string text7 = enumerator.Current;
			string text14 = text4 + "\\" + text7;
			IReadOnlyDictionary<string, KindModel2> readOnlyDictionary = _boosterXService6.ResolveReadOnlyDictionary(hive, text14, RegistryView.Default);
			if (!ContainsItemDisplayNameModel5(subEntry3.DisplayNameModel5, subEntry3.Text3, text7, readOnlyDictionary))
			{
				continue;
			}
			string text15 = text14 + "\\command";
			IReadOnlyDictionary<string, KindModel2> readOnlyDictionary2 = _boosterXService6.ResolveReadOnlyDictionary(hive, text15, RegistryView.Default);
			if (!subEntry3.IsEnabled || ContainsItem2(readOnlyDictionary, readOnlyDictionary2))
			{
				TryResolve(FormatText27(_boosterXService6.Compute(hive, text15, string.Empty, RegistryView.Default)), out var text12, out var text13);
				string text10 = FormatText12(text7, readOnlyDictionary);
				string text11 = FormatText13(text7, readOnlyDictionary, text12);
				string text9 = (string.IsNullOrWhiteSpace(subEntry3.Text2) ? text7 : (subEntry3.Text2 + "\\" + text7));
				string text8 = subEntry3.DisplayNameModel5.Id + "|verb|" + subEntry3.Text3 + "|" + text9;
				string text16 = text14 + "\\shell";
				bool isEnabled = _boosterXService6.ResolveString(hive, text16, RegistryView.Default).Count > 0;
				KindModel11 kindModel = ComputeDictionary(map, text8, delegate
				{
					KindModel11 kindModel2 = new KindModel11();
					kindModel2.SetText(text8);
					kindModel2.SetTextString(subEntry3.Text);
					kindModel2.SetText2(subEntry3.DisplayNameModel5.Id);
					kindModel2.SetText3(string.IsNullOrWhiteSpace(subEntry3.Text2) ? ("verb:" + text7) : ("verb:" + text9));
					kindModel2.Kind = ShellVerbMode.ShellVerb;
					kindModel2.Title = text10;
					kindModel2.SetText4(FormatText27(ResolveKindModel2(readOnlyDictionary, "Icon")?.Value));
					kindModel2.SetText5(text11);
					kindModel2.SetText7(text12);
					kindModel2.SetText8(text13);
					kindModel2.SetText12(subEntry3.Text3);
					kindModel2.SetFlagBoolean(enabled: true);
					kindModel2.SetFlag2(enabled: true);
					kindModel2.SetFlag3(enabled: true);
					kindModel2.CanToggle = true;
					kindModel2.SetFlag4(enabled: true);
					kindModel2.SetFlag5(enabled: true);
					kindModel2.ShowsSubmenuIndicator = isEnabled;
					kindModel2.SetNumber(subEntry3.IsEnabled ? CalculateValueReadOnlyDictionary(readOnlyDictionary, readOnlyDictionary2) : CalculateValueString(subEntry3.Text3, readOnlyDictionary));
					return kindModel2;
				});
				if (string.IsNullOrWhiteSpace(kindModel.GetText2()))
				{
					kindModel.SetTextString(subEntry3.Text);
				}
				if (string.IsNullOrWhiteSpace(kindModel.Title))
				{
					kindModel.Title = text10;
				}
				if (string.IsNullOrWhiteSpace(kindModel.GetText5()))
				{
					kindModel.SetText4(FormatText27(ResolveKindModel2(readOnlyDictionary, "Icon")?.Value));
				}
				if (string.IsNullOrWhiteSpace(kindModel.GetText6()))
				{
					kindModel.SetText5(text11);
				}
				if (string.IsNullOrWhiteSpace(kindModel.GetText8()))
				{
					kindModel.SetText7(text12);
					kindModel.SetText8(text13);
				}
				kindModel.ShowsSubmenuIndicator |= isEnabled;
				List<IsDisabledModel> list = kindModel.GetList();
				IsDisabledModel isDisabledModel = new IsDisabledModel();
				isDisabledModel.SetRegistryHive(hive);
				isDisabledModel.SetText(text14);
				isDisabledModel.SetTextString(text7);
				isDisabledModel.SetText2(subEntry3.Text3);
				isDisabledModel.IsDisabled = readOnlyDictionary.ContainsKey("LegacyDisable");
				list.Add(isDisabledModel);
				if (isEnabled)
				{
					AddEntry4(map, subEntry3.DisplayNameModel5, subEntry3.Text3, hive, text16, kindModel.GetText(), text9, subEntry3.IsEnabled);
				}
			}
		}
	}

	private void AddEntry5(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, string text2)
	{
		SubEntry6 subEntry7 = new SubEntry6();
		subEntry7.DisplayNameModel5 = displayNameModel5;
		subEntry7.LocalizedFileNamesService = this;
		subEntry7.Text = text2;
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		foreach (RegistryHive registryHive in registryHiveArray)
		{
			string text8 = FormatText24(new string[3] { subEntry7.Text, "shellex", "ContextMenuHandlers" });
			using IEnumerator<string> enumerator = _boosterXService6.ResolveString(registryHive, text8, RegistryView.Default).GetEnumerator();
			while (enumerator.MoveNext())
			{
				SubEntry6 subEntry6 = subEntry7;
				string text3 = enumerator.Current;
				string text9 = text8 + "\\" + text3;
				string value = FormatText27(_boosterXService6.Compute(registryHive, text9, string.Empty, RegistryView.Default));
				if (!Validate10(value) && Validate9(text3))
				{
					value = text3;
				}
				string text10;
				bool isDisabled = TryGetValue(value, out text10);
				string text5 = FormatText26(text10);
				string text6 = FormatText7(text3, text5);
				string text7 = FormatText9(text5);
				if (!MatchesDisplayNameModel5(subEntry6.DisplayNameModel5, text3, text5, text6, text7))
				{
					string text4 = subEntry6.DisplayNameModel5.Id + "|handler|" + subEntry6.Text + "|" + text3;
					List<IsDisabledModel> list = ComputeDictionary(map, text4, delegate
					{
						KindModel11 kindModel = new KindModel11();
						kindModel.SetText(text4);
						kindModel.SetText2(subEntry6.DisplayNameModel5.Id);
						kindModel.SetText3("handler:" + text5);
						kindModel.Kind = ShellVerbMode.ShellExtensionHandler;
						kindModel.Title = text6;
						kindModel.SetText5(subEntry6.LocalizedFileNamesService.FormatText10(text5));
						kindModel.SetText9(text5);
						kindModel.SetText7(text7);
						kindModel.SetText12(subEntry6.Text);
						kindModel.CanToggle = true;
						kindModel.SetFlag4(enabled: true);
						kindModel.SetFlag5(enabled: true);
						kindModel.SetNumber(CalculateValue2(subEntry6.Text, text3, text5));
						return kindModel;
					}).GetList();
					IsDisabledModel isDisabledModel = new IsDisabledModel();
					isDisabledModel.SetRegistryHive(registryHive);
					isDisabledModel.SetText(text9);
					isDisabledModel.SetTextString(text3);
					isDisabledModel.SetText2(subEntry6.Text);
					isDisabledModel.IsDisabled = isDisabled;
					list.Add(isDisabledModel);
				}
			}
		}
	}

	private void AddEntry6(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, CancellationToken cancellationToken, int count3)
	{
		bool isEnabled = displayNameModel5.Kind == DesktopBackgroundMode.New;
		string text2 = displayNameModel5.Id + "|group|new";
		if (!isEnabled)
		{
			ComputeDictionary(map, text2, delegate
			{
				KindModel11 kindModel3 = new KindModel11();
				kindModel3.SetText(text2);
				kindModel3.SetText2(displayNameModel5.Id);
				kindModel3.SetText3("group:new");
				kindModel3.Kind = ShellVerbMode.NewMenuGroup;
				kindModel3.Title = SettingsModel2.GetText39();
				kindModel3.SetText5(SystemManagerHelper5.FormatText("ECC8"));
				kindModel3.SetText6(SystemManagerHelper5.FormatTextString("PlusCircleOutline"));
				kindModel3.SetText12(displayNameModel5.GetText());
				kindModel3.SetNumber(count3);
				kindModel3.ShowsSubmenuIndicator = true;
				return kindModel3;
			});
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		RegistryHive[] registryHiveArray = _registryHiveArray;
		foreach (RegistryHive hive in registryHiveArray)
		{
			foreach (string item in _boosterXService6.ResolveString(hive, "Software\\Classes", RegistryView.Default))
			{
				cancellationToken.ThrowIfCancellationRequested();
				if (item.StartsWith(".", StringComparison.Ordinal))
				{
					string text7 = FormatText27(_boosterXService6.Compute(hive, FormatText24(new string[1] { item }), string.Empty, RegistryView.Default));
					if (IsValidRegistryHive(hive, item, text7))
					{
						hashSet.Add(item);
					}
				}
			}
		}
		foreach (string text in hashSet.OrderBy((string value107) => value107, StringComparer.OrdinalIgnoreCase))
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text4 = FormatText3(text);
			List<ValuesItem> list = ResolveValuesItem(text, text4).ToList();
			if (list.Count == 0)
			{
				continue;
			}
			ValuesItem valuesItem = list.First();
			string text6 = valuesItem.Mode;
			string text5 = FormatText5(text, text4, valuesItem.Values);
			string text3 = displayNameModel5.Id + "|new|" + text;
			KindModel11 kindModel = ComputeDictionary(map, text3, delegate
			{
				KindModel11 kindModel2 = new KindModel11();
				kindModel2.SetText(text3);
				kindModel2.SetTextString(isEnabled ? string.Empty : text2);
				kindModel2.SetText2(displayNameModel5.Id);
				kindModel2.SetText3("new:" + text + "|" + text4);
				kindModel2.Kind = ShellVerbMode.NewMenuEntry;
				kindModel2.Title = text5;
				kindModel2.SetText4(FormatTextReadOnlyDictionary(valuesItem.Values, null, null));
				kindModel2.SetText5(FormatTextReadOnlyDictionary(valuesItem.Values, text, text4));
				kindModel2.SetText10(text4);
				kindModel2.SetText11(text6);
				kindModel2.SetText12(text);
				kindModel2.CanToggle = true;
				kindModel2.SetFlag4(enabled: true);
				kindModel2.SetFlag5(enabled: true);
				kindModel2.SetNumber(600);
				return kindModel2;
			});
			foreach (ValuesItem item2 in list)
			{
				List<IsDisabledModel> list2 = kindModel.GetList();
				IsDisabledModel isDisabledModel = new IsDisabledModel();
				isDisabledModel.SetRegistryHive(item2.GetRegistryHive());
				isDisabledModel.SetText(item2.GetText());
				isDisabledModel.SetTextString("ShellNew");
				isDisabledModel.SetText2(item2.GetText2());
				isDisabledModel.IsDisabled = item2.IsDisabled;
				list2.Add(isDisabledModel);
			}
		}
		AddEntry7(map, displayNameModel5, isEnabled ? string.Empty : text2);
	}

	private void AddEntry7(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5, string text2)
	{
		List<ValuesItem> list = new List<ValuesItem>();
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		foreach (RegistryHive registryHive in registryHiveArray)
		{
			if (_boosterXService6.IsValidRegistryHive(registryHive, "Software\\Classes\\Folder\\ShellNew", RegistryView.Default))
			{
				IReadOnlyDictionary<string, KindModel2> readOnlyDictionary = _boosterXService6.ResolveReadOnlyDictionary(registryHive, "Software\\Classes\\Folder\\ShellNew", RegistryView.Default);
				if (IsValidReadOnlyDictionary(readOnlyDictionary))
				{
					ValuesItem valuesItem2 = new ValuesItem();
					valuesItem2.SetRegistryHive(registryHive);
					valuesItem2.SetText("Software\\Classes\\Folder\\ShellNew");
					valuesItem2.SetTextString("Folder");
					valuesItem2.Values = readOnlyDictionary;
					valuesItem2.Mode = FormatText6(readOnlyDictionary);
					valuesItem2.IsDisabled = ContainsItemReadOnlyDictionary(readOnlyDictionary);
					list.Add(valuesItem2);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		ValuesItem valuesItem = list.First();
		KindModel11 kindModel = ComputeDictionary(map, displayNameModel5.Id + "|new|folder", delegate
		{
			KindModel11 kindModel2 = new KindModel11();
			kindModel2.SetText(displayNameModel5.Id + "|new|folder");
			kindModel2.SetTextString(text2);
			kindModel2.SetText2(displayNameModel5.Id);
			kindModel2.SetText3("new:folder|Folder");
			kindModel2.Kind = ShellVerbMode.NewMenuEntry;
			kindModel2.Title = SystemManagerHelper8.FormatTextString(FormatText27(ResolveKindModel2(valuesItem.Values, "MenuText")?.Value));
			kindModel2.SetText4(FormatTextReadOnlyDictionary(valuesItem.Values, null, null));
			kindModel2.SetText5(FormatTextReadOnlyDictionary(valuesItem.Values, null, null));
			kindModel2.SetText10("Folder");
			kindModel2.SetText11(valuesItem.Mode);
			kindModel2.SetText12("Folder");
			kindModel2.CanToggle = true;
			kindModel2.SetFlag4(enabled: true);
			kindModel2.SetFlag5(enabled: true);
			kindModel2.SetNumber(590);
			return kindModel2;
		});
		if (string.IsNullOrWhiteSpace(kindModel.Title))
		{
			kindModel.Title = SystemManagerHelper8.FormatTextString(FormatText27(_boosterXService6.Compute(RegistryHive.ClassesRoot, "Folder", string.Empty, RegistryView.Default)));
		}
		if (string.IsNullOrWhiteSpace(kindModel.Title))
		{
			kindModel.Title = "Folder";
		}
		foreach (ValuesItem item in list)
		{
			List<IsDisabledModel> list2 = kindModel.GetList();
			IsDisabledModel isDisabledModel = new IsDisabledModel();
			isDisabledModel.SetRegistryHive(item.GetRegistryHive());
			isDisabledModel.SetText(item.GetText());
			isDisabledModel.SetTextString("ShellNew");
			isDisabledModel.SetText2(item.GetText2());
			isDisabledModel.IsDisabled = item.IsDisabled;
			list2.Add(isDisabledModel);
		}
	}

	private void CleanupResourcesDictionary(IDictionary<string, KindModel11> map, DisplayNameModel5 displayNameModel5)
	{
		if (string.IsNullOrWhiteSpace(_name3) || !Directory.Exists(_name3))
		{
			return;
		}
		string text2 = string.Empty;
		if (displayNameModel5.Kind != DesktopBackgroundMode.SendTo)
		{
			text2 = displayNameModel5.Id + "|group|sendto";
			ComputeDictionary(map, text2, delegate
			{
				KindModel11 kindModel2 = new KindModel11();
				kindModel2.SetText(text2);
				kindModel2.SetText2(displayNameModel5.Id);
				kindModel2.SetText3("group:sendto");
				kindModel2.Kind = ShellVerbMode.SendToGroup;
				kindModel2.Title = SettingsModel2.GetText66();
				kindModel2.SetText12(_name3);
				kindModel2.SetNumber(520);
				return kindModel2;
			});
		}
		Dictionary<string, string> cache = GetDictionary();
		foreach (string text in GetString2().OrderBy((string value48) => FormatText21(value48, cache), StringComparer.CurrentCultureIgnoreCase))
		{
			string text4 = Path.GetFileName(text);
			if (!string.IsNullOrWhiteSpace(text4))
			{
				string text3 = displayNameModel5.Id + "|sendto|" + text4;
				ComputeDictionary(map, text3, delegate
				{
					KindModel11 kindModel = new KindModel11();
					kindModel.SetText(text3);
					kindModel.SetTextString(text2);
					kindModel.SetText2(displayNameModel5.Id);
					kindModel.SetText3("sendto:" + text4);
					kindModel.Kind = ShellVerbMode.SendToEntry;
					kindModel.Title = FormatText21(text, cache);
					kindModel.SetText4(text);
					kindModel.SetText5(text);
					kindModel.SetText7(text);
					kindModel.SetText12(_name3);
					kindModel.SetText13(text);
					kindModel.SetText14(SettingsModel2.GetText72());
					kindModel.CanToggle = true;
					kindModel.SetFlag4(enabled: true);
					kindModel.SetNumber((displayNameModel5.Kind == DesktopBackgroundMode.SendTo) ? 300 : 530);
					return kindModel;
				});
			}
		}
	}

	private void AddEntryDisplayNameModel5(DisplayNameModel5 displayNameModel5, IList<KindModel11> items, IReadOnlyDictionary<string, PathItem> map, ContextMenuEditorKind contextMenuEditorKind)
	{
		List<PathItem> list = map.Values.Where((PathItem pathItem63) => (displayNameModel5.Kind != DesktopBackgroundMode.New) ? ((contextMenuEditorKind != (ContextMenuEditorKind)1) ? (pathItem63.GetSnapshotIdModel().ItemKind != ShellVerbMode.Windows11ExplorerCommand) : (pathItem63.GetSnapshotIdModel().ItemKind == ShellVerbMode.Windows11ExplorerCommand)) : (pathItem63.GetSnapshotIdModel().ItemKind == ShellVerbMode.NewMenuEntry)).OrderByDescending((PathItem pathItem108) => pathItem108.GetSnapshotIdModel().CreatedUtc).ToList();
		if (list.Count == 0)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(items.Select((KindModel11 kindModel1164) => FormatTextDisplayNameModel5(displayNameModel5, kindModel1164.GetText(), kindModel1164.GetText4())), StringComparer.OrdinalIgnoreCase);
		KindModel11 kindModel11111 = items.FirstOrDefault((KindModel11 kindModel11109) => kindModel11109.GetText4() == "group:new");
		KindModel11 kindModel11112 = items.FirstOrDefault((KindModel11 kindModel11110) => kindModel11110.GetText4() == "group:sendto");
		foreach (PathItem item in list)
		{
			if (hashSet.Contains(FormatTextDisplayNameModel5(displayNameModel5, item.GetSnapshotIdModel().ItemId, item.GetSnapshotIdModel().CanonicalId)))
			{
				continue;
			}
			if (item.GetSnapshotIdModel().ItemKind == ShellVerbMode.NewMenuEntry && displayNameModel5.Kind != DesktopBackgroundMode.New && kindModel11111 == null)
			{
				KindModel11 kindModel11113 = new KindModel11();
				kindModel11113.SetText(displayNameModel5.Id + "|group|new");
				kindModel11113.SetText2(displayNameModel5.Id);
				kindModel11113.SetText3("group:new");
				kindModel11113.Kind = ShellVerbMode.NewMenuGroup;
				kindModel11113.Title = SettingsModel2.GetText39();
				kindModel11113.SetText12(displayNameModel5.GetText());
				kindModel11113.SetNumber(500);
				kindModel11111 = kindModel11113;
				items.Add(kindModel11111);
			}
			if (item.GetSnapshotIdModel().ItemKind == ShellVerbMode.SendToEntry && displayNameModel5.Kind != DesktopBackgroundMode.SendTo && kindModel11112 == null)
			{
				KindModel11 kindModel11114 = new KindModel11();
				kindModel11114.SetText(displayNameModel5.Id + "|group|sendto");
				kindModel11114.SetText2(displayNameModel5.Id);
				kindModel11114.SetText3("group:sendto");
				kindModel11114.Kind = ShellVerbMode.SendToGroup;
				kindModel11114.Title = SettingsModel2.GetText66();
				kindModel11114.SetText12(_name3);
				kindModel11114.SetNumber(520);
				kindModel11112 = kindModel11114;
				items.Add(kindModel11112);
			}
			KindModel11 kindModel11115 = new KindModel11();
			kindModel11115.SetText(FormatText32(displayNameModel5, item.GetSnapshotIdModel()));
			kindModel11115.SetTextString((item.GetSnapshotIdModel().ItemKind != ShellVerbMode.SendToEntry) ? ((item.GetSnapshotIdModel().ItemKind != ShellVerbMode.NewMenuEntry || displayNameModel5.Kind != DesktopBackgroundMode.New) ? item.GetSnapshotIdModel().ParentItemId : string.Empty) : ((displayNameModel5.Kind == DesktopBackgroundMode.SendTo) ? string.Empty : (displayNameModel5.Id + "|group|sendto")));
			kindModel11115.SetText2(displayNameModel5.Id);
			kindModel11115.SetText3(item.GetSnapshotIdModel().CanonicalId);
			kindModel11115.Kind = item.GetSnapshotIdModel().ItemKind;
			kindModel11115.SetSettingsOption((SettingsOption)2);
			kindModel11115.Title = item.GetSnapshotIdModel().Title + SettingsModel2.GetText70();
			kindModel11115.SetText4(item.GetSnapshotIdModel().IconPath);
			kindModel11115.SetText5(item.GetSnapshotIdModel().IconPath);
			kindModel11115.SetText7(item.GetSnapshotIdModel().CommandPath);
			kindModel11115.SetText8(item.GetSnapshotIdModel().CommandArguments);
			kindModel11115.SetText9(item.GetSnapshotIdModel().Clsid);
			kindModel11115.SetText10(item.GetSnapshotIdModel().ProgId);
			kindModel11115.SetText11(item.GetSnapshotIdModel().ShellNewMode);
			PathModel13 pathModel = ByteHelper.Compute(item.GetSnapshotIdModel().Files);
			string text;
			if (pathModel != null)
			{
				text = pathModel.Path;
				if (text != null)
				{
					goto IL_03f5;
				}
			}
			HiveModel2 hiveModel2112 = ByteHelper.Compute(item.GetSnapshotIdModel().Trees);
			if (hiveModel2112 != null)
			{
				text = hiveModel2112.SubKeyPath;
				if (text != null)
				{
					goto IL_03f5;
				}
			}
			List<HiveModel> values = item.GetSnapshotIdModel().Values;
			if (values != null)
			{
				HiveModel hiveModel2113 = ByteHelper.Compute(values);
				if (hiveModel2113 != null)
				{
					text = hiveModel2113.SubKeyPath;
					if (text != null)
					{
						goto IL_03f5;
					}
				}
			}
			text = string.Empty;
			goto IL_03f5;
			IL_03f5:
			kindModel11115.SetText12(text);
			PathModel13 pathModel2 = ByteHelper.Compute(item.GetSnapshotIdModel().Files);
			string text2;
			if (pathModel2 != null)
			{
				text2 = pathModel2.Path;
				if (text2 != null)
				{
					goto IL_0420;
				}
			}
			text2 = string.Empty;
			goto IL_0420;
			IL_0420:
			kindModel11115.SetText13(text2);
			kindModel11115.SetText14((item.GetSnapshotIdModel().Files.Count > 0) ? SettingsModel2.GetText72() : FormatTextRegistryHive(item.GetSnapshotIdModel().Trees.Select((HiveModel2 hiveModel2111) => hiveModel2111.Hive)));
			kindModel11115.SetNumber((item.GetSnapshotIdModel().ItemKind == ShellVerbMode.NewMenuEntry) ? 650 : ((item.GetSnapshotIdModel().ItemKind == ShellVerbMode.SendToEntry) ? 540 : 450));
			kindModel11115.IsEnabled = false;
			kindModel11115.SetFlag(enabled: true);
			kindModel11115.CanRestore = true;
			kindModel11115.SetText15(item.Path);
			items.Add(kindModel11115);
		}
	}

	private KindModel11 ResolveKindModel112(KindModel11 kindModel11, DisplayNameModel5 displayNameModel5, IReadOnlyDictionary<string, PathItem> map)
	{
		HashSet<string> _set = new HashSet<string>(ResolveString(displayNameModel5), StringComparer.OrdinalIgnoreCase);
		List<IsDisabledModel> list = kindModel11.GetList().OrderByDescending((IsDisabledModel isDisabledMode22) => _set.Contains(isDisabledMode22.GetText3())).ThenBy((IsDisabledModel isDisabledMode112) => Array.IndexOf(_registryHiveArray2, isDisabledMode112.GetRegistryHive()))
			.ThenBy((IsDisabledModel isDisabledMode113) => isDisabledMode113.GetText(), StringComparer.OrdinalIgnoreCase)
			.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			list[i].SetFlag(i == 0);
		}
		kindModel11.SetList(list);
		if (list.Count > 0)
		{
			kindModel11.IsEnabled = !list[0].IsDisabled;
			if (!kindModel11.IsEnabled && !kindModel11.Title.EndsWith(SettingsModel2.GetText70(), StringComparison.Ordinal))
			{
				kindModel11.Title += SettingsModel2.GetText70();
			}
		}
		kindModel11.SetText14((kindModel11.Kind == ShellVerbMode.Windows11SystemCommand) ? SettingsModel2.FormatText3(ShellVerbMode.Windows11SystemCommand) : ((kindModel11.Kind == ShellVerbMode.SendToEntry) ? SettingsModel2.GetText72() : ((list.Count != 0 || (kindModel11.Kind != ShellVerbMode.NewMenuGroup && kindModel11.Kind != ShellVerbMode.SendToGroup)) ? FormatTextRegistryHive(list.Select((IsDisabledModel isDisabledMode114) => isDisabledMode114.GetRegistryHive())) : SettingsModel2.GetText75())));
		kindModel11.SetText15(map.TryGetValue(FormatTextDisplayNameModel5(displayNameModel5, kindModel11.GetText(), kindModel11.GetText4()), out var value) ? value.Path : string.Empty);
		kindModel11.CanRestore = !string.IsNullOrWhiteSpace(kindModel11.GetText16());
		return kindModel11;
	}

	private void CleanupResources3(IEnumerable<KindModel11> items, DisplayNameModel5 displayNameModel5, CancellationToken cancellationToken)
	{
		List<string> items2 = _list.Where((DisplayNameModel5 displayNameMod115) => displayNameMod115.Kind != DesktopBackgroundMode.SendTo).SelectMany(ResolveString).Concat(ResolveString(displayNameModel5))
			.Where((string value116) => !string.IsNullOrWhiteSpace(value116))
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
		foreach (KindModel11 item in items.ToList())
		{
			cancellationToken.ThrowIfCancellationRequested();
			switch (item.Kind)
			{
			case ShellVerbMode.ShellExtensionHandler:
				AddEntry8(item, items2);
				break;
			case ShellVerbMode.ShellVerb:
				AddEntryKindModel11(item, items2);
				break;
			}
		}
	}

	private void AddEntryKindModel11(KindModel11 kindModel11, IEnumerable<string> items)
	{
		string text2 = ByteHelper.Compute(kindModel11.GetList())?.GetText2();
		if (string.IsNullOrWhiteSpace(text2))
		{
			return;
		}
		foreach (string item in items)
		{
			string text3 = FormatText24(new string[2] { item, "shell" });
			RegistryHive[] registryHiveArray = _registryHiveArray2;
			foreach (RegistryHive registryHive in registryHiveArray)
			{
				string text4 = _boosterXService6.ResolveString(registryHive, text3, RegistryView.Default).FirstOrDefault((string value12) => string.Equals(value12, text2, StringComparison.OrdinalIgnoreCase));
				if (string.IsNullOrWhiteSpace(text4))
				{
					continue;
				}
				string text = text3 + "\\" + text4;
				if (!kindModel11.GetList().Any((IsDisabledModel isDisabledMode20) => isDisabledMode20.GetRegistryHive() == registryHive && string.Equals(isDisabledMode20.GetText(), text, StringComparison.OrdinalIgnoreCase)))
				{
					IReadOnlyDictionary<string, KindModel2> readOnlyDictionary = _boosterXService6.ResolveReadOnlyDictionary(registryHive, text, RegistryView.Default);
					TryResolve(FormatText27(_boosterXService6.Compute(registryHive, text + "\\command", string.Empty, RegistryView.Default)), out var text5, out var _);
					if (MatchesKindModel11(kindModel11, text4, readOnlyDictionary, text5))
					{
						List<IsDisabledModel> list = kindModel11.GetList();
						IsDisabledModel isDisabledModel = new IsDisabledModel();
						isDisabledModel.SetRegistryHive(registryHive);
						isDisabledModel.SetText(text);
						isDisabledModel.SetTextString(text4);
						isDisabledModel.SetText2(item);
						isDisabledModel.IsDisabled = readOnlyDictionary.ContainsKey("LegacyDisable");
						list.Add(isDisabledModel);
					}
				}
			}
		}
	}

	private bool MatchesKindModel11(KindModel11 kindModel11, string text, IReadOnlyDictionary<string, KindModel2> map, string text3)
	{
		if (!string.IsNullOrWhiteSpace(kindModel11.GetText8()))
		{
			return string.Equals(Environment.ExpandEnvironmentVariables(kindModel11.GetText8()).Trim().Trim('"'), Environment.ExpandEnvironmentVariables(text3 ?? string.Empty).Trim().Trim('"'), StringComparison.OrdinalIgnoreCase);
		}
		return string.Equals(FormatText12(text, map), kindModel11.Title, StringComparison.CurrentCultureIgnoreCase);
	}

	private void AddEntry8(KindModel11 kindModel11, IEnumerable<string> items)
	{
		if (string.IsNullOrWhiteSpace(kindModel11.GetText10()))
		{
			return;
		}
		foreach (string item in items)
		{
			string text2 = FormatText24(new string[3] { item, "shellex", "ContextMenuHandlers" });
			RegistryHive[] registryHiveArray = _registryHiveArray2;
			for (int i = 0; i < registryHiveArray.Length; i++)
			{
				SubEntry5 subEntry6 = new SubEntry5();
				subEntry6.RegistryHive = registryHiveArray[i];
				foreach (string item2 in _boosterXService6.ResolveString(subEntry6.RegistryHive, text2, RegistryView.Default))
				{
					SubEntry5 subEntry5 = subEntry6;
					string text = text2 + "\\" + item2;
					if (!kindModel11.GetList().Any((IsDisabledModel isDisabledMode66) => isDisabledMode66.GetRegistryHive() == subEntry5.RegistryHive && string.Equals(isDisabledMode66.GetText(), text, StringComparison.OrdinalIgnoreCase)))
					{
						string value = FormatText27(_boosterXService6.Compute(subEntry5.RegistryHive, text, string.Empty, RegistryView.Default));
						if (!Validate10(value) && Validate9(item2))
						{
							value = item2;
						}
						string text3;
						bool isDisabled = TryGetValue(value, out text3);
						if (string.Equals(FormatText26(text3), kindModel11.GetText10(), StringComparison.OrdinalIgnoreCase))
						{
							List<IsDisabledModel> list = kindModel11.GetList();
							IsDisabledModel isDisabledModel = new IsDisabledModel();
							isDisabledModel.SetRegistryHive(subEntry5.RegistryHive);
							isDisabledModel.SetText(text);
							isDisabledModel.SetTextString(item2);
							isDisabledModel.SetText2(item);
							isDisabledModel.IsDisabled = isDisabled;
							list.Add(isDisabledModel);
						}
					}
				}
			}
		}
	}

	private IEnumerable<IsDisabledModel> CreateIsDisabledModel(KindModel11 kindModel11)
	{
		IsDisabledModel isDisabledModel = ResolveIsDisabledModel(kindModel11);
		if (isDisabledModel != null)
		{
			return new BoosterX.Core.SingleItemReadOnlyList<IsDisabledModel>(isDisabledModel);
		}
		return Array.Empty<IsDisabledModel>();
	}

	private IsDisabledModel ResolveIsDisabledModel(KindModel11 kindModel11)
	{
		return kindModel11.GetList().OrderByDescending((IsDisabledModel isDisabledMode117) => isDisabledMode117.GetFlag()).ThenBy((IsDisabledModel isDisabledMode118) => Array.IndexOf(_registryHiveArray2, isDisabledMode118.GetRegistryHive()))
			.FirstOrDefault();
	}

	private IEnumerable<IsDisabledModel> ResolveIsDisabledModelKindModel11(KindModel11 kindModel11)
	{
		return kindModel11.GetList().GroupBy((IsDisabledModel isDisabledMode119) => isDisabledMode119.GetText4(), StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, IsDisabledModel> grouping120) => grouping120.First())
			.ToList();
	}

	private void CleanupResources4(KindModel11 kindModel11, IReadOnlyList<IsDisabledModel> items, bool flag2)
	{
		if (items.Count == 0)
		{
			return;
		}
		FormatTextKindModel11(kindModel11, items, flag2);
		foreach (IsDisabledModel item in items)
		{
			_boosterXService6.ApplyRegistryHive3(item.GetRegistryHive(), item.GetText(), RegistryView.Default);
		}
	}

	private void DeletePath(KindModel11 kindModel11)
	{
		string text = kindModel11.GetText14();
		if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
		{
			if (!Matches12(text, _name3))
			{
				throw new UnauthorizedAccessException("SendTo item is outside the SendTo directory.");
			}
			ReadFileKindModel11(kindModel11);
			File.Delete(text);
			return;
		}
		throw new FileNotFoundException("SendTo item was not found.", text);
	}

	private string FormatTextKindModel11(KindModel11 kindModel11, IReadOnlyList<IsDisabledModel> items, bool flag2)
	{
		SnapshotIdModel snapshotIdModel = new SnapshotIdModel
		{
			TargetId = kindModel11.GetText3(),
			ItemId = kindModel11.GetText(),
			ParentItemId = kindModel11.GetText2(),
			CanonicalId = kindModel11.GetText4(),
			ItemKind = kindModel11.Kind,
			Title = kindModel11.Title,
			IconPath = kindModel11.GetText5(),
			CommandPath = kindModel11.GetText8(),
			CommandArguments = kindModel11.GetText9(),
			Clsid = kindModel11.GetText10(),
			ProgId = kindModel11.GetText11(),
			ShellNewMode = kindModel11.GetText12(),
			CreatedUtc = _factory3(),
			CreatedByDangerousAction = flag2
		};
		foreach (IsDisabledModel item in items)
		{
			if (kindModel11.Kind == ShellVerbMode.Windows11ExplorerCommand)
			{
				RegistryValueKind? registryValueKind = _boosterXService6.ResolveRegistryValueKind(item.GetRegistryHive(), item.GetText(), item.GetText2(), RegistryView.Default);
				snapshotIdModel.Values.Add(new HiveModel
				{
					Hive = item.GetRegistryHive(),
					SubKeyPath = item.GetText(),
					Name = item.GetText2(),
					Exists = registryValueKind.HasValue,
					Kind = registryValueKind.GetValueOrDefault(RegistryValueKind.String),
					Value = (registryValueKind.HasValue ? _boosterXService6.Compute(item.GetRegistryHive(), item.GetText(), item.GetText2(), RegistryView.Default) : string.Empty)
				});
			}
			else
			{
				snapshotIdModel.Trees.Add(new HiveModel2
				{
					Hive = item.GetRegistryHive(),
					SubKeyPath = item.GetText(),
					Tree = _boosterXService6.ResolveValuesModel2(item.GetRegistryHive(), item.GetText(), RegistryView.Default)
				});
			}
		}
		string text = WriteFileSnapshotIdModel(snapshotIdModel);
		EnsureDirectory("Created snapshot " + text);
		return text;
	}

	private string ReadFileKindModel11(KindModel11 kindModel11)
	{
		FileInfo fileInfo = new FileInfo(kindModel11.GetText14());
		SnapshotIdModel snapshotIdModel = new SnapshotIdModel
		{
			TargetId = kindModel11.GetText3(),
			ItemId = kindModel11.GetText(),
			ParentItemId = kindModel11.GetText2(),
			CanonicalId = kindModel11.GetText4(),
			ItemKind = kindModel11.Kind,
			Title = kindModel11.Title,
			IconPath = kindModel11.GetText5(),
			CommandPath = kindModel11.GetText8(),
			CommandArguments = kindModel11.GetText9(),
			CreatedUtc = _factory3(),
			CreatedByDangerousAction = false
		};
		snapshotIdModel.Files.Add(new PathModel13
		{
			Path = fileInfo.FullName,
			FileName = fileInfo.Name,
			Base64Content = Convert.ToBase64String(File.ReadAllBytes(fileInfo.FullName)),
			LastWriteTimeUtc = fileInfo.LastWriteTimeUtc
		});
		string text = WriteFileSnapshotIdModel(snapshotIdModel);
		EnsureDirectory("Created SendTo snapshot " + text);
		return text;
	}

	private void ApplyReadOnlyCollection(IReadOnlyCollection<IsDisabledModel> items)
	{
		if (items.Any((IsDisabledModel isDisabledMode121) => isDisabledMode121.Validate()) && !Validate2())
		{
			throw new UnauthorizedAccessException("Machine-wide changes require administrator rights.");
		}
	}

	private void ApplySnapshotIdModel(SnapshotIdModel snapshotIdModel)
	{
		if (!snapshotIdModel.Trees.Any((HiveModel2 hiveModel2122) => hiveModel2122.Hive == RegistryHive.LocalMachine || hiveModel2122.Hive == RegistryHive.ClassesRoot))
		{
			List<HiveModel> values = snapshotIdModel.Values;
			if (values == null || !values.Any((HiveModel hiveModel123) => hiveModel123.Hive == RegistryHive.LocalMachine || hiveModel123.Hive == RegistryHive.ClassesRoot))
			{
				return;
			}
		}
		if (!Validate2())
		{
			throw new UnauthorizedAccessException("Restoring machine-wide entries requires administrator rights.");
		}
	}

	private void WriteFile(PathModel13 pathModel13)
	{
		if (pathModel13 != null && pathModel13.Base64Content != null)
		{
			string text = (string.IsNullOrWhiteSpace(pathModel13.FileName) ? Path.GetFileName(pathModel13.Path) : pathModel13.FileName);
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidOperationException("Snapshot file name is empty.");
			}
			string text2 = Path.Combine(_name3, text);
			if (!Matches12(text2, _name3))
			{
				throw new UnauthorizedAccessException("Snapshot file target is outside the SendTo directory.");
			}
			Directory.CreateDirectory(_name3);
			File.WriteAllBytes(text2, Convert.FromBase64String(pathModel13.Base64Content));
			if (pathModel13.LastWriteTimeUtc != default(DateTime))
			{
				File.SetLastWriteTimeUtc(text2, pathModel13.LastWriteTimeUtc);
			}
		}
	}

	private void ReadFileSnapshotIdModel(SnapshotIdModel snapshotIdModel)
	{
		foreach (HiveModel2 tree in snapshotIdModel.Trees)
		{
			CleanupResourcesRegistryHive(tree.Hive, tree.SubKeyPath, tree.Tree);
		}
		foreach (HiveModel item in snapshotIdModel.Values ?? new List<HiveModel>())
		{
			object obj = _boosterXService6.Compute(item.Hive, item.SubKeyPath, item.Name, RegistryView.Default);
			if (item.Exists != (obj != null) || (item.Exists && !Matches3(item.Value, obj)))
			{
				throw new InvalidDataException($"Registry value was not restored: {item.Hive}\\{item.SubKeyPath} [{item.Name}].");
			}
		}
		foreach (PathModel13 file in snapshotIdModel.Files)
		{
			string text = (string.IsNullOrWhiteSpace(file.FileName) ? Path.GetFileName(file.Path) : file.FileName);
			string text2 = Path.Combine(_name3, text ?? string.Empty);
			byte[] bytes = Convert.FromBase64String(file.Base64Content ?? string.Empty);
			if (!File.Exists(text2) || !ByteHelper.IsValidByte(File.ReadAllBytes(text2), bytes))
			{
				throw new InvalidDataException("Snapshot file was not restored: " + text2 + ".");
			}
		}
	}

	private void CleanupResourcesRegistryHive(RegistryHive hive, string text, ValuesModel2 valuesModel2)
	{
		if (!_boosterXService6.IsValidRegistryHive(hive, text, RegistryView.Default))
		{
			throw new InvalidDataException($"Registry key was not restored: {hive}\\{text}.");
		}
		IReadOnlyDictionary<string, KindModel2> readOnlyDictionary = _boosterXService6.ResolveReadOnlyDictionary(hive, text, RegistryView.Default);
		if (readOnlyDictionary.Count != valuesModel2.Values.Count)
		{
			throw new InvalidDataException($"Registry values were not fully restored: {hive}\\{text}.");
		}
		foreach (KeyValuePair<string, KindModel2> value2 in valuesModel2.Values)
		{
			if (!readOnlyDictionary.TryGetValue(value2.Key, out var value) || value.Kind != value2.Value.Kind || !Matches3(value2.Value.Value, value.Value))
			{
				throw new InvalidDataException($"Registry value was not restored: {hive}\\{text} [{value2.Key}].");
			}
		}
		if (_boosterXService6.ResolveString(hive, text, RegistryView.Default).Count != valuesModel2.SubKeys.Count)
		{
			throw new InvalidDataException($"Registry subkeys were not fully restored: {hive}\\{text}.");
		}
		foreach (KeyValuePair<string, ValuesModel2> subKey in valuesModel2.SubKeys)
		{
			CleanupResourcesRegistryHive(hive, text + "\\" + subKey.Key, subKey.Value);
		}
	}

	private static bool Matches3(object value, object target)
	{
		if (!(value is byte[] bytes))
		{
			if (value is string[] first && target is string[] second)
			{
				return first.SequenceEqual(second);
			}
		}
		else if (target is byte[] bytes2)
		{
			return ByteHelper.IsValidByte(bytes, bytes2);
		}
		return object.Equals(value, target);
	}

	private void ApplyKindModel113(KindModel11 kindModel11, IsDisabledModel isDisabledModel)
	{
		switch (kindModel11.Kind)
		{
		case ShellVerbMode.ShellVerb:
			_boosterXService6.ApplyRegistryHive(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), "LegacyDisable", string.Empty, RegistryValueKind.String, RegistryView.Default);
			break;
		case ShellVerbMode.ShellExtensionHandler:
		{
			string text = FormatText27(_boosterXService6.Compute(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), string.Empty, RegistryView.Default));
			if (!TryGetValue(text, out var _))
			{
				string obj = "-" + (string.IsNullOrWhiteSpace(text) ? kindModel11.GetText10() : text.Trim());
				_boosterXService6.ApplyRegistryHive(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), string.Empty, obj, RegistryValueKind.String, RegistryView.Default);
			}
			break;
		}
		case ShellVerbMode.Windows11ExplorerCommand:
			_boosterXService6.ApplyRegistryHive(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), isDisabledModel.GetText2(), string.Empty, RegistryValueKind.String, RegistryView.Default);
			break;
		default:
			throw new InvalidOperationException("Safe disable is not supported for this item type.");
		case ShellVerbMode.NewMenuEntry:
			CleanupResourcesIsDisabledModel(isDisabledModel);
			break;
		}
	}

	private void ApplyKindModel114(KindModel11 kindModel11, IsDisabledModel isDisabledModel)
	{
		switch (kindModel11.Kind)
		{
		case ShellVerbMode.ShellVerb:
			_boosterXService6.ApplyRegistryHive2(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), "LegacyDisable", RegistryView.Default);
			break;
		case ShellVerbMode.ShellExtensionHandler:
		{
			if (TryGetValue(FormatText27(_boosterXService6.Compute(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), string.Empty, RegistryView.Default)), out var text))
			{
				_boosterXService6.ApplyRegistryHive(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), string.Empty, text, RegistryValueKind.String, RegistryView.Default);
			}
			break;
		}
		case ShellVerbMode.Windows11ExplorerCommand:
			_boosterXService6.ApplyRegistryHive2(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), isDisabledModel.GetText2(), RegistryView.Default);
			break;
		default:
			throw new InvalidOperationException("Safe enable is not supported for this item type.");
		case ShellVerbMode.NewMenuEntry:
			ApplyKindModel115(kindModel11, isDisabledModel);
			break;
		}
	}

	private void CleanupResourcesIsDisabledModel(IsDisabledModel isDisabledModel)
	{
		foreach (string item in _boosterXService6.ResolveReadOnlyDictionary(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), RegistryView.Default).Keys.Where((string value124) => !string.Equals(value124, "BoosterXDisabled", StringComparison.OrdinalIgnoreCase)).ToList())
		{
			_boosterXService6.ApplyRegistryHive2(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), item, RegistryView.Default);
		}
		_boosterXService6.ApplyRegistryHive(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), "BoosterXDisabled", string.Empty, RegistryValueKind.String, RegistryView.Default);
	}

	private void ApplyKindModel115(KindModel11 kindModel11, IsDisabledModel isDisabledModel)
	{
		string text = ((!string.IsNullOrWhiteSpace(kindModel11.GetText16())) ? kindModel11.GetText16() : FormatText(kindModel11.GetText3(), kindModel11.GetText4()));
		if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
		{
			SnapshotIdModel snapshotIdModel = ReadFileString(text);
			HiveModel2 hiveModel25 = snapshotIdModel.Trees.FirstOrDefault((HiveModel2 hiveModel24) => hiveModel24.Hive == isDisabledModel.GetRegistryHive() && string.Equals(hiveModel24.SubKeyPath, isDisabledModel.GetText(), StringComparison.OrdinalIgnoreCase));
			if (hiveModel25 != null)
			{
				ApplySnapshotIdModel(snapshotIdModel);
				_boosterXService6.ApplyRegistryHive5(hiveModel25.Hive, hiveModel25.SubKeyPath, hiveModel25.Tree, RegistryView.Default);
				return;
			}
		}
		_boosterXService6.ApplyRegistryHive2(isDisabledModel.GetRegistryHive(), isDisabledModel.GetText(), "BoosterXDisabled", RegistryView.Default);
	}

	private string WriteFileSnapshotIdModel(SnapshotIdModel snapshotIdModel)
	{
		Directory.CreateDirectory(_name);
		string path = $"{snapshotIdModel.CreatedUtc:yyyyMMdd_HHmmss}_{FormatText29(snapshotIdModel.TargetId)}_{FormatText29(snapshotIdModel.CanonicalId)}_{snapshotIdModel.SnapshotId}.json";
		string text = Path.Combine(_name, path);
		File.WriteAllText(text, JsonConvert.FormatText13(snapshotIdModel, (JsonSerializerResult3)1), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		RunAction();
		return text;
	}

	private void CopyFile(string value)
	{
		if (string.IsNullOrWhiteSpace(value) || !File.Exists(value))
		{
			return;
		}
		try
		{
			string text = value + ".restored";
			if (File.Exists(text))
			{
				text = value + "." + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff") + ".restored";
			}
			File.Move(value, text);
			RunAction();
		}
		catch (IOException ex)
		{
			EnsureDirectory("Failed to archive restored snapshot " + value + ": " + ex.Message);
		}
		catch (UnauthorizedAccessException ex2)
		{
			EnsureDirectory("Failed to archive restored snapshot " + value + ": " + ex2.Message);
		}
	}

	private SnapshotIdModel ReadFileString(string value)
	{
		SnapshotIdModel obj = JsonConvert.DeserializeObject<SnapshotIdModel>(File.ReadAllText(value, Encoding.UTF8)) ?? throw new InvalidDataException("Snapshot is empty or invalid.");
		SnapshotIdModel snapshotIdModel = obj;
		if (snapshotIdModel.Trees == null)
		{
			snapshotIdModel.Trees = new List<HiveModel2>();
		}
		snapshotIdModel = obj;
		if (snapshotIdModel.Files == null)
		{
			snapshotIdModel.Files = new List<PathModel13>();
		}
		CleanupResourcesSnapshotIdModel(obj);
		return obj;
	}

	private static void CleanupResourcesSnapshotIdModel(SnapshotIdModel snapshotIdModel)
	{
		foreach (HiveModel2 tree in snapshotIdModel.Trees)
		{
			CleanupResourcesValuesModel2(tree.Tree);
		}
		foreach (HiveModel item in snapshotIdModel.Values ?? new List<HiveModel>())
		{
			item.Value = Compute(item.Value, item.Kind);
		}
	}

	private static void CleanupResourcesValuesModel2(ValuesModel2 valuesModel2)
	{
		if (valuesModel2 == null)
		{
			return;
		}
		ValuesModel2 valuesModel3 = valuesModel2;
		if (valuesModel3.Values == null)
		{
			valuesModel3.Values = new Dictionary<string, KindModel2>(StringComparer.OrdinalIgnoreCase);
		}
		valuesModel3 = valuesModel2;
		if (valuesModel3.SubKeys == null)
		{
			valuesModel3.SubKeys = new Dictionary<string, ValuesModel2>(StringComparer.OrdinalIgnoreCase);
		}
		foreach (KindModel2 value in valuesModel2.Values.Values)
		{
			value.Value = Compute(value.Value, value.Kind);
		}
		foreach (ValuesModel2 value2 in valuesModel2.SubKeys.Values)
		{
			CleanupResourcesValuesModel2(value2);
		}
	}

	private static object Compute(object value, RegistryValueKind registryValueKind)
	{
		if (value == null)
		{
			return null;
		}
		switch (registryValueKind)
		{
		case RegistryValueKind.String:
		case RegistryValueKind.ExpandString:
			return Convert.ToString(value, CultureInfo.InvariantCulture);
		case RegistryValueKind.None:
		case RegistryValueKind.Binary:
			if (value is string s)
			{
				return Convert.FromBase64String(s);
			}
			if (value is JArray jArray2)
			{
				return jArray2.Compute3<byte[]>();
			}
			goto default;
		case RegistryValueKind.DWord:
			return Convert.ToInt32(value, CultureInfo.InvariantCulture);
		case RegistryValueKind.MultiString:
			if (value is JArray jArray)
			{
				return jArray.Compute3<string[]>();
			}
			goto default;
		default:
			return value;
		case RegistryValueKind.QWord:
			return Convert.ToInt64(value, CultureInfo.InvariantCulture);
		}
	}

	private SnapshotIdModel ResolveSnapshotIdModel(string value)
	{
		try
		{
			return ReadFileString(value);
		}
		catch
		{
			return null;
		}
	}

	private IEnumerable<string> GetString()
	{
		if (!Directory.Exists(_name))
		{
			return Array.Empty<string>();
		}
		return Directory.GetFiles(_name, "*.json", SearchOption.TopDirectoryOnly);
	}

	private IReadOnlyList<PathItem> GetPathItem()
	{
		lock (_syncRoot2)
		{
			if (_list2 != null)
			{
				return _list2;
			}
			_list2 = GetString().Select(CreatePathItem).Where((PathItem pathItem125) => pathItem125.GetSnapshotIdModel() != null).OrderByDescending((PathItem pathItem126) => pathItem126.GetSnapshotIdModel().CreatedUtc)
				.ToList();
			return _list2;
		}
	}

	private IReadOnlyDictionary<string, PathItem> ResolveReadOnlyDictionary(string value)
	{
		return GetPathItem().Where((PathItem pathItem35) => string.Equals(pathItem35.GetSnapshotIdModel().TargetId, value, StringComparison.OrdinalIgnoreCase)).GroupBy((PathItem pathItem127) => pathItem127.GetSnapshotIdModel().CanonicalId, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, PathItem> grouping128) => grouping128.Key, (IGrouping<string, PathItem> grouping129) => grouping129.First(), StringComparer.OrdinalIgnoreCase);
	}

	private IReadOnlyDictionary<string, PathItem> ResolveReadOnlyDictionaryDisplayNameModel5(DisplayNameModel5 displayNameModel5)
	{
		return GetPathItem().Where((PathItem pathItem167) => MatchesSnapshotIdModel(pathItem167.GetSnapshotIdModel(), displayNameModel5)).GroupBy((PathItem pathItem168) => FormatTextDisplayNameModel5(displayNameModel5, pathItem168.GetSnapshotIdModel().ItemId, pathItem168.GetSnapshotIdModel().CanonicalId), StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, PathItem> grouping130) => grouping130.Key, (IGrouping<string, PathItem> grouping131) => grouping131.First(), StringComparer.OrdinalIgnoreCase);
	}

	private static bool MatchesSnapshotIdModel(SnapshotIdModel snapshotIdModel, DisplayNameModel5 displayNameModel5)
	{
		if (displayNameModel5.Kind == DesktopBackgroundMode.New)
		{
			return snapshotIdModel.ItemKind == ShellVerbMode.NewMenuEntry;
		}
		if (displayNameModel5.Kind == DesktopBackgroundMode.SendTo)
		{
			return snapshotIdModel.ItemKind == ShellVerbMode.SendToEntry;
		}
		return string.Equals(snapshotIdModel.TargetId, displayNameModel5.Id, StringComparison.OrdinalIgnoreCase);
	}

	private void RunAction()
	{
		lock (_syncRoot2)
		{
			_list2 = null;
		}
	}

	private IEnumerable<string> ResolveString(DisplayNameModel5 displayNameModel5)
	{
		List<string> list = new List<string>();
		switch (displayNameModel5.Kind)
		{
		default:
			list.Add(displayNameModel5.GetText());
			break;
		case DesktopBackgroundMode.ProgId:
			list.Add("*");
			list.Add("AllFilesystemObjects");
			list.Add(displayNameModel5.GetText());
			break;
		case DesktopBackgroundMode.Extension:
			list.Add("*");
			list.Add("AllFilesystemObjects");
			list.Add(displayNameModel5.GetText());
			list.Add("SystemFileAssociations\\" + displayNameModel5.GetText());
			if (!string.IsNullOrWhiteSpace(displayNameModel5.GetText3()))
			{
				list.Add(displayNameModel5.GetText3());
			}
			break;
		case DesktopBackgroundMode.DesktopBackground:
			list.Add("Directory\\Background");
			list.Add(displayNameModel5.GetText());
			break;
		}
		return list.Where((string value132) => !string.IsNullOrWhiteSpace(value132)).Distinct(StringComparer.OrdinalIgnoreCase);
	}

	private DisplayNameModel5 ResolveDisplayNameModel52(string value)
	{
		string text = FormatText3(value);
		DisplayNameModel5 displayNameModel = new DisplayNameModel5();
		displayNameModel.Id = "ext:" + value;
		displayNameModel.DisplayName = FormatText4(value, text) + " (" + value + ")";
		displayNameModel.Kind = DesktopBackgroundMode.Extension;
		displayNameModel.SetText(value);
		displayNameModel.SetTextString(value);
		displayNameModel.SetText2(text);
		displayNameModel.SetFlag(enabled: true);
		displayNameModel.SetDisplayNameKind2((DisplayNameKind2)1);
		return displayNameModel;
	}

	private DisplayNameModel5 ResolveDisplayNameModel53(string value)
	{
		DisplayNameModel5 displayNameModel = new DisplayNameModel5();
		displayNameModel.Id = "progid:" + value;
		displayNameModel.DisplayName = "ProgID: " + value;
		displayNameModel.Kind = DesktopBackgroundMode.ProgId;
		displayNameModel.SetText(value);
		displayNameModel.SetTextString(value);
		displayNameModel.SetText2(value);
		displayNameModel.SetFlag(enabled: true);
		displayNameModel.SetDisplayNameKind2((DisplayNameKind2)2);
		return displayNameModel;
	}

	private string FormatText3(string value)
	{
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		int num = 0;
		string text;
		while (true)
		{
			if (num < registryHiveArray.Length)
			{
				RegistryHive hive = registryHiveArray[num];
				text = FormatText27(_boosterXService6.Compute(hive, FormatText24(new string[1] { value }), string.Empty, RegistryView.Default));
				if (!string.IsNullOrWhiteSpace(text))
				{
					break;
				}
				num++;
				continue;
			}
			return string.Empty;
		}
		return text;
	}

	private string FormatText4(string value, string text)
	{
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		int num = 0;
		string text2;
		while (true)
		{
			if (num < registryHiveArray.Length)
			{
				RegistryHive hive = registryHiveArray[num];
				text2 = SystemManagerHelper8.FormatTextString(FormatText27(_boosterXService6.Compute(hive, FormatText24(new string[1] { value }), "FriendlyTypeName", RegistryView.Default)));
				if (!string.IsNullOrWhiteSpace(text2))
				{
					break;
				}
				num++;
				continue;
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				registryHiveArray = _registryHiveArray2;
				foreach (RegistryHive hive2 in registryHiveArray)
				{
					string text3 = SystemManagerHelper8.FormatTextString(FormatText27(_boosterXService6.Compute(hive2, FormatText24(new string[1] { text }), "FriendlyTypeName", RegistryView.Default)));
					if (string.IsNullOrWhiteSpace(text3))
					{
						string text4 = SystemManagerHelper8.FormatTextString(FormatText27(_boosterXService6.Compute(hive2, FormatText24(new string[1] { text }), string.Empty, RegistryView.Default)));
						if (!string.IsNullOrWhiteSpace(text4))
						{
							return text4;
						}
						continue;
					}
					return text3;
				}
			}
			string text5 = SystemManagerHelper8.FormatText4(value);
			if (!string.IsNullOrWhiteSpace(text5) && !string.Equals(text5, value, StringComparison.OrdinalIgnoreCase))
			{
				return text5;
			}
			return SettingsModel2.BuildText(value);
		}
		return text2;
	}

	private IEnumerable<ValuesItem> ResolveValuesItem(string value, string text)
	{
		List<SubEntry4> list = ResolveSubEntry4(value, text).ToList();
		List<ValuesItem> list2 = new List<ValuesItem>();
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		foreach (RegistryHive registryHive in registryHiveArray)
		{
			for (int j = 0; j < list.Count; j++)
			{
				SubEntry4 subEntry = list[j];
				if (_boosterXService6.IsValidRegistryHive(registryHive, subEntry.GetText(), RegistryView.Default))
				{
					IReadOnlyDictionary<string, KindModel2> readOnlyDictionary = _boosterXService6.ResolveReadOnlyDictionary(registryHive, subEntry.GetText(), RegistryView.Default);
					if (IsValidReadOnlyDictionary(readOnlyDictionary))
					{
						ValuesItem valuesItem137 = new ValuesItem();
						valuesItem137.SetRegistryHive(registryHive);
						valuesItem137.SetText(subEntry.GetText());
						valuesItem137.SetTextString(subEntry.GetText2());
						valuesItem137.Values = readOnlyDictionary;
						valuesItem137.Mode = FormatText6(readOnlyDictionary);
						valuesItem137.IsDisabled = ContainsItemReadOnlyDictionary(readOnlyDictionary);
						valuesItem137.SetNumber(j);
						list2.Add(valuesItem137);
					}
				}
			}
		}
		return list2.OrderByDescending((ValuesItem valuesItem133) => valuesItem133.Validate()).ThenBy((ValuesItem valuesItem134) => Array.IndexOf(_registryHiveArray2, valuesItem134.GetRegistryHive())).ThenBy((ValuesItem valuesItem135) => valuesItem135.GetNumber())
			.ThenBy((ValuesItem valuesItem136) => valuesItem136.GetText(), StringComparer.OrdinalIgnoreCase);
	}

	private bool IsValidRegistryHive(RegistryHive hive, string text, string text2)
	{
		foreach (SubEntry4 item in ResolveSubEntry4(text, text2))
		{
			if (_boosterXService6.IsValidRegistryHive(hive, item.GetText(), RegistryView.Default) && IsValidReadOnlyDictionary(_boosterXService6.ResolveReadOnlyDictionary(hive, item.GetText(), RegistryView.Default)))
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerable<SubEntry4> ResolveSubEntry4(string value, string text)
	{
		List<SubEntry4> list = new List<SubEntry4>();
		AddEntry9(list, FormatText24(new string[2] { value, "ShellNew" }), value);
		foreach (string item in ResolveString2(value, text))
		{
			AddEntry9(list, FormatText24(new string[3] { value, item, "ShellNew" }), value + "\\" + item);
			AddEntry9(list, FormatText24(new string[2] { item, "ShellNew" }), item);
		}
		return list.GroupBy((SubEntry4 subEntry4137) => subEntry4137.GetText(), StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, SubEntry4> grouping138) => grouping138.First());
	}

	private IEnumerable<string> ResolveString2(string value, string text)
	{
		List<string> list = new List<string>();
		AddEntryCollection(list, text);
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		foreach (RegistryHive hive in registryHiveArray)
		{
			AddEntryCollection(list, FormatText27(_boosterXService6.Compute(hive, FormatText24(new string[1] { value }), string.Empty, RegistryView.Default)));
		}
		return list;
	}

	private static void AddEntryCollection(ICollection<string> items, string text)
	{
		if (!string.IsNullOrWhiteSpace(text) && !items.Any((string value61) => string.Equals(value61, text, StringComparison.OrdinalIgnoreCase)))
		{
			items.Add(text);
		}
	}

	private static void AddEntry9(ICollection<SubEntry4> items, string text, string text2)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			SubEntry4 subEntry = new SubEntry4();
			subEntry.SetText(text);
			subEntry.SetTextString(text2);
			items.Add(subEntry);
		}
	}

	private string FormatText5(string value, string text, IReadOnlyDictionary<string, KindModel2> map)
	{
		string text2 = SystemManagerHelper8.FormatTextString(FormatText27(ResolveKindModel2(map, "MenuText")?.Value));
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		text2 = SystemManagerHelper8.FormatTextString(FormatText27(ResolveKindModel2(map, "ItemName")?.Value));
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		return FormatText4(value, text);
	}

	private string FormatTextReadOnlyDictionary(IReadOnlyDictionary<string, KindModel2> map, string text, string text2)
	{
		string text3 = FormatText27(ResolveKindModel2(map, "IconPath")?.Value);
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		if (string.IsNullOrWhiteSpace(text) && string.IsNullOrWhiteSpace(text2))
		{
			return string.Empty;
		}
		return FormatText20(text, text2);
	}

	private static string FormatText6(IReadOnlyDictionary<string, KindModel2> map)
	{
		if (map != null && map.Count != 0)
		{
			if (map.ContainsKey("NullFile"))
			{
				return "NullFile";
			}
			if (map.ContainsKey("FileName"))
			{
				return "FileName";
			}
			if (map.ContainsKey("Command"))
			{
				return "Command";
			}
			if (map.ContainsKey("Data"))
			{
				return "Data";
			}
			if (map.ContainsKey("Handler"))
			{
				return "Handler";
			}
			if (map.ContainsKey("Directory"))
			{
				return "Directory";
			}
			return "ShellNew";
		}
		return string.Empty;
	}

	private static bool ContainsItem(IReadOnlyDictionary<string, KindModel2> map)
	{
		if (map != null)
		{
			if (!map.ContainsKey("NullFile") && !map.ContainsKey("FileName") && !map.ContainsKey("Command") && !map.ContainsKey("Data") && !map.ContainsKey("Handler"))
			{
				return map.ContainsKey("Directory");
			}
			return true;
		}
		return false;
	}

	private static bool IsValidReadOnlyDictionary(IReadOnlyDictionary<string, KindModel2> map)
	{
		if (!ContainsItem(map))
		{
			return ContainsItemReadOnlyDictionary(map);
		}
		return true;
	}

	private static bool ContainsItemReadOnlyDictionary(IReadOnlyDictionary<string, KindModel2> map)
	{
		return map?.ContainsKey("BoosterXDisabled") ?? false;
	}

	private string FormatText7(string value, string text)
	{
		string text2 = SystemManagerHelper8.FormatText5(text);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			RegistryHive[] registryHiveArray = _registryHiveArray2;
			foreach (RegistryHive hive in registryHiveArray)
			{
				string text3 = SystemManagerHelper8.FormatTextString(FormatText27(_boosterXService6.Compute(hive, FormatText24(new string[2] { "CLSID", text }), "LocalizedString", RegistryView.Default)));
				if (string.IsNullOrWhiteSpace(text3))
				{
					text3 = SystemManagerHelper8.FormatTextString(FormatText27(_boosterXService6.Compute(hive, FormatText24(new string[2] { "CLSID", text }), string.Empty, RegistryView.Default)));
					if (!string.IsNullOrWhiteSpace(text3))
					{
						return FormatText8(value, text3);
					}
					continue;
				}
				return FormatText8(value, text3);
			}
		}
		return value;
	}

	private static bool ContainsItemDisplayNameModel5(DisplayNameModel5 displayNameModel5, string text, string text2, IReadOnlyDictionary<string, KindModel2> map)
	{
		if (!map.ContainsKey("ProgrammaticAccessOnly") && !map.ContainsKey("Extended"))
		{
			if (map.ContainsKey("SuppressionPolicy"))
			{
				return false;
			}
			if (map.ContainsKey("SuppressionPolicyEx"))
			{
				return false;
			}
			if (Matches4(displayNameModel5, text, text2, map))
			{
				return false;
			}
			if (SystemManagerHelper8.ValidateString(FormatText26(FormatText27(ResolveKindModel2(map, "ExplorerCommandHandler")?.Value))))
			{
				return false;
			}
			return !text2.StartsWith(".", StringComparison.Ordinal);
		}
		return false;
	}

	private static bool ContainsItem2(IReadOnlyDictionary<string, KindModel2> map, IReadOnlyDictionary<string, KindModel2> map2)
	{
		if (!map.ContainsKey("ExplorerCommandHandler") && !map.ContainsKey("DelegateExecute") && !map.ContainsKey("HasLUAShield"))
		{
			return map2.ContainsKey("DelegateExecute");
		}
		return true;
	}

	private static int CalculateValueReadOnlyDictionary(IReadOnlyDictionary<string, KindModel2> map, IReadOnlyDictionary<string, KindModel2> map2)
	{
		if (!map.ContainsKey("HasLUAShield") && !map.ContainsKey("DelegateExecute") && !map2.ContainsKey("DelegateExecute"))
		{
			return 300;
		}
		return 270;
	}

	private bool MatchesDisplayNameModel5(DisplayNameModel5 displayNameModel5, string text, string text2, string text3, string text4)
	{
		if (string.IsNullOrWhiteSpace(text2))
		{
			return true;
		}
		if (Matches6(displayNameModel5, text, text2))
		{
			return false;
		}
		if (ValidateString(text2))
		{
			return true;
		}
		if (Matches8(text, text2))
		{
			return true;
		}
		if (Validate5(text, text3, text4))
		{
			return true;
		}
		if (Matches7(text, text2))
		{
			return true;
		}
		if (displayNameModel5.Kind == DesktopBackgroundMode.DirectoryBackground && (string.Equals(text, "NvCplDesktopContext", StringComparison.OrdinalIgnoreCase) || string.Equals(text2, "{3D1975AF-48C6-4f8e-A182-BE0E08FA86A9}", StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		if (!string.Equals(text, "EpmRightMenu", StringComparison.OrdinalIgnoreCase) && !string.Equals(text2, "{a5354344-b5da-4901-afd1-f0adc1d0b8bd}", StringComparison.OrdinalIgnoreCase))
		{
			if (displayNameModel5.Kind != 0 && displayNameModel5.Kind != DesktopBackgroundMode.DirectoryBackground)
			{
				return false;
			}
			if (string.Equals(text, "New", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (displayNameModel5.Kind == DesktopBackgroundMode.DesktopBackground && (string.Equals(text, "Sharing", StringComparison.OrdinalIgnoreCase) || string.Equals(text2, "{f81e9010-6ea4-11ce-a7ff-00aa003ca9f6}", StringComparison.OrdinalIgnoreCase)))
			{
				return true;
			}
			return false;
		}
		return displayNameModel5.Kind != DesktopBackgroundMode.Drive;
	}

	private static bool Matches4(DisplayNameModel5 displayNameModel5, string text, string text2, IReadOnlyDictionary<string, KindModel2> map)
	{
		string text3 = FormatText27(ResolveKindModel2(map, "AppliesTo")?.Value);
		if (string.IsNullOrWhiteSpace(text3))
		{
			return false;
		}
		if (text3.IndexOf("System.", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (displayNameModel5.Kind == DesktopBackgroundMode.Drive && text.Equals("Drive", StringComparison.OrdinalIgnoreCase))
		{
			return Matches5(text2);
		}
		if (displayNameModel5.Kind == DesktopBackgroundMode.Directory && text.Equals("Directory", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(text2, "UpdateEncryptionSettings", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool Matches5(string value)
	{
		if (!string.Equals(value, "change-passphrase", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "change-pin", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "encrypt-bde", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "encrypt-bde-elev", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "manage-bde", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "resume-bde", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "resume-bde-elev", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(value, "unlock-bde", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool Matches6(DisplayNameModel5 displayNameModel5, string text, string text2)
	{
		if (displayNameModel5.Kind == DesktopBackgroundMode.DesktopBackground)
		{
			if (!string.Equals(text2, "{0bf754aa-c967-445c-ab3d-d8fda9bae7ef}", StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(text, "DesktopSlideshow", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	private static bool Matches7(string value, string text)
	{
		if (!string.Equals(value, "Offline Files", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{474C98EE-CF3D-41f5-80E3-4AAB0AB04301}", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "EnhancedStorageShell", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{2854F705-3548-414C-A113-93E27C808C85}", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "VMDiskMenuHandler", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "VMDiskMenuHandler64", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{271DC252-6FE1-4D59-9053-E4CF50AB99DE}", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{E4D28EDC-8C0B-43EE-9E7D-C8A8682334DC}", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{596AB062-B4D2-4215-9F74-E9109B0A8153}", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{D6791A63-E7E2-4fee-BF52-5DED8E86E9B8}", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(text, "{fbeb8a05-beee-4442-804e-409d6c4515e9}", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		int num = 0;
		while (true)
		{
			if (num < registryHiveArray.Length)
			{
				RegistryHive hive = registryHiveArray[num];
				if (_boosterXService6.ResolveReadOnlyDictionary(hive, FormatText24(new string[2] { "CLSID", value }), RegistryView.Default).Keys.Any((string value139) => value139.StartsWith("ImplementsVerbs", StringComparison.OrdinalIgnoreCase)))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool Matches8(string value, string text)
	{
		if (!string.Equals(value, "Open With", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "Open With EncryptionMenu", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "Compatibility", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "NvAppShExt", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "OpenGLShExt", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "PintoStartScreen", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{09799AFB-AD67-11d1-ABCD-00C04FC30936}", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{A470F8CF-A1E8-4f65-8335-227475AA5C46}", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{1d27f844-3a1f-4410-85ac-14651078412d}", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{A929C4CE-FD36-4270-B4F5-34ECAC5BD63C}", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "{E97DEC16-A50D-49bb-AE24-CF682282E08D}", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(text, "{470C0EBD-5D73-4d58-9CED-E91E22E23282}", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool Validate5(string value, string text, string text2)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return !Matches10(value);
		}
		if (!Matches9(text))
		{
			return false;
		}
		if (Validate6(text2))
		{
			return true;
		}
		if (Matches10(value))
		{
			return false;
		}
		return true;
	}

	private static string FormatText8(string value, string text)
	{
		string text2 = SettingsModel2.BuildText(text);
		if (Matches9(text2) && Matches10(value))
		{
			return SettingsModel2.BuildText(value);
		}
		return text2;
	}

	private static bool Matches9(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		string text = value.Trim();
		if (!text.EndsWith(" Class", StringComparison.OrdinalIgnoreCase) && !text.EndsWith(" Context Menu Handler", StringComparison.OrdinalIgnoreCase) && !text.EndsWith(" verb handler", StringComparison.OrdinalIgnoreCase) && !text.EndsWith(" Shell Extension", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(text, "Encryption Context Menu", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool Matches10(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && !Validate9(value))
		{
			string text = value.Trim();
			if (!string.Equals(text, "Sharing", StringComparison.OrdinalIgnoreCase) && text.IndexOf(' ') < 0 && text.IndexOf('-') < 0)
			{
				return text.Any(char.IsDigit);
			}
			return true;
		}
		return false;
	}

	private static bool Validate6(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = Environment.ExpandEnvironmentVariables(value).Trim().Trim('"');
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		if (!string.IsNullOrWhiteSpace(folderPath))
		{
			return text.StartsWith(folderPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static int CalculateValueString(string value, IReadOnlyDictionary<string, KindModel2> map)
	{
		int num = (value.Equals("DesktopBackground", StringComparison.OrdinalIgnoreCase) ? 700 : 300);
		string text = FormatText27(ResolveKindModel2(map, "Position")?.Value);
		if (text.Equals("Top", StringComparison.OrdinalIgnoreCase))
		{
			return num - 100;
		}
		if (text.Equals("Bottom", StringComparison.OrdinalIgnoreCase))
		{
			return num + 200;
		}
		return num;
	}

	private static int CalculateValue2(string value, string text, string text2)
	{
		if (!string.Equals(text2, "{0bf754aa-c967-445c-ab3d-d8fda9bae7ef}", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "DesktopSlideshow", StringComparison.OrdinalIgnoreCase))
		{
			if (!value.Equals("DesktopBackground", StringComparison.OrdinalIgnoreCase))
			{
				return 400;
			}
			return 480;
		}
		return 480;
	}

	private string FormatText9(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		int num = 0;
		string text;
		while (true)
		{
			if (num < registryHiveArray.Length)
			{
				RegistryHive hive = registryHiveArray[num];
				text = FormatText27(_boosterXService6.Compute(hive, FormatText24(new string[3] { "CLSID", value, "InprocServer32" }), string.Empty, RegistryView.Default));
				if (!string.IsNullOrWhiteSpace(text))
				{
					break;
				}
				num++;
				continue;
			}
			return string.Empty;
		}
		return text;
	}

	private string FormatText10(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		int num = 0;
		string text;
		while (true)
		{
			if (num < registryHiveArray.Length)
			{
				RegistryHive hive = registryHiveArray[num];
				text = FormatText27(_boosterXService6.Compute(hive, FormatText24(new string[3] { "CLSID", value, "DefaultIcon" }), string.Empty, RegistryView.Default));
				if (!string.IsNullOrWhiteSpace(text))
				{
					break;
				}
				num++;
				continue;
			}
			string text2 = FormatText11(value);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				return text2;
			}
			if (string.Equals(value, "{9f95ca1a-e80e-4c0f-acd1-4c9b7900b982}", StringComparison.OrdinalIgnoreCase))
			{
				return string.Empty;
			}
			return SystemManagerHelper8.FormatText6(value);
		}
		return text;
	}

	private string FormatText11(string value)
	{
		if (!string.Equals(value, "{3D1975AF-48C6-4f8e-A182-BE0E08FA86A9}", StringComparison.OrdinalIgnoreCase))
		{
			return string.Empty;
		}
		foreach (string item in _boosterXService6.ResolveString(RegistryHive.CurrentUser, "Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\AppModel\\Repository\\Packages", RegistryView.Default))
		{
			if (item.StartsWith("NVIDIACorp.NVIDIAControlPanel_", StringComparison.OrdinalIgnoreCase))
			{
				string text = "Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\AppModel\\Repository\\Packages\\" + item;
				string text2 = FormatText27(_boosterXService6.Compute(RegistryHive.CurrentUser, text, "PackageRootFolder", RegistryView.Default));
				string text3 = (string.IsNullOrWhiteSpace(text2) ? string.Empty : Path.Combine(text2, "nvcplui.exe"));
				if (File.Exists(text3))
				{
					return text3;
				}
			}
		}
		return new string[2]
		{
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "NVIDIA Corporation", "Control Panel Client", "nvcplui.exe"),
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "nvcplui.exe")
		}.FirstOrDefault(File.Exists) ?? string.Empty;
	}

	private string FormatText12(string value, IReadOnlyDictionary<string, KindModel2> map)
	{
		string text = SystemManagerHelper8.FormatTextString(FormatText27(ResolveKindModel2(map, "MUIVerb")?.Value));
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		text = SystemManagerHelper8.FormatTextString(FormatText27(ResolveKindModel2(map, "LocalizedString")?.Value));
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		text = SystemManagerHelper8.FormatTextString(FormatText27(ResolveKindModel2(map, string.Empty)?.Value));
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		text = SystemManagerHelper8.FormatText5(FormatText26(FormatText27(ResolveKindModel2(map, "ExplorerCommandHandler")?.Value)));
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		text = FormatText14(value);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return value;
	}

	private string FormatText13(string value, IReadOnlyDictionary<string, KindModel2> map, string text2)
	{
		string text3 = FormatText27(ResolveKindModel2(map, "Icon")?.Value);
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		if (map != null && map.ContainsKey("HasLUAShield"))
		{
			return "stock:shield";
		}
		string value2 = FormatText26(FormatText27(ResolveKindModel2(map, "ExplorerCommandHandler")?.Value));
		text3 = FormatText10(value2);
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		text3 = FormatText19(value);
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		return text2;
	}

	private string FormatText14(string value)
	{
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		int num = 0;
		string text2;
		while (true)
		{
			if (num < registryHiveArray.Length)
			{
				RegistryHive registryHive = registryHiveArray[num];
				string arg = ((registryHive == RegistryHive.CurrentUser) ? "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\CommandStore\\shell" : "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\CommandStore\\shell");
				string text = $"{arg}\\{value}";
				text2 = SystemManagerHelper8.FormatTextString(FormatText27(_boosterXService6.Compute(registryHive, text, "MUIVerb", RegistryView.Default)));
				if (!string.IsNullOrWhiteSpace(text2))
				{
					break;
				}
				text2 = SystemManagerHelper8.FormatTextString(FormatText27(_boosterXService6.Compute(registryHive, text, "LocalizedString", RegistryView.Default)));
				if (string.IsNullOrWhiteSpace(text2))
				{
					text2 = SystemManagerHelper8.FormatTextString(FormatText27(_boosterXService6.Compute(registryHive, text, string.Empty, RegistryView.Default)));
					if (string.IsNullOrWhiteSpace(text2))
					{
						num++;
						continue;
					}
					return text2;
				}
				return text2;
			}
			return string.Empty;
		}
		return text2;
	}

	private string FormatText15(string value, string text)
	{
		string value2 = FormatText17(value);
		if (string.IsNullOrWhiteSpace(value2))
		{
			return text;
		}
		string text2 = FormatText14(value2);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		return text;
	}

	private string FormatText16(string value)
	{
		string value2 = FormatText17(value);
		if (!string.IsNullOrWhiteSpace(value2))
		{
			return FormatText19(value2);
		}
		return string.Empty;
	}

	private static string FormatText17(string value)
	{
		switch (value)
		{
		case "cut":
			return "Windows.cut";
		case "open":
			return "Windows.open";
		case "copy":
			return "Windows.copy";
		case "rename":
			return "Windows.rename";
		case "format":
			return "Windows.DiskFormat";
		case "delete":
			return "Windows.delete";
		case "refresh":
			return "Windows.Refresh";
		case "pin-start":
			return "Windows.pintostartscreen";
		case "open-with":
			return "Windows.OpenWith";
		case "properties":
			return "Windows.properties";
		case "open-new-tab":
			return "Windows.opennewtab";
		case "copy-as-path":
			return "Windows.copyaspath";
		case "open-new-window":
			return "Windows.opennewwindow";
		case "pin-quick-access":
			return "Windows.PinToHome";
		case "turn-on-bitlocker":
			return "Windows.BitLocker.Encrypt";
		case "share":
		case "share-command-bar":
			return "Windows.ModernShare";
		default:
			return string.Empty;
		}
	}

	private static string FormatText18(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		if (value.Equals("open", StringComparison.OrdinalIgnoreCase))
		{
			return SystemManagerHelper8.FormatText("Open", "Открыть");
		}
		if (value.Equals("openas", StringComparison.OrdinalIgnoreCase))
		{
			return SystemManagerHelper8.FormatText("Open with", "Открыть с помощью");
		}
		if (value.Equals("runas", StringComparison.OrdinalIgnoreCase))
		{
			return SystemManagerHelper8.FormatText("Run as administrator", "Запуск от имени администратора");
		}
		if (value.Equals("edit", StringComparison.OrdinalIgnoreCase))
		{
			return SystemManagerHelper8.FormatText("Edit", "Изменить");
		}
		if (value.Equals("print", StringComparison.OrdinalIgnoreCase))
		{
			return SystemManagerHelper8.FormatText("Print", "Печать");
		}
		if (value.Equals("preview", StringComparison.OrdinalIgnoreCase))
		{
			return SystemManagerHelper8.FormatText("Preview", "Предварительный просмотр");
		}
		return string.Empty;
	}

	private string FormatText19(string value)
	{
		RegistryHive[] registryHiveArray = _registryHiveArray2;
		int num = 0;
		string text2;
		while (true)
		{
			if (num < registryHiveArray.Length)
			{
				RegistryHive registryHive = registryHiveArray[num];
				string arg = ((registryHive == RegistryHive.CurrentUser) ? "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\CommandStore\\shell" : "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\CommandStore\\shell");
				string text = $"{arg}\\{value}";
				text2 = FormatText27(_boosterXService6.Compute(registryHive, text, "Icon", RegistryView.Default));
				if (!string.IsNullOrWhiteSpace(text2))
				{
					break;
				}
				num++;
				continue;
			}
			return string.Empty;
		}
		return text2;
	}

	private string FormatText20(string value, string text)
	{
		foreach (string item in new string[2] { text, value }.Where((string value140) => !string.IsNullOrWhiteSpace(value140)))
		{
			RegistryHive[] registryHiveArray = _registryHiveArray2;
			foreach (RegistryHive hive in registryHiveArray)
			{
				string text2 = FormatText27(_boosterXService6.Compute(hive, FormatText24(new string[2] { item, "DefaultIcon" }), string.Empty, RegistryView.Default));
				if (!string.IsNullOrWhiteSpace(text2))
				{
					return text2;
				}
			}
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			return "filetype:" + value;
		}
		return string.Empty;
	}

	private IEnumerable<string> GetString2()
	{
		try
		{
			return Directory.GetFiles(_name3, "*", SearchOption.TopDirectoryOnly).Where((string value141) => !Validate7(value141)).Where((string value142) => !string.Equals(Path.GetFileName(value142), "desktop.ini", StringComparison.OrdinalIgnoreCase))
				.ToList();
		}
		catch (IOException)
		{
			return Array.Empty<string>();
		}
		catch (UnauthorizedAccessException)
		{
			return Array.Empty<string>();
		}
	}

	private Dictionary<string, string> GetDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string path = Path.Combine(_name3, "desktop.ini");
		if (!File.Exists(path))
		{
			return dictionary;
		}
		try
		{
			StreamReader streamReader = new StreamReader(path, Encoding.Default, detectEncodingFromByteOrderMarks: true);
			try
			{
				bool flag = false;
				while (!streamReader.EndOfStream)
				{
					string text = streamReader.ReadLine()?.Trim();
					if (string.IsNullOrWhiteSpace(text) || text.StartsWith(";", StringComparison.Ordinal))
					{
						continue;
					}
					if (text.StartsWith("[", StringComparison.Ordinal) && text.EndsWith("]", StringComparison.Ordinal))
					{
						flag = string.Equals(text, "[LocalizedFileNames]", StringComparison.OrdinalIgnoreCase);
					}
					else
					{
						if (!flag)
						{
							continue;
						}
						int num = text.IndexOf('=');
						if (num <= 0 || num >= text.Length - 1)
						{
							continue;
						}
						string text2 = text.Substring(0, num).Trim();
						string value = text.Substring(num + 1).Trim();
						if (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(value))
						{
							string value2 = SystemManagerHelper8.FormatTextString(value);
							if (!string.IsNullOrWhiteSpace(value2))
							{
								dictionary[text2] = value2;
							}
						}
					}
				}
				return dictionary;
			}
			finally
			{
				((IDisposable)streamReader).Dispose();
			}
		}
		catch (IOException)
		{
			return dictionary;
		}
		catch (UnauthorizedAccessException)
		{
			return dictionary;
		}
	}

	private static string FormatText21(string value, IReadOnlyDictionary<string, string> map)
	{
		string fileName = Path.GetFileName(value);
		if (string.IsNullOrWhiteSpace(fileName))
		{
			return string.Empty;
		}
		if (map != null && map.TryGetValue(fileName, out var value2) && !string.IsNullOrWhiteSpace(value2))
		{
			return value2;
		}
		if (!string.Equals(Path.GetExtension(fileName), ".lnk", StringComparison.OrdinalIgnoreCase) && !Matches11(fileName))
		{
			return fileName;
		}
		return Path.GetFileNameWithoutExtension(fileName);
	}

	private static bool Matches11(string value)
	{
		string extension = Path.GetExtension(value);
		if (!string.Equals(extension, ".DeskLink", StringComparison.OrdinalIgnoreCase) && !string.Equals(extension, ".MAPIMail", StringComparison.OrdinalIgnoreCase) && !string.Equals(extension, ".ZFSendToTarget", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(extension, ".mydocs", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool Validate7(string value)
	{
		try
		{
			return (File.GetAttributes(value) & FileAttributes.Hidden) == FileAttributes.Hidden;
		}
		catch (IOException)
		{
			return true;
		}
		catch (UnauthorizedAccessException)
		{
			return true;
		}
	}

	private static string FormatText22(IReadOnlyDictionary<string, KindModel2> map, string text)
	{
		string text2 = SystemManagerHelper8.FormatTextString(FormatText27(ResolveKindModel2(map, "MUIVerb")?.Value));
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		string text3 = SystemManagerHelper8.FormatTextString(FormatText27(ResolveKindModel2(map, string.Empty)?.Value));
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		return SettingsModel2.BuildText(text);
	}

	private static KindModel2 ResolveKindModel2(IReadOnlyDictionary<string, KindModel2> map, string text)
	{
		if (!map.TryGetValue(text, out var value))
		{
			return null;
		}
		return value;
	}

	private static string FormatText23(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text2 = value.Trim();
		if (!text2.StartsWith("\"", StringComparison.Ordinal))
		{
			text2 = "\"" + text2 + "\"";
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text2 + " " + text.Trim();
		}
		return text2;
	}

	private static void TryResolve(string value, out string text, out string text2)
	{
		text = string.Empty;
		text2 = string.Empty;
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		string text3 = value.Trim();
		if (text3.StartsWith("\"", StringComparison.Ordinal))
		{
			int num = text3.IndexOf('"', 1);
			if (num > 0)
			{
				text = text3.Substring(1, num - 1);
				text2 = text3.Substring(num + 1).Trim();
				return;
			}
		}
		int num2 = text3.IndexOf(' ');
		if (num2 < 0)
		{
			text = text3;
			return;
		}
		text = text3.Substring(0, num2);
		text2 = text3.Substring(num2 + 1).Trim();
	}

	private static string FormatText24(string[] values)
	{
		return string.Join("\\", new string[1] { "Software\\Classes" }.Concat(values.Where((string value143) => !string.IsNullOrWhiteSpace(value143))));
	}

	private static bool Validate8(string value)
	{
		string text = value.Trim();
		if (!text.StartsWith(".", StringComparison.Ordinal))
		{
			return text.All(char.IsLetterOrDigit);
		}
		return true;
	}

	private static string FormatText25(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = value.Trim();
		if (!text.StartsWith(".", StringComparison.Ordinal))
		{
			return "." + text;
		}
		return text;
	}

	private static string GetText()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
		if (!string.IsNullOrWhiteSpace(folderPath))
		{
			return Path.Combine(folderPath, "Microsoft", "Windows", "SendTo");
		}
		return string.Empty;
	}

	private static bool Matches12(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			string text2 = Path.GetFullPath(value).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			string text3 = Path.GetFullPath(text).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			if (!text2.Equals(text3, StringComparison.OrdinalIgnoreCase) && !text2.StartsWith(text3 + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
			{
				return text2.StartsWith(text3 + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	private static string FormatText26(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = value.Trim().Trim('{', '}');
		if (!Guid.TryParse(text, out var _))
		{
			return string.Empty;
		}
		return "{" + text + "}";
	}

	private static bool Validate9(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		Guid result;
		return Guid.TryParse(value.Trim().Trim('{', '}'), out result);
	}

	private static bool Validate10(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = value.Trim();
		if (text.StartsWith("-", StringComparison.Ordinal))
		{
			text = text.Substring(1);
		}
		return Validate9(text);
	}

	private static bool TryGetValue(string value, out string text)
	{
		text = value ?? string.Empty;
		string text2 = text.Trim();
		if (text2.StartsWith("-", StringComparison.Ordinal) && text2.Length > 1)
		{
			string text3 = text2.Substring(1).Trim();
			if (!Guid.TryParse(text3.Trim('{', '}'), out var _))
			{
				text = text2;
				return false;
			}
			text = text3;
			return true;
		}
		text = text2;
		return false;
	}

	private static bool IsValidShellVerbMode(ShellVerbMode shellVerbMode)
	{
		if (shellVerbMode != 0 && shellVerbMode != ShellVerbMode.ShellExtensionHandler && shellVerbMode != ShellVerbMode.Windows11ExplorerCommand && shellVerbMode != ShellVerbMode.NewMenuEntry)
		{
			return shellVerbMode == ShellVerbMode.SendToEntry;
		}
		return true;
	}

	private static string FormatText27(object value)
	{
		if (value != null)
		{
			if (!(value is string result))
			{
				return value.ToString();
			}
			return result;
		}
		return string.Empty;
	}

	private static string FormatTextRegistryHive(IEnumerable<RegistryHive> items)
	{
		HashSet<RegistryHive> hashSet = new HashSet<RegistryHive>(items);
		List<string> list = new List<string>();
		if (hashSet.Contains(RegistryHive.CurrentUser))
		{
			list.Add(SettingsModel2.GetText72());
		}
		if (hashSet.Contains(RegistryHive.LocalMachine) || hashSet.Contains(RegistryHive.ClassesRoot))
		{
			list.Add(SettingsModel2.GetText73());
		}
		if (list.Count != 0)
		{
			return string.Join(" + ", list);
		}
		return SettingsModel2.GetText74();
	}

	private static string FormatText28(string value, string text)
	{
		string text2 = (value.StartsWith("Software\\Classes\\", StringComparison.OrdinalIgnoreCase) ? value.Substring(17) : value);
		int num = text2.IndexOf(text, StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			return text2.Substring(0, num);
		}
		return text2;
	}

	private static DisplayNameModel5 ResolveDisplayNameModel54(DisplayNameModel5 displayNameModel5)
	{
		DisplayNameModel5 displayNameModel6 = new DisplayNameModel5();
		displayNameModel6.Id = displayNameModel5.Id;
		displayNameModel6.DisplayName = displayNameModel5.DisplayName;
		displayNameModel6.Kind = displayNameModel5.Kind;
		displayNameModel6.SetText(displayNameModel5.GetText());
		displayNameModel6.SetTextString(displayNameModel5.GetText2());
		displayNameModel6.SetText2(displayNameModel5.GetText3());
		displayNameModel6.SetFlag(displayNameModel5.GetFlag());
		displayNameModel6.SetDisplayNameKind2(displayNameModel5.GetDisplayNameKind2());
		return displayNameModel6;
	}

	private static DisplayNameModel5 ResolveDisplayNameModel55(DisplayNameModel5 displayNameModel5)
	{
		DisplayNameModel5 displayNameModel6 = ResolveDisplayNameModel54(displayNameModel5);
		displayNameModel6.DisplayName = SettingsModel2.FormatTextDesktopBackgroundMode(displayNameModel6.Kind);
		return displayNameModel6;
	}

	private static T ComputeDictionary<T>(IDictionary<string, T> map, string text, Func<T> selector)
	{
		if (!map.TryGetValue(text, out var value))
		{
			value = (map[text] = selector());
		}
		return value;
	}

	private static string FormatText29(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "item";
		}
		string text = value;
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		return text.Replace(':', '_').Replace('\\', '_').Replace('/', '_');
	}

	private static string FormatText30(string value)
	{
		int num = value.LastIndexOf('\\');
		if (num >= 0)
		{
			return value.Substring(num + 1);
		}
		return value;
	}

	private static string FormatText31(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "canonical:" + (text ?? string.Empty);
		}
		return "item:" + value;
	}

	private static string FormatTextDisplayNameModel5(DisplayNameModel5 displayNameModel5, string text, string text2)
	{
		if (displayNameModel5.Kind != DesktopBackgroundMode.New && displayNameModel5.Kind != DesktopBackgroundMode.SendTo)
		{
			return FormatText31(text, text2);
		}
		return "canonical:" + (text2 ?? string.Empty);
	}

	private static string FormatText32(DisplayNameModel5 displayNameModel5, SnapshotIdModel snapshotIdModel)
	{
		if (snapshotIdModel.ItemKind == ShellVerbMode.NewMenuEntry && displayNameModel5.Kind == DesktopBackgroundMode.New)
		{
			return displayNameModel5.Id + "|new|" + snapshotIdModel.CanonicalId;
		}
		if (snapshotIdModel.ItemKind == ShellVerbMode.SendToEntry && displayNameModel5.Kind == DesktopBackgroundMode.SendTo)
		{
			return displayNameModel5.Id + "|sendto|" + snapshotIdModel.CanonicalId;
		}
		return snapshotIdModel.ItemId;
	}

	private static bool Validate11()
	{
		return true;
	}

	private static bool CreateBoolean()
	{
		try
		{
			return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	private void EnsureDirectory(string value)
	{
		try
		{
			Directory.CreateDirectory(_name2);
			string path = Path.Combine(_name2, "ContextMenuEditor.log");
			string contents = $"{_factory3():O} {value}{Environment.NewLine}";
			lock (_syncRoot)
			{
				File.AppendAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch
		{
		}
	}

	private PathItem CreatePathItem(string value)
	{
		return new PathItem(value, ResolveSnapshotIdModel(value));
	}
}
