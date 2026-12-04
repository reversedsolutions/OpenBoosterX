using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using BoosterX.UI;

namespace BoosterX.Core;

public static class SettingsModel2
{
	public static string Settings => FormatText("Settings", "Настройки", "Settings");

	public static string Scope => FormatText("Scope", "Область", "Scope");

	public static string Source => FormatText("Source", "Источник", "Source");

	public static string Title => FormatText("Title", "Название", "Title");

	public static string Icon => FormatText("Icon", "Иконка", "Icon");

	public static string Restore => FormatText("Restore", "Восстановить", "Restore");

	public static string Details => FormatText("Details", "Сведения", "Details");

	public static bool Validate()
	{
		return CultureInfo.CurrentUICulture.Name.StartsWith("ru", StringComparison.OrdinalIgnoreCase);
	}

	private static string FormatText(string value, string text, [CallerMemberName] string text2 = null)
	{
		if (!string.IsNullOrWhiteSpace(text2))
		{
			string text3 = Application.Current?.TryFindResource("ContextMenuEditor_" + text2) as string;
			if (!string.IsNullOrWhiteSpace(text3))
			{
				return text3;
			}
		}
		if (!Validate())
		{
			return value;
		}
		return text;
	}

	public static string FormatTextString(string value, string text)
	{
		string text2 = Application.Current?.TryFindResource("ContextMenuEditor_" + value) as string;
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		return text;
	}

	public static string GetText()
	{
		return FormatText("Context Menu Editor", "Редактор контекстного меню", "PageTitle");
	}

	public static string GetText2()
	{
		return FormatText("Live preview", "Живой предпросмотр", "Preview");
	}

	public static string GetText3()
	{
		return FormatText("Menu type", "Тип меню", "MenuSurface");
	}

	public static string GetText4()
	{
		return FormatText("Classic", "Классическое", "ClassicMenu");
	}

	public static string GetText5()
	{
		return "Windows 11";
	}

	public static string GetText6()
	{
		return FormatText("The left side mirrors the menu structure. Nested entries open as a submenu.", "Слева показывается структура меню. Вложенные элементы открываются как подменю.", "PreviewHint");
	}

	public static string GetText7()
	{
		return FormatText("Search by file type, extension or ProgID", "Поиск по типу файла, расширению или ProgID", "SearchPlaceholder");
	}

	public static string GetText8()
	{
		return GetText7();
	}

	public static string GetText9()
	{
		return FormatText("Desktop background is loaded by default.", "По умолчанию загружается меню рабочего стола.", "SearchHint");
	}

	public static string GetText10()
	{
		return FormatText("Update", "Обновить", "Update");
	}

	public static string GetText11()
	{
		return FormatText("Item type", "Тип пункта", "ItemType");
	}

	public static string GetText12()
	{
		return FormatText("Command path", "Путь команды", "CommandPath");
	}

	public static string GetText13()
	{
		return FormatText("Arguments", "Аргументы", "Arguments");
	}

	public static string GetText14()
	{
		return FormatText("Resolved command / server", "Итоговая команда / сервер", "ResolvedCommand");
	}

	public static string GetText15()
	{
		return "CLSID";
	}

	public static string GetText16()
	{
		return "ProgID";
	}

	public static string GetText17()
	{
		return FormatText("ShellNew mode", "Режим ShellNew", "ShellNewMode");
	}

	public static string GetText18()
	{
		return FormatText("Save", "Сохранить", "Save");
	}

	public static string GetText19()
	{
		return FormatText("Hide", "Не показывать", "DisableCurrent");
	}

	public static string GetText20()
	{
		return FormatText("Show", "Показывать", "EnableCurrent");
	}

	public static string GetText21()
	{
		return FormatText("Hide everywhere", "Не показывать везде", "DisableAll");
	}

	public static string GetText22()
	{
		return FormatText("Show everywhere", "Показывать везде", "EnableAll");
	}

	public static string GetText23()
	{
		return FormatText("Remove here", "Удалить здесь", "RemoveCurrent");
	}

	public static string GetText24()
	{
		return FormatText("Remove everywhere", "Удалить везде", "RemoveAll");
	}

	public static string GetText25()
	{
		return FormatText("Actions", "Действия", "Actions");
	}

