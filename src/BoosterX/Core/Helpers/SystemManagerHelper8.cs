using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper8
{
	private static readonly ConcurrentDictionary<string, string> _cache = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, string> _cache2 = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, string> _cache3 = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, bool> _cache4 = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, string> _cache5 = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static readonly Lazy<bool> _lazy = new Lazy<bool>(Validate4);

	public static bool Validate()
	{
		return _lazy.Value;
	}

	public static string FormatText(string value, string text)
	{
		if (!Validate())
		{
			return value;
		}
		return text;
	}

	public static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = Environment.ExpandEnvironmentVariables(value.Trim());
		if (text.StartsWith("@", StringComparison.Ordinal))
		{
			return FormatText2(text);
		}
		return SettingsModel2.BuildText(text);
	}

	public static string FormatText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return _cache.GetOrAdd(value, delegate(string value3)
		{
			char[] array = new char[1024];
			return (PManagerX.SHLoadIndirectString(value3, array, array.Length, IntPtr.Zero) != 0) ? string.Empty : SettingsModel2.BuildText(new string(array).TrimEnd(default(char)).Trim());
		});
	}

	public static string FormatText3(string value, string text)
	{
		if (!string.Equals(text, "{3D1975AF-48C6-4f8e-A182-BE0E08FA86A9}", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "NvCplDesktopContext", StringComparison.OrdinalIgnoreCase))
		{
			if (string.Equals(text, "{9f95ca1a-e80e-4c0f-acd1-4c9b7900b982}", StringComparison.OrdinalIgnoreCase))
			{
				return "Convert to file format...";
			}
			if (!string.Equals(text, "{f81e9010-6ea4-11ce-a7ff-00aa003ca9f6}", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "Sharing", StringComparison.OrdinalIgnoreCase))
			{
				if (!string.Equals(text, "{a5354344-b5da-4901-afd1-f0adc1d0b8bd}", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "EpmRightMenu", StringComparison.OrdinalIgnoreCase))
				{
					if (!string.Equals(text, "{0bf754aa-c967-445c-ab3d-d8fda9bae7ef}", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "DesktopSlideshow", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "SlideshowContextMenu", StringComparison.OrdinalIgnoreCase))
					{
						if (!string.Equals(text, "{5C6B744C-4CD1-5EA7-BDC6-0E6679A956BF}", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, ".SpotlightLearnMore", StringComparison.OrdinalIgnoreCase))
						{
							if (!string.Equals(text, "{2ECAB2B4-B6A8-5482-0AE6-D1A5BF594B00}", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, ".SpotlightNextImage", StringComparison.OrdinalIgnoreCase))
							{
								return string.Empty;
							}
							return FormatText2("@shell32.dll,-52130");
						}
						return FormatText2("@shell32.dll,-51937");
					}
					return FormatText2("@shell32.dll,-51920");
				}
				return FormatText("Partition master", "Мастер разделов");
			}
			return FormatText("Give access to", "Предоставить доступ к");
		}
		return FormatText("NVIDIA Control Panel", "Панель управления NVIDIA");
	}

	public static string FormatText4(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = value.Trim();
		if (!text.StartsWith(".", StringComparison.Ordinal))
		{
			text = "." + text;
		}
		return _cache5.GetOrAdd(text, delegate(string value4)
		{
			PManagerX.ShellFileInfo psfi = default(PManagerX.ShellFileInfo);
			try
			{
				if (PManagerX.SHGetFileInfo(value4, 128u, out psfi, (uint)Marshal.SizeOf(typeof(PManagerX.ShellFileInfo)), 1040u) == IntPtr.Zero)
				{
					return string.Empty;
				}
				return SettingsModel2.BuildText(psfi.TypeName);
			}
			catch
			{
				return string.Empty;
			}
		});
	}

	public static bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return _cache4.GetOrAdd(value, Validate2);
	}

	public static string FormatText5(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return _cache2.GetOrAdd(value, FormatText7);
	}

	public static string FormatText6(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return _cache3.GetOrAdd(value, FormatText8);
	}

	private static string FormatText7(string value)
	{
		if (!Guid.TryParse(value, out var result))
		{
			return string.Empty;
		}
		object obj = null;
		IntPtr titlePointer = IntPtr.Zero;
		try
		{
			Type typeFromCLSID = Type.GetTypeFromCLSID(result, throwOnError: false);
			if (typeFromCLSID == null)
			{
				return string.Empty;
			}
			obj = Activator.CreateInstance(typeFromCLSID);
			if (!(obj is PManagerX.IExplorerCommandTitleProvider explorerCommandTitleProvider))
			{
				return string.Empty;
			}
			if (explorerCommandTitleProvider.GetTitle(null, out titlePointer) == 0 && !(titlePointer == IntPtr.Zero))
			{
				return SettingsModel2.BuildText(Marshal.PtrToStringUni(titlePointer));
			}
			return string.Empty;
		}
		catch (COMException)
		{
			return string.Empty;
		}
		catch (UnauthorizedAccessException)
		{
			return string.Empty;
		}
		catch (InvalidCastException)
		{
			return string.Empty;
		}
		catch (NotSupportedException)
		{
			return string.Empty;
		}
		finally
		{
			if (titlePointer != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(titlePointer);
			}
			if (obj != null && Marshal.IsComObject(obj))
			{
				Marshal.FinalReleaseComObject(obj);
			}
		}
	}

	private static bool Validate2(string value)
	{
		if (!Guid.TryParse(value, out var result))
		{
			return false;
		}
		object obj = null;
		try
		{
			Type typeFromCLSID = Type.GetTypeFromCLSID(result, throwOnError: false);
			if (typeFromCLSID == null)
			{
				return false;
			}
			obj = Activator.CreateInstance(typeFromCLSID);
			if (!(obj is PManagerX.IExplorerCommandStateProvider explorerCommandStateProvider))
			{
				return false;
			}
			int commandState;
			return explorerCommandStateProvider.GetState(null, okToBeSlow: false, out commandState) == 0 && (commandState & 2) != 0;
		}
		catch (COMException)
		{
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
		catch (InvalidCastException)
		{
			return false;
		}
		catch (NotSupportedException)
		{
			return false;
		}
		finally
		{
			if (obj != null && Marshal.IsComObject(obj))
			{
				Marshal.FinalReleaseComObject(obj);
			}
		}
	}

	private static string FormatText8(string value)
	{
		if (!Guid.TryParse(value, out var result))
		{
			return string.Empty;
		}
		object obj = null;
		IntPtr iconPointer = IntPtr.Zero;
		try
		{
			Type typeFromCLSID = Type.GetTypeFromCLSID(result, throwOnError: false);
			if (typeFromCLSID == null)
			{
				return string.Empty;
			}
			obj = Activator.CreateInstance(typeFromCLSID);
			if (!(obj is PManagerX.IExplorerCommandStateProvider explorerCommandStateProvider))
			{
				return string.Empty;
			}
			string text2;
			if (explorerCommandStateProvider.GetIcon(null, out iconPointer) == 0 && !(iconPointer == IntPtr.Zero))
			{
				string text = Marshal.PtrToStringUni(iconPointer);
				if (text != null)
				{
					text2 = text.Trim();
					if (text2 != null)
					{
						goto IL_0087;
					}
				}
				text2 = string.Empty;
				goto IL_0087;
			}
			return string.Empty;
			IL_0087:
			return Environment.ExpandEnvironmentVariables(text2);
		}
		catch (COMException)
		{
			return string.Empty;
		}
		catch (UnauthorizedAccessException)
		{
			return string.Empty;
		}
		catch (InvalidCastException)
		{
			return string.Empty;
		}
		catch (NotSupportedException)
		{
			return string.Empty;
		}
		finally
		{
			if (iconPointer != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(iconPointer);
			}
			if (obj != null && Marshal.IsComObject(obj))
			{
				Marshal.FinalReleaseComObject(obj);
			}
		}
	}

	private static string FormatText9(string value, string text)
	{
		if (!TryGetValue(value, out var text2, out var count))
		{
			return text;
		}
		string text3 = FormatText10(text2, count);
		if (string.IsNullOrWhiteSpace(text3))
		{
			return text;
		}
		if (!Validate())
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return text3;
		}
		if (!Validate3(text))
		{
			return text3;
		}
		return text;
	}

	private static string FormatText10(string value, int count)
	{
		if (!Validate())
		{
			return string.Empty;
		}
		string text = $"{value}|{count}";
		switch (UInt32Handler.CalculateValue(text))
		{
		case 286155518u:
			if (text == "fsquirt.exe|-2343")
			{
				return "Устройство Bluetooth";
			}
			goto default;
		case 36422442u:
			if (text == "shell32.dll|-52130")
			{
				return "Следующий фон";
			}
			goto default;
		case 963368377u:
			if (text == "mspaint.exe|-59414")
			{
				return "Точечный рисунок";
			}
			goto default;
		case 859050389u:
			if (text == "shell32.dll|-34575")
			{
				return "Документы";
			}
			goto default;
		case 420288649u:
			if (text == "fxsresm.dll|-120")
			{
				return "Получатель факса";
			}
			goto default;
		case 1444576499u:
			if (text == "shell32.dll|-30397")
			{
				return "Ярлык";
			}
			goto default;
		case 1427798880u:
			if (text == "shell32.dll|-30396")
			{
				return "Папку";
			}
			goto default;
		case 1747853569u:
			if (text == "shell32.dll|-30315")
			{
				return "Создать";
			}
			goto default;
		case 1706431384u:
			if (text == "display.dll|-4")
			{
				return "Параметры экрана";
			}
			goto default;
		case 1663965474u:
			if (text == "shell32.dll|-30318")
			{
				return "Ярлык";
			}
			goto default;
		case 2123497811u:
			if (text == "sendmail.dll|-4")
			{
				return "Адресат";
			}
			goto default;
		case 2060112779u:
			if (text == "wordpad.exe|-213")
			{
				return "Формат RTF";
			}
			goto default;
		case 2767378509u:
			if (text == "wab32res.dll|-10203")
			{
				return "Контакт";
			}
			goto default;
		case 2306195454u:
			if (text == "zipfldr.dll|-10194")
			{
				return "Сжатая ZIP-папка";
			}
			goto default;
		case 2205088455u:
			if (text == "zipfldr.dll|-10148")
			{
				return "Сжатая ZIP-папка";
			}
			goto default;
		case 2963921232u:
			if (text == "shell32.dll|-51920")
			{
				return "Следующий фон рабочего стола";
			}
			goto default;
		case 2783395356u:
			if (text == "sendmail.dll|-21")
			{
				return "Рабочий стол (создать ярлык)";
			}
			goto default;
		case 3330255003u:
			if (text == "themecpl.dll|-10")
			{
				return "Персонализация";
			}
			goto default;
		case 3081511660u:
			if (text == "shell32.dll|-51937")
			{
				return "Подробнее об этом изображении";
			}
			goto default;
		case 2980698851u:
			if (text == "shell32.dll|-51921")
			{
				return "Подробнее об этом фоне";
			}
			goto default;
		default:
			return string.Empty;
		}
	}

	private static bool TryGetValue(string value, out string text, out int count2)
	{
		text = string.Empty;
		count2 = 0;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text2 = Environment.ExpandEnvironmentVariables(value.Trim()).TrimStart('@').Trim('"');
		int num = text2.LastIndexOf(',');
		if (num > 0 && num < text2.Length - 1)
		{
			string path = text2.Substring(0, num).Trim().Trim('"');
			if (!int.TryParse(text2.Substring(num + 1).Trim(), out count2))
			{
				return false;
			}
			text = Path.GetFileName(path).ToLowerInvariant();
			return !string.IsNullOrWhiteSpace(text);
		}
		return false;
	}

	private static bool Validate3(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Any((char ch5) => ch5 >= 'Ѐ' && ch5 <= 'ӿ');
		}
		return false;
	}

	private static bool Validate4()
	{
		try
		{
			return IsValidCultureInfo(CultureInfo.GetCultureInfo(PManagerX.GetUserDefaultUILanguage()));
		}
		catch (CultureNotFoundException)
		{
			return IsValidCultureInfo(CultureInfo.InstalledUICulture);
		}
	}

	private static bool IsValidCultureInfo(CultureInfo formatProvider)
	{
		string text;
		if (formatProvider != null)
		{
			text = formatProvider.Name;
			if (text != null)
			{
				goto IL_0015;
			}
		}
		text = string.Empty;
		goto IL_0015;
		IL_0015:
		return text.StartsWith("ru", StringComparison.OrdinalIgnoreCase);
	}
}
