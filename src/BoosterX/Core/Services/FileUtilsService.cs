using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using PIManagerX;
using TsudaKageyu;

namespace BoosterX.Core;

internal sealed class FileUtilsService
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static readonly SemaphoreSlim _semaphore2 = new SemaphoreSlim(1, 1);

	private static BitmapSource _bitmapSource = null;

	private static readonly SemaphoreSlim _semaphore3 = new SemaphoreSlim(1, 1);

	public static bool MatchPattern(string value)
	{
		if (new Regex("[" + Regex.Escape(new string(Path.GetInvalidPathChars())) + "]").IsMatch(value))
		{
			return false;
		}
		return !Regex.IsMatch(value, "([\\*\\?\\|\\\\/<>:]+)|([\\. ]+$)|^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(\\.|$)", RegexOptions.IgnoreCase);
	}

	public static void RunAction(string value, string text)
	{
		FileInfo fileInfo = new FileInfo(value);
		fileInfo.MoveTo(fileInfo.Directory.FullName + "\\" + text);
	}

	public static string FormatText(string value, string text)
	{
		string[] files = Directory.GetFiles(value);
		int num = 0;
		string text2;
		while (true)
		{
			if (num < files.Length)
			{
				text2 = files[num];
				if (text2.Split('\\').Last().Contains(text))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return text2;
	}

	public static string FormatTextString(string value, string text)
	{
		string[] directories = Directory.GetDirectories(value);
		int num = 0;
		string text2;
		while (true)
		{
			if (num < directories.Length)
			{
				text2 = directories[num];
				if (text2.Split('\\').Last().Contains(text))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return text2;
	}

	public static void CleanupResources(string value, string text, string text2, string text3, bool flag4)
	{
		using (Stream stream = Assembly.GetCallingAssembly().GetManifestResourceStream(value + "." + ((text2 == string.Empty) ? string.Empty : (text2 + ".")) + text3))
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			try
			{
				FileStream fileStream = new FileStream(text + "\\" + text3, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);
				try
				{
					BinaryWriter binaryWriter = new BinaryWriter(fileStream);
					try
					{
						binaryWriter.Write(binaryReader.ReadBytes((int)stream.Length));
					}
					finally
					{
						((IDisposable)binaryWriter).Dispose();
					}
				}
				finally
				{
					((IDisposable)fileStream).Dispose();
				}
			}
			finally
			{
				((IDisposable)binaryReader).Dispose();
			}
		}
		if (flag4)
		{
			string path = Path.Combine(text, text3);
			File.SetAttributes(path, File.GetAttributes(path) | FileAttributes.Hidden);
		}
	}

	public static BitmapImage UpdateUi(string value)
	{
		try
		{
			BitmapImage bitmapImage = null;
			Application.Current.Dispatcher.Invoke(delegate
			{
				bitmapImage = new BitmapImage(new Uri(value));
			});
			return bitmapImage;
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
			return new BitmapImage();
		}
	}

	public static async Task<BitmapSource> UpdateUiAsync(string value)
	{
		await _semaphore.WaitAsync();
		string text = null;
		try
		{
			if (value.IsNullOrEmptyOrLiteralNull())
			{
				return UpdateUi2();
			}
			text = FormatText2(value.StripCommandLineArguments());
			if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
			{
				IconExtractor iconExtractor = new IconExtractor(text);
				_ = iconExtractor.FileName;
				Icon[] allIcons = iconExtractor.GetAllIcons();
				if (allIcons != null && allIcons.Length != 0)
				{
					Icon[] array = null;
					try
					{
						array = allIcons[0].Split();
						if (array != null && array.Length != 0)
						{
							Exception ex = null;
							foreach (Icon item in array.OrderByDescending((Icon icon13) => icon13.Width * icon13.Height))
							{
								try
								{
									using Bitmap bitmap = IconUtil.ToBitmap(item);
									IntPtr handle = bitmap.GetHbitmap();
									try
									{
										BitmapSource bitmapSource = null;
										Application.Current.Dispatcher.Invoke(delegate
										{
											bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(handle, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
											bitmapSource.Freeze();
										});
										return bitmapSource;
									}
									finally
									{
										PManagerX.DeleteGdiObject(handle);
									}
								}
								catch (Exception ex2)
								{
									ex = ex2;
								}
							}
							if (ex != null)
							{
								AppLogger.WarnString("[FileUtils] Failed to convert icons from '" + text + "', falling back to default", ex);
							}
							return UpdateUi2();
						}
						return UpdateUi2();
					}
					finally
					{
						foreach (Icon item2 in (array ?? Array.Empty<Icon>()).Concat(allIcons).Where((Icon icon14) => icon14 != null).Distinct())
						{
							item2.Dispose();
						}
					}
				}
				return UpdateUi2();
			}
			return UpdateUi2();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FileUtils] Failed to get exe icon from '" + (text ?? value) + "', falling back to default", exception);
			return UpdateUi2();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	internal static string FormatText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = Environment.ExpandEnvironmentVariables(value.Trim().Trim('"')).Replace('/', '\\');
		if (!text.StartsWith("\\??\\Volume{", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("\\??\\GLOBALROOT\\", StringComparison.OrdinalIgnoreCase))
		{
			if (text.StartsWith("\\??\\UNC\\", StringComparison.OrdinalIgnoreCase))
			{
				text = "\\\\" + text.Substring(8);
			}
			else if (text.StartsWith("\\??\\", StringComparison.Ordinal))
			{
				text = text.Substring(4);
			}
			else if (text.StartsWith("\\\\?\\UNC\\", StringComparison.OrdinalIgnoreCase))
			{
				text = "\\\\" + text.Substring(8);
			}
			else if (text.StartsWith("\\\\?\\", StringComparison.Ordinal) && text.Length >= 7 && char.IsLetter(text[4]) && text[5] == ':')
			{
				text = text.Substring(4);
			}
			else if (text.StartsWith("\\DosDevices\\UNC\\", StringComparison.OrdinalIgnoreCase))
			{
				text = "\\\\" + text.Substring(16);
			}
			else if (text.StartsWith("\\DosDevices\\", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(12);
			}
			else if (!text.StartsWith("\\GLOBAL??\\Volume{", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("\\GLOBAL??\\GLOBALROOT\\", StringComparison.OrdinalIgnoreCase))
			{
				if (text.StartsWith("\\GLOBAL??\\UNC\\", StringComparison.OrdinalIgnoreCase))
				{
					text = "\\\\" + text.Substring(14);
				}
				else if (text.StartsWith("\\GLOBAL??\\", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(10);
				}
			}
			else
			{
				text = "\\\\?\\" + text.Substring(10);
			}
		}
		else
		{
			text = "\\\\?\\" + text.Substring(4);
		}
		text = FormatText3(text);
		if (text.StartsWith("\\Device\\Mup\\", StringComparison.OrdinalIgnoreCase))
		{
			text = "\\\\" + text.Substring(12).TrimStart('\\');
		}
		else if (text.StartsWith("\\Device\\LanmanRedirector\\", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = text.Substring(25).TrimStart('\\');
			if (text2.StartsWith(";", StringComparison.Ordinal))
			{
				int num = text2.IndexOf('\\');
				text2 = ((num >= 0) ? text2.Substring(num + 1) : string.Empty);
			}
			text = (string.IsNullOrWhiteSpace(text2) ? string.Empty : ("\\\\" + text2));
		}
		else if (text.StartsWith("\\Device\\", StringComparison.OrdinalIgnoreCase))
		{
			text = FormatText4(text);
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		try
		{
			return text.StartsWith("\\\\?\\", StringComparison.Ordinal) ? text : Path.GetFullPath(text);
		}
		catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
		{
			return text;
		}
	}

	private static string FormatText3(string value)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		if (string.IsNullOrWhiteSpace(folderPath))
		{
			return value;
		}
		string text = value.TrimStart('\\');
		if (text.StartsWith("SystemRoot\\", StringComparison.OrdinalIgnoreCase))
		{
			return Path.Combine(folderPath, text.Substring(11));
		}
		if (text.StartsWith("Windows\\", StringComparison.OrdinalIgnoreCase))
		{
			string pathRoot = Path.GetPathRoot(folderPath);
			if (!string.IsNullOrWhiteSpace(pathRoot))
			{
				return Path.Combine(pathRoot, text);
			}
			return value;
		}
		if (!text.StartsWith("System32\\", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("SysWOW64\\", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("System\\", StringComparison.OrdinalIgnoreCase))
		{
			return value;
		}
		return Path.Combine(folderPath, text);
	}

	private static string FormatText4(string value)
	{
		string text = null;
		string text2 = null;
		string[] logicalDrives = Environment.GetLogicalDrives();
		for (int i = 0; i < logicalDrives.Length; i++)
		{
			string text3 = logicalDrives[i].TrimEnd('\\');
			string[] dosDeviceTargets = PManagerX.GetDosDeviceTargets(text3);
			foreach (string text4 in dosDeviceTargets)
			{
				if (value.StartsWith(text4, StringComparison.OrdinalIgnoreCase) && (value.Length <= text4.Length || value[text4.Length] == '\\') && (text == null || text4.Length > text.Length))
				{
					text = text4;
					text2 = text3;
				}
			}
		}
		if (text != null)
		{
			return text2 + value.Substring(text.Length);
		}
		return value;
	}

	public static async Task<BitmapImage> UpdateUiAsyncString(string value)
	{
		await _semaphore2.WaitAsync();
		try
		{
			return Application.Current.Dispatcher.Invoke(delegate
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.UriSource = new Uri(value, UriKind.RelativeOrAbsolute);
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				return bitmapImage;
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FileUtils] Failed to load bitmap from file", exception);
			return null;
		}
		finally
		{
			_semaphore2.Release();
		}
	}

	public static BitmapSource UpdateUi2()
	{
		if (_bitmapSource != null)
		{
			return _bitmapSource;
		}
		try
		{
			BitmapSource bitmapSource = null;
			Process currentProcess = Process.GetCurrentProcess();
			Icon icon = Icon.ExtractAssociatedIcon(currentProcess.MainModule.FileName);
			Application.Current.Dispatcher.Invoke(delegate
			{
				bitmapSource = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
			});
			_bitmapSource = bitmapSource;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FileUtils] Failed to get BX icon, using empty bitmap", exception);
			Application.Current.Dispatcher.Invoke(delegate
			{
				_bitmapSource = new BitmapImage();
			});
		}
		return _bitmapSource;
	}

	public static string FormatText5(string value)
	{
		PManagerX.ShellLink shellLink = new PManagerX.ShellLink();
		((PManagerX.IPersistFile)shellLink).Load(value, 0u);
		StringBuilder stringBuilder = new StringBuilder(260);
		PManagerX.WIN32_FIND_DATAW pfd = default(PManagerX.WIN32_FIND_DATAW);
		((PManagerX.IShellLink)shellLink).GetPath(stringBuilder, stringBuilder.Capacity, out pfd, (PManagerX.SLGP_FLAGS)0);
		return stringBuilder.ToString();
	}

	public static void DeletePath(bool enabled, string text, string text2, string text3)
	{
		try
		{
			string[] array = File.ReadAllLines(text3);
			int num = 0;
			if (enabled)
			{
				string[] array2 = array;
				for (int i = 0; i < array2.Length && !(array2[i] == text); i++)
				{
					num++;
				}
			}
			else
			{
				string[] array2 = array;
				for (int i = 0; i < array2.Length && !array2[i].Contains(text); i++)
				{
					num++;
				}
			}
			array[num] = text2;
			File.Delete(text3);
			FileStream fileStream = new FileStream(text3, FileMode.Create);
			try
			{
				StreamWriter streamWriter = new StreamWriter(fileStream);
				try
				{
					string[] array2 = array;
					foreach (string value in array2)
					{
						streamWriter.WriteLine(value);
					}
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FileUtils] Failed to change line in file", exception);
		}
	}

	public static void DeletePathInt32(int value, string text, string text2)
	{
		try
		{
			string[] array = File.ReadAllLines(text2);
			array[value] = text;
			File.Delete(text2);
			FileStream fileStream = new FileStream(text2, FileMode.Create);
			try
			{
				StreamWriter streamWriter = new StreamWriter(fileStream);
				try
				{
					string[] array2 = array;
					foreach (string value2 in array2)
					{
						streamWriter.WriteLine(value2);
					}
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FileUtils] Failed to change line by number in file", exception);
		}
	}

	public static void DeletePathBoolean(bool enabled, string text, string text2)
	{
		try
		{
			string[] array = File.ReadAllLines(text2);
			int num = 0;
			if (enabled)
			{
				string[] array2 = array;
				for (int i = 0; i < array2.Length && !(array2[i] == text); i++)
				{
					num++;
				}
			}
			else
			{
				string[] array2 = array;
				for (int i = 0; i < array2.Length && !array2[i].Contains(text); i++)
				{
					num++;
				}
			}
			File.Delete(text2);
			FileStream fileStream = new FileStream(text2, FileMode.Create);
			try
			{
				StreamWriter streamWriter = new StreamWriter(fileStream);
				try
				{
					for (int j = 0; j < array.Length; j++)
					{
						if (j != num)
						{
							streamWriter.WriteLine(array[j]);
						}
					}
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FileUtils] Failed to delete line in file", exception);
		}
	}

	public static long CalculateValue(List<string> items, string text, bool flag2)
	{
		long num = 0L;
		if (items != null && items.Count != 0)
		{
			text = (string.IsNullOrWhiteSpace(text) ? "*" : text);
			try
			{
				foreach (string item in items)
				{
					if (string.IsNullOrWhiteSpace(item))
					{
						continue;
					}
					if (item.StartsWith("?:\\"))
					{
						DriveInfo[] drives = DriveInfo.GetDrives();
						foreach (DriveInfo driveInfo in drives)
						{
							num += CalculateValueString(item.Replace("?:\\", driveInfo.Name), text, flag2);
						}
					}
					else
					{
						num += CalculateValueString(item, text, flag2);
					}
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to calculate directory files size", exception);
			}
			return num;
		}
		return num;
	}

	private static long CalculateValueDirectoryInfo(DirectoryInfo directoryInfo, string[] values)
	{
		long num = 0L;
		Stack<DirectoryInfo> stack = new Stack<DirectoryInfo>();
		Regex[] array = (values ?? Array.Empty<string>()).Where((string value16) => !string.IsNullOrWhiteSpace(value16)).Select((string value17) => new Regex("^" + Regex.Escape(value17).Replace("\\*", ".*").Replace("\\?", ".") + "$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant)).ToArray();
		stack.Push(directoryInfo);
		while (stack.Count > 0)
		{
			DirectoryInfo directoryInfo2 = stack.Pop();
			FileSystemInfo[] fileSystemInfos;
			try
			{
				fileSystemInfos = directoryInfo2.GetFileSystemInfos();
			}
			catch (UnauthorizedAccessException)
			{
				AppLogger.Info("[FileUtils] Skipped inaccessible directory: " + directoryInfo2.FullName);
				continue;
			}
			catch (DirectoryNotFoundException)
			{
				continue;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[FileUtils] Failed to enumerate directory " + directoryInfo2.FullName, exception);
				continue;
			}
			FileSystemInfo[] array2 = fileSystemInfos;
			foreach (FileSystemInfo fileSystemInfo in array2)
			{
				if (fileSystemInfo is DirectoryInfo directoryInfo3)
				{
					if ((directoryInfo3.Attributes & FileAttributes.ReparsePoint) == 0)
					{
						stack.Push(directoryInfo3);
					}
					continue;
				}
				FileInfo fileInfo = fileSystemInfo as FileInfo;
				if (fileInfo != null && (array.Length == 0 || array.Any((Regex regex2) => regex2.IsMatch(fileInfo.Name))))
				{
					try
					{
						num += fileInfo.Length;
					}
					catch (Exception exception2)
					{
						AppLogger.WarnString("[FileUtils] Failed to get file size for " + fileInfo.FullName, exception2);
					}
				}
			}
		}
		return num;
	}

	public static long CalculateValueString(string value, string text, bool flag2)
	{
		long num = 0L;
		if (string.IsNullOrWhiteSpace(value))
		{
			return num;
		}
		text = (string.IsNullOrWhiteSpace(text) ? "*" : text);
		string[] values = text.Split('|');
		try
		{
			string text2 = value.Replace("%username%", Environment.UserName);
			if (Directory.Exists(text2))
			{
				if (flag2)
				{
					num = CalculateValueDirectoryInfo(new DirectoryInfo(text2), values);
				}
				else
				{
					foreach (string item in ResolveString(text2, text))
					{
						try
						{
							num += new FileInfo(item).Length;
						}
						catch (Exception exception)
						{
							AppLogger.WarnString("[FileUtils] Failed to get file size", exception);
						}
					}
				}
			}
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[FileUtils] Failed to calculate directory files size in GetDirectoryFilesSize2", exception2);
		}
		return num;
	}

	private static List<string> ResolveString(string value, string text)
	{
		HashSet<string> hashSet = new HashSet<string>();
		text = (string.IsNullOrWhiteSpace(text) ? "*" : text);
		string[] array = text.Split('|');
		foreach (string text2 in array)
		{
			try
			{
				string[] files = Directory.GetFiles(value, text2.Trim());
				foreach (string item in files)
				{
					hashSet.Add(item);
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[FileUtils] Failed to add files from directory\n" + value + "\n" + text2, exception);
			}
		}
		return hashSet.ToList();
	}

	public static string ReadRegistryValue(string value)
	{
		string text = string.Empty;
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\Shell\\MuiCache");
			string[] valueNames = registryKey.GetValueNames();
			foreach (string text2 in valueNames)
			{
				if (text2.Contains(value.Split('\\').Last()) && text2.Contains("FriendlyAppName"))
				{
					text = registryKey.GetValue(text2).ToString();
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to get exe name from MuiCache registry", exception);
		}
		if (text == string.Empty || text == null)
		{
			try
			{
				text = FileVersionInfo.GetVersionInfo(value).ProductName;
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("[FileUtils] Failed to get exe name from version info", exception2);
			}
		}
		if (text == string.Empty || text == null)
		{
			try
			{
				string[] valueNames = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall").GetSubKeyNames();
				foreach (string text3 in valueNames)
				{
					RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\" + text3);
					if (value.Contains(registryKey2.GetValue("InstallLocation").ToString().Replace('/', '\\')))
					{
						text = registryKey2.GetValue("DisplayName").ToString();
					}
				}
			}
			catch (Exception exception3)
			{
				AppLogger.WarnString("Failed to get exe name from uninstall registry", exception3);
			}
		}
		if (text == string.Empty || text == null)
		{
			text = value.Split('\\').Last();
		}
		return text;
	}

	public static void RunSynchronized(string value, string text, Encoding encoding)
	{
		_semaphore3.Wait();
		try
		{
			Encoding encoding2 = encoding ?? new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			if (!File.Exists(value))
			{
				FileSecurity fileSecurity = new FileSecurity();
				fileSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, AccessControlType.Allow));
				using (File.Create(value, 1024, FileOptions.None, fileSecurity))
				{
				}
			}
			FileStream fileStream2 = new FileStream(value, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
			try
			{
				StreamWriter streamWriter = new StreamWriter(fileStream2, encoding2);
				try
				{
					streamWriter.WriteLine(text);
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
			finally
			{
				((IDisposable)fileStream2).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FileUtils] Failed to write to file", exception);
		}
		finally
		{
			_semaphore3.Release();
		}
	}

	public static void CleanupResourcesString(string value, string text, Encoding encoding)
	{
		Encoding encoding2 = encoding ?? Encoding.Default;
		try
		{
			if (!File.Exists(value))
			{
				FileSecurity fileSecurity = new FileSecurity();
				fileSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, AccessControlType.Allow));
				using (File.Create(value, 1024, FileOptions.None, fileSecurity))
				{
				}
			}
			FileStream fileStream2 = new FileStream(value, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
			try
			{
				StreamWriter streamWriter = new StreamWriter(fileStream2, encoding2);
				try
				{
					streamWriter.WriteLine(text);
				}
				finally
				{
					((IDisposable)streamWriter).Dispose();
				}
			}
			finally
			{
				((IDisposable)fileStream2).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FileUtils] Failed to rewrite file", exception);
		}
	}

	public static void RunActionString(string value)
	{
		ProcessUtilsHelper.LaunchProcess3("takeown /f \"" + value + "\"");
		ProcessUtilsHelper.LaunchProcess3("icacls \"" + value + "\" /grant *S-1-5-32-544:F");
	}
}
