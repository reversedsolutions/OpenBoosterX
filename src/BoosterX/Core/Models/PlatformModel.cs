using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace BoosterX.Core;

internal class PlatformModel : IEquatable<PlatformModel>
{
	private string _platform;

	private string _executable;

	private string _installPath;

	private string _installSize;

	private bool _isDlc;

	private string _version;

	private string _appName;

	private IReadOnlyList<string> _installedDLCs;

	private string _language;

	private string _versionEtag;

	private string _buildId;

	private bool _pinnedVersion;

	[JsonPropertyName("platform")]
	public string Platform
	{
		[CompilerGenerated]
		get
		{
			return _platform;
		}
		[CompilerGenerated]
		set
		{
			_platform = value;
		}
	}

	[JsonPropertyName("executable")]
	public string Executable
	{
		[CompilerGenerated]
		get
		{
			return _executable;
		}
		[CompilerGenerated]
		set
		{
			_executable = value;
		}
	}

	[JsonPropertyName("install_path")]
	public string InstallPath
	{
		[CompilerGenerated]
		get
		{
			return _installPath;
		}
		[CompilerGenerated]
		set
		{
			_installPath = value;
		}
	}

	[JsonPropertyName("install_size")]
	public string InstallSize
	{
		[CompilerGenerated]
		get
		{
			return _installSize;
		}
		[CompilerGenerated]
		set
		{
			_installSize = value;
		}
	}

	[JsonPropertyName("is_dlc")]
	public bool IsDlc
	{
		[CompilerGenerated]
		get
		{
			return _isDlc;
		}
		[CompilerGenerated]
		set
		{
			_isDlc = value;
		}
	}

	[JsonPropertyName("version")]
	public string Version
	{
		[CompilerGenerated]
		get
		{
			return _version;
		}
		[CompilerGenerated]
		set
		{
			_version = value;
		}
	}

	[JsonPropertyName("appName")]
	public string AppName
	{
		[CompilerGenerated]
		get
		{
			return _appName;
		}
		[CompilerGenerated]
		set
		{
			_appName = value;
		}
	}

	[JsonPropertyName("installedDLCs")]
	public IReadOnlyList<string> InstalledDLCs
	{
		[CompilerGenerated]
		get
		{
			return _installedDLCs;
		}
		[CompilerGenerated]
		set
		{
			_installedDLCs = value;
		}
	}

	[JsonPropertyName("language")]
	public string Language
	{
		[CompilerGenerated]
		get
		{
			return _language;
		}
		[CompilerGenerated]
		set
		{
			_language = value;
		}
	}

	[JsonPropertyName("versionEtag")]
	public string VersionEtag
	{
		[CompilerGenerated]
		get
		{
			return _versionEtag;
		}
		[CompilerGenerated]
		set
		{
			_versionEtag = value;
		}
	}

	[JsonPropertyName("buildId")]
	public string BuildId
	{
		[CompilerGenerated]
		get
		{
			return _buildId;
		}
		[CompilerGenerated]
		set
		{
			_buildId = value;
		}
	}

	[JsonPropertyName("pinnedVersion")]
	public bool PinnedVersion
	{
		[CompilerGenerated]
		get
		{
			return _pinnedVersion;
		}
		[CompilerGenerated]
		set
		{
			_pinnedVersion = value;
		}
	}

	public PlatformModel(string Platform, string Executable, string InstallPath, string InstallSize, bool IsDlc, string Version, string AppName, IReadOnlyList<string> InstalledDLCs, string Language, string VersionEtag, string BuildId, bool PinnedVersion)
	{
		_platform = Platform;
		_executable = Executable;
		_installPath = InstallPath;
		_installSize = InstallSize;
		_isDlc = IsDlc;
		_version = Version;
		_appName = AppName;
		_installedDLCs = InstalledDLCs;
		_language = Language;
		_versionEtag = VersionEtag;
		_buildId = BuildId;
		_pinnedVersion = PinnedVersion;
	}