	public static string GetText26()
	{
		return FormatText("Visibility", "Видимость", "VisibilitySection");
	}

	public static string GetText27()
	{
		return FormatText("Backup", "Резервная копия", "BackupSection");
	}

	public static string GetText28()
	{
		return FormatText("Removal", "Удаление", "DeleteSection");
	}

	public static string GetText29()
	{
		return FormatText("Only here", "Только здесь", "CurrentScope");
	}

	public static string GetText30()
	{
		return FormatText("Everywhere", "Везде", "EverywhereScope");
	}

	public static string GetText31()
	{
		return FormatText("Hide", "Скрыть", "HideAction");
	}

	public static string GetText32()
	{
		return FormatText("Show", "Показать", "ShowAction");
	}

	public static string GetText33()
	{
		return FormatText("Hide here", "Скрыть здесь", "HideHereAction");
	}

	public static string GetText34()
	{
		return FormatText("Hide everywhere", "Скрыть везде", "HideEverywhereAction");
	}

	public static string GetText35()
	{
		return FormatText("Show here", "Показать здесь", "ShowHereAction");
	}

	public static string GetText36()
	{
		return FormatText("Show everywhere", "Показать везде", "ShowEverywhereAction");
	}

	public static string GetText37()
	{
		return FormatText("Select an item", "Выберите пункт", "EmptySelectionTitle");
	}

	public static string GetText38()
	{
		return FormatText("Pick a menu entry on the left to inspect or edit it.", "Выберите пункт слева, чтобы посмотреть его свойства или отредактировать.", "EmptySelectionHint");
	}

	public static string GetText39()
	{
		return FormatText("Create", "Создать", "CreateGroupTitle");
	}

	public static string GetText40()
	{
		return FormatText("View", "Вид", "Windows11View");
	}

	public static string GetText41()
	{
		return FormatText("Sort by", "Сортировка", "Windows11SortBy");
	}

	public static string GetText42()
	{
		return FormatText("Group by", "Группировка", "Windows11GroupBy");
	}

	public static string GetText43()
	{
		return FormatText("Refresh", "Обновить", "Windows11Refresh");
	}

	public static string GetText44()
	{
		return FormatText("Customize this folder...", "Настроить папку...", "Windows11CustomizeFolder");
	}

	public static string GetText45()
	{
		return FormatText("Paste", "Вставить", "Windows11Paste");
	}

	public static string GetText46()
	{
		return FormatText("Properties", "Свойства", "Windows11Properties");
	}

	public static string GetText47()
	{
		return FormatText("Cut", "Вырезать", "Windows11Cut");
	}

	public static string GetText48()
	{
		return FormatText("Copy", "Копировать", "Windows11Copy");
	}

	public static string GetText49()
	{
		return FormatText("Rename", "Переименовать", "Windows11Rename");
	}

	public static string GetText50()
	{
		return FormatText("Share", "Поделиться", "Windows11Share");
	}

	public static string GetText51()
	{
		return FormatText("Delete", "Удалить", "Windows11Delete");
	}

	public static string GetText52()
	{
		return FormatText("Open", "Открыть", "Windows11Open");
	}

	public static string GetText53()
	{
		return FormatText("Open in new tab", "Открыть в новой вкладке", "Windows11OpenNewTab");
	}

	public static string GetText54()
	{
		return FormatText("Open in new window", "Открыть в новом окне", "Windows11OpenNewWindow");
	}

	public static string GetText55()
	{
		return FormatText("Turn on BitLocker", "Включить BitLocker", "Windows11TurnOnBitLocker");
	}

	public static string GetText56()
	{
		return FormatText("Format...", "Форматировать...", "Windows11Format");
	}

	public static string GetText57()
	{
		return FormatText("Open with", "Открыть с помощью", "Windows11OpenWith");
	}

	public static string GetText58()
	{
		return FormatText("Take ownership", "Стать владельцем", "Windows11TakeOwnership");
	}

	public static string GetText59()
	{
		return FormatText("Compress to...", "Сжать до...", "Windows11CompressTo");
	}

	public static string GetText60()
	{
		return FormatText("Copy as path", "Копировать как путь", "Windows11CopyAsPath");
	}

