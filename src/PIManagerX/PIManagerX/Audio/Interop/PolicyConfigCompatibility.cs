using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

internal sealed class PolicyConfigCompatibility
{
	private bool? _isAvailable;

	internal bool IsAvailable()
	{
		if (_isAvailable.HasValue)
		{
			return _isAvailable.Value;
		}
		IPolicyConfig policyConfig = null;
		try
		{
			policyConfig = Create();
			_isAvailable = policyConfig != null;
		}
		catch (COMException)
		{
			_isAvailable = false;
		}
		catch (InvalidCastException)
		{
			_isAvailable = false;
		}
		finally
		{
			CoreAudioInterop.Release(policyConfig);
		}
		return _isAvailable.Value;
	}

	internal int SetDefaultEndpoint(string endpointId, ERole role)
	{
		IPolicyConfig policyConfig = null;
		try
		{
			policyConfig = Create();
			return policyConfig.SetDefaultEndpoint(endpointId, role);
		}
		catch (COMException ex)
		{
			return ex.ErrorCode;
		}
		catch (InvalidCastException ex2)
		{
			return ex2.HResult;
		}
		finally
		{
			CoreAudioInterop.Release(policyConfig);
		}
	}

	internal int SetEndpointVisibility(string endpointId, bool visible)
	{
		IPolicyConfig policyConfig = null;
		try
		{
			policyConfig = Create();
			return policyConfig.SetEndpointVisibility(endpointId, visible);
		}
		catch (COMException ex)
		{
			return ex.ErrorCode;
		}
		catch (InvalidCastException ex2)
		{
			return ex2.HResult;
		}
		finally
		{
			CoreAudioInterop.Release(policyConfig);
		}
	}

	internal int SetDeviceFormat(string endpointId, IntPtr format)
	{
		IPolicyConfig policyConfig = null;
		try
		{
			policyConfig = Create();
			return policyConfig.SetDeviceFormat(endpointId, format, format);
		}
		catch (COMException ex)
		{
			return ex.ErrorCode;
		}
		catch (InvalidCastException ex2)
		{
			return ex2.HResult;
		}
		finally
		{
			CoreAudioInterop.Release(policyConfig);
		}
	}

	internal int SetSystemEffectsEnabled(string endpointId, bool enabled)
	{
		IPolicyConfig policyConfig = null;
		try
		{
			policyConfig = Create();
			PropertyKey key = PropertyKeys.DisableSystemEffects;
			PropVariant value = PropVariant.FromUInt32((!enabled) ? 1u : 0u);
			return policyConfig.SetPropertyValue(endpointId, ref key, ref value);
		}
		catch (COMException ex)
		{
			return ex.ErrorCode;
		}
		catch (InvalidCastException ex2)
		{
			return ex2.HResult;
		}
		finally
		{
			CoreAudioInterop.Release(policyConfig);
		}
	}

	private static IPolicyConfig Create()
	{
		return (IPolicyConfig)new PolicyConfigClientComObject();
	}
}
