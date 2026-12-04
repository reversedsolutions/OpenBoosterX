using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class StartupProfileService
{
	private static readonly string _name = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "BoosterX", "AmdPboStartup");

	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	internal StartupProfileService(string value = null)
	{
		_text = (string.IsNullOrWhiteSpace(value) ? GetString() : Path.GetFullPath(value));
		_text2 = Path.Combine(GetText(), "startup-profile.json");
		_text3 = Path.Combine(GetText(), "startup-journal.json");
	}

	internal static string GetString()
	{
		return _name;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal string GetText3()
	{
		return _text3;
	}

	internal bool Matches()
	{
		return string.Equals(GetText(), GetString(), StringComparison.OrdinalIgnoreCase);
	}

	internal void EnsureDirectory()
	{
		if (Matches())
		{
			Directory.CreateDirectory(GetText());
			if ((File.GetAttributes(GetText()) & FileAttributes.ReparsePoint) != 0)
			{
				throw new UnauthorizedAccessException("Startup storage cannot be a reparse point.");
			}
			DirectorySecurity directorySecurity = new DirectorySecurity();
			SecurityIdentifier owner = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
			directorySecurity.SetOwner(owner);
			directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
			WellKnownSidType[] array = new WellKnownSidType[2]
			{
				WellKnownSidType.BuiltinAdministratorsSid,
				WellKnownSidType.LocalSystemSid
			};
			foreach (WellKnownSidType sidType in array)
			{
				directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(sidType, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			}
			new DirectoryInfo(GetText()).SetAccessControl(directorySecurity);
			if (!Validate())
			{
				throw new UnauthorizedAccessException("Existing startup files are not protected.");
			}
		}
	}

	internal bool Validate()
	{
		if (!Matches())
		{
			return true;
		}
		string[] array = new string[4]
		{
			GetText(),
			GetText2(),
			GetText3(),
			GetText3() + ".lock"
		};
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				string text = array[num];
				FileAttributes attributes;
				try
				{
					attributes = File.GetAttributes(text);
				}
				catch (FileNotFoundException)
				{
					goto IL_0130;
				}
				catch (DirectoryNotFoundException)
				{
					return false;
				}
				if ((attributes & FileAttributes.ReparsePoint) == 0)
				{
					FileSystemSecurity fileSystemSecurity = (((attributes & FileAttributes.Directory) != 0) ? ((FileSystemSecurity)new DirectoryInfo(text).GetAccessControl()) : ((FileSystemSecurity)new FileInfo(text).GetAccessControl()));
					if (!IsValidSecurityIdentifier((SecurityIdentifier)fileSystemSecurity.GetOwner(typeof(SecurityIdentifier))))
					{
						break;
					}
					foreach (FileSystemAccessRule accessRule in fileSystemSecurity.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)))
					{
						if (accessRule.AccessControlType == AccessControlType.Allow && (accessRule.FileSystemRights & (FileSystemRights.Write | FileSystemRights.DeleteSubdirectoriesAndFiles | FileSystemRights.Delete | FileSystemRights.ChangePermissions | FileSystemRights.TakeOwnership)) != 0 && !IsValidSecurityIdentifier((SecurityIdentifier)accessRule.IdentityReference))
						{
							return false;
						}
					}
					goto IL_0130;
				}
				return false;
			}
			return true;
			IL_0130:
			num++;
		}
		return false;
	}

	private static bool IsValidSecurityIdentifier(SecurityIdentifier securityIdentifier)
	{
		if (!securityIdentifier.IsWellKnown(WellKnownSidType.BuiltinAdministratorsSid))
		{
			return securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid);
		}
		return true;
	}

	internal bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string fullPath;
		try
		{
			fullPath = Path.GetFullPath(value);
		}
		catch (Exception)
		{
			return false;
		}
		string value2 = (GetText().EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal) ? GetText() : (GetText() + Path.DirectorySeparatorChar));
		return fullPath.StartsWith(value2, StringComparison.OrdinalIgnoreCase);
	}
}
