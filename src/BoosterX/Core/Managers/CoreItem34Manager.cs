using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal class CoreItem34Manager : ICoreItem34Provider
{
	private static readonly CoreItem34Manager _coreItem34Manager = new CoreItem34Manager();

	private readonly CoreItem34 _coreItem34 = new CoreItem34();

	public static CoreItem34Manager GetInstance()
	{
		return _coreItem34Manager;
	}

	[SpecialName]
	[CompilerGenerated]
	public CoreItem34 GetCoreItem34()
	{
		return _coreItem34;
	}

	CoreItem34 ICoreItem34Provider.GetCoreItem34()
	{

		return this.GetCoreItem34();
	}

	public AbsolutePath ResolveAbsolutePath(ProgramFilesX86DirectoryMode input)
	{
		return input switch
		{
			ProgramFilesX86DirectoryMode.ProgramFilesX86Directory => CreateAbsolutePath(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)),
			ProgramFilesX86DirectoryMode.LocalApplicationDataDirectory => CreateAbsolutePath(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)),
			ProgramFilesX86DirectoryMode.CommonApplicationDataDirectory => CreateAbsolutePath(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)),
			ProgramFilesX86DirectoryMode.HomeDirectory => CreateAbsolutePath(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)),
			ProgramFilesX86DirectoryMode.XDG_CONFIG_HOME => CreateAbsolutePath(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)),
			_ => throw new ArgumentOutOfRangeException("knownPath", input, null),
		};
	}

	AbsolutePath ICoreItem34Provider.ResolveAbsolutePath(ProgramFilesX86DirectoryMode input)
	{

		return this.ResolveAbsolutePath(input);
	}

	public AbsolutePath CreateAbsolutePath(string value)
	{
		return new AbsolutePath(Path.GetFullPath(value), this);
	}

	AbsolutePath ICoreItem34Provider.CreateAbsolutePath(string value)
	{

		return this.CreateAbsolutePath(value);
	}

	public bool IsValidAbsolutePath(AbsolutePath absolutePath)
	{
		return Directory.Exists(absolutePath.GetText());
	}

	bool ICoreItem34Provider.IsValidAbsolutePath(AbsolutePath absolutePath)
	{

		return this.IsValidAbsolutePath(absolutePath);
	}

	public bool IsValidAbsolutePath2(AbsolutePath absolutePath)
	{
		return File.Exists(absolutePath.GetText());
	}

	bool ICoreItem34Provider.IsValidAbsolutePath2(AbsolutePath absolutePath)
	{

		return this.IsValidAbsolutePath2(absolutePath);
	}

	public IEnumerable<AbsolutePath> CreateAbsolutePath2(AbsolutePath absolutePath, string text, bool flag2 = false)
	{
		SearchOption searchOption = (flag2 ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
		if (!Directory.Exists(absolutePath.GetText()))
		{
			yield break;
		}
		foreach (string item in Directory.EnumerateFiles(absolutePath.GetText(), text, searchOption))
		{
			yield return CreateAbsolutePath(item);
		}
	}

	IEnumerable<AbsolutePath> ICoreItem34Provider.CreateAbsolutePath2(AbsolutePath absolutePath, string text, bool flag2 = false)
	{

		return this.CreateAbsolutePath2(absolutePath, text, flag2);
	}

	public IEnumerable<AbsolutePath> CreateAbsolutePath3(AbsolutePath absolutePath, string text = "*", bool flag2 = false)
	{
		SearchOption searchOption = (flag2 ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
		if (!Directory.Exists(absolutePath.GetText()))
		{
			yield break;
		}
		foreach (string item in Directory.EnumerateDirectories(absolutePath.GetText(), text, searchOption))
		{
			yield return CreateAbsolutePath(item);
		}
	}

	IEnumerable<AbsolutePath> ICoreItem34Provider.CreateAbsolutePath3(AbsolutePath absolutePath, string text = "*", bool flag2 = false)
	{

		return this.CreateAbsolutePath3(absolutePath, text, flag2);
	}

	public IEnumerable<AbsolutePath> GetAbsolutePath()
	{
		return DriveInfo.GetDrives().Where((DriveInfo driveInfo21) => driveInfo21.IsReady).Select(ResolveAbsolutePathDriveInfo);
	}

	IEnumerable<AbsolutePath> ICoreItem34Provider.GetAbsolutePath()
	{

		return this.GetAbsolutePath();
	}

	public Stream ResolveStream(AbsolutePath absolutePath)
	{
		return File.OpenRead(absolutePath.GetText());
	}

	Stream ICoreItem34Provider.ResolveStream(AbsolutePath absolutePath)
	{

		return this.ResolveStream(absolutePath);
	}

	public ICoreItem34Provider GetICoreItem34Provider(IEnumerable<(AbsolutePath, AbsolutePath)> items, IEnumerable<(ProgramFilesX86DirectoryMode, AbsolutePath)> items2, bool flag2 = false)
	{
		return this;
	}

	ICoreItem34Provider ICoreItem34Provider.GetICoreItem34Provider(IEnumerable<(AbsolutePath, AbsolutePath)> items, IEnumerable<(ProgramFilesX86DirectoryMode, AbsolutePath)> items2, bool flag2 = false)
	{

		return this.GetICoreItem34Provider(items, items2, flag2);
	}

	private AbsolutePath ResolveAbsolutePathDriveInfo(DriveInfo driveInfo)
	{
		return CreateAbsolutePath(driveInfo.RootDirectory.FullName);
	}
}