	public static string GetText61()
	{
		return FormatText("Pin to Quick access", "Закрепить на панели быстрого доступа", "Windows11PinQuickAccess");
	}

	public static string GetText62()
	{
		return FormatText("Pin to Start", "Закрепить в меню \"Пуск\"", "Windows11PinStart");
	}

	public static string GetText63()
	{
		return FormatText("Display settings", "Параметры экрана", "Windows11DisplaySettings");
	}

	public static string GetText64()
	{
		return FormatText("Personalize", "Персонализация", "Windows11Personalize");
	}

	public static string GetText65()
	{
		return FormatText("Show more options", "Показать дополнительные параметры", "Windows11ShowMoreOptions");
	}

	public static string GetText66()
	{
		return FormatText("Send to", "Отправить", "SendToGroupTitle");
	}

	public static string GetText67()
	{
		return FormatText("Main menu", "Главное меню", "PreviewRoot");
	}

	public static string GetText68()
	{
		return FormatText("Back", "Назад", "PreviewBack");
	}

	public static string GetText69()
	{
		return FormatText("New file templates", "Шаблоны новых файлов", "NewFileTemplates");
	}

	public static string GetText70()
	{
		return FormatText(" [disabled]", " [отключено]", "DisabledSuffix");
	}

	public static string GetText71()
	{
		return FormatText("Confirm action", "Подтвердите действие", "ConfirmActionTitle");
	}

	public static string GetText72()
	{
		return FormatText("User", "Пользователь", "UserScope");
	}

	public static string GetText73()
	{
		return FormatText("Machine", "Система", "MachineScope");
	}

	public static string GetText74()
	{
		return FormatText("Unknown", "Неизвестно", "UnknownScope");
	}

	public static string GetText75()
	{
		return FormatText("Preview group", "Группа предпросмотра", "PreviewGroupScope");
	}

	public static string FormatTextDesktopBackgroundMode(DesktopBackgroundMode desktopBackgroundMode)
	{
		return desktopBackgroundMode switch
		{
			DesktopBackgroundMode.DesktopBackground => FormatTextString("TargetDesktopBackground", "Desktop background"), 
			DesktopBackgroundMode.Directory => FormatTextString("TargetDirectory", "Folders"), 
			DesktopBackgroundMode.DirectoryBackground => FormatTextString("TargetDirectoryBackground", "Folder empty area"), 
			DesktopBackgroundMode.Drive => FormatTextString("TargetDrive", "Drives"), 
			DesktopBackgroundMode.AllFiles => FormatTextString("TargetAllFiles", "All files"), 
			DesktopBackgroundMode.New => FormatTextString("TargetNew", "Create"), 
			DesktopBackgroundMode.SendTo => FormatTextString("TargetSendTo", "Send to"), 
			DesktopBackgroundMode.Extension => FormatTextString("TargetExtension", "File type"), 
			DesktopBackgroundMode.ProgId => "ProgID", 
			_ => FormatTextString("TargetDefault", "Context target"), 
		};
	}

	public static string FormatTextBoolean(bool enabled, bool flag)
	{
		if (flag)
		{
			return FormatText("Machine-wide delete is available.", "Доступно удаление на уровне всей системы.", "SafetyMachineWideDeleteAllowed");
		}
		if (enabled)
		{
			return FormatText("Browsing is available. System entries are protected by the current policy.", "Просмотр доступен. Системные пункты защищены текущей политикой.", "SafetySystemEntriesProtected");
		}
		return FormatText("Browsing is available. Run BoosterX as administrator to change system entries.", "Просмотр доступен. Запустите BoosterX от имени администратора, чтобы изменять системные пункты.", "SafetyRunAsAdministrator");
	}

	public static string FormatTextInt32(int value)
	{
		return string.Format(FormatTextString("LoadedStatusFormat", "Loaded entries: {0}"), value);
	}

	public static string FormatText2(string value)
	{
		return string.Format(FormatTextString("LoadingStatusFormat", "Loading: {0}..."), value);
	}

