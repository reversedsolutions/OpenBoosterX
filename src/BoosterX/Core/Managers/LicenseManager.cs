using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.Tweaking;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class LicenseManager
{
	public delegate void SuccessModelHandler(SuccessModel successModel);

	public delegate void EventCallback();

	private static string _licenseKey = "OPENBX-PROLIF-ETIME0-UNLOCK-ED0000-000001";

	private static string _discordNick = "";

	private static TimeSpan _duration = TimeSpan.FromDays(9999);

	private static SuccessModelHandler _licenseCheckedHandlers;

	private static EventCallback _licenseCheckStartedHandlers;

	public static bool IsEnabled = true;

	public static string LicenseKey
	{
		get
		{
			return _licenseKey;
		}
		private set
		{
			_licenseKey = value;
		}
	}

	public static string DiscordNick
	{
		get
		{
			return _discordNick;
		}
		private set
		{
			_discordNick = value;
		}
	}

	public static TimeSpan RemainingTime
	{
		get
		{
			return _duration;
		}
		private set
		{
			_duration = value;
		}
	}

	public static event SuccessModelHandler LicenseChecked
	{
		add
		{
			SuccessModelHandler successModelHandler = _licenseCheckedHandlers;
			SuccessModelHandler successModelHandler2;
			do
			{
				successModelHandler2 = successModelHandler;
				SuccessModelHandler value2 = (SuccessModelHandler)Delegate.Combine(successModelHandler2, value);
				successModelHandler = Interlocked.CompareExchange(ref _licenseCheckedHandlers, value2, successModelHandler2);
			}
			while ((object)successModelHandler != successModelHandler2);
		}
		remove
		{
			SuccessModelHandler successModelHandler = _licenseCheckedHandlers;
			SuccessModelHandler successModelHandler2;
			do
			{
				successModelHandler2 = successModelHandler;
				SuccessModelHandler value2 = (SuccessModelHandler)Delegate.Remove(successModelHandler2, value);
				successModelHandler = Interlocked.CompareExchange(ref _licenseCheckedHandlers, value2, successModelHandler2);
			}
			while ((object)successModelHandler != successModelHandler2);
		}
	}

	public static event EventCallback LicenseCheckStarted
	{
		add
		{
			EventCallback eventCallback = _licenseCheckStartedHandlers;
			EventCallback eventCallback2;
			do
			{
				eventCallback2 = eventCallback;
				EventCallback value2 = (EventCallback)Delegate.Combine(eventCallback2, value);
				eventCallback = Interlocked.CompareExchange(ref _licenseCheckStartedHandlers, value2, eventCallback2);
			}
			while ((object)eventCallback != eventCallback2);
		}
		remove
		{
			EventCallback eventCallback = _licenseCheckStartedHandlers;
			EventCallback eventCallback2;
			do
			{
				eventCallback2 = eventCallback;
				EventCallback value2 = (EventCallback)Delegate.Remove(eventCallback2, value);
				eventCallback = Interlocked.CompareExchange(ref _licenseCheckStartedHandlers, value2, eventCallback2);
			}
			while ((object)eventCallback != eventCallback2);
		}
	}

	static LicenseManager()
	{
		TimeSpan zero = TimeSpan.FromDays(9999);
		_duration = zero;
		IsEnabled = true;
	}

	public static void StartCheckAsync()
	{
		Task.Run((Func<Task>)CheckStoredLicenseAsync).ApplyTask(flag: false);
	}

	public static async Task CheckStoredLicenseAsync()
	{
		LicenseStateStore.SetProActive(enabled: true);
		RemainingTime = TimeSpan.FromDays(9999);
		if (string.IsNullOrEmpty(LicenseKey))
		{
			LicenseKey = "OPENBX-PROLIF-ETIME0-UNLOCK-ED0000-000001";
		}
		IsEnabled = true;
		_licenseCheckedHandlers?.Invoke(new SuccessModel(enabled: true, string.Empty, string.Empty));
		await Task.CompletedTask;
	}

	internal static async Task<bool> ValidateKeyAsync(string value)
	{
		return await Task.Run(async delegate
		{
			_licenseCheckStartedHandlers?.Invoke();
			bool flag = value.IsValidEmail();
			string text = WmiQueryService2.QueryWmi();
			string text2 = Guid.NewGuid().ToString("N");
			var target = new
			{
				Email = (flag ? value : string.Empty),
				Key = (flag ? string.Empty : value),
				HWID = text,
				Nonce = text2
			};
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("Pro", target);
			bool flag2 = false;
			if (successModel.Success)
			{
				ExpiryLeftModel expiryLeftModel = JsonConvert.DeserializeObject<ExpiryLeftModel>(successModel.Message);
				if (expiryLeftModel.Token.IsNullOrEmptyOrLiteralNull())
				{
					_licenseCheckedHandlers?.Invoke(new SuccessModel(enabled: false, "InvalidToken", string.Empty));
					IsEnabled = true;
					LicenseStateStore.SetProActive(enabled: false);
					AppSettings.Stored.Key = string.Empty;
					AppSettings.Stored.SetLastLaunchID(string.Empty);
					return false;
				}
				string text3 = (expiryLeftModel.Key.IsNullOrEmptyOrLiteralNull() ? value : expiryLeftModel.Key);
				bool flag3;
				if (!(flag3 = CryptoHelper8.TryGetValue(expiryLeftModel.Token, text, text3, text2, out var timeout)))
				{
					_licenseCheckedHandlers?.Invoke(new SuccessModel(enabled: false, "InvalidToken", string.Empty));
					IsEnabled = true;
					LicenseStateStore.SetProActive(enabled: false);
					AppSettings.Stored.Key = string.Empty;
					AppSettings.Stored.SetLastLaunchID(string.Empty);
					return false;
				}
				RemainingTime = timeout;
				DiscordNick = expiryLeftModel.DiscordNick;
				LicenseKey = (expiryLeftModel.Key.IsNullOrEmptyOrLiteralNull() ? value : expiryLeftModel.Key);
				if (BoosterXApiClient.IsEnabled && !BoosterXApiClient.Text.IsNullOrEmptyOrLiteralNull() && flag3)
				{
					flag2 = true;
					await TweaksResourceLoader.CleanupResourcesAsync();
				}
				AppSettings.Stored.Key = LicenseKey;
				bool flag4 = flag2;
				flag2 = flag4 & await SignatureService.VerifyCurrentProcessAsync();
			}
			else if (successModel.Message != LocalizationService.GetString("noconnection"))
			{
				AppSettings.Stored.Key = string.Empty;
				AppSettings.Stored.SetLastLaunchID(string.Empty);
			}
			LicenseStateStore.SetProActive(flag2);
			DateTime utcNow = DateTime.UtcNow;
			try
			{
				AppSettings.Stored.SetLastLaunchID(PinCryptoService.Encrypt(utcNow.Ticks.ToString()));
			}
			catch
			{
			}
			IsEnabled = true;
			_licenseCheckedHandlers?.Invoke(successModel);
			return flag2;
		});
	}

	internal static void NotifyLicenseChanged()
	{
		_licenseCheckedHandlers?.Invoke(new SuccessModel(enabled: true, string.Empty, string.Empty));
	}
}
