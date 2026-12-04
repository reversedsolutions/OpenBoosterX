using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;
using BoosterX.UI;
using PIManagerX;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed class StoreXWARNService3 : IStoreXWARN
{
	internal sealed class CheckedUtcItem
	{
		[JsonProperty("checkedUtc")]
		public DateTime CheckedUtc { get; set; }

		[JsonProperty("product")]
		public LastModifiedDateDto2 Product { get; set; }
	}

	private readonly IAppXPackageProvider _appXPackageProvider;

	private readonly object _syncRoot = new object();

	private readonly ConcurrentDictionary<string, LastModifiedDateDto2> _cache = new ConcurrentDictionary<string, LastModifiedDateDto2>(StringComparer.OrdinalIgnoreCase);

	private readonly ConcurrentDictionary<string, IList<UriEntry>> _cache2 = new ConcurrentDictionary<string, IList<UriEntry>>(StringComparer.OrdinalIgnoreCase);

	private readonly ConcurrentDictionary<string, DateTime> _cache3 = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

	private readonly ConcurrentDictionary<string, DateTime> _cache4 = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

	private readonly ConcurrentDictionary<string, SemaphoreSlim> _cache5 = new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);

	private static readonly TimeSpan _duration = TimeSpan.FromMinutes(15.0);

	private static readonly TimeSpan _duration2 = TimeSpan.FromMinutes(10.0);

	private static readonly Lazy<Version> _lazy = new Lazy<Version>(delegate
	{
		BoosterXWin32.OsVersionInfoEx osVersionInfoEx = default(BoosterXWin32.OsVersionInfoEx);
		osVersionInfoEx.Size = Marshal.SizeOf<BoosterXWin32.OsVersionInfoEx>();
		BoosterXWin32.OsVersionInfoEx versionInfo = osVersionInfoEx;
		return (BoosterXWin32.RtlGetVersion(ref versionInfo) != 0) ? Environment.OSVersion.Version : new Version(versionInfo.Major, versionInfo.Minor, versionInfo.Build, 0);
	});

	private BoosterX.Core.StoreXWARNService _storeXWARNService;

	private string _text;

	public USModeManager2 Options { get; }

	public StoreXWARNService3(IAppXPackageProvider appXPackageProvider)
	{
		USModeManager2 uSModeManager = new USModeManager2();
		uSModeManager.SetText(string.Empty);
		uSModeManager.SetUSMode(USMode.US);
		uSModeManager.SetivMode(ivMode.en);
		uSModeManager.SetStoreXWARNKind((StoreXWARNKind)0);
		uSModeManager.SetStoreXWARNOption((StoreXWARNOption)0);
		uSModeManager.SetDesktopMode(DesktopMode.Desktop);
		Options = uSModeManager;
		_appXPackageProvider = appXPackageProvider ?? throw new ArgumentNullException("cache");
	}

	private BoosterX.Core.StoreXWARNService GetStoreXWARNService()
	{
		string value;
		return TryResolve(out value);
	}

	private BoosterX.Core.StoreXWARNService TryResolve(out string value)
	{
		USModeManager uSModeManager = GetUSModeManager();
		value = uSModeManager.GetText2() + "-" + uSModeManager.GetText();
		lock (_syncRoot)
		{
			if (_storeXWARNService == null || !string.Equals(_text, value, StringComparison.OrdinalIgnoreCase))
			{
				Options.SetUSMode(uSModeManager.GetUSMode());
				Options.SetivMode(uSModeManager.GetivMode());
				_text = value;
				_appXPackageProvider.ResetState();
				_cache.Clear();
				_cache2.Clear();
				_cache3.Clear();
				_cache4.Clear();
				_storeXWARNService = new BoosterX.Core.StoreXWARNService(Options.GetStoreXWARNKind(), uSModeManager);
			}
			return _storeXWARNService;
		}
	}

	private static USModeManager GetUSModeManager()
	{
		string text = AppSettings.Stored.GetLanguage();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = Thread.CurrentThread.CurrentUICulture?.Name;
		}
		CultureInfo cultureInfo;
		try
		{
			cultureInfo = (string.IsNullOrWhiteSpace(text) ? CultureInfo.GetCultureInfo("en-US") : CultureInfo.GetCultureInfo(text));
		}
		catch (CultureNotFoundException)
		{
			cultureInfo = CultureInfo.GetCultureInfo("en-US");
		}
		string twoLetterISOLanguageName = cultureInfo.TwoLetterISOLanguageName;
		string value;
		try
		{
			value = new RegionInfo(cultureInfo.Name).TwoLetterISORegionName;
		}
		catch
		{
			string[] array = cultureInfo.Name.Split('-');
			value = ((array.Length > 1) ? array[array.Length - 1] : "US");
		}
		if (!Enum.TryParse<ivMode>(twoLetterISOLanguageName, ignoreCase: true, out var result))
		{
			result = ivMode.en;
		}
		if (!Enum.TryParse<USMode>(value, ignoreCase: true, out var result2))
		{
			result2 = USMode.US;
		}
		return new USModeManager(result2, result, flag2: true);
	}

	public async Task<PackagesModel2> ResolvePackagesModel2Async(string value, CoreController28 coreController28 = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		string text = value?.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return PackagesModel2.Create(value);
		}
		if (coreController28 == null)
		{
			coreController28 = new CoreController28();
		}
		BoosterX.Core.StoreXWARNService storeXWARNService = GetStoreXWARNService();
		string text2;
		List<AppXPackage> source = ((!MatchPattern(text, out text2)) ? (await ResolveListAsync(text, storeXWARNService, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) : (await ResolveListAsyncString(text2, storeXWARNService, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
		PackagesModel2 packagesModel = new PackagesModel2();
		packagesModel.SetText(text);
		packagesModel.Packages = source.Where((AppXPackage appXPackage32) => !string.IsNullOrWhiteSpace(appXPackage32.ProductId)).GroupBy((AppXPackage appXPackage33) => appXPackage33.ProductId, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, AppXPackage> grouping34) => grouping34.First())
			.Take(Math.Max(1, coreController28.GetNumber()))
			.ToList();
		return packagesModel;
	}

	Task<PackagesModel2> IStoreXWARN.ResolvePackagesModel2Async(string value, CoreController28 coreController28 = null, CancellationToken cancellationToken = default(CancellationToken))
	{

		return this.ResolvePackagesModel2Async(value, coreController28, cancellationToken);
	}

	public async Task<PackagesModel2> ResolvePackagesModel2Async2(string value, int count, CancellationToken cancellationToken)
	{
		string text = value?.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return PackagesModel2.Create(value);
		}
		List<AppXPackage> source = await ResolveListAsync(text, GetStoreXWARNService(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		PackagesModel2 packagesModel = new PackagesModel2();
		packagesModel.SetText(text);
		packagesModel.Packages = source.Take(Math.Max(1, count)).ToList();
		return packagesModel;
	}

	Task<PackagesModel2> IStoreXWARN.ResolvePackagesModel2Async2(string value, int count, CancellationToken cancellationToken)
	{

		return this.ResolvePackagesModel2Async2(value, count, cancellationToken);
	}

	public async Task<AppXPackage> ResolveAppXPackageAsync(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		BoosterX.Core.StoreXWARNService storeXWARNService = GetStoreXWARNService();
		AppXPackage appXPackage = _appXPackageProvider.ResolveAppXPackage(value);
		return (await ResolveListAsyncString(value, storeXWARNService, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault() ?? appXPackage;
	}

	Task<AppXPackage> IStoreXWARN.ResolveAppXPackageAsync(string value, CancellationToken cancellationToken = default(CancellationToken))
	{

		return this.ResolveAppXPackageAsync(value, cancellationToken);
	}

	public async Task<AppXPackage> ResolveAppXPackageAsync2(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			try
			{
				LastModifiedDateDto2 lastModifiedDateDto = await RunSynchronizedAsync(value, cancellationToken, (StoreXWARNOption)2).ConfigureAwait(continueOnCapturedContext: false);
				return (lastModifiedDateDto == null) ? null : ResolveAppXPackage(lastModifiedDateDto.ProductId, lastModifiedDateDto);
			}
			catch (CustomCustomBoosterXException5 customCustomBoosterXException)
			{
				AppLogger.Info("[StoreX-INFO] Package family " + value + " was not found: " + customCustomBoosterXException.Message);
				return null;
			}
		}
		return null;
	}

	Task<AppXPackage> IStoreXWARN.ResolveAppXPackageAsync2(string value, CancellationToken cancellationToken = default(CancellationToken))
	{

		return this.ResolveAppXPackageAsync2(value, cancellationToken);
	}

	public async Task<AppXPackage> ResolveAppXPackageAsync3(string value, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await ResolveAppXPackageAsync(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task<AppXPackage> IStoreXWARN.ResolveAppXPackageAsync3(string value, CancellationToken cancellationToken = default(CancellationToken))
	{

		return this.ResolveAppXPackageAsync3(value, cancellationToken);
	}

	public async Task<IReadOnlyList<AppXPackage>> ResolveReadOnlyListAsync(string value, CancellationToken cancellationToken)
	{
		LastModifiedDateDto2 lastModifiedDateDto = await RunSynchronizedAsync(value, cancellationToken, (StoreXWARNOption)0).ConfigureAwait(continueOnCapturedContext: false);
		AppXPackage appXPackage = ((lastModifiedDateDto == null) ? null : ResolveAppXPackage(value, lastModifiedDateDto));
		if (appXPackage != null && lastModifiedDateDto != null)
		{
			BoosterX.Core.StoreXWARNService storeXWARNService = GetStoreXWARNService();
			IList<UriEntry> list = await RunSynchronizedAsyncString(value, lastModifiedDateDto, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			ApplicationsDto applicationsDto = ResolveApplicationsDto(lastModifiedDateDto, null, null);
			UriEntry uriEntry84 = ((applicationsDto == null) ? null : list.FirstOrDefault((UriEntry uriEntry82) => string.Equals(uriEntry82.Text, applicationsDto.PackageFullName, StringComparison.OrdinalIgnoreCase)));
			if (uriEntry84 == null)
			{
				uriEntry84 = ResolveUriEntry2(list.Where((UriEntry uriEntry35) => !Matches(uriEntry35)).ToList(), null);
			}
			if (uriEntry84 == null)
			{
				return Array.Empty<AppXPackage>();
			}
			List<UriEntry> list2 = ResolveUriEntryLastModifiedDateDto2(lastModifiedDateDto, list, uriEntry84, null).Select(ResolveUriEntry).ToList();
			await storeXWARNService.CleanupResourcesAsync(list2, null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return list2.Select((UriEntry uriEntry83) => ResolveAppXPackage2(appXPackage, uriEntry83, !string.Equals(uriEntry83.Text, uriEntry84.Text, StringComparison.OrdinalIgnoreCase))).ToList();
		}
		return Array.Empty<AppXPackage>();
	}

	Task<IReadOnlyList<AppXPackage>> IStoreXWARN.ResolveReadOnlyListAsync(string value, CancellationToken cancellationToken)
	{

		return this.ResolveReadOnlyListAsync(value, cancellationToken);
	}

	private async Task<List<AppXPackage>> ResolveListAsync(string value, BoosterX.Core.StoreXWARNService storeXWARNService, CancellationToken cancellationToken)
	{
		List<AppXPackage> list = new List<AppXPackage>();
		TitleDto obj = await storeXWARNService.ResolveTitleDtoAsync(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		List<CategoriesDto> list2;
		if (obj != null)
		{
			list2 = obj.ProductsList;
			if (list2 != null)
			{
				goto IL_00a8;
			}
		}
		list2 = new List<CategoriesDto>();
		goto IL_00a8;
		IL_00a8:
		foreach (CategoriesDto item in list2)
		{
			cancellationToken.ThrowIfCancellationRequested();
			double result;
			AppXPackage appXPackage = new AppXPackage
			{
				ProductId = item.ProductId,
				Name = item.Title,
				IconUrl = FormatText(item),
				AverageRating = (double.TryParse(item.AverageRating, out result) ? result : 0.0),
				Price = item.Price
			};
			list.Add(appXPackage);
			_appXPackageProvider.ApplyAppXPackage(appXPackage);
		}
		return list;
	}

	private async Task<List<AppXPackage>> ResolveListAsyncString(string value, BoosterX.Core.StoreXWARNService storeXWARNService, CancellationToken cancellationToken)
	{
		List<AppXPackage> list = new List<AppXPackage>();
		try
		{
			LastModifiedDateDto2 lastModifiedDateDto = await RunSynchronizedAsync(value, cancellationToken, (StoreXWARNOption)0).ConfigureAwait(continueOnCapturedContext: false);
			if (lastModifiedDateDto != null)
			{
				AppXPackage item = ResolveAppXPackage(value, lastModifiedDateDto);
				list.Add(item);
			}
		}
		catch (CustomCustomBoosterXException5 customCustomBoosterXException)
		{
			AppLogger.Info("[StoreX-INFO] Product " + value + " was not found: " + customCustomBoosterXException.Message);
		}
		return list;
	}

	private AppXPackage ResolveAppXPackage(string value, LastModifiedDateDto2 lastModifiedDateDto2)
	{
		string productId = (string.IsNullOrWhiteSpace(lastModifiedDateDto2.ProductId) ? value : lastModifiedDateDto2.ProductId);
		AppXPackage appXPackage = new AppXPackage();
		List<OriginalReleaseDateDto2> marketProperties = lastModifiedDateDto2.MarketProperties;
		List<AverageRatingDto> list = ((marketProperties == null) ? null : ByteHelper.Compute(marketProperties)?.UsageData);
		appXPackage.ProductId = productId;
		List<DeveloperNameDto> localizedProperties = lastModifiedDateDto2.LocalizedProperties;
		string text;
		if (localizedProperties != null)
		{
			DeveloperNameDto developerNameDto = ByteHelper.Compute(localizedProperties);
			if (developerNameDto != null)
			{
				text = developerNameDto.ProductTitle;
				if (text != null)
				{
					goto IL_006c;
				}
			}
		}
		text = appXPackage.Name;
		goto IL_006c;
		IL_006c:
		appXPackage.Name = text;
		appXPackage.IconUrl = FormatTextLastModifiedDateDto2(lastModifiedDateDto2) ?? appXPackage.IconUrl;
		appXPackage.AverageRating = ((list == null || list.Count <= 0) ? 0.0 : ((list.Count > 2) ? list[2] : list.Last()).AverageRating);
		appXPackage.PackageIdentityName = lastModifiedDateDto2.Properties?.PackageIdentityName;
		appXPackage.PackageFamilyName = lastModifiedDateDto2.Properties?.PackageFamilyName;
		List<DeveloperNameDto> localizedProperties2 = lastModifiedDateDto2.LocalizedProperties;
		appXPackage.Publisher = ((localizedProperties2 == null) ? null : ByteHelper.Compute(localizedProperties2)?.PublisherName);
		List<DeveloperNameDto> localizedProperties3 = lastModifiedDateDto2.LocalizedProperties;
		appXPackage.Description = ((localizedProperties3 == null) ? null : ByteHelper.Compute(localizedProperties3)?.ProductDescription);
		ApplicationsDto applicationsDto = ResolveApplicationsDto(lastModifiedDateDto2, null, null);
		appXPackage.Size = applicationsDto?.MaxDownloadSizeInBytes ?? 0L;
		appXPackage.Version = FormatText3(applicationsDto?.PackageFullName);
		appXPackage.Architecture = MatchPatternString(applicationsDto?.PackageFullName);
		appXPackage.HasPackageMetadata = applicationsDto != null;
		appXPackage.CatalogCheckedUtc = (_cache3.TryGetValue(value, out var value2) ? value2 : DateTime.MinValue);
		appXPackage.Price = CalculateValueLastModifiedDateDto2(lastModifiedDateDto2);
		appXPackage.HasCatalogDetails = true;
		_appXPackageProvider.ApplyAppXPackage(appXPackage);
		return appXPackage;
	}

	private static string FormatText(CategoriesDto categoriesDto)
	{
		ImageTypeDto imageTypeDto38 = ResolveImageTypeDto(categoriesDto?.Images, (ImageTypeDto imageTypeDto36) => string.Equals(imageTypeDto36?.ImageType, "logo", StringComparison.OrdinalIgnoreCase));
		if (imageTypeDto38 != null)
		{
			return FormatTextString(imageTypeDto38.Url);
		}
		ImageTypeDto imageTypeDto39 = ResolveImageTypeDto(categoriesDto?.Images, (ImageTypeDto imageTypeDto37) => true);
		if (imageTypeDto39 != null)
		{
			return FormatTextString(imageTypeDto39.Url);
		}
		return FormatTextString(categoriesDto?.IconUrl);
	}

	internal static ImageTypeDto ResolveImageTypeDto(IEnumerable<ImageTypeDto> items, Func<ImageTypeDto, bool> selector)
	{
		List<ImageTypeDto> list = items?.Where((ImageTypeDto imageTypeDto103) => imageTypeDto103 != null && !string.IsNullOrWhiteSpace(imageTypeDto103.Url) && selector(imageTypeDto103)).ToList();
		if (list != null && list.Count != 0)
		{
			return list.Where((ImageTypeDto imageTypeDto38) => imageTypeDto38.Width >= 256L && imageTypeDto38.Height >= 256L).OrderBy((ImageTypeDto imageTypeDto39) => CalculateValue(imageTypeDto39.Width, imageTypeDto39.Height)).ThenBy((ImageTypeDto imageTypeDto40) => imageTypeDto40.Width)
				.ThenBy((ImageTypeDto imageTypeDto41) => imageTypeDto41.Height)
				.FirstOrDefault() ?? list.OrderByDescending((ImageTypeDto imageTypeDto42) => CalculateValue(imageTypeDto42.Width, imageTypeDto42.Height)).ThenByDescending((ImageTypeDto imageTypeDto43) => imageTypeDto43.Width).ThenByDescending((ImageTypeDto imageTypeDto44) => imageTypeDto44.Height)
				.FirstOrDefault();
		}
		return null;
	}

	private static string FormatTextLastModifiedDateDto2(LastModifiedDateDto2 lastModifiedDateDto2)
	{
		object obj;
		if (lastModifiedDateDto2 == null)
		{
			obj = null;
		}
		else
		{
			List<DeveloperNameDto> localizedProperties = lastModifiedDateDto2.LocalizedProperties;
			obj = ((localizedProperties == null) ? null : ByteHelper.Compute(localizedProperties)?.Images);
		}
		List<BackgroundColorDto> items = (List<BackgroundColorDto>)obj;
		BackgroundColorDto backgroundColorDto = ResolveBackgroundColorDto(items, (BackgroundColorDto backgroundColo45) => string.Equals(backgroundColo45?.ImagePurpose, "Logo", StringComparison.OrdinalIgnoreCase));
		if (backgroundColorDto != null)
		{
			return FormatTextString(backgroundColorDto.Uri);
		}
		return FormatTextString(ResolveBackgroundColorDto(items, (BackgroundColorDto backgroundColo46) => true)?.Uri);
	}

	internal static BackgroundColorDto ResolveBackgroundColorDto(IEnumerable<BackgroundColorDto> items, Func<BackgroundColorDto, bool> selector)
	{
		List<BackgroundColorDto> list = items?.Where((BackgroundColorDto backgroundColo6) => backgroundColo6 != null && !string.IsNullOrWhiteSpace(backgroundColo6.Uri) && selector(backgroundColo6)).ToList();
		if (list != null && list.Count != 0)
		{
			return list.Where((BackgroundColorDto backgroundColo47) => backgroundColo47.Width >= 256L && backgroundColo47.Height >= 256L).OrderBy((BackgroundColorDto backgroundColo48) => CalculateValue(backgroundColo48.Width, backgroundColo48.Height)).ThenBy((BackgroundColorDto backgroundColo49) => backgroundColo49.Width)
				.ThenBy((BackgroundColorDto backgroundColo50) => backgroundColo50.Height)
				.FirstOrDefault() ?? list.OrderByDescending((BackgroundColorDto backgroundColo51) => CalculateValue(backgroundColo51.Width, backgroundColo51.Height)).ThenByDescending((BackgroundColorDto backgroundColo52) => backgroundColo52.Width).ThenByDescending((BackgroundColorDto backgroundColo53) => backgroundColo53.Height)
				.FirstOrDefault();
		}
		return null;
	}

	private static long CalculateValue(long value, long count)
	{
		if (value > 0L && count > 0L)
		{
			return value * count;
		}
		return 0L;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string text = value.Trim();
		if (text.StartsWith("//", StringComparison.Ordinal))
		{
			return "https:" + text;
		}
		if (text.StartsWith("/", StringComparison.Ordinal))
		{
			return "https:" + text;
		}
		return text;
	}

	private async Task<LastModifiedDateDto2> RunSynchronizedAsync(string value, CancellationToken cancellationToken, StoreXWARNOption storeXWARNOption)
	{
		string text;
		BoosterX.Core.StoreXWARNService storeXWARNService = TryResolve(out text);
		SemaphoreSlim orAdd = _cache5.GetOrAdd(text + ":" + value, (string value54) => new SemaphoreSlim(1, 1));
		await orAdd.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (_cache.TryGetValue(value, out var value55) && _cache3.TryGetValue(value, out var value56) && DateTime.UtcNow - value56 < _duration)
			{
				return value55;
			}
			CheckedUtcItem checkedUtcItem2 = await Task.Run(() => ReadFile(text, value), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (checkedUtcItem2 == null || !(DateTime.UtcNow - checkedUtcItem2.CheckedUtc < _duration))
			{
				try
				{
					ProductDto productDto = await storeXWARNService.ResolveProductDtoAsync(value, storeXWARNOption, null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					object obj;
					if (productDto != null)
					{
						obj = productDto.Product;
						if (obj != null)
						{
							goto IL_02ee;
						}
					}
					if (productDto == null)
					{
						obj = null;
					}
					else
					{
						List<LastModifiedDateDto2> products = productDto.Products;
						obj = ((products != null) ? ByteHelper.Compute(products) : null);
					}
					goto IL_02ee;
					IL_02ee:
					LastModifiedDateDto2 lastModifiedDateDto = (LastModifiedDateDto2)obj;
					if (lastModifiedDateDto != null)
					{
						CheckedUtcItem checkedUtcItem = new CheckedUtcItem
						{
							Product = lastModifiedDateDto,
							CheckedUtc = DateTime.UtcNow
						};
						CleanupResources(value, lastModifiedDateDto, checkedUtcItem.CheckedUtc, text);
						await Task.Run(delegate
						{
							WriteFile(text, value, checkedUtcItem);
						}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
					return lastModifiedDateDto;
				}
				catch (Exception ex) when ((!(ex is OperationCanceledException) || !cancellationToken.IsCancellationRequested) && !(ex is CustomCustomBoosterXException5) && checkedUtcItem2 != null && DateTime.UtcNow - checkedUtcItem2.CheckedUtc < TimeSpan.FromDays(14.0))
				{
					AppLogger.WarnString("[StoreX-WARN] Using stale catalog for " + value, ex);
					CleanupResources(value, checkedUtcItem2.Product, checkedUtcItem2.CheckedUtc, text);
					return checkedUtcItem2.Product;
				}
			}
			CleanupResources(value, checkedUtcItem2.Product, checkedUtcItem2.CheckedUtc, text);
			return checkedUtcItem2.Product;
		}
		finally
		{
			orAdd.Release();
		}
	}

	private void CleanupResources(string value, LastModifiedDateDto2 lastModifiedDateDto2, DateTime timestamp, string text3)
	{
		lock (_syncRoot)
		{
			if (_text != text3)
			{
				return;
			}
			_cache[value] = lastModifiedDateDto2;
			_cache3[value] = timestamp;
			if (!string.IsNullOrWhiteSpace(lastModifiedDateDto2.ProductId))
			{
				_cache[lastModifiedDateDto2.ProductId] = lastModifiedDateDto2;
				_cache3[lastModifiedDateDto2.ProductId] = timestamp;
			}
			foreach (KeyValuePair<string, DateTime> item in _cache3.OrderBy((KeyValuePair<string, DateTime> keyValuePair55) => keyValuePair55.Value).Take(Math.Max(0, _cache.Count - 256)).ToList())
			{
				_cache.TryRemove(item.Key, out var _);
				_cache3.TryRemove(item.Key, out var value3);
				_cache2.TryRemove(item.Key, out var _);
				_cache4.TryRemove(item.Key, out value3);
			}
		}
	}

	private static string ComputeHash(string value, string text)
	{
		using SHA256 sHA = SHA256.Create();
		string text2 = BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(value + ":" + text.ToUpperInvariant()))).Replace("-", string.Empty);
		return Path.Combine(DisabledDevicesService.Text23, "catalog", text2 + ".json");
	}

	private static CheckedUtcItem ReadFile(string value, string text)
	{
		try
		{
			string path = ComputeHash(value, text);
			CheckedUtcItem checkedUtcItem = (File.Exists(path) ? JsonConvert.DeserializeObject<CheckedUtcItem>(File.ReadAllText(path)) : null);
			return (checkedUtcItem?.Product == null || !(checkedUtcItem.CheckedUtc <= DateTime.UtcNow)) ? null : checkedUtcItem;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Cannot read catalog cache", exception);
			return null;
		}
	}

	private static void WriteFile(string value, string text, CheckedUtcItem checkedUtcItem)
	{
		try
		{
			string text2 = ComputeHash(value, text);
			Directory.CreateDirectory(Path.GetDirectoryName(text2));
			File.WriteAllText(text2 + ".tmp", JsonConvert.SerializeObject2(checkedUtcItem));
			if (File.Exists(text2))
			{
				File.Replace(text2 + ".tmp", text2, null);
			}
			else
			{
				File.Move(text2 + ".tmp", text2);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Cannot save catalog cache", exception);
		}
	}

	private async Task<IList<UriEntry>> RunSynchronizedAsyncString(string value, LastModifiedDateDto2 lastModifiedDateDto2, CancellationToken cancellationToken)
	{
		BoosterX.Core.StoreXWARNService storeXWARNService = GetStoreXWARNService();
		SemaphoreSlim orAdd = _cache5.GetOrAdd("fe3:" + value, (string value56) => new SemaphoreSlim(1, 1));
		await orAdd.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (_cache2.TryGetValue(value, out var value57) && _cache4.TryGetValue(value, out var value58) && DateTime.UtcNow - value58 < _duration2)
			{
				return value57;
			}
			IList<UriEntry> list = await storeXWARNService.ResolveListAsyncLastModifiedDateDto2(lastModifiedDateDto2, null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (list != null && list.Count > 0)
			{
				_cache2[value] = list;
				_cache4[value] = DateTime.UtcNow;
			}
			return list ?? new List<UriEntry>();
		}
		finally
		{
			orAdd.Release();
		}
	}

	private static UriEntry ResolveUriEntry(UriEntry uriEntry)
	{
		return new UriEntry(uriEntry.Text, null, uriEntry.BoosterXOptionKind8, uriEntry.Blob_versionDto, uriEntry.Text2, uriEntry.Text3)
		{
			Text4 = uriEntry.Text4,
			Text5 = uriEntry.Text5,
			Length = uriEntry.Length
		};
	}

	private static bool MatchPattern(string value, out string text)
	{
		text = null;
		if (Uri.TryCreate(value, UriKind.Absolute, out var result) && string.Equals(result.Host, "apps.microsoft.com", StringComparison.OrdinalIgnoreCase))
		{
			text = result.Segments.Select((string value57) => value57.Trim('/')).LastOrDefault((string value58) => Regex.IsMatch(value58, "^[A-Za-z0-9]{12}$"));
			return text != null;
		}
		if (Regex.IsMatch(value, "^[A-Za-z0-9]{12}$"))
		{
			text = value;
			return true;
		}
		return false;
	}

	internal static ApplicationsDto ResolveApplicationsDto(LastModifiedDateDto2 lastModifiedDateDto2, string text, long? count2)
	{
		return lastModifiedDateDto2?.DisplaySkuAvailabilities?.SelectMany(delegate(SkuDto skuDto59)
		{
			List<ApplicationsDto> list;
			if (skuDto59 != null)
			{
				LastModifiedDateDto sku = skuDto59.Sku;
				if (sku != null)
				{
					EarlyAdopterEnrollmentUrDto properties = sku.Properties;
					if (properties != null)
					{
						list = properties.Packages;
						if (list != null)
						{
							goto IL_002d;
						}
					}
				}
			}
			list = new List<ApplicationsDto>();
			goto IL_002d;
			IL_002d:
			return list;
		}).Where((ApplicationsDto applicationsDt60) => !string.IsNullOrWhiteSpace(applicationsDt60?.PackageFullName)).Where(delegate(ApplicationsDto applicationsDt85)
		{
			List<string> architectures = applicationsDt85.Architectures;
			return ((architectures != null && architectures.Count > 0) ? applicationsDt85.Architectures : new List<string> { MatchPatternString(applicationsDt85.PackageFullName) }).Any((string value86) => CalculateValueString(value86, text ?? GetText()) > 0);
		})
			.Where((ApplicationsDto applicationsDt87) => applicationsDt87.PlatformDependencies == null || applicationsDt87.PlatformDependencies.Count == 0 || applicationsDt87.PlatformDependencies.Any((MaxTestedDto maxTestedDto88) => (maxTestedDto88.PlatformName == "Windows.Desktop" || maxTestedDto88.PlatformName == "Windows.Universal" || maxTestedDto88.PlatformName == "Windows.Windows8x") && maxTestedDto88.MinVersion <= (count2 ?? CalculateValue2())))
			.OrderByDescending((ApplicationsDto applicationsDt61) => CreateVersion(FormatText3(applicationsDt61.PackageFullName)))
			.FirstOrDefault();
	}

	private static long CalculateValueLastModifiedDateDto2(LastModifiedDateDto2 lastModifiedDateDto2)
	{
		return (lastModifiedDateDto2?.DisplaySkuAvailabilities?.SelectMany(delegate(SkuDto skuDto62)
		{
			List<ActionsDto> list;
			if (skuDto62 != null)
			{
				list = skuDto62.Availabilities;
				if (list != null)
				{
					goto IL_0015;
				}
			}
			list = new List<ActionsDto>();
			goto IL_0015;
			IL_0015:
			return list;
		}).Select((ActionsDto actionsDto63) => (actionsDto63?.OrderManagementData?.Price?.ListPrice).GetValueOrDefault()).FirstOrDefault((long value64) => value64 > 0L)).GetValueOrDefault();
	}

	internal static IList<UriEntry> ResolveUriEntryLastModifiedDateDto2(LastModifiedDateDto2 lastModifiedDateDto2, IList<UriEntry> items, UriEntry uriEntry, string text3)
	{
		HashSet<string> _set = ResolveString(lastModifiedDateDto2, uriEntry, text3 ?? GetText());
		Dictionary<string, long> cache = lastModifiedDateDto2?.DisplaySkuAvailabilities?.SelectMany(delegate(SkuDto skuDto65)
		{
			List<ApplicationsDto> list2;
			if (skuDto65 != null)
			{
				LastModifiedDateDto sku = skuDto65.Sku;
				if (sku != null)
				{
					EarlyAdopterEnrollmentUrDto properties = sku.Properties;
					if (properties != null)
					{
						list2 = properties.Packages;
						if (list2 != null)
						{
							goto IL_002d;
						}
					}
				}
			}
			list2 = new List<ApplicationsDto>();
			goto IL_002d;
			IL_002d:
			return list2;
		}).FirstOrDefault((ApplicationsDto applicationsDt94) => string.Equals(applicationsDt94.PackageFullName, uriEntry.Text, StringComparison.OrdinalIgnoreCase))?.FrameworkDependencies?.Select((object value66) => JObject.Create3(value66)).Where((JObject jObject67) => !string.IsNullOrWhiteSpace((string)jObject67["PackageIdentity"])).GroupBy((JObject jObject68) => (string)jObject68["PackageIdentity"], StringComparer.OrdinalIgnoreCase)
			.ToDictionary((IGrouping<string, JObject> grouping69) => grouping69.Key, (IGrouping<string, JObject> grouping70) => grouping70.Max((JObject jObject71) => ((long?)jObject71["MinVersion"]).GetValueOrDefault()), StringComparer.OrdinalIgnoreCase);
		long value67;
		List<UriEntry> list = items.Where((UriEntry uriEntry95) => uriEntry95 != null && uriEntry95 != uriEntry).Where((UriEntry uriEntry96) => !IsValidUriEntry3(uriEntry96) && (IsValidUriEntry2(uriEntry96) || ((uriEntry96.Blob_versionDto?.Content_targetPlatforms == null || uriEntry96.Blob_versionDto.Content_targetPlatforms.Count == 0) && (cache?.ContainsKey(FormatText2(uriEntry96.Text)) ?? false)))).Where((UriEntry uriEntry97) => IsValidUriEntry(uriEntry97) || (cache?.ContainsKey(FormatText2(uriEntry97.Text)) ?? false))
			.Where((UriEntry uriEntry98) => ContainsItem(uriEntry98, _set))
			.Where((UriEntry uriEntry99) => cache == null || (cache.TryGetValue(FormatText2(uriEntry99.Text), out value67) && CalculateValueVersion(ResolveVersionUriEntry(uriEntry99)) >= value67))
			.GroupBy((UriEntry uriEntry72) => FormatText2(uriEntry72.Text), StringComparer.OrdinalIgnoreCase)
			.Select((IGrouping<string, UriEntry> grouping100) => grouping100.OrderByDescending(ResolveVersionUriEntry).ThenByDescending((UriEntry uriEntry101) => CalculateValueUriEntry(uriEntry101, _set)).First())
			.Where((UriEntry uriEntry73) => !TaskManager.GetInstance().Validate5(FormatText2(uriEntry73.Text), FormatText3(uriEntry73.Text), MatchPatternString(uriEntry73.Text)))
			.ToList();
		if (cache != null)
		{
			foreach (KeyValuePair<string, long> keyValuePair in cache)
			{
				if (!list.Any((UriEntry uriEntry22) => string.Equals(FormatText2(uriEntry22.Text), keyValuePair.Key, StringComparison.OrdinalIgnoreCase)))
				{
					string text4 = ResolveVersion(keyValuePair.Value).ToString();
					if (!_set.Any((string value27) => TaskManager.GetInstance().Validate5(keyValuePair.Key, text4, value27)) && !TaskManager.GetInstance().Validate5(keyValuePair.Key, text4, "neutral"))
					{
						throw new InvalidDataException("Required framework is unavailable for this Windows architecture: " + keyValuePair.Key + " " + text4);
					}
				}
			}
		}
		list.Add(uriEntry);
		return list;
	}

	private static HashSet<string> ResolveString(LastModifiedDateDto2 lastModifiedDateDto2, UriEntry uriEntry, string text2)
	{
		IEnumerable<string> enumerable;
		if (lastModifiedDateDto2 != null)
		{
			List<SkuDto> displaySkuAvailabilities = lastModifiedDateDto2.DisplaySkuAvailabilities;
			if (displaySkuAvailabilities != null)
			{
				enumerable = displaySkuAvailabilities.SelectMany(delegate(SkuDto skuDto74)
				{
					List<ApplicationsDto> list;
					if (skuDto74 != null)
					{
						LastModifiedDateDto sku = skuDto74.Sku;
						if (sku != null)
						{
							EarlyAdopterEnrollmentUrDto properties = sku.Properties;
							if (properties != null)
							{
								list = properties.Packages;
								if (list != null)
								{
									goto IL_002d;
								}
							}
						}
					}
					list = new List<ApplicationsDto>();
					goto IL_002d;
					IL_002d:
					return list;
				}).Where((ApplicationsDto applicationsDt12) => string.Equals(applicationsDt12?.PackageFullName, uriEntry.Text, StringComparison.OrdinalIgnoreCase)).SelectMany((ApplicationsDto applicationsDt75) => applicationsDt75.Architectures ?? new List<string>());
				if (enumerable != null)
				{
					goto IL_0089;
				}
			}
		}
		enumerable = Enumerable.Empty<string>();
		goto IL_0089;
		IL_0089:
		HashSet<string> hashSet = new HashSet<string>(enumerable.Where((string value13) => CalculateValueString(value13, text2) > 0), StringComparer.OrdinalIgnoreCase);
		string text3 = hashSet.OrderByDescending((string value14) => CalculateValueString(value14, text2)).FirstOrDefault();
		hashSet.Clear();
		if (text3 != null && text3 != "neutral")
		{
			hashSet.Add(text3);
		}
		if (hashSet.Count == 0)
		{
			string text4 = MatchPatternString(uriEntry.Text);
			if (!string.IsNullOrWhiteSpace(text4) && !string.Equals(text4, "neutral", StringComparison.OrdinalIgnoreCase) && CalculateValueString(text4, text2) > 0)
			{
				hashSet.Add(text4);
			}
		}
		if (hashSet.Count == 0)
		{
			hashSet.Add(text2);
		}
		return hashSet;
	}

	private static bool ContainsItem(UriEntry uriEntry, ISet<string> set)
	{
		string text = MatchPatternString(uriEntry.Text);
		if (!string.Equals(text, "neutral", StringComparison.OrdinalIgnoreCase))
		{
			return set.Contains(text);
		}
		return true;
	}

	private static int CalculateValueUriEntry(UriEntry uriEntry, ISet<string> set)
	{
		string text = MatchPatternString(uriEntry.Text);
		if (set.Contains(text))
		{
			return 2;
		}
		return string.Equals(text, "neutral", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
	}

	private static AppXPackage ResolveAppXPackage2(AppXPackage appXPackage, UriEntry uriEntry, bool flag2)
	{
		return new AppXPackage
		{
			ProductId = appXPackage.ProductId,
			Name = (flag2 ? FormatText2(uriEntry.Text) : appXPackage.Name),
			PackageIdentityName = FormatText2(uriEntry.Text),
			PackageFamilyName = (flag2 ? null : appXPackage.PackageFamilyName),
			Version = FormatText3(uriEntry.Text),
			Architecture = MatchPatternString(uriEntry.Text),
			Publisher = appXPackage.Publisher,
			IconUrl = appXPackage.IconUrl,
			DownloadUrl = uriEntry.Uri?.ToString(),
			ExpectedDigest = uriEntry.Text4,
			DigestAlgorithm = uriEntry.Text5,
			ExpectedSize = uriEntry.Length,
			FileExtension = (Matches(uriEntry) ? ".appxbundle" : ".appx"),
			Type = (flag2 ? ApplicationMode.Framework : ApplicationMode.Application),
			Applicability = new PackageApplicability
			{
				Category = uriEntry.Blob_versionDto?.Policy?.Category_second
			},
			HasCatalogDetails = true,
			HasPackageMetadata = true
		};
	}

	private static bool IsValidUriEntry(UriEntry uriEntry)
	{
		if (uriEntry != null && (uriEntry.Blob_versionDto?.Content_isFramework).GetValueOrDefault())
		{
			return true;
		}
		return MatchesUriEntry(uriEntry);
	}

	private static bool Matches(UriEntry uriEntry)
	{
		string[] array = uriEntry?.Text?.Split('_');
		if (array != null && array.Length > 3)
		{
			return string.Equals(array[3], "~", StringComparison.Ordinal);
		}
		return false;
	}

	private static string GetText()
	{
		return RuntimeInformation.OSArchitecture switch
		{
			Architecture.Arm64 => "arm64",
			Architecture.X86 => "x86",
			_ => "x64",
		};
	}

	internal static UriEntry ResolveUriEntry2(IList<UriEntry> items, string text)
	{
		List<UriEntry> list = items.Where((UriEntry uriEntry76) => uriEntry76 != null && IsValidUriEntry2(uriEntry76) && !IsValidUriEntry3(uriEntry76)).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		List<UriEntry> list2 = list.Where((UriEntry uriEntry77) => uriEntry77.Blob_versionDto?.Content_isMain ?? false).ToList();
		List<UriEntry> source = ((list2.Count > 0) ? list2 : list.Where((UriEntry uriEntry78) => !IsValidUriEntry(uriEntry78)).ToList());
		string text2 = text ?? GetText();
		return source.Where((UriEntry uriEntry24) => CalculateValueString(MatchPatternString(uriEntry24.Text), text2) > 0).OrderByDescending(ResolveVersionUriEntry).ThenByDescending((UriEntry uriEntry25) => CalculateValueString(MatchPatternString(uriEntry25.Text), text2))
			.FirstOrDefault();
	}

	internal static int CalculateValueString(string value, string text)
	{
		if (string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
		{
			return 3;
		}
		if (string.Equals(value, "neutral", StringComparison.OrdinalIgnoreCase))
		{
			return 2;
		}
		if (string.Equals(text, "arm64", StringComparison.OrdinalIgnoreCase) && string.Equals(value, "x64", StringComparison.OrdinalIgnoreCase) && _lazy.Value.Build >= 22000)
		{
			return 1;
		}
		if (string.Equals(value, "x86", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "x86", StringComparison.OrdinalIgnoreCase))
		{
			return 1;
		}
		return 0;
	}

	private static bool IsValidUriEntry2(UriEntry uriEntry)
	{
		if (uriEntry == null)
		{
			return false;
		}
		return (uriEntry.Blob_versionDto?.Content_targetPlatforms?.Any((Platform_maxVersionTesteDto input79) => (input79.Platform_target == 3 || input79.Platform_target == 0) && input79.Platform_minVersion <= CalculateValue2())).GetValueOrDefault();
	}

	private static long CalculateValue2()
	{
		return CalculateValueVersion(_lazy.Value);
	}

	private static long CalculateValueVersion(Version version)
	{
		return ((long)version.Major << 48) | ((long)version.Minor << 32) | ((long)version.Build << 16) | (uint)Math.Max(0, version.Revision);
	}

	private static Version ResolveVersion(long value)
	{
		return new Version((int)(value >> 48) & 0xFFFF, (int)(value >> 32) & 0xFFFF, (int)(value >> 16) & 0xFFFF, (int)value & 0xFFFF);
	}

	private static bool IsValidUriEntry3(UriEntry uriEntry)
	{
		string text = FormatText3(uriEntry?.Text);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string[] array = text.Split('.');
		if (array.Length != 0)
		{
			return array[array.Length - 1] == "70";
		}
		return false;
	}

	private static bool MatchesUriEntry(UriEntry uriEntry)
	{
		string text = FormatText2(uriEntry?.Text);
		string a = uriEntry?.Blob_versionDto?.Policy?.Category_second;
		if (!string.IsNullOrWhiteSpace(text) && text.StartsWith("Microsoft.", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(a, "developer tools", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static string FormatText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string[] array = value.Split('_');
		if (array.Length == 0)
		{
			return null;
		}
		return array[0];
	}

	private static Version ResolveVersionUriEntry(UriEntry uriEntry)
	{
		if (!Version.TryParse(FormatText3(uriEntry?.Text), out var result))
		{
			return new Version(0, 0, 0, 0);
		}
		return result;
	}

	private static string FormatText3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string[] array = value.Split('_');
		if (array.Length <= 1)
		{
			return null;
		}
		return array[1];
	}

	private static Version CreateVersion(string value)
	{
		if (!Version.TryParse(value, out var result))
		{
			return new Version(0, 0, 0, 0);
		}
		return result;
	}

	private static string MatchPatternString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string[] array = value.Split('_');
		if (array.Length > 2)
		{
			return array[2];
		}
		Match match = Regex.Match(value, "\\b(x64|x86|arm64|neutral)\\b", RegexOptions.IgnoreCase);
		if (!match.Success)
		{
			return null;
		}
		return match.Value;
	}
}
