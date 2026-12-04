using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

internal class AutoInstallDxvkModel : IEquatable<AutoInstallDxvkModel>
{
	private bool _autoInstallDxvk;

	private bool _autoInstallDxvkNvapi;

	private bool _autoInstallVkd3d;

	private bool _preferSystemLibs;

	private bool _enableEsync;

	private bool _enableMsync;

	private bool _enableFsync;

	private bool _nvidiaPrime;

	private IReadOnlyList<KeyModel2> _environmentOptions;

	private IReadOnlyList<object> _wrapperOptions;

	private bool _showFps;

	private bool _useGameMode;

	private bool _battlEyeRuntime;

	private bool _eacRuntime;

	private string _language;

	private string _beforeLaunchScriptPath;

	private string _afterLaunchScriptPath;

	private BinModel _wineVersion;

	private string _winePrefix;

	private string _wineCrossoverBottle;

	[JsonPropertyName("autoInstallDxvk")]
	public bool AutoInstallDxvk
	{
		[CompilerGenerated]
		get
		{
			return _autoInstallDxvk;
		}
		[CompilerGenerated]
		set
		{
			_autoInstallDxvk = value;
		}
	}

	[JsonPropertyName("autoInstallDxvkNvapi")]
	public bool AutoInstallDxvkNvapi
	{
		[CompilerGenerated]
		get
		{
			return _autoInstallDxvkNvapi;
		}
		[CompilerGenerated]
		set
		{
			_autoInstallDxvkNvapi = value;
		}
	}

	[JsonPropertyName("autoInstallVkd3d")]
	public bool AutoInstallVkd3d
	{
		[CompilerGenerated]
		get
		{
			return _autoInstallVkd3d;
		}
		[CompilerGenerated]
		set
		{
			_autoInstallVkd3d = value;
		}
	}

	[JsonPropertyName("preferSystemLibs")]
	public bool PreferSystemLibs
	{
		[CompilerGenerated]
		get
		{
			return _preferSystemLibs;
		}
		[CompilerGenerated]
		set
		{
			_preferSystemLibs = value;
		}
	}

	[JsonPropertyName("enableEsync")]
	public bool EnableEsync
	{
		[CompilerGenerated]
		get
		{
			return _enableEsync;
		}
		[CompilerGenerated]
		set
		{
			_enableEsync = value;
		}
	}

	[JsonPropertyName("enableMsync")]
	public bool EnableMsync
	{
		[CompilerGenerated]
		get
		{
			return _enableMsync;
		}
		[CompilerGenerated]
		set
		{
			_enableMsync = value;
		}
	}

	[JsonPropertyName("enableFsync")]
	public bool EnableFsync
	{
		[CompilerGenerated]
		get
		{
			return _enableFsync;
		}
		[CompilerGenerated]
		set
		{
			_enableFsync = value;
		}
	}

	[JsonPropertyName("nvidiaPrime")]
	public bool NvidiaPrime
	{
		[CompilerGenerated]
		get
		{
			return _nvidiaPrime;
		}
		[CompilerGenerated]
		set
		{
			_nvidiaPrime = value;
		}
	}

	[JsonPropertyName("enviromentOptions")]
	public IReadOnlyList<KeyModel2> EnvironmentOptions
	{
		[CompilerGenerated]
		get
		{
			return _environmentOptions;
		}
		[CompilerGenerated]
		set
		{
			_environmentOptions = value;
		}
	}

	[JsonPropertyName("wrapperOptions")]
	public IReadOnlyList<object> WrapperOptions
	{
		[CompilerGenerated]
		get
		{
			return _wrapperOptions;
		}
		[CompilerGenerated]
		set
		{
			_wrapperOptions = value;
		}
	}

	[JsonPropertyName("showFps")]
	public bool ShowFps
	{
		[CompilerGenerated]
		get
		{
			return _showFps;
		}
		[CompilerGenerated]
		set
		{
			_showFps = value;
		}
	}

	[JsonPropertyName("useGameMode")]
	public bool UseGameMode
	{
		[CompilerGenerated]
		get
		{
			return _useGameMode;
		}
		[CompilerGenerated]
		set
		{
			_useGameMode = value;
		}
	}

	[JsonPropertyName("battlEyeRuntime")]
	public bool BattlEyeRuntime
	{
		[CompilerGenerated]
		get
		{
			return _battlEyeRuntime;
		}
		[CompilerGenerated]
		set
		{
			_battlEyeRuntime = value;
		}
	}

