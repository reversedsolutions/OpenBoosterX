using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class UpdaterService : IDisposable
{
	private sealed class SubEntry
	{
		private int _number;

		private string _text;

		private string _text2;

		private string _text3;

		private string _text4;

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}

		public string GetText4()
		{
			return _text4;
		}

		public void SetText3(string value)
		{
			_text4 = value;
		}
	}

	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(3.0);

	private static readonly TimeSpan _duration2 = TimeSpan.FromSeconds(10.0);

	private readonly HttpClient _httpClient;

	private readonly TimeSpan _duration3;

	private readonly TimeSpan _duration4;

	private readonly string _name;

	private CancellationTokenSource _cts;

	public UpdaterService(HttpMessageHandler httpMessageHandler = null, TimeSpan? timeout = null, TimeSpan? timeout2 = null, string text3 = null)
	{
		_httpClient = ((httpMessageHandler == null) ? new HttpClient() : new HttpClient(httpMessageHandler, disposeHandler: true));
		_httpClient.Timeout = Timeout.InfiniteTimeSpan;
		_duration3 = timeout ?? _duration;
		_duration4 = timeout2 ?? _duration2;
		_name = text3;
	}

	internal static bool TryGetValue(string value, IEnumerable<string> items, string text2, string text3, out VersionModel18 versionModel18)
	{
		versionModel18 = null;
		if (TryGetValueString(value, out var _) && !string.IsNullOrWhiteSpace(text3) && text3.Length == 64 && !text3.Any((char ch11) => !Uri.IsHexDigit(ch11)))
		{
			List<string> list = (items ?? Enumerable.Empty<string>()).Where((string value12) => !string.IsNullOrWhiteSpace(value12)).ToList();
			if (list.Count == 0 && !string.IsNullOrWhiteSpace(text2))
			{
				list.Add(text2);
			}
			List<Uri> list2 = new List<Uri>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in list)
			{
				if (Uri.TryCreate(item, UriKind.Absolute, out var result) && string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
				{
					if (hashSet.Add(result.AbsoluteUri))
					{
						list2.Add(result);
					}
					continue;
				}
				return false;
			}
			if (list2.Count == 0)
			{
				return false;
			}
			VersionModel18 versionModel19 = new VersionModel18();
			versionModel19.Version = value;
			versionModel19.SetReadOnlyList(list2);
			versionModel19.SetText(text3.ToUpperInvariant());
			versionModel18 = versionModel19;
			return true;
		}
		return false;
	}

	internal static IReadOnlyList<Uri> ResolveUri(IReadOnlyList<Uri> items)
	{
		if (items != null && items.Count != 0)
		{
			List<Uri> list = new List<Uri>(5);
			for (int i = 0; i < 5; i++)
			{
				list.Add(items[i % items.Count]);
			}
			return list;
		}
		return Array.Empty<Uri>();
	}

	public async Task CleanupResourcesAsync(VersionModel18 versionModel18, IProgress<DoubleHandler5> progress, CancellationToken cancellationToken)
	{
		if (versionModel18 == null)
		{
			throw new BoosterXException6(MetadataMode.Metadata, "Update metadata is missing.");
		}
		CancelOperation();
		_cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		try
		{
			string text = await EnsureDirectoryAsync(versionModel18, _name ?? GetString(), progress, _cts.Token);
			progress?.Report(new DoubleHandler5((BoosterXOptionKind25)2));
			await Task.Run(delegate
			{
				LaunchProcess(text, _cts.Token);
			}, _cts.Token);
		}
		finally
		{
			_cts.Dispose();
			_cts = null;
		}
	}

	internal async Task<string> EnsureDirectoryAsync(VersionModel18 versionModel18, string text, IProgress<DoubleHandler5> progress, CancellationToken cancellationToken)
	{
		Directory.CreateDirectory(text);
		IReadOnlyList<Uri> readOnlyList = ResolveUri(versionModel18.GetReadOnlyList());
		BoosterXException6 boosterXException = null;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			cancellationToken.ThrowIfCancellationRequested();
			Uri uri = readOnlyList[i];
			string text2 = Path.Combine(text, $"BoosterX-{Guid.NewGuid():N}.part");
			try
			{
				progress?.Report(new DoubleHandler5((BoosterXOptionKind25)0, null, i + 1, readOnlyList.Count));
				await SendHttpRequestAsync(uri, text2, i + 1, readOnlyList.Count, progress, cancellationToken);
				progress?.Report(new DoubleHandler5((BoosterXOptionKind25)1));
				await UpdateAsyncString(text2, versionModel18, cancellationToken);
				return text2;
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				DeletePath(text2);
				throw;
			}
			catch (BoosterXException6 boosterXException2)
			{
				boosterXException = boosterXException2;
				AppLogger.WarnString($"[Updater] Attempt {i + 1}/{readOnlyList.Count} failed for {uri}. {boosterXException2.Message}", boosterXException2);
				DeletePath(text2);
			}
			catch (HttpRequestException exception)
			{
				boosterXException = new BoosterXException6(MetadataMode.Network, "The update request failed.", exception);
				AppLogger.WarnString($"[Updater] Attempt {i + 1}/{readOnlyList.Count} failed for {uri}.", exception);
				DeletePath(text2);
			}
			catch (IOException exception2)
			{
				boosterXException = new BoosterXException6(MetadataMode.Network, "The update stream failed.", exception2);
				AppLogger.WarnString($"[Updater] Attempt {i + 1}/{readOnlyList.Count} failed for {uri}.", exception2);
				DeletePath(text2);
			}
		}
		throw boosterXException ?? new BoosterXException6(MetadataMode.MirrorsUnavailable, "No update mirror completed successfully.");
	}

	public void CancelOperation()
	{
		try
		{
			_cts?.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	public static bool Matches(string[] values)
	{
		if (values != null && values.Length == 2 && string.Equals(values[0], "--apply-update", StringComparison.OrdinalIgnoreCase))
		{
			return !string.IsNullOrWhiteSpace(values[1]);
		}
		return false;
	}

	public static async Task UpdateAsync(string value)
	{
		SubEntry subEntry = null;
		try
		{
			subEntry = ResolveSubEntry(value);
			await CleanupResourcesAsyncInt32(subEntry.GetNumber(), 30000);
			DeletePath(subEntry.GetText4());
			RunActionString(subEntry.GetText2(), subEntry.GetText(), subEntry.GetText3(), LaunchProcessString);
		}
		catch (Exception ex)
		{
			AppLogger.WarnString("[Updater] Failed to apply the downloaded update.", ex);
			if (subEntry != null)
			{
				WriteFile(subEntry.GetText4(), MetadataMode.Apply);
				if (!(ex is TimeoutException))
				{
					RunAction2(subEntry.GetText());
				}
			}
		}
	}

	public static bool ReadFile(out MetadataMode metadataMode)
	{
		metadataMode = MetadataMode.Apply;
		string text = GetText();
		try
		{
			if (!File.Exists(text))
			{
				return false;
			}
			string value = File.ReadAllText(text).Trim();
			DeletePath(text);
			return Enum.TryParse<MetadataMode>(value, ignoreCase: true, out metadataMode);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Updater] Failed to read the apply-failure marker.", exception);
			return false;
		}
	}

	public static void RunAction()
	{
		try
		{
			string fileName = Process.GetCurrentProcess().MainModule.FileName;
			DeletePath(fileName + ".backup");
			DeletePath(fileName + ".update");
			string @string = GetString();
			string[] array = (Directory.Exists(@string) ? Directory.GetFiles(@string, "*.part") : Array.Empty<string>());
			for (int i = 0; i < array.Length; i++)
			{
				DeletePath(array[i]);
			}
			DeletePath(Path.Combine(@string, "BoosterX.UpdateRunner.exe"));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Updater] Failed to clean update artifacts after startup.", exception);
		}
	}

	public void Dispose()
	{
		CancelOperation();
		_cts?.Dispose();
		_httpClient.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private async Task SendHttpRequestAsync(Uri uri, string text, int count2, int count3, IProgress<DoubleHandler5> progress, CancellationToken cancellationToken)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		cancellationTokenSource.CancelAfter(_duration3);
		HttpResponseMessage httpResponseMessage;
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, uri);
			httpResponseMessage = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token);
		}
		catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
		{
			throw new BoosterXException6(MetadataMode.Network, "The mirror did not return the first bytes in time.", exception);
		}
		using (httpResponseMessage)
		{
			if (httpResponseMessage.StatusCode >= HttpStatusCode.OK && httpResponseMessage.StatusCode < HttpStatusCode.MultipleChoices)
			{
				if (httpResponseMessage.Content == null)
				{
					throw new BoosterXException6(MetadataMode.MirrorsUnavailable, "The mirror returned an empty HTTP response.");
				}
				long? contentLength = httpResponseMessage.Content.Headers.ContentLength;
				using (Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync())
				{
					using FileStream fileStream = new FileStream(text, System.IO.FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
					byte[] array = new byte[81920];
					int num;
					try
					{
						num = await stream.ReadAsync(array, 0, array.Length, cancellationTokenSource.Token);
					}
					catch (OperationCanceledException exception2) when (!cancellationToken.IsCancellationRequested)
					{
						throw new BoosterXException6(MetadataMode.Network, "The mirror did not return the first bytes in time.", exception2);
					}
					long num2 = 0L;
					while (num > 0)
					{
						await fileStream.WriteAsync(array, 0, num, cancellationToken);
						num2 += num;
						progress?.Report(new DoubleHandler5((BoosterXOptionKind25)0, ResolveDouble(num2, contentLength), count2, count3));
						using CancellationTokenSource cancellationTokenSource2 = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
						cancellationTokenSource2.CancelAfter(_duration4);
						try
						{
							num = await stream.ReadAsync(array, 0, array.Length, cancellationTokenSource2.Token);
						}
						catch (OperationCanceledException exception3) when (!cancellationToken.IsCancellationRequested)
						{
							throw new BoosterXException6(MetadataMode.Network, "The update download stopped making progress.", exception3);
						}
					}
					await fileStream.FlushAsync(cancellationToken);
				}
				return;
			}
			throw new BoosterXException6(MetadataMode.MirrorsUnavailable, $"The mirror returned HTTP {(int)httpResponseMessage.StatusCode}.");
		}
	}

	private static async Task UpdateAsyncString(string value, VersionModel18 versionModel18, CancellationToken cancellationToken)
	{
		if (!string.Equals(await Task.Run(() => ComputeHash(value, cancellationToken), cancellationToken), versionModel18.GetText(), StringComparison.OrdinalIgnoreCase))
		{
			throw new BoosterXException6(MetadataMode.Integrity, "The downloaded file SHA-256 does not match release metadata.");
		}
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(value);
		string text = versionInfo.ProductVersion ?? versionInfo.FileVersion;
		if (!TryGetValueString(versionModel18.Version, out var version) || !TryGetValueString(text, out var version2) || version != version2)
		{
			throw new BoosterXException6(MetadataMode.Integrity, "The downloaded file version '" + text + "' does not match '" + versionModel18.Version + "'.");
		}
	}

	private static string ComputeHash(string value, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		FileStream fileStream = new FileStream(value, System.IO.FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.SequentialScan);
		try
		{
			using SHA256 sHA = SHA256.Create();
			byte[] array = sHA.ComputeHash(fileStream);
			cancellationToken.ThrowIfCancellationRequested();
			return BitConverter.ToString(array).Replace("-", string.Empty);
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	private static bool TryGetValueString(string value, out Version version)
	{
		version = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (!Version.TryParse(ByteHelper.Compute2(value.Replace(',', '.').Split(' ')), out var result))
		{
			return false;
		}
		version = new Version(result.Major, Math.Max(0, result.Minor), Math.Max(0, result.Build), Math.Max(0, result.Revision));
		return true;
	}

	private static double? ResolveDouble(long value, long? count)
	{
		if (count.HasValue && count.Value > 0L)
		{
			return Math.Min(100.0, (double)value * 100.0 / (double)count.Value);
		}
		return null;
	}

	private static void LaunchProcess(string value, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		string fileName = Process.GetCurrentProcess().MainModule.FileName;
		string workingDirectory = Path.GetDirectoryName(fileName) ?? throw new InvalidOperationException("The BoosterX executable directory is unavailable.");
		string text = fileName + ".update";
		string value2 = fileName + ".backup";
		string @string = GetString();
		string text2 = Path.Combine(@string, "BoosterX.UpdateRunner.exe");
		string text3 = GetText();
		Directory.CreateDirectory(@string);
		File.Copy(value, text, overwrite: true);
		File.Copy(value, text2, overwrite: true);
		DeletePath(value);
		DeletePath(value2);
		DeletePath(text3);
		AnonymousPipeServerStream anonymousPipeServerStream = new AnonymousPipeServerStream(PipeDirection.Out, HandleInheritability.Inheritable);
		try
		{
			string clientHandleAsString = anonymousPipeServerStream.GetClientHandleAsString();
			Process process = Process.Start(new ProcessStartInfo
			{
				FileName = text2,
				Arguments = "--apply-update " + clientHandleAsString,
				WorkingDirectory = workingDirectory,
				UseShellExecute = false,
				CreateNoWindow = true
			}) ?? throw new BoosterXException6(MetadataMode.Apply, "The update runner could not be started.");
			anonymousPipeServerStream.DisposeLocalCopyOfClientHandle();
			using StreamWriter streamWriter = new StreamWriter(anonymousPipeServerStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 1024, leaveOpen: true)
			{
				AutoFlush = true
			};
			streamWriter.WriteLine(Process.GetCurrentProcess().Id);
			streamWriter.WriteLine(fileName);
			streamWriter.WriteLine(text);
			streamWriter.WriteLine(value2);
			streamWriter.WriteLine(text3);
			process.Dispose();
		}
		finally
		{
			((IDisposable)anonymousPipeServerStream).Dispose();
		}
	}

	private static SubEntry ResolveSubEntry(string value)
	{
		AnonymousPipeClientStream anonymousPipeClientStream = new AnonymousPipeClientStream(PipeDirection.In, value);
		try
		{
			StreamReader streamReader = new StreamReader(anonymousPipeClientStream, Encoding.UTF8);
			try
			{
				if (!int.TryParse(streamReader.ReadLine(), out var result) || result <= 0)
				{
					throw new InvalidDataException("The update parent PID is invalid.");
				}
				string text = streamReader.ReadLine();
				string text2 = streamReader.ReadLine();
				string text3 = streamReader.ReadLine();
				string text4 = streamReader.ReadLine();
				if (new string[4] { text, text2, text3, text4 }.Any(string.IsNullOrWhiteSpace))
				{
					throw new InvalidDataException("The update apply request is incomplete.");
				}
				string directoryName = Path.GetDirectoryName(Path.GetFullPath(text));
				if (!string.Equals(directoryName, Path.GetDirectoryName(Path.GetFullPath(text2)), StringComparison.OrdinalIgnoreCase) || !string.Equals(directoryName, Path.GetDirectoryName(Path.GetFullPath(text3)), StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidDataException("Target, payload and backup must be in the same directory.");
				}
				SubEntry subEntry = new SubEntry();
				subEntry.SetNumber(result);
				subEntry.SetText(Path.GetFullPath(text));
				subEntry.SetTextString(Path.GetFullPath(text2));
				subEntry.SetText2(Path.GetFullPath(text3));
				subEntry.SetText3(Path.GetFullPath(text4));
				return subEntry;
			}
			finally
			{
				((IDisposable)streamReader).Dispose();
			}
		}
		finally
		{
			((IDisposable)anonymousPipeClientStream).Dispose();
		}
	}

	internal static async Task CleanupResourcesAsyncInt32(int value, int count)
	{
		try
		{
			Process process = Process.GetProcessById(value);
			try
			{
				if (!(await Task.Run(() => process.WaitForExit(count))))
				{
					throw new TimeoutException("The previous BoosterX process did not exit in time.");
				}
			}
			finally
			{
				if (process != null)
				{
					((IDisposable)process).Dispose();
				}
			}
		}
		catch (ArgumentException)
		{
		}
	}

	internal static void RunActionString(string value, string text, string text2, Action<string> callback)
	{
		File.Replace(value, text, text2, ignoreMetadataErrors: true);
		try
		{
			callback(text);
		}
		catch (Exception exception)
		{
			CopyFile(text, text2);
			throw new BoosterXException6(MetadataMode.Apply, "The updated executable could not be started.", exception);
		}
	}

	private static void CopyFile(string value, string text)
	{
		if (File.Exists(text))
		{
			if (File.Exists(value))
			{
				File.Replace(text, value, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text, value);
			}
		}
	}

	private static void LaunchProcessString(string value)
	{
		string workingDirectory = Path.GetDirectoryName(value) ?? AppDomain.CurrentDomain.BaseDirectory;
		Process.Start(new ProcessStartInfo
		{
			FileName = value,
			WorkingDirectory = workingDirectory,
			UseShellExecute = true
		});
	}

	private static void RunAction2(string value)
	{
		try
		{
			if (File.Exists(value))
			{
				LaunchProcessString(value);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Updater] Failed to restart the existing BoosterX executable.", exception);
		}
	}

	private static void WriteFile(string value, MetadataMode metadataMode)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(value);
			if (!string.IsNullOrWhiteSpace(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(value, metadataMode.ToString(), Encoding.UTF8);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Updater] Failed to write the apply-failure marker.", exception);
		}
	}

	private static string GetString()
	{
		return DisabledDevicesService.Text53;
	}

	private static string GetText()
	{
		return Path.Combine(GetString(), "apply-failure.txt");
	}

	private static void DeletePath(string value)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(value) && File.Exists(value))
			{
				File.Delete(value);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Updater] Failed to delete update artifact '" + value + "'.", exception);
		}
	}
}
