using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public class StoreXWARNViewModel : INotifyPropertyChanged
{
	private readonly IStoreXWARN _storeXWARN;

	private readonly IStoreXWARN2 _storeXWARN2;

	private readonly StoreXWARNService2 _storeXWARNService2;

	private AppXPackage _appXPackage;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private string _name = LocalizationService.GetString("Loading");

	private string _iconUrl;

	private BitmapSource _icon;

	private BitmapSource _iconBlur;

	private string _averageRating;

	private string _information;

	private SolidColorBrush _informationColor = VisualUtils.grayTextColor;

	private bool _isInstalled;

	private bool _canUpdate;

	private bool _isCheckingUpdate;

	private bool _isPaid;

	private bool _isSelected;

	private bool _isInstalling;

	private string _statusText;

	private SolidColorBrush _statusColor = VisualUtils.mainColor3;

	private double _statusOpacity = 0.8;

	private PropertyChangedEventHandler _propertyChangedHandlers;

	public string ProductId { get; set; }

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			RunAction("Name");
		}
	}

	public string IconUrl
	{
		get
		{
			return _iconUrl;
		}
		set
		{
			if (!string.Equals(_iconUrl, value, StringComparison.OrdinalIgnoreCase))
			{
				_iconUrl = value;
				RunAction("IconUrl");
			}
		}
	}

	public BitmapSource Icon
	{
		get
		{
			return _icon;
		}
		set
		{
			_icon = value;
			RunAction("Icon");
		}
	}

	public BitmapSource IconBlur
	{
		get
		{
			return _iconBlur;
		}
		set
		{
			_iconBlur = value;
			RunAction("IconBlur");
		}
	}

	public string AverageRating
	{
		get
		{
			return _averageRating;
		}
		set
		{
			_averageRating = value;
			RunAction("AverageRating");
		}
	}

	public string Information
	{
		get
		{
			return _information;
		}
		set
		{
			_information = value;
			RunAction("Information");
		}
	}

	public SolidColorBrush InformationColor
	{
		get
		{
			return _informationColor;
		}
		set
		{
			_informationColor = value;
			RunAction("InformationColor");
		}
	}

	public bool IsInstalled
	{
		get
		{
			return _isInstalled;
		}
		set
		{
			_isInstalled = value;
			RunAction("IsInstalled");
		}
	}

	public bool CanUpdate
	{
		get
		{
			return _canUpdate;
		}
		set
		{
			_canUpdate = value;
			RunAction("CanUpdate");
		}
	}

	public bool IsCheckingUpdate
	{
		get
		{
			return _isCheckingUpdate;
		}
		set
		{
			_isCheckingUpdate = value;
			RunAction("IsCheckingUpdate");
		}
	}

	public string InstalledVersion { get; private set; }

	public bool IsPaid
	{
		get
		{
			return _isPaid;
		}
		set
		{
			_isPaid = value;
			RunAction("IsPaid");
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (_isSelected != value)
			{
				_isSelected = value;
				RunAction("IsSelected");
				RunAction3();
			}
		}
	}

	public bool IsInstalling
	{
		get
		{
			return _isInstalling;
		}
		set
		{
			_isInstalling = value;
			RunAction("IsInstalling");
		}
	}

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			_statusText = value;
			RunAction("StatusText");
		}
	}

	public SolidColorBrush StatusColor
	{
		get
		{
			return _statusColor;
		}
		set
		{
			_statusColor = value;
			RunAction("StatusColor");
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		set
		{
			_statusOpacity = value;
			RunAction("StatusOpacity");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = _propertyChangedHandlers;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref _propertyChangedHandlers, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = _propertyChangedHandlers;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref _propertyChangedHandlers, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	public StoreXWARNViewModel(StoreXWARNService2 storeXWARNService2, string text = null)
		: this(storeXWARNService2, IStoreXWARN2Helper.GetIStoreXWARN(), IStoreXWARN2Helper.GetIStoreXWARN2(), text)
	{
	}

	public StoreXWARNViewModel(StoreXWARNService2 storeXWARNService2, IStoreXWARN storeXWARN, string text2 = null)
		: this(storeXWARNService2, storeXWARN, IStoreXWARN2Helper.GetIStoreXWARN2(), text2)
	{
	}

	public StoreXWARNViewModel(StoreXWARNService2 storeXWARNService2, IStoreXWARN storeXWARN, IStoreXWARN2 storeXWARN2, string text3 = null)
	{
		_storeXWARNService2 = storeXWARNService2 ?? throw new ArgumentNullException("parent");
		_storeXWARN = storeXWARN ?? throw new ArgumentNullException("searchService");
		_storeXWARN2 = storeXWARN2 ?? throw new ArgumentNullException("iconCacheService");
		if (!string.IsNullOrEmpty(text3))
		{
			ProductId = text3;
		}
	}

	public StoreXWARNViewModel(StoreXWARNService2 storeXWARNService2, AppXPackage appXPackage)
		: this(storeXWARNService2, IStoreXWARN2Helper.GetIStoreXWARN(), IStoreXWARN2Helper.GetIStoreXWARN2())
	{
		ApplyAppXPackage(appXPackage);
	}

	public Task UpdateAsync()
	{
		return RunSynchronizedAsync(CancellationToken.None);
	}

	internal void ApplyAppXPackage(AppXPackage appXPackage)
	{
		_appXPackage = appXPackage ?? throw new ArgumentNullException("appXPackage");
		ProductId = appXPackage.ProductId;
		ApplyAppXPackage2(appXPackage);
		IsInstalled = appXPackage.IsInstalled;
	}

	internal string GetText()
	{
		return _appXPackage?.PackageFamilyName;
	}

	internal void RunAction2()
	{
		if (_appXPackage != null)
		{
			if (!TaskManager.GetInstance().Validate())
			{
				Information = LocalizationService.GetString("StoreXInstalledStateUnavailable");
				return;
			}
			IsInstalled = TryGetValue(_appXPackage, out var text);
			InstalledVersion = text;
			RunAction("InstalledVersion");
			CanUpdate = IsInstalled && _appXPackage.HasPackageMetadata && Validate(_appXPackage.Version, text);
			Information = ((!IsInstalled) ? ((IsPaid || !_appXPackage.HasPackageMetadata) ? LocalizationService.GetString("Unavailable") : FormatText(_appXPackage.Size)) : (CanUpdate ? LocalizationService.GetString("StoreXCanUpdate") : ((!_appXPackage.HasPackageMetadata || DateTime.UtcNow - _appXPackage.CatalogCheckedUtc > TimeSpan.FromMinutes(15.0)) ? LocalizationService.GetString("StoreXUpdateCheckUnavailable") : LocalizationService.GetString("Installed"))));
			InformationColor = (CanUpdate ? VisualUtils.mainColor : VisualUtils.grayTextColor);
			SetIsSelected();
		}
	}

	public async Task RunSynchronizedAsync(CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken);
		try
		{
			AppXPackage appXPackage = await _storeXWARN.ResolveAppXPackageAsync(ProductId, cancellationToken).ConfigureAwait(continueOnCapturedContext: true);
			cancellationToken.ThrowIfCancellationRequested();
			if (appXPackage == null)
			{
				Information = LocalizationService.GetString("StoreXUpdateCheckUnavailable");
				return;
			}
			_appXPackage = appXPackage;
			ApplyAppXPackage2(appXPackage);
			RunAction2();
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			throw;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] AppXVM failed to load package " + ProductId, exception);
			if (Name == LocalizationService.GetString("Loading"))
			{
				Name = LocalizationService.GetString("StoreXCardUnavailable");
			}
			Information = (IsInstalled ? LocalizationService.GetString("StoreXUpdateCheckUnavailable") : LocalizationService.GetString("storexerror2"));
			InformationColor = (IsInstalled ? VisualUtils.grayTextColor : VisualUtils.redColor);
		}
		finally
		{
			IsCheckingUpdate = false;
			_semaphore.Release();
		}
	}

	private static bool TryGetValue(AppXPackage appXPackage, out string text)
	{
		string text2;
		return TaskManager.GetInstance().TryGetValue(appXPackage?.PackageIdentityName, appXPackage?.PackageFamilyName, out text, out text2);
	}

	internal async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (string.IsNullOrEmpty(IconUrl))
		{
			return;
		}
		try
		{
			string iconUrl = IconUrl;
			BitmapImage bitmapImage = await _storeXWARN2.ResolveBitmapImageAsync(iconUrl, cancellationToken).ConfigureAwait(continueOnCapturedContext: true);
			cancellationToken.ThrowIfCancellationRequested();
			if (string.Equals(iconUrl, IconUrl, StringComparison.OrdinalIgnoreCase) && bitmapImage != null && bitmapImage.PixelWidth > 0 && Icon != bitmapImage)
			{
				Icon = bitmapImage;
				BitmapSource iconBlur = await Task.Run(() => ResolveBitmapSource(bitmapImage), cancellationToken);
				cancellationToken.ThrowIfCancellationRequested();
				if (iconUrl == IconUrl)
				{
					IconBlur = iconBlur;
				}
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] AppXVM failed to load icon for " + ProductId, exception);
		}
	}

	internal static BitmapSource ResolveBitmapSource(BitmapSource bitmapSource)
	{
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(new TransformedBitmap(bitmapSource, new ScaleTransform(24.0 / (double)bitmapSource.PixelWidth, 24.0 / (double)bitmapSource.PixelHeight)), PixelFormats.Pbgra32, null, 0.0);
		int pixelWidth = formatConvertedBitmap.PixelWidth;
		int pixelHeight = formatConvertedBitmap.PixelHeight;
		int num = pixelWidth * 4;
		byte[] array = new byte[num * pixelHeight];
		formatConvertedBitmap.CopyPixels(array, num, 0);
		for (int i = 0; i < 3; i++)
		{
			byte[] array2 = new byte[array.Length];
			for (int j = 0; j < pixelHeight; j++)
			{
				for (int k = 0; k < pixelWidth; k++)
				{
					for (int l = 0; l < 4; l++)
					{
						int num2 = 0;
						int num3 = 0;
						for (int m = -4; m <= 4; m++)
						{
							for (int n = -4; n <= 4; n++)
							{
								int num4 = Math.Max(0, Math.Min(pixelWidth - 1, k + n));
								int num5 = Math.Max(0, Math.Min(pixelHeight - 1, j + m));
								num2 += array[num5 * num + num4 * 4 + l];
								num3++;
							}
						}
						array2[j * num + k * 4 + l] = (byte)(num2 / num3);
					}
				}
			}
			array = array2;
		}
		BitmapSource bitmapSource2 = BitmapSource.Create(pixelWidth, pixelHeight, 96.0, 96.0, PixelFormats.Pbgra32, null, array, num);
		bitmapSource2.Freeze();
		return bitmapSource2;
	}

	private void ApplyAppXPackage2(AppXPackage appXPackage)
	{
		Name = (string.IsNullOrWhiteSpace(appXPackage.Name) ? Name : appXPackage.Name);
		IconUrl = appXPackage.IconUrl;
		AverageRating = appXPackage.AverageRating.ToString("F1");
		IsPaid = appXPackage.IsPaid;
	}

	internal static bool Validate(string value, string text)
	{
		if (Version.TryParse(value, out var result) && Version.TryParse(text, out var result2))
		{
			return result > result2;
		}
		return false;
	}

	private static string FormatText(double value)
	{
		if (!(value > 0.0))
		{
			return string.Empty;
		}
		return $"{value / 1024.0 / 1024.0:F2} MB";
	}

	private static string FormatTextString(string value, string text)
	{
		string @string = LocalizationService.GetString(value);
		if (!string.IsNullOrWhiteSpace(@string) && !string.Equals(@string, value, StringComparison.OrdinalIgnoreCase))
		{
			return @string;
		}
		return text;
	}

	private void RunAction3()
	{
		if (IsSelected)
		{
			if (_storeXWARNService2 != null && Matches() && !string.IsNullOrEmpty(ProductId))
			{
				StatusText = LocalizationService.GetString("OnQueue");
				StatusColor = VisualUtils.mainColor3;
				StatusOpacity = 0.8;
				_storeXWARNService2.AddEntry(this);
			}
			else
			{
				IsSelected = false;
			}
		}
		else
		{
			StatusText = null;
			StatusOpacity = 0.0;
			_storeXWARNService2?.RemoveEntry(this);
		}
	}

	public void RunActionString(string value, SolidColorBrush brush)
	{
		StatusText = value;
		StatusColor = brush;
		StatusOpacity = 1.0;
	}

	public void RunAction4()
	{
		CanUpdate = false;
		Information = FormatTextString("StoreXUpdateViaStore", "Update through Microsoft Store");
		InformationColor = VisualUtils.mainColor3;
		IsSelected = false;
	}

	private bool Matches()
	{
		if (!string.Equals(ProductId, "9WZDNCRFJBMP", StringComparison.OrdinalIgnoreCase) && !CanUpdate)
		{
			AppXPackage appXPackage = _appXPackage;
			if (appXPackage != null && appXPackage.HasCatalogDetails && _appXPackage.HasPackageMetadata && !IsInstalled)
			{
				return !IsPaid;
			}
			return false;
		}
		return true;
	}

	private void SetIsSelected()
	{
		if (IsSelected && !Matches())
		{
			IsSelected = false;
		}
	}

	protected virtual void RunAction([CallerMemberName] string value = null)
	{
		_propertyChangedHandlers?.Invoke(this, new PropertyChangedEventArgs(value));
	}
}
