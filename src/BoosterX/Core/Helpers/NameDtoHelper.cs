using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;

namespace BoosterX.Core;

internal static class NameDtoHelper
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public CancellationToken CancellationToken;

		public Regex[] RegexArray;

		public DateTime? Timestamp;

		public Dictionary<string, FileInfo> Cache;
	}

	internal sealed class SubEntry
	{
		public CancellationToken CancellationToken;
	}

	internal static IReadOnlyList<string> ResolveString(NameDto2 nameDto2)
	{
		return ResolveStringNameDto2(nameDto2, CancellationToken.None);
	}

	internal static IReadOnlyList<string> ResolveStringNameDto2(NameDto2 nameDto2, CancellationToken cancellationToken)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		IEnumerable<string> enumerable = nameDto2?.Paths;
		foreach (string item in enumerable ?? Enumerable.Empty<string>())
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (string.IsNullOrWhiteSpace(item))
			{
				continue;
			}
			string text = Environment.ExpandEnvironmentVariables(item.Replace("%username%", Environment.UserName));
			if (text.StartsWith("?:\\", StringComparison.Ordinal))
			{
				DriveInfo[] drives = DriveInfo.GetDrives();
				foreach (DriveInfo driveInfo in drives)
				{
					cancellationToken.ThrowIfCancellationRequested();
					try
					{
						if (driveInfo.IsReady && driveInfo.DriveType == DriveType.Fixed)
						{
							AddEntry(hashSet, text.Replace("?:\\", driveInfo.RootDirectory.FullName), cancellationToken);
						}
					}
					catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
					{
						throw;
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("Failed to inspect cleanup drive: " + driveInfo.Name, exception);
					}
				}
			}
			else
			{
				AddEntry(hashSet, text, cancellationToken);
			}
		}
		return hashSet.ToList();
	}

	internal static IReadOnlyList<string> ResolveString2(NameDto2 nameDto2)
	{
		return ResolveString3(nameDto2, CancellationToken.None);
	}

	internal static IReadOnlyList<string> ResolveString3(NameDto2 nameDto2, CancellationToken cancellationToken)
	{
		return ResolveFileInfo(nameDto2, cancellationToken).Select((FileInfo fileInfo14) => fileInfo14.FullName).ToList();
	}

	internal static IReadOnlyList<FileInfo> ResolveFileInfo(NameDto2 nameDto2, CancellationToken cancellationToken)
	{
		Dictionary<string, FileInfo> dictionary = new Dictionary<string, FileInfo>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in ResolveStringNameDto2(nameDto2, cancellationToken))
		{
			cancellationToken.ThrowIfCancellationRequested();
			foreach (FileInfo item2 in ResolveFileInfoNameDto2(nameDto2, item, cancellationToken))
			{
				dictionary[item2.FullName] = item2;
			}
		}
		return dictionary.Values.ToList();
	}

	internal static long CalculateValue(IEnumerable<NameDto2> items)
	{
		long num = 0L;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (NameDto2 item in items ?? Enumerable.Empty<NameDto2>())
		{
			try
			{
				foreach (FileInfo item2 in ResolveFileInfo(item, CancellationToken.None))
				{
					if (hashSet.Add(item2.FullName))
					{
						try
						{
							num += item2.Length;
						}
						catch (IOException ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
						{
						}
						catch (Exception exception)
						{
							AppLogger.WarnString($"Failed to get cleanup file size: {item2}", exception);
						}
					}
				}
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("Failed to calculate cleanup rule size: " + item?.Name, exception2);
			}
		}
		return num;
	}

	internal static IReadOnlyList<string> ResolveString4(NameDto2 nameDto2, string text)
	{
		return ResolveString5(nameDto2, text, CancellationToken.None);
	}

	internal static IReadOnlyList<string> ResolveString5(NameDto2 nameDto2, string text, CancellationToken cancellationToken)
	{
		return ResolveFileInfoNameDto2(nameDto2, text, cancellationToken).Select((FileInfo fileInfo15) => fileInfo15.FullName).ToList();
	}

	internal static IReadOnlyList<FileInfo> ResolveFileInfoNameDto2(NameDto2 nameDto2, string text, CancellationToken cancellationToken)
	{
		LocalClosure localClosure = default(LocalClosure);
		localClosure.CancellationToken = cancellationToken;
		localClosure.Cache = new Dictionary<string, FileInfo>(StringComparer.OrdinalIgnoreCase);
		if (nameDto2 != null && !string.IsNullOrWhiteSpace(text))
		{
			localClosure.Timestamp = ((nameDto2.MinAgeDays > 0) ? new DateTime?(DateTime.UtcNow.AddDays(-nameDto2.MinAgeDays)) : null);
			localClosure.RegexArray = (nameDto2.ExcludePatterns ?? new List<string>()).Where((string value16) => !string.IsNullOrWhiteSpace(value16)).Select(ResolveRegex).ToArray();
			string[] array = (string.IsNullOrWhiteSpace(nameDto2.SearchPattern) ? "*" : nameDto2.SearchPattern).Split('|').Select((string value17) => (!(value17.Trim() == "*.*")) ? value17.Trim() : "*").Where((string value18) => value18.Length > 0)
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.ToArray();
			if (File.Exists(text))
			{
				ApplyFileInfo(new FileInfo(text), ref localClosure);
				return localClosure.Cache.Values.ToList();
			}
			if (!Directory.Exists(text))
			{
				return localClosure.Cache.Values.ToList();
			}
			foreach (string item in ResolveString8(text, nameDto2.IncludeInsideFolders, localClosure.CancellationToken))
			{
				localClosure.CancellationToken.ThrowIfCancellationRequested();
				string[] array2 = array;
				foreach (string searchPattern in array2)
				{
					localClosure.CancellationToken.ThrowIfCancellationRequested();
					try
					{
						foreach (FileInfo item2 in new DirectoryInfo(item).EnumerateFiles(searchPattern))
						{
							localClosure.CancellationToken.ThrowIfCancellationRequested();
							ApplyFileInfo(item2, ref localClosure);
						}
					}
					catch (OperationCanceledException) when (localClosure.CancellationToken.IsCancellationRequested)
					{
						throw;
					}
					catch (IOException ex2) when (ex2 is FileNotFoundException || ex2 is DirectoryNotFoundException)
					{
					}
					catch (Exception)
					{
					}
				}
			}
			return localClosure.Cache.Values.ToList();
		}
		return localClosure.Cache.Values.ToList();
	}

	internal static void DeletePath(NameDto2 nameDto2)
	{
		if (nameDto2 == null || !nameDto2.DeleteEmptyDirectories)
		{
			return;
		}
		foreach (string text in ResolveString(nameDto2))
		{
			foreach (string item in ResolveString7(text, flag: true).Where((string value21) => !string.Equals(value21, text, StringComparison.OrdinalIgnoreCase)).OrderByDescending((string value19) => value19.Length))
			{
				try
				{
					if (!Directory.EnumerateFileSystemEntries(item).Any())
					{
						Directory.Delete(item, recursive: false);
					}
				}
				catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
				{
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("Failed to delete empty cleanup directory: " + item, exception);
				}
			}
		}
	}

	internal static bool IsValidNameDto2(NameDto2 nameDto2)
	{
		if (nameDto2 == null)
		{
			return false;
		}
		int build = Environment.OSVersion.Version.Build;
		if (nameDto2.MinimumWindowsBuild > 0 && build < nameDto2.MinimumWindowsBuild)
		{
			return false;
		}
		if (nameDto2.MaximumWindowsBuild > 0)
		{
			return build <= nameDto2.MaximumWindowsBuild;
		}
		return true;
	}

	private static void AddEntry(ISet<string> set, string text, CancellationToken cancellationToken)
	{
		try
		{
			foreach (string item in ResolveString6(text, cancellationToken))
			{
				cancellationToken.ThrowIfCancellationRequested();
				set.Add(Path.GetFullPath(item).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			throw;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to resolve cleanup path: " + text, exception);
		}
	}

	private static IEnumerable<string> ResolveString6(string value, CancellationToken cancellationToken)
	{
		SubEntry subEntry2 = new SubEntry();
		subEntry2.CancellationToken = cancellationToken;
		subEntry2.CancellationToken.ThrowIfCancellationRequested();
		if (value.IndexOf('*') < 0 && value.IndexOf('?') < 0)
		{
			return new string[1] { value };
		}
		string pathRoot = Path.GetPathRoot(value);
		if (string.IsNullOrWhiteSpace(pathRoot))
		{
			return Array.Empty<string>();
		}
		IEnumerable<string> enumerable = new string[1] { pathRoot };
		string[] array = value.Substring(pathRoot.Length).Split(new char[2]
		{
			Path.DirectorySeparatorChar,
			Path.AltDirectorySeparatorChar
		}, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			SubEntry subEntry = subEntry2;
			string text = array[i];
			subEntry.CancellationToken.ThrowIfCancellationRequested();
			enumerable = ((text.IndexOf('*') >= 0 || text.IndexOf('?') >= 0) ? enumerable.SelectMany(delegate(string value10)
			{
				subEntry.CancellationToken.ThrowIfCancellationRequested();
				if (!Directory.Exists(value10))
				{
					return Enumerable.Empty<string>();
				}
				try
				{
					return Directory.EnumerateDirectories(value10, text, SearchOption.TopDirectoryOnly).ToList();
				}
				catch (IOException ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
				{
					return Enumerable.Empty<string>();
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("Failed to expand cleanup path: " + value10 + "\\" + text, exception);
					return Enumerable.Empty<string>();
				}
			}).ToList() : enumerable.Select((string value11) => Path.Combine(value11, text)).ToList());
		}
		return enumerable;
	}

	private static IEnumerable<string> ResolveString7(string value, bool flag)
	{
		return ResolveString8(value, flag, CancellationToken.None);
	}

	private static IEnumerable<string> ResolveString8(string value, bool flag, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (!Directory.Exists(value))
		{
			yield break;
		}
		Stack<string> stack = new Stack<string>();
		stack.Push(value);
		while (stack.Count > 0)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = stack.Pop();
			yield return text;
			if (!flag)
			{
				continue;
			}
			try
			{
				foreach (DirectoryInfo item in new DirectoryInfo(text).EnumerateDirectories())
				{
					cancellationToken.ThrowIfCancellationRequested();
					try
					{
						if ((item.Attributes & FileAttributes.ReparsePoint) == 0)
						{
							stack.Push(item.FullName);
						}
					}
					catch (IOException ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
					{
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("Failed to inspect cleanup directory: " + item.FullName, exception);
					}
				}
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				throw;
			}
			catch (IOException ex3) when (ex3 is FileNotFoundException || ex3 is DirectoryNotFoundException)
			{
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("Failed to enumerate cleanup directory: " + text, exception2);
			}
		}
	}

	private static Regex ResolveRegex(string value)
	{
		string str = Environment.ExpandEnvironmentVariables(value.Replace("%username%", Environment.UserName));
		return new Regex("^" + Regex.Escape(str).Replace("\\*", ".*").Replace("\\?", ".") + "$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}

	internal static void ApplyFileInfo(FileInfo fileInfo, ref LocalClosure localClosure)
	{
		localClosure.CancellationToken.ThrowIfCancellationRequested();
		try
		{
			string text = fileInfo.FullName;
			if (!localClosure.RegexArray.Any((Regex regex23) => regex23.IsMatch(text)) && (!localClosure.Timestamp.HasValue || !(fileInfo.LastWriteTimeUtc > localClosure.Timestamp.Value)))
			{
				localClosure.Cache[text] = fileInfo;
			}
		}
		catch (IOException ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString($"Failed to inspect cleanup file: {fileInfo}", exception);
		}
	}
}
