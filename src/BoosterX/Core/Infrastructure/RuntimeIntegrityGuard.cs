using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class RuntimeIntegrityGuard
{
	private static readonly TimeSpan _duration = TimeSpan.FromMinutes(1.0);

	private static readonly Dictionary<RuntimeMethodHandle, string> _cache = new Dictionary<RuntimeMethodHandle, string>();

	private static readonly object _syncRoot = new object();

	private static Timer _timer;

	private static int _count;

	internal static void Start()
	{

	}

	private static async Task UpdateAsync()
	{
		ResetState();
		await Task.Delay(TimeSpan.FromSeconds(20.0));
		lock (_syncRoot)
		{
			if (_timer == null)
			{
				_timer = new Timer(RunAction, null, TimeSpan.Zero, _duration);
			}
		}
	}

	private static void RunAction(object value)
	{
		if (Interlocked.Exchange(ref _count, 1) != 1)
		{
			UpdateAsync2();
		}
	}

	private static async Task UpdateAsync2()
	{
		try
		{
			if (Matches() || Validate())
			{
				LicenseStateStore.SetProActive(enabled: false);
				if (LicenseStateStore.IsProActive())
				{
					ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM " + Process.GetCurrentProcess().ProcessName + " && exit");
				}
			}
			else if (!(await ValidateAsync().ConfigureAwait(continueOnCapturedContext: false)))
			{
				LicenseStateStore.SetProActive(enabled: false);
				if (LicenseStateStore.IsProActive())
				{
					ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM " + Process.GetCurrentProcess().ProcessName + " && exit");
				}
			}
			else if (!LicenseStateStore.IsProActive())
			{
				LicenseStateStore.SetProActive(enabled: true);
			}
		}
		catch
		{
		}
		finally
		{
			Volatile.Write(ref _count, 0);
		}
	}

	private static void ResetState()
	{
		try
		{
			_cache.Clear();
			ApplyMethodBase(typeof(LicenseStateStore).GetProperty("IsValid", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.GetGetMethod(nonPublic: true));
			ApplyMethodBase(typeof(LicenseStateStore).GetMethod("SetProActive", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			ApplyMethodBase(typeof(LicenseStateStore).GetMethod("SetProActive", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			ApplyMethodBase(typeof(LicenseStateStore).GetMethod("SetProActive", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
		}
		catch
		{
		}
	}

	private static void ApplyMethodBase(MethodBase methodBase)
	{
		if (!(methodBase == null))
		{
			byte[] array = methodBase.GetMethodBody()?.GetILAsByteArray();
			if (array != null && array.Length != 0)
			{
				_cache[methodBase.MethodHandle] = ComputeSha256(array);
			}
		}
	}

	private static bool Matches()
	{
		foreach (KeyValuePair<RuntimeMethodHandle, string> item in _cache)
		{
			MethodBase methodFromHandle = MethodBase.GetMethodFromHandle(item.Key);
			if (!(methodFromHandle == null))
			{
				byte[] array = methodFromHandle.GetMethodBody()?.GetILAsByteArray();
				if (array == null)
				{
					return true;
				}
				string b = ComputeSha256(array);
				if (!string.Equals(item.Value, b, StringComparison.Ordinal))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool Validate()
	{
		try
		{
			string value = Process.GetCurrentProcess().MainModule?.FileName ?? string.Empty;
			if (value.IsNullOrEmptyOrLiteralNull())
			{
				return true;
			}
			return !SignatureService.VerifyExecutableSignature(value);
		}
		catch
		{
			return true;
		}
	}

	private static async Task<bool> ValidateAsync()
	{
		try
		{
			string key = AppSettings.Stored.Key;
			if (key.IsNullOrEmptyOrLiteralNull())
			{
				return false;
			}
			bool flag = key.IsValidEmail();
			string text = WmiQueryService2.QueryWmi();
			string text2 = Guid.NewGuid().ToString("N");
			var target = new
			{
				Email = (flag ? key : string.Empty),
				Key = (flag ? string.Empty : key),
				HWID = text,
				Nonce = text2
			};
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("Pro", target).ConfigureAwait(continueOnCapturedContext: false);
			if (!successModel.Success)
			{
				return false;
			}
			ExpiryLeftModel expiryLeftModel = JsonConvert.DeserializeObject<ExpiryLeftModel>(successModel.Message);
			if (expiryLeftModel == null)
			{
				return false;
			}
			if (expiryLeftModel.Token.IsNullOrEmptyOrLiteralNull())
			{
				return false;
			}
			string text3 = (expiryLeftModel.Key.IsNullOrEmptyOrLiteralNull() ? key : expiryLeftModel.Key);
			if (!CryptoHelper8.TryGetValue(expiryLeftModel.Token, text, text3, text2, out var _))
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static string ComputeSha256(byte[] bytes)
	{
		using SHA256 sHA = SHA256.Create();
		return Convert.ToBase64String(sHA.ComputeHash(bytes));
	}
}
