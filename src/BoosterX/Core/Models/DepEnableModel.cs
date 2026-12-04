using System;

namespace BoosterX.Core;

public sealed class DepEnableModel : ObservableViewModelBase
{
	private bool _depEnable;

	private bool _depAtlThunkDisable;

	private bool _sehopEnable;

	private bool _forceRelocateImages;

	private bool _bottomUpAslr;

	private bool _highEntropyAslr;

	private bool _strictHandleChecks;

	private bool _disableWin32k;

	private bool _disableExtensionPoints;

	private bool _disableDynamicCode;

	private bool _controlFlowGuard;

	private bool _auditOnly;

	public bool DepEnable
	{
		get
		{
			return _depEnable;
		}
		set
		{
			SetProperty(ref _depEnable, value, "DepEnable", null, Array.Empty<string>());
		}
	}

	public bool DepAtlThunkDisable
	{
		get
		{
			return _depAtlThunkDisable;
		}
		set
		{
			SetProperty(ref _depAtlThunkDisable, value, "DepAtlThunkDisable", null, Array.Empty<string>());
		}
	}

	public bool SehopEnable
	{
		get
		{
			return _sehopEnable;
		}
		set
		{
			SetProperty(ref _sehopEnable, value, "SehopEnable", null, Array.Empty<string>());
		}
	}

	public bool ForceRelocateImages
	{
		get
		{
			return _forceRelocateImages;
		}
		set
		{
			SetProperty(ref _forceRelocateImages, value, "ForceRelocateImages", null, Array.Empty<string>());
		}
	}

	public bool BottomUpAslr
	{
		get
		{
			return _bottomUpAslr;
		}
		set
		{
			SetProperty(ref _bottomUpAslr, value, "BottomUpAslr", null, Array.Empty<string>());
		}
	}

	public bool HighEntropyAslr
	{
		get
		{
			return _highEntropyAslr;
		}
		set
		{
			SetProperty(ref _highEntropyAslr, value, "HighEntropyAslr", null, Array.Empty<string>());
		}
	}

	public bool StrictHandleChecks
	{
		get
		{
			return _strictHandleChecks;
		}
		set
		{
			SetProperty(ref _strictHandleChecks, value, "StrictHandleChecks", null, Array.Empty<string>());
		}
	}

	public bool DisableWin32k
	{
		get
		{
			return _disableWin32k;
		}
		set
		{
			SetProperty(ref _disableWin32k, value, "DisableWin32k", null, Array.Empty<string>());
		}
	}

	public bool DisableExtensionPoints
	{
		get
		{
			return _disableExtensionPoints;
		}
		set
		{
			SetProperty(ref _disableExtensionPoints, value, "DisableExtensionPoints", null, Array.Empty<string>());
		}
	}

	public bool DisableDynamicCode
	{
		get
		{
			return _disableDynamicCode;
		}
		set
		{
			SetProperty(ref _disableDynamicCode, value, "DisableDynamicCode", null, Array.Empty<string>());
		}
	}

	public bool ControlFlowGuard
	{
		get
		{
			return _controlFlowGuard;
		}
		set
		{
			SetProperty(ref _controlFlowGuard, value, "ControlFlowGuard", null, Array.Empty<string>());
		}
	}

	public bool AuditOnly
	{
		get
		{
			return _auditOnly;
		}
		set
		{
			SetProperty(ref _auditOnly, value, "AuditOnly", null, Array.Empty<string>());
		}
	}

	public DepEnableModel GetDepEnableModel()
	{
		return new DepEnableModel
		{
			DepEnable = DepEnable,
			DepAtlThunkDisable = DepAtlThunkDisable,
			SehopEnable = SehopEnable,
			ForceRelocateImages = ForceRelocateImages,
			BottomUpAslr = BottomUpAslr,
			HighEntropyAslr = HighEntropyAslr,
			StrictHandleChecks = StrictHandleChecks,
			DisableWin32k = DisableWin32k,
			DisableExtensionPoints = DisableExtensionPoints,
			DisableDynamicCode = DisableDynamicCode,
			ControlFlowGuard = ControlFlowGuard,
			AuditOnly = AuditOnly
		};
	}
}
