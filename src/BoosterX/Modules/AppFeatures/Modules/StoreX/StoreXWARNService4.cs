using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed class StoreXWARNService4 : IStoreXWARN3
{
	private readonly string _name;

	public StoreXWARNService4()
		: this(DisabledDevicesService.Text25)
	{
	}

	internal StoreXWARNService4(string value)
	{
		_name = value ?? throw new ArgumentNullException("value");
	}

	public async Task<string> FormatTextAsync(AppXPackage appXPackage, IProgress<double> progress, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(appXPackage?.DownloadUrl))
		{
			throw new ArgumentException("Download URL is empty", "package");
		}
		cancellationToken.ThrowIfCancellationRequested();
		Directory.CreateDirectory(_name);
		string text2 = FormatText(appXPackage.PackageIdentityName ?? appXPackage.Name);
		string text3 = FormatText(appXPackage.Version);
		string text4 = FormatText(appXPackage.Architecture);
		bool flag;
		switch (appXPackage.FileExtension)
		{
		default:
			flag = false;
			break;
		case ".appxbundle":
		case ".msix":
		case ".msixbundle":
			flag = true;
			break;
		}
		string text5 = (flag ? appXPackage.FileExtension : ".appx");
		string text6 = text2 + "_" + text3 + "_" + text4 + text5;
		string text = Path.Combine(_name, text6);
		try
		{
			int num = 0;
			while (true)
			{
				cancellationToken.ThrowIfCancellationRequested();
				DeletePath(text);
				try
				{
					using HttpService4 httpService = new HttpService4(appXPackage.DownloadUrl, text);
					CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
					try
					{
						cts.CancelAfter(TimeSpan.FromMinutes(2.0));
						Stopwatch stopwatch = Stopwatch.StartNew();
						httpService.Subscribe(delegate(long? value4, long count4P1)
						{
							cts.CancelAfter(TimeSpan.FromMinutes(2.0));
							if (value4 > 0L && (stopwatch.ElapsedMilliseconds >= 100L || count4P1 == value4))
							{
								stopwatch.Restart();
								double value5 = (double)count4P1 / (double)value4.Value * 100.0;
								progress?.Report(value5);
							}
							return cancellationToken.IsCancellationRequested;
						});
						await httpService.SendHttpRequestAsync(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
						cancellationToken.ThrowIfCancellationRequested();
						if (!File.Exists(text))
						{
							throw new FileNotFoundException("Downloaded package file does not exist", text);
						}
						if (new FileInfo(text).Length == 0L)
						{
							throw new IOException("Downloaded package file is empty: " + text);
						}
						await Task.Run(delegate
						{
							using FileStream stream = File.OpenRead(text);
							ComputeHash(stream, appXPackage, cancellationToken);
						}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						return text;
					}
					finally
					{
						if (cts != null)
						{
							((IDisposable)cts).Dispose();
						}
					}
				}
				catch (Exception exception) when (IsValidException(exception, cancellationToken, num))
				{
					AppLogger.WarnString($"[StoreX-WARN] Transient download failure for {text6}; retrying attempt {num + 2}/{2}", exception);
					DeletePath(text);
					await Task.Delay(350, cancellationToken);
				}
				num++;
			}
		}
		catch (OperationCanceledException innerException) when (!cancellationToken.IsCancellationRequested)
		{
			DeletePath(text);
			throw new TimeoutException("The package download stopped responding.", innerException);
		}
		catch (OperationCanceledException)
		{
			DeletePath(text);
			throw;
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[StoreX-WARN] Download failed for " + text6, exception2);
			DeletePath(text);
			throw;
		}
	}

	Task<string> IStoreXWARN3.FormatTextAsync(AppXPackage appXPackage, IProgress<double> progress, CancellationToken cancellationToken)
	{

		return this.FormatTextAsync(appXPackage, progress, cancellationToken);
	}

	internal static void ComputeHash(Stream stream, AppXPackage appXPackage, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (appXPackage.ExpectedSize > 0L && stream.Length != appXPackage.ExpectedSize)
		{
			throw new InvalidDataException("Downloaded package size does not match Microsoft metadata.");
		}
		if (!string.IsNullOrWhiteSpace(appXPackage.ExpectedDigest))
		{
			byte[] array = Convert.FromBase64String(appXPackage.ExpectedDigest);
			string text = appXPackage.DigestAlgorithm?.Replace("-", string.Empty).ToUpperInvariant();
			object obj;
			if (!(text == "SHA256") && (text != null || array.Length != 32))
			{
				if (!(text == "SHA1") && (text != null || array.Length != 20))
				{
					throw new InvalidDataException("Unsupported package digest algorithm.");
				}
				obj = SHA1.Create();
			}
			else
			{
				obj = SHA256.Create();
			}
			using HashAlgorithm hashAlgorithm = (HashAlgorithm)obj;
			byte[] array2 = new byte[81920];
			int inputCount;
			while ((inputCount = stream.Read(array2, 0, array2.Length)) > 0)
			{
				cancellationToken.ThrowIfCancellationRequested();
				hashAlgorithm.TransformBlock(array2, 0, inputCount, array2, 0);
			}
			hashAlgorithm.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
			if (!ByteHelper.IsValidByte(hashAlgorithm.Hash, array))
			{
				throw new InvalidDataException("Downloaded package digest does not match Microsoft metadata.");
			}
			stream.Position = 0L;
		}
		ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
		try
		{
			System.IO.Compression.ZipArchiveEntry zipArchiveEntry = zipArchive.GetEntry("AppxManifest.xml") ?? zipArchive.GetEntry("AppxMetadata/AppxBundleManifest.xml");
			if (zipArchiveEntry != null && zipArchive.GetEntry("AppxSignature.p7x") != null && zipArchiveEntry.Length <= 4194304L)
			{
				using (Stream stream2 = zipArchiveEntry.Open())
				{
					XElement xElement10 = XDocument.Load(stream2).Root?.Elements().FirstOrDefault((XElement xElement9) => xElement9.Name.LocalName == "Identity");
					if (xElement10 == null || !string.Equals((string)xElement10.Attribute("Name"), appXPackage.PackageIdentityName, StringComparison.OrdinalIgnoreCase) || !Version.TryParse((string)xElement10.Attribute("Version"), out var result) || result.ToString() != appXPackage.Version)
					{
						throw new InvalidDataException("Downloaded package identity does not match the selected version.");
					}
					cancellationToken.ThrowIfCancellationRequested();
					return;
				}
			}
			throw new InvalidDataException("The download is not a signed AppX/MSIX package.");
		}
		finally
		{
			((IDisposable)zipArchive).Dispose();
		}
	}

	internal static bool IsValidException(Exception exception, CancellationToken cancellationToken, int count2)
	{
		if (count2 < 1 && !cancellationToken.IsCancellationRequested)
		{
			if (exception is TaskCanceledException)
			{
				return true;
			}
			Exception ex = exception;
			while (true)
			{
				if (ex != null)
				{
					if (ex is SocketException)
					{
						break;
					}
					if (ex is WebException ex2)
					{
						switch (ex2.Status)
						{
						case WebExceptionStatus.NameResolutionFailure:
						case WebExceptionStatus.ConnectFailure:
						case WebExceptionStatus.ReceiveFailure:
						case WebExceptionStatus.SendFailure:
						case WebExceptionStatus.ConnectionClosed:
						case WebExceptionStatus.KeepAliveFailure:
						case WebExceptionStatus.Timeout:
						case WebExceptionStatus.ProxyNameResolutionFailure:
							return true;
						}
					}
					ex = ex.InnerException;
					continue;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "unknown";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		string text = value;
		char[] array = invalidFileNameChars;
		foreach (char oldChar in array)
		{
			text = text.Replace(oldChar, '_');
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return "unknown";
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
			AppLogger.WarnString("[StoreX-WARN] Failed to delete partial package " + value, exception);
		}
	}
}
