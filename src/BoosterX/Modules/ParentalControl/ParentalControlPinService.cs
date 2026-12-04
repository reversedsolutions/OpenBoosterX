using System;
using System.Linq;
using System.Threading;
using BoosterX.Core;

namespace BoosterX.Modules.ParentalControl;

internal static class ParentalControlPinService
{
	private static EventHandler _eventHandler;

	public static void SubscribePinChanged(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public static void UnsubscribePinChanged(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public static bool HasPin()
	{
		return !AppSettings.Stored.GetPinCode().IsNullOrEmptyOrLiteralNull();
	}

	public static bool VerifyPin(string value)
	{
		if (value.IsNullOrEmptyOrLiteralNull())
		{
			return false;
		}
		string pinCode = AppSettings.Stored.GetPinCode();
		if (pinCode.IsNullOrEmptyOrLiteralNull())
		{
			return false;
		}
		try
		{
			return string.Equals(PinCryptoService.Decrypt(pinCode), value, StringComparison.Ordinal);
		}
		catch
		{
			return false;
		}
	}

	public static void SavePin(string value)
	{
		if (value.IsNullOrEmptyOrLiteralNull() || value.Length != 4 || !value.All(char.IsDigit))
		{
			throw new ArgumentException("PIN must be a 4-digit string.", "value");
		}
		string pinCode = PinCryptoService.Encrypt(value);
		AppSettings.Stored.SetPinCode(pinCode);
		NotifyPinChanged();
	}

	public static void RemovePin()
	{
		ProcessUtilsHelper.LaunchProcess3("reg delete \"HKEY_CURRENT_USER\\Software\\BoosterX\" /v \"PinCode\" /f");
		NotifyPinChanged();
	}

	private static void NotifyPinChanged()
	{
		_eventHandler?.Invoke(null, EventArgs.Empty);
	}
}