	[CompilerGenerated]
	protected PlatformModel(PlatformModel platformModel)
	{
		_platform = platformModel._platform;
		_executable = platformModel._executable;
		_installPath = platformModel._installPath;
		_installSize = platformModel._installSize;
		_isDlc = platformModel._isDlc;
		_version = platformModel._version;
		_appName = platformModel._appName;
		_installedDLCs = platformModel._installedDLCs;
		_language = platformModel._language;
		_versionEtag = platformModel._versionEtag;
		_buildId = platformModel._buildId;
		_pinnedVersion = platformModel._pinnedVersion;
	}

	protected new virtual Type GetType()
	{
		return typeof(PlatformModel);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("Installed");
		stringBuilder.Append(" { ");
		if (BuildText(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	protected virtual bool BuildText(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Platform = ");
		builder.Append((object)Platform);
		builder.Append(", Executable = ");
		builder.Append((object)Executable);
		builder.Append(", InstallPath = ");
		builder.Append((object)InstallPath);
		builder.Append(", InstallSize = ");
		builder.Append((object)InstallSize);
		builder.Append(", IsDlc = ");
		builder.Append(IsDlc.ToString());
		builder.Append(", Version = ");
		builder.Append((object)Version);
		builder.Append(", AppName = ");
		builder.Append((object)AppName);
		builder.Append(", InstalledDLCs = ");
		builder.Append(InstalledDLCs);
		builder.Append(", Language = ");
		builder.Append((object)Language);
		builder.Append(", VersionEtag = ");
		builder.Append((object)VersionEtag);
		builder.Append(", BuildId = ");
		builder.Append((object)BuildId);
		builder.Append(", PinnedVersion = ");
		builder.Append(PinnedVersion.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PlatformModel platformModel, PlatformModel platformModel2)
	{
		return !(platformModel == platformModel2);
	}

	[CompilerGenerated]
	public static bool operator ==(PlatformModel platformModel, PlatformModel platformModel2)
	{
		if ((object)platformModel != platformModel2)
		{
			return platformModel?.Equals(platformModel2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((((((EqualityComparer<Type>.Default.GetHashCode(GetType()) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_platform)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_executable)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_installPath)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_installSize)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_isDlc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_version)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_appName)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(_installedDLCs)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_language)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_versionEtag)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_buildId)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_pinnedVersion);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as PlatformModel);
	}

	[CompilerGenerated]
	public virtual bool Equals(PlatformModel platformModel)
	{
		if ((object)this != platformModel)
		{
			if ((object)platformModel != null && GetType() == platformModel.GetType() && EqualityComparer<string>.Default.Equals(_platform, platformModel._platform) && EqualityComparer<string>.Default.Equals(_executable, platformModel._executable) && EqualityComparer<string>.Default.Equals(_installPath, platformModel._installPath) && EqualityComparer<string>.Default.Equals(_installSize, platformModel._installSize) && EqualityComparer<bool>.Default.Equals(_isDlc, platformModel._isDlc) && EqualityComparer<string>.Default.Equals(_version, platformModel._version) && EqualityComparer<string>.Default.Equals(_appName, platformModel._appName) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(_installedDLCs, platformModel._installedDLCs) && EqualityComparer<string>.Default.Equals(_language, platformModel._language) && EqualityComparer<string>.Default.Equals(_versionEtag, platformModel._versionEtag) && EqualityComparer<string>.Default.Equals(_buildId, platformModel._buildId))
			{
				return EqualityComparer<bool>.Default.Equals(_pinnedVersion, platformModel._pinnedVersion);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<PlatformModel>.Equals(PlatformModel platformModel)
	{

		return this.Equals(platformModel);
	}

	public virtual PlatformModel CreatePlatformModel()
	{
		return new PlatformModel(this);
	}

	public void TryResolve(out string value, out string text, out string text2, out string text3, out bool flag4, out string text5, out string text6, out IReadOnlyList<string> items, out string text8, out string text9, out string text10, out bool flag11)
	{
		value = Platform;
		text = Executable;
		text2 = InstallPath;
		text3 = InstallSize;
		flag4 = IsDlc;
		text5 = Version;
		text6 = AppName;
		items = InstalledDLCs;
		text8 = Language;
		text9 = VersionEtag;
		text10 = BuildId;
		flag11 = PinnedVersion;
	}
}
