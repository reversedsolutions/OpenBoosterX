using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class CityModelHelper
{
	internal sealed class CityItem
	{
		public string City { get; set; }

		public string Country { get; set; }

		public string IP { get; set; }

		public int Port { get; set; }

		public string Notes { get; set; }

		public bool IsActive { get; set; }
	}

	private static readonly List<CityModel> _list;

	private static readonly SemaphoreSlim _semaphore;

	private static CityModel _cityModel;

	private static DateTime _timestamp;

	static CityModelHelper()
	{
		List<CityModel> list = new List<CityModel>(1);
		CityModel cityModel = new CityModel();
		cityModel.City = "Frankfurt";
		cityModel.SetText("de");
		cityModel.SetTextString("77.110.116.81");
		cityModel.SetNumber(81);
		cityModel.IsActive = true;
		list.Add(cityModel);
		_list = list;
		_semaphore = new SemaphoreSlim(1, 1);
		_timestamp = DateTime.MinValue;
	}

	public static CityModel GetCityModel()
	{
		return CreateCityModel(_list).First();
	}

	public static async Task<CityModel> RunSynchronizedAsync(bool enabled, CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken);
		try
		{
			if (!enabled && _cityModel != null && DateTime.UtcNow - _timestamp < TimeSpan.FromMinutes(10.0))
			{
				return _cityModel;
			}
			_cityModel = (await ResolveCityModelAsync(await ResolveListAsync(cancellationToken), cancellationToken)) ?? GetCityModel();
			_timestamp = DateTime.UtcNow;
			return _cityModel;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static async Task<List<CityModel>> ResolveListAsync(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("GetOpenSpeedServers", null);
		if (successModel.Success && !string.IsNullOrWhiteSpace(successModel.Message))
		{
			try
			{
				List<CityModel> list = (JsonConvert.DeserializeObject<List<CityItem>>(successModel.Message) ?? new List<CityItem>()).Where((CityItem cityItem7) => !string.IsNullOrWhiteSpace(cityItem7.City) && !string.IsNullOrWhiteSpace(cityItem7.IP)).Select(delegate(CityItem cityItem8)
				{
					CityModel cityModel = new CityModel();
					cityModel.City = cityItem8.City.Trim();
					cityModel.SetText((cityItem8.Country ?? "us").Trim().ToLowerInvariant());
					cityModel.SetTextString(cityItem8.IP.Trim());
					int port = cityItem8.Port;
					cityModel.SetNumber((port <= 0 || port > 65535) ? 81 : cityItem8.Port);
					cityModel.SetText2(cityItem8.Notes?.Trim());
					cityModel.IsActive = cityItem8.IsActive;
					return cityModel;
				}).ToList();
				return (list.Count > 0) ? list : CreateCityModel(_list);
			}
			catch
			{
				return CreateCityModel(_list);
			}
		}
		return CreateCityModel(_list);
	}

	private static async Task<CityModel> ResolveCityModelAsync(List<CityModel> items, CancellationToken cancellationToken)
	{
		if (items != null && items.Count != 0)
		{
			Task<(CityModel, double?)>[] array = items.Select((CityModel cityModel17) => ResolveValueTupleAsync(cityModel17, cancellationToken)).ToArray();
			await Task.WhenAll(array);
			List<CityModel> list = array.Select((Task<(CityModel, double?)> task9) => task9.Result).OrderBy(((CityModel, double?) valueTuple10) => valueTuple10.Item2.GetValueOrDefault(double.MaxValue)).Select(delegate((CityModel, double?) valueTuple11)
			{
				valueTuple11.Item1.SetNullable(valueTuple11.Item2);
				return valueTuple11.Item1;
			})
				.Where((CityModel cityModel12) => cityModel12.GetNullable().HasValue)
				.Take(3)
				.ToList();
			if (list.Count == 0)
			{
				return ByteHelper.Compute(items);
			}
			await Task.WhenAll(list.Select((CityModel cityModel18) => SendHttpRequestAsync(cityModel18, cancellationToken)).ToArray());
			return list.OrderByDescending((CityModel cityModel13) => cityModel13.GetNullable2().GetValueOrDefault()).ThenBy((CityModel cityModel14) => cityModel14.GetNullable().GetValueOrDefault(double.MaxValue)).FirstOrDefault() ?? ByteHelper.Compute(items);
		}
		return null;
	}

	private static async Task<double?> SendHttpRequestAsync(CityModel cityModel, CancellationToken cancellationToken)
	{
		try
		{
			using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			cancellationTokenSource.CancelAfter(TimeSpan.FromMilliseconds(750.0));
			using HttpClient httpClient = new HttpClient
			{
				Timeout = Timeout.InfiniteTimeSpan
			};
			using HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(FormatText(cityModel, "downloading"), HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
			httpResponseMessage.EnsureSuccessStatusCode();
			using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
			byte[] array = new byte[65536];
			long num = 0L;
			Stopwatch stopwatch = Stopwatch.StartNew();
			int num2;
			for (; num < 2097152L; num += num2)
			{
				if (cancellationTokenSource.IsCancellationRequested)
				{
					break;
				}
				num2 = await stream.ReadAsync(array, 0, array.Length, cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (num2 <= 0)
				{
					break;
				}
			}
			stopwatch.Stop();
			double totalSeconds = stopwatch.Elapsed.TotalSeconds;
			if (num != 0L && totalSeconds > 0.0)
			{
				double value = (double)num * 8.0 / 1024.0 / 1024.0 / totalSeconds;
				cityModel.SetNullableDouble(value);
				return value;
			}
			return null;
		}
		catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			return cityModel.GetNullable2();
		}
		catch
		{
			return null;
		}
	}

	private static string FormatText(CityModel cityModel, string text)
	{
		string arg = (string.IsNullOrWhiteSpace(cityModel.GetText2()) ? "77.110.116.81" : cityModel.GetText2().Trim());
		int number = cityModel.GetNumber();
		int num = ((number <= 0 || number > 65535) ? 81 : cityModel.GetNumber());
		return $"http://{arg}:{num}/{text.TrimStart('/')}";
	}

	private static async Task<(CityModel, double?)> ResolveValueTupleAsync(CityModel cityModel, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return (cityModel, null);
		}
		try
		{
			using Ping ping = new Ping();
			PingReply pingReply = await ping.SendPingAsync(cityModel.GetText2(), 1500);
			if (pingReply.Status == IPStatus.Success)
			{
				return (cityModel, pingReply.RoundtripTime);
			}
		}
		catch
		{
		}
		return (cityModel, null);
	}

	private static List<CityModel> CreateCityModel(IEnumerable<CityModel> items)
	{
		return items.Select(delegate(CityModel cityModel15)
		{
			CityModel cityModel16 = new CityModel();
			cityModel16.City = cityModel15.City;
			cityModel16.SetText(cityModel15.GetText());
			cityModel16.SetTextString(cityModel15.GetText2());
			cityModel16.SetNumber(cityModel15.GetNumber());
			cityModel16.SetText2(cityModel15.GetText3());
			cityModel16.IsActive = cityModel15.IsActive;
			cityModel16.SetNullableDouble(cityModel15.GetNullable2());
			return cityModel16;
		}).ToList();
	}
}