	[JsonPropertyName("eacRuntime")]
	public bool EacRuntime
	{
		[CompilerGenerated]
		get
		{
			return _eacRuntime;
		}
		[CompilerGenerated]
		set
		{
			_eacRuntime = value;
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

	[JsonPropertyName("beforeLaunchScriptPath")]
	public string BeforeLaunchScriptPath
	{
		[CompilerGenerated]
		get
		{
			return _beforeLaunchScriptPath;
		}
		[CompilerGenerated]
		set
		{
			_beforeLaunchScriptPath = value;
		}
	}

	[JsonPropertyName("afterLaunchScriptPath")]
	public string AfterLaunchScriptPath
	{
		[CompilerGenerated]
		get
		{
			return _afterLaunchScriptPath;
		}
		[CompilerGenerated]
		set
		{
			_afterLaunchScriptPath = value;
		}
	}

	[JsonPropertyName("wineVersion")]
	public BinModel WineVersion
	{
		[CompilerGenerated]
		get
		{
			return _wineVersion;
		}
		[CompilerGenerated]
		set
		{
			_wineVersion = value;
		}
	}

	[JsonPropertyName("winePrefix")]
	public string WinePrefix
	{
		[CompilerGenerated]
		get
		{
			return _winePrefix;
		}
		[CompilerGenerated]
		set
		{
			_winePrefix = value;
		}
	}

	[JsonPropertyName("wineCrossoverBottle")]
	public string WineCrossoverBottle
	{
		[CompilerGenerated]
		get
		{
			return _wineCrossoverBottle;
		}
		[CompilerGenerated]
		set
		{
			_wineCrossoverBottle = value;
		}
	}

	public AutoInstallDxvkModel(bool AutoInstallDxvk, bool AutoInstallDxvkNvapi, bool AutoInstallVkd3d, bool PreferSystemLibs, bool EnableEsync, bool EnableMsync, bool EnableFsync, bool NvidiaPrime, IReadOnlyList<KeyModel2> EnvironmentOptions, IReadOnlyList<object> WrapperOptions, bool ShowFps, bool UseGameMode, bool BattlEyeRuntime, bool EacRuntime, string Language, string BeforeLaunchScriptPath, string AfterLaunchScriptPath, BinModel WineVersion, string WinePrefix, string WineCrossoverBottle)
	{
		_autoInstallDxvk = AutoInstallDxvk;
		_autoInstallDxvkNvapi = AutoInstallDxvkNvapi;
		_autoInstallVkd3d = AutoInstallVkd3d;
		_preferSystemLibs = PreferSystemLibs;
		_enableEsync = EnableEsync;
		_enableMsync = EnableMsync;
		_enableFsync = EnableFsync;
		_nvidiaPrime = NvidiaPrime;
		_environmentOptions = EnvironmentOptions;
		_wrapperOptions = WrapperOptions;
		_showFps = ShowFps;
		_useGameMode = UseGameMode;
		_battlEyeRuntime = BattlEyeRuntime;
		_eacRuntime = EacRuntime;
		_language = Language;
		_beforeLaunchScriptPath = BeforeLaunchScriptPath;
		_afterLaunchScriptPath = AfterLaunchScriptPath;
		_wineVersion = WineVersion;
		_winePrefix = WinePrefix;
		_wineCrossoverBottle = WineCrossoverBottle;
	}

	[CompilerGenerated]
	protected AutoInstallDxvkModel(AutoInstallDxvkModel autoInstallDxvkModel)
	{
		_autoInstallDxvk = autoInstallDxvkModel._autoInstallDxvk;
		_autoInstallDxvkNvapi = autoInstallDxvkModel._autoInstallDxvkNvapi;
		_autoInstallVkd3d = autoInstallDxvkModel._autoInstallVkd3d;
		_preferSystemLibs = autoInstallDxvkModel._preferSystemLibs;
		_enableEsync = autoInstallDxvkModel._enableEsync;
		_enableMsync = autoInstallDxvkModel._enableMsync;
		_enableFsync = autoInstallDxvkModel._enableFsync;
		_nvidiaPrime = autoInstallDxvkModel._nvidiaPrime;
		_environmentOptions = autoInstallDxvkModel._environmentOptions;
		_wrapperOptions = autoInstallDxvkModel._wrapperOptions;
		_showFps = autoInstallDxvkModel._showFps;
		_useGameMode = autoInstallDxvkModel._useGameMode;
		_battlEyeRuntime = autoInstallDxvkModel._battlEyeRuntime;
		_eacRuntime = autoInstallDxvkModel._eacRuntime;
		_language = autoInstallDxvkModel._language;
		_beforeLaunchScriptPath = autoInstallDxvkModel._beforeLaunchScriptPath;
		_afterLaunchScriptPath = autoInstallDxvkModel._afterLaunchScriptPath;
		_wineVersion = autoInstallDxvkModel._wineVersion;
		_winePrefix = autoInstallDxvkModel._winePrefix;
		_wineCrossoverBottle = autoInstallDxvkModel._wineCrossoverBottle;
	}

	protected new virtual Type GetType()
	{
		return typeof(AutoInstallDxvkModel);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("LinuxGameConfig");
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
		builder.Append("AutoInstallDxvk = ");
		builder.Append(AutoInstallDxvk.ToString());
		builder.Append(", AutoInstallDxvkNvapi = ");
		builder.Append(AutoInstallDxvkNvapi.ToString());
		builder.Append(", AutoInstallVkd3d = ");
		builder.Append(AutoInstallVkd3d.ToString());
		builder.Append(", PreferSystemLibs = ");
		builder.Append(PreferSystemLibs.ToString());
		builder.Append(", EnableEsync = ");
		builder.Append(EnableEsync.ToString());
		builder.Append(", EnableMsync = ");
		builder.Append(EnableMsync.ToString());
		builder.Append(", EnableFsync = ");
		builder.Append(EnableFsync.ToString());
		builder.Append(", NvidiaPrime = ");
		builder.Append(NvidiaPrime.ToString());
		builder.Append(", EnvironmentOptions = ");
		builder.Append(EnvironmentOptions);
		builder.Append(", WrapperOptions = ");
		builder.Append(WrapperOptions);
		builder.Append(", ShowFps = ");
		builder.Append(ShowFps.ToString());
		builder.Append(", UseGameMode = ");
		builder.Append(UseGameMode.ToString());
		builder.Append(", BattlEyeRuntime = ");
		builder.Append(BattlEyeRuntime.ToString());
		builder.Append(", EacRuntime = ");
		builder.Append(EacRuntime.ToString());
		builder.Append(", Language = ");
		builder.Append((object)Language);
		builder.Append(", BeforeLaunchScriptPath = ");
		builder.Append((object)BeforeLaunchScriptPath);
		builder.Append(", AfterLaunchScriptPath = ");
		builder.Append((object)AfterLaunchScriptPath);
		builder.Append(", WineVersion = ");
		builder.Append(WineVersion);
		builder.Append(", WinePrefix = ");
		builder.Append((object)WinePrefix);
		builder.Append(", WineCrossoverBottle = ");
		builder.Append((object)WineCrossoverBottle);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AutoInstallDxvkModel autoInstallDxvkModel, AutoInstallDxvkModel autoInstallDxvkModel2)
	{
		return !(autoInstallDxvkModel == autoInstallDxvkModel2);
	}

	[CompilerGenerated]
	public static bool operator ==(AutoInstallDxvkModel autoInstallDxvkModel, AutoInstallDxvkModel autoInstallDxvkModel2)
	{
		if ((object)autoInstallDxvkModel != autoInstallDxvkModel2)
		{
			return autoInstallDxvkModel?.Equals(autoInstallDxvkModel2) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(GetType()) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_autoInstallDxvk)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_autoInstallDxvkNvapi)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_autoInstallVkd3d)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_preferSystemLibs)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_enableEsync)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_enableMsync)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_enableFsync)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_nvidiaPrime)) * -1521134295 + EqualityComparer<IReadOnlyList<KeyModel2>>.Default.GetHashCode(_environmentOptions)) * -1521134295 + EqualityComparer<IReadOnlyList<object>>.Default.GetHashCode(_wrapperOptions)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_showFps)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_useGameMode)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_battlEyeRuntime)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(_eacRuntime)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_language)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_beforeLaunchScriptPath)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_afterLaunchScriptPath)) * -1521134295 + EqualityComparer<BinModel>.Default.GetHashCode(_wineVersion)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_winePrefix)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(_wineCrossoverBottle);
	}

	[CompilerGenerated]
	public override bool Equals(object value)
	{
		return Equals(value as AutoInstallDxvkModel);
	}

	[CompilerGenerated]
	public virtual bool Equals(AutoInstallDxvkModel autoInstallDxvkModel)
	{
		if ((object)this != autoInstallDxvkModel)
		{
			if ((object)autoInstallDxvkModel != null && GetType() == autoInstallDxvkModel.GetType() && EqualityComparer<bool>.Default.Equals(_autoInstallDxvk, autoInstallDxvkModel._autoInstallDxvk) && EqualityComparer<bool>.Default.Equals(_autoInstallDxvkNvapi, autoInstallDxvkModel._autoInstallDxvkNvapi) && EqualityComparer<bool>.Default.Equals(_autoInstallVkd3d, autoInstallDxvkModel._autoInstallVkd3d) && EqualityComparer<bool>.Default.Equals(_preferSystemLibs, autoInstallDxvkModel._preferSystemLibs) && EqualityComparer<bool>.Default.Equals(_enableEsync, autoInstallDxvkModel._enableEsync) && EqualityComparer<bool>.Default.Equals(_enableMsync, autoInstallDxvkModel._enableMsync) && EqualityComparer<bool>.Default.Equals(_enableFsync, autoInstallDxvkModel._enableFsync) && EqualityComparer<bool>.Default.Equals(_nvidiaPrime, autoInstallDxvkModel._nvidiaPrime) && EqualityComparer<IReadOnlyList<KeyModel2>>.Default.Equals(_environmentOptions, autoInstallDxvkModel._environmentOptions) && EqualityComparer<IReadOnlyList<object>>.Default.Equals(_wrapperOptions, autoInstallDxvkModel._wrapperOptions) && EqualityComparer<bool>.Default.Equals(_showFps, autoInstallDxvkModel._showFps) && EqualityComparer<bool>.Default.Equals(_useGameMode, autoInstallDxvkModel._useGameMode) && EqualityComparer<bool>.Default.Equals(_battlEyeRuntime, autoInstallDxvkModel._battlEyeRuntime) && EqualityComparer<bool>.Default.Equals(_eacRuntime, autoInstallDxvkModel._eacRuntime) && EqualityComparer<string>.Default.Equals(_language, autoInstallDxvkModel._language) && EqualityComparer<string>.Default.Equals(_beforeLaunchScriptPath, autoInstallDxvkModel._beforeLaunchScriptPath) && EqualityComparer<string>.Default.Equals(_afterLaunchScriptPath, autoInstallDxvkModel._afterLaunchScriptPath) && EqualityComparer<BinModel>.Default.Equals(_wineVersion, autoInstallDxvkModel._wineVersion) && EqualityComparer<string>.Default.Equals(_winePrefix, autoInstallDxvkModel._winePrefix))
			{
				return EqualityComparer<string>.Default.Equals(_wineCrossoverBottle, autoInstallDxvkModel._wineCrossoverBottle);
			}
			return false;
		}
		return true;
	}

	bool IEquatable<AutoInstallDxvkModel>.Equals(AutoInstallDxvkModel autoInstallDxvkModel)
	{

		return this.Equals(autoInstallDxvkModel);
	}

	public virtual AutoInstallDxvkModel CreateAutoInstallDxvkModel()
	{
		return new AutoInstallDxvkModel(this);
	}

	public void TryResolve(out bool enabled, out bool flag, out bool flag2, out bool flag3, out bool flag4, out bool flag5, out bool flag6, out bool flag7, out IReadOnlyList<KeyModel2> items, out IReadOnlyList<object> items2, out bool flag10, out bool flag11, out bool flag12, out bool flag13, out string text14, out string text15, out string text16, out BinModel binModel, out string text18, out string text19)
	{
		enabled = AutoInstallDxvk;
		flag = AutoInstallDxvkNvapi;
		flag2 = AutoInstallVkd3d;
		flag3 = PreferSystemLibs;
		flag4 = EnableEsync;
		flag5 = EnableMsync;
		flag6 = EnableFsync;
		flag7 = NvidiaPrime;
		items = EnvironmentOptions;
		items2 = WrapperOptions;
		flag10 = ShowFps;
		flag11 = UseGameMode;
		flag12 = BattlEyeRuntime;
		flag13 = EacRuntime;
		text14 = Language;
		text15 = BeforeLaunchScriptPath;
		text16 = AfterLaunchScriptPath;
		binModel = WineVersion;
		text18 = WinePrefix;
		text19 = WineCrossoverBottle;
	}
}