	public static string FormatTextShellVerbMode(ShellVerbMode shellVerbMode)
	{
		return shellVerbMode switch
		{
			ShellVerbMode.ShellVerb => FormatText("Shell command", "Команда оболочки", "KindShellVerb"), 
			ShellVerbMode.ShellExtensionHandler => FormatText("Shell extension", "Обработчик оболочки", "KindShellExtensionHandler"), 
			ShellVerbMode.Windows11ExplorerCommand => FormatText("Windows 11 app command", "Команда приложения Windows 11", "KindWindows11ExplorerCommand"), 
			ShellVerbMode.Windows11SystemCommand => FormatText("Windows system command", "Системная команда Windows", "KindWindows11SystemCommand"), 
			ShellVerbMode.NativeShellCommand => FormatText("Windows Shell command", "Команда оболочки Windows", "KindNativeShellCommand"), 
			ShellVerbMode.NewMenuGroup => FormatText("Create group", "Группа Создать", "KindNewMenuGroup"), 
			ShellVerbMode.NewMenuEntry => FormatText("Create entry", "Пункт Создать", "KindNewMenuEntry"), 
			ShellVerbMode.SendToGroup => FormatText("SendTo group", "Группа Отправить", "KindSendToGroup"), 
			ShellVerbMode.SendToEntry => FormatText("SendTo entry", "Пункт Отправить", "KindSendToEntry"), 
			ShellVerbMode.Separator => FormatText("Separator", "Разделитель", "KindSeparator"), 
			_ => "-", 
		};
	}

	public static string FormatText3(ShellVerbMode shellVerbMode)
	{
		return shellVerbMode switch
		{
			ShellVerbMode.ShellVerb => FormatText("Command", "Команда", "BadgeShellVerb"), 
			ShellVerbMode.ShellExtensionHandler => FormatText("Handler", "Хендлер", "BadgeShellExtensionHandler"), 
			ShellVerbMode.Windows11ExplorerCommand => "IExplorerCommand", 
			ShellVerbMode.Windows11SystemCommand => FormatText("System", "Система", "BadgeWindows11SystemCommand"), 
			ShellVerbMode.NativeShellCommand => "Shell", 
			ShellVerbMode.NewMenuGroup => FormatText("Group", "Группа", "BadgeNewMenuGroup"), 
			ShellVerbMode.NewMenuEntry => FormatText("New", "Новый", "BadgeNewMenuEntry"), 
			ShellVerbMode.SendToGroup => FormatText("Group", "Группа", "BadgeSendToGroup"), 
			ShellVerbMode.SendToEntry => FormatText("SendTo", "Отправить", "BadgeSendToEntry"), 
			_ => string.Empty, 
		};
	}

	public static string FormatTextSettingsOption(SettingsOption settingsOption)
	{
		return settingsOption switch
		{
			(SettingsOption)2 => FormatTextString("OriginBackupSnapshot", "Backup snapshot"), 
			(SettingsOption)1 => FormatTextString("OriginSyntheticPreviewFallback", "Preview fallback"), 
			_ => FormatTextString("OriginParsedWindows", "Windows"), 
		};
	}

	public static string FormatText4(string value, bool flag)
	{
		return string.Format(flag ? FormatTextString("DisableAllConfirmationFormat", "Hide \"{0}\" everywhere? A backup snapshot will be created first.") : FormatTextString("DisableCurrentConfirmationFormat", "Hide \"{0}\" in the current scope? A backup snapshot will be created first."), value);
	}

	public static string FormatText5(string value, bool flag)
	{
		return string.Format(flag ? FormatTextString("EnableAllConfirmationFormat", "Show \"{0}\" everywhere?") : FormatTextString("EnableCurrentConfirmationFormat", "Show \"{0}\" in the current scope?"), value);
	}

	public static string FormatText6(string value, bool flag)
	{
		return string.Format(flag ? FormatTextString("DeleteAllConfirmationFormat", "Remove \"{0}\" from every scope for the current source? This action is destructive, but a backup snapshot will be created first.") : FormatTextString("DeleteCurrentConfirmationFormat", "Remove \"{0}\" from the current scope? This action is destructive, but a backup snapshot will be created first."), value);
	}

	public static string BuildText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		for (int i = 0; i < value.Length; i++)
		{
			char c = value[i];
			if (c != '&')
			{
				stringBuilder.Append(c);
			}
			else if (i + 1 < value.Length && value[i + 1] == '&')
			{
				stringBuilder.Append('&');
				i++;
			}
		}
		return stringBuilder.ToString().Trim();
	}
}
