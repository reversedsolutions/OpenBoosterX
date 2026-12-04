using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class ResendODService
{
	internal sealed class DisplayNameItem
	{
		private readonly Uri _uri;

		private readonly Kind _kind;

		private DateTimeOffset _dateTimeOffset;

		public string DisplayName { get; }

		public DisplayNameItem(string value, Uri uri, Kind kind)
		{
			DisplayName = value;
			_uri = uri;
			_kind = kind;
		}

		public Uri GetUri()
		{
			return _uri;
		}

		public Kind GetKind()
		{
			return _kind;
		}

		public DateTimeOffset GetDateTimeOffset()
		{
			return _dateTimeOffset;
		}

		public void SetDateTimeOffset(DateTimeOffset timestamp)
		{
			_dateTimeOffset = timestamp;
		}
	}

	internal sealed class ReasonItem
	{
		private readonly DisplayNameItem _displayNameItem;

		private readonly bool _flag;

		private readonly int _number;

		public string Reason { get; }

		private ReasonItem(DisplayNameItem displayNameItem, bool flag, int count2, string text3)
		{
			_displayNameItem = displayNameItem;
			_flag = flag;
			_number = count2;
			Reason = text3;
		}

		public DisplayNameItem GetDisplayNameItem()
		{
			return _displayNameItem;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public int GetNumber()
		{
			return _number;
		}

		public static ReasonItem Create(DisplayNameItem displayNameItem, int count)
		{
			return new ReasonItem(displayNameItem, flag: true, count, "ok");
		}

		public static ReasonItem CreateDisplayNameItem(DisplayNameItem displayNameItem, int count, string text2)
		{
			return new ReasonItem(displayNameItem, flag: false, count, text2);
		}
	}

	internal enum Kind
	{
		Health,
		Connectivity
	}

	private static readonly byte[] _buffer = Encoding.ASCII.GetBytes("BOOSTERX-PROBE-1");

	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(30.0);

	private static readonly DisplayNameItem _displayNameItem = new DisplayNameItem("main api", new Uri("https://api.boosterx.org/"), Kind.Health);

	private static readonly DisplayNameItem _displayNameItem2 = new DisplayNameItem("reserve api", new Uri("https://reserve.boosterx.org/"), Kind.Connectivity);

	private static readonly DisplayNameItem _displayNameItem3 = new DisplayNameItem("chinese api", new Uri("http://139.196.166.96/"), Kind.Health);

	private static readonly DisplayNameItem _displayNameItem4 = new DisplayNameItem("debug api", new Uri("http://localhost:5081/"), Kind.Health);

	private static DisplayNameItem _displayNameItem5;

	private static string _text;

	private static bool _isEnabled;

	public static bool GetBoolean()
	{
		return _isEnabled;
	}

	private static void SetBoolean(bool enabled)
	{
		_isEnabled = enabled;
	}

	internal static Uri GetUri()
	{
		return _displayNameItem5?.GetUri();
	}

	internal static async Task<bool> CancelOperationAsync(HttpClient httpClient, string text, CancellationToken cancellationToken, int count3, int count4, bool flag5)
	{
		SetBoolean(enabled: false);
		_displayNameItem5 = null;
		List<DisplayNameItem> list = ResolveDisplayNameItem(text).Where((DisplayNameItem displayNameIte2) => !flag5 || displayNameIte2.GetUri().Scheme == Uri.UriSchemeHttps).ToList();
		if (list.Count == 0)
		{
			AppLogger.Warn("API selection failed: every endpoint is in cooldown.");
			return false;
		}
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		cancellationTokenSource.CancelAfter(count4);
		List<Task<ReasonItem>> list2 = new List<Task<ReasonItem>>();
		Task<ReasonItem> task = SendHttpRequestAsync(httpClient, list[0], cancellationTokenSource.Token);
		list2.Add(task);
		Task task2 = Task.Delay(count3, cancellationTokenSource.Token);
		if (await Task.WhenAny(task, task2).ConfigureAwait(continueOnCapturedContext: false) == task)
		{
			ReasonItem reasonItem = await task.ConfigureAwait(continueOnCapturedContext: false);
			if (reasonItem.GetFlag())
			{
				ApplyDisplayNameItem(reasonItem.GetDisplayNameItem());
				cancellationTokenSource.Cancel();
				return true;
			}
		}
		for (int i = 1; i < list.Count; i++)
		{
			list2.Add(SendHttpRequestAsync(httpClient, list[i], cancellationTokenSource.Token));
		}
		while (list2.Count > 0 && !cancellationTokenSource.IsCancellationRequested)
		{
			Task<ReasonItem> task3 = await Task.WhenAny(list2).ConfigureAwait(continueOnCapturedContext: false);
			list2.Remove(task3);
			ReasonItem reasonItem2 = await task3.ConfigureAwait(continueOnCapturedContext: false);
			if (reasonItem2.GetFlag())
			{
				ApplyDisplayNameItem(reasonItem2.GetDisplayNameItem());
				cancellationTokenSource.Cancel();
				return true;
			}
		}
		cancellationTokenSource.Cancel();
		AppLogger.Warn("API selection failed: no endpoint passed its probe.");
		return false;
	}

	internal static void AddEntry(Uri uri, string text)
	{
		DisplayNameItem displayNameItem = ResolveDisplayNameItemUri(uri);
		if (displayNameItem != null)
		{
			displayNameItem.SetDateTimeOffset(DateTimeOffset.UtcNow.Add(_duration));
			string text2 = ((_displayNameItem5 == null || _displayNameItem5 == displayNameItem) ? "none" : _displayNameItem5.DisplayName);
			if (_displayNameItem5 == displayNameItem)
			{
				_text = displayNameItem.DisplayName;
				_displayNameItem5 = null;
				SetBoolean(enabled: false);
			}
			AppLogger.Warn("API endpoint invalidated: " + displayNameItem.DisplayName + " -> " + text2 + "; cooldown=30s; reason=" + text);
		}
	}

	internal static bool TryGetValue(string value, out Uri uri, out Uri uri2)
	{
		DisplayNameItem displayNameItem = _displayNameItem5;
		uri2 = displayNameItem?.GetUri();
		uri = ((displayNameItem == null) ? null : ResolveUri(value, new NewsModel(displayNameItem.GetUri())));
		if (uri2 != null)
		{
			return uri != null;
		}
		return false;
	}

	public static Uri CreateUri(string value)
	{
		DisplayNameItem displayNameItem = _displayNameItem5;
		if (displayNameItem == null)
		{
			return null;
		}
		return ResolveUri(value, new NewsModel(displayNameItem.GetUri()));
	}

	private static Uri ResolveUri(string value, NewsModel newsModel)
	{
		return value switch
		{
			"Pro" => new Uri(newsModel.GetText4()),
			"News" => new Uri(newsModel.News),
			"Auth" => new Uri(newsModel.GetText()),
			"Trial" => new Uri(newsModel.GetText5()),
			"Trial2" => new Uri(newsModel.GetText6()),
			"ResendOD" => new Uri(newsModel.GetText11()),
			"AiModels" => new Uri(newsModel.GetText24()),
			"TweaksAdd" => new Uri(newsModel.GetText17()),
			"TweaksGet" => new Uri(newsModel.GetText16()),
			"GameCover" => new Uri(newsModel.GetText8()),
			"BackUpAdd" => new Uri(newsModel.GetText14()),
			"BackUpGet" => new Uri(newsModel.GetText13()),
			"SelfUnhwid" => new Uri(newsModel.GetText10()),
			"GetServers" => new Uri(newsModel.GetText21()),
			"UsersAndVer" => new Uri(newsModel.GetText2()),
			"UnhwidCheck" => new Uri(newsModel.GetText9()),
			"TweaksCheck" => new Uri(newsModel.GetText20()),
			"ClientError" => new Uri(newsModel.GetText27()),
			"DiscordRole" => new Uri(newsModel.GetText7()),
			"TweaXStream" => new Uri(newsModel.GetText25()),
			"ClientConfig" => new Uri(newsModel.GetText3()),
			"BackUpDelete" => new Uri(newsModel.GetText15()),
			"VectorSearch" => new Uri(newsModel.GetText23()),
			"TweaksUpdate" => new Uri(newsModel.GetText19()),
			"TweaksDelete" => new Uri(newsModel.GetText18()),
			"TweaXComplete" => new Uri(newsModel.GetText26()),
			"BackUpGetList" => new Uri(newsModel.GetText12()),
			"BenchmarkCommunity" => new Uri(new Uri(newsModel.GetText4()), "benchmark/community/action"),
			"GetOpenSpeedServers" => new Uri(newsModel.GetText22()),
			_ => null,
		};
	}

	internal static IReadOnlyList<Uri> CreateUriString(string value)
	{
		return ResolveDisplayNameItem(value).Select((DisplayNameItem displayNameIte7) => displayNameIte7.GetUri()).ToArray();
	}

	internal static DateTimeOffset ResolveDateTimeOffset(Uri uri)
	{
		return ResolveDisplayNameItemUri(uri)?.GetDateTimeOffset() ?? DateTimeOffset.MinValue;
	}

	internal static void ApplyUri(Uri uri)
	{
		ApplyDisplayNameItem(ResolveDisplayNameItemUri(uri) ?? throw new ArgumentException("Unknown API endpoint.", "uri"));
	}

	internal static void RunAction()
	{
		_displayNameItem5 = null;
		_text = null;
		SetBoolean(enabled: false);
		_displayNameItem.SetDateTimeOffset(DateTimeOffset.MinValue);
		_displayNameItem2.SetDateTimeOffset(DateTimeOffset.MinValue);
		_displayNameItem3.SetDateTimeOffset(DateTimeOffset.MinValue);
	}

	private static IEnumerable<DisplayNameItem> ResolveDisplayNameItem(string value)
	{
		DisplayNameItem[] source = ((!string.Equals(value, "zh-CN", StringComparison.OrdinalIgnoreCase)) ? new DisplayNameItem[3] { _displayNameItem, _displayNameItem2, _displayNameItem3 } : new DisplayNameItem[3] { _displayNameItem3, _displayNameItem, _displayNameItem2 });
		DateTimeOffset timestamp = DateTimeOffset.UtcNow;
		return source.Where((DisplayNameItem displayNameIte9) => displayNameIte9.GetDateTimeOffset() <= timestamp);
	}

	private static async Task<ReasonItem> SendHttpRequestAsync(HttpClient httpClient, DisplayNameItem displayNameItem, CancellationToken cancellationToken)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		HttpStatusCode? httpStatusCode = null;
		int num = 0;
		string text = "cancelled";
		try
		{
			string relativeUri = ((displayNameItem.GetKind() == Kind.Connectivity) ? "_connectivity" : "_health");
			using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, new Uri(displayNameItem.GetUri(), relativeUri));
			httpRequestMessage.Headers.CacheControl = new CacheControlHeaderValue
			{
				NoCache = true
			};
			using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			httpStatusCode = httpResponseMessage.StatusCode;
			if (httpResponseMessage.StatusCode != HttpStatusCode.OK)
			{
				text = $"HTTP {(int)httpResponseMessage.StatusCode}";
				return ReasonItem.CreateDisplayNameItem(displayNameItem, 0, "failed");
			}
			if (displayNameItem.GetKind() != Kind.Connectivity)
			{
				byte[] array = await LoadAsync(httpResponseMessage.Content, 8, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				num = array.Length;
				bool flag = ByteHelper.IsValidByte(array, Encoding.ASCII.GetBytes("Healthy"));
				text = (flag ? "ok" : "invalid body");
				return flag ? ReasonItem.Create(displayNameItem, num) : ReasonItem.CreateDisplayNameItem(displayNameItem, num, text);
			}
			ReasonItem reasonItem = await ResolveReasonItemAsync(httpResponseMessage, displayNameItem, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			num = reasonItem.GetNumber();
			text = reasonItem.Reason;
			return reasonItem;
		}
		catch (OperationCanceledException)
		{
			text = "cancelled or timed out";
			return ReasonItem.CreateDisplayNameItem(displayNameItem, num, text);
		}
		catch (Exception ex2)
		{
			text = ex2.GetType().Name;
			return ReasonItem.CreateDisplayNameItem(displayNameItem, num, text);
		}
		finally
		{
			AppLogger.Info($"API probe server={displayNameItem.DisplayName}; type={displayNameItem.GetKind()}; elapsed={stopwatch.ElapsedMilliseconds}ms; " + string.Format("status={0}; bytes={1}; result={2}", httpStatusCode.HasValue ? ((int)httpStatusCode.Value).ToString() : "none", num, text));
		}
	}

	private static async Task<ReasonItem> ResolveReasonItemAsync(HttpResponseMessage httpResponseMessage, DisplayNameItem displayNameItem, CancellationToken cancellationToken)
	{
		if (httpResponseMessage.Content.Headers.ContentEncoding.Count != 0)
		{
			return ReasonItem.CreateDisplayNameItem(displayNameItem, 0, "compressed response");
		}
		CacheControlHeaderValue cacheControl = httpResponseMessage.Headers.CacheControl;
		if (cacheControl == null || !cacheControl.NoStore)
		{
			return ReasonItem.CreateDisplayNameItem(displayNameItem, 0, "missing no-store");
		}
		if (!httpResponseMessage.Headers.TryGetValues("X-BoosterX-Probe", out var values) || values.Count() != 1 || !string.Equals(values.Single(), "reserve-v1", StringComparison.Ordinal))
		{
			return ReasonItem.CreateDisplayNameItem(displayNameItem, 0, "invalid probe header");
		}
		byte[] array = await LoadAsync(httpResponseMessage.Content, 32769, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (array.Length != 32768)
		{
			return ReasonItem.CreateDisplayNameItem(displayNameItem, array.Length, "invalid size");
		}
		return array.Skip(array.Length - _buffer.Length).SequenceEqual(_buffer) ? ReasonItem.Create(displayNameItem, array.Length) : ReasonItem.CreateDisplayNameItem(displayNameItem, array.Length, "invalid trailer");
	}

	private static async Task<byte[]> LoadAsync(HttpContent httpContent, int count, CancellationToken cancellationToken)
	{
		using Stream stream = await httpContent.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
		byte[] array = new byte[count];
		int i;
		int num;
		for (i = 0; i < array.Length; i += num)
		{
			num = await stream.ReadAsync(array, i, array.Length - i, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (num == 0)
			{
				break;
			}
		}
		if (i == array.Length)
		{
			return array;
		}
		Array.Resize(ref array, i);
		return array;
	}

	private static void ApplyDisplayNameItem(DisplayNameItem displayNameItem)
	{
		string text = _displayNameItem5?.DisplayName ?? _text ?? "none";
		_displayNameItem5 = displayNameItem;
		SetBoolean(enabled: true);
		_text = null;
		AppLogger.Info("API endpoint selected: " + text + " -> " + displayNameItem.DisplayName);
	}

	private static DisplayNameItem ResolveDisplayNameItemUri(Uri uri)
	{
		if (uri == null)
		{
			return null;
		}
		if (_displayNameItem5 != null && Uri.Compare(_displayNameItem5.GetUri(), uri, UriComponents.SchemeAndServer, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return _displayNameItem5;
		}
		return new DisplayNameItem[3] { _displayNameItem, _displayNameItem2, _displayNameItem3 }.FirstOrDefault((DisplayNameItem displayNameIte17) => Uri.Compare(displayNameIte17.GetUri(), uri, UriComponents.SchemeAndServer, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0);
	}
}
