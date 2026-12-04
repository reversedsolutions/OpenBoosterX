using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class PathDetailsModel : CleanUpService
{
	internal sealed class PathItem
	{
		private readonly long _number;

		public string Path { get; }

		public string SizeText { get; }

		public bool Exists { get; }

		internal PathItem(string value, long count, string text2)
		{
			Path = value;
			_number = count;
			SizeText = text2;
			Exists = Directory.Exists(value);
		}

		public long GetNumber()
		{
			return _number;
		}
	}

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private NameDto2 _cleanUpScopeText;

	private double _amount;

	private MaterialIconKind _icon;

	public ObservableCollection<PathItem> PathDetails { get; } = new ObservableCollection<PathItem>();


	public string CleanUpPatternText => LocalizationService.GetString("CleanUpFileMask") + ": " + GetText();

	public string CleanUpScopeText => LocalizationService.GetString("CleanUpSearchScope") + ": " + LocalizationService.GetString(_cleanUpScopeText.IncludeInsideFolders ? "CleanUpAllSubfolders" : "CleanUpCurrentFolderOnly");

	public string CleanUpActionText
	{
		get
		{
			string @string = LocalizationService.GetString("CleanUpAction");
			return @string + ": " + LocalizationService.GetString(_cleanUpScopeText.Operation switch
			{
				"WindowsUpdateCache" => "CleanUpWindowsUpdateAction", 
				"DeliveryOptimizationCache" => "CleanUpDeliveryOptimizationAction", 
				"WindowsComponentCleanup" => "CleanUpWindowsComponentAction", 
				_ => "CleanUpDeleteMatchingFiles", 
			});
		}
	}

	public string CleanUpAgeText
	{
		get
		{
			if (_cleanUpScopeText.MinAgeDays <= 0)
			{
				return string.Empty;
			}
			return string.Format("{0}: {1} {2}", LocalizationService.GetString("CleanUpMinimumAge"), _cleanUpScopeText.MinAgeDays, LocalizationService.GetString("Days"));
		}
	}

	public string CleanUpRiskText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_cleanUpScopeText.RiskLevel))
			{
				return LocalizationService.GetString("CleanUpRisk") + ": " + LocalizationService.GetString("CleanUpRisk" + _cleanUpScopeText.RiskLevel);
			}
			return string.Empty;
		}
	}

	public SolidColorBrush CleanUpRiskColor
	{
		get
		{
			string riskLevel = _cleanUpScopeText.RiskLevel;
			if (!(riskLevel == "Medium"))
			{
				if (riskLevel == "High")
				{
					return VisualUtils.redColor;
				}
				return VisualUtils.mainColor;
			}
			return VisualUtils.yellowColor;
		}
	}

	public string CleanUpRequirementsText
	{
		get
		{
			if ((_cleanUpScopeText.RequiredProcessesClosed?.Count ?? 0) <= 0)
			{
				return string.Empty;
			}
			return LocalizationService.GetString("CleanUpCloseProcesses") + ": " + string.Join(", ", _cleanUpScopeText.RequiredProcessesClosed);
		}
	}

	public Visibility ProDetailsVisibility
	{
		get
		{
			if (!LicenseStateStore.IsProActive())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public RelayCommand OpenLocationCommand => new RelayCommand(delegate(object value5)
	{
		LaunchProcess(value5 as string);
	});

	public override string Name
	{
		get
		{
			return LocalizationService.GetString(_cleanUpScopeText.Name);
		}
		set
		{
		}
	}

	public override string Description => LocalizationService.GetString(_cleanUpScopeText.Description);

	public string WarningText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_cleanUpScopeText.Warning))
			{
				return LocalizationService.GetString(_cleanUpScopeText.Warning);
			}
			return string.Empty;
		}
	}

	public Visibility WarningVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_cleanUpScopeText.Warning))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public override bool IsPRO => _cleanUpScopeText.IsPRO;

	public string HeaderKey
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_cleanUpScopeText.Header))
			{
				return _cleanUpScopeText.Header;
			}
			return "CleanUpHeaderWindows";
		}
	}

	public string Header => LocalizationService.GetString(HeaderKey);

	public MaterialIconKind Icon
	{
		get
		{
			return _icon;
		}
		set
		{
			_icon = value;
			OnPropertyChanged("Icon");
		}
	}

	public PathDetailsModel(NameDto2 nameDto2)
	{
		_cleanUpScopeText = nameDto2 ?? new NameDto2();
		SetIcon();
	}

	private string GetText()
	{
		if (!string.IsNullOrWhiteSpace(_cleanUpScopeText.SearchPattern))
		{
			return _cleanUpScopeText.SearchPattern;
		}
		return "*";
	}

	internal bool Validate2()
	{
		return _cleanUpScopeText.Matches();
	}

	[SpecialName]
	protected internal override bool Validate()
	{
		if (!_cleanUpScopeText.IsPRO)
		{
			return true;
		}
		return LicenseStateStore.IsProActive();
	}

	private void SetIcon()
	{
		if (!string.IsNullOrWhiteSpace(_cleanUpScopeText.IconPath) && Enum.TryParse<MaterialIconKind>(string.Concat(_cleanUpScopeText.IconPath.Split('-').Select((string value6) => StringExtensions.FormatText2(value6))), out var result))
		{
			Icon = result;
		}
	}

	protected internal override object Compute()
	{
		return _cleanUpScopeText;
	}

	protected internal override Task UpdateAsync()
	{
		return UpdateAsync3();
	}

	protected internal override Task UpdateAsync2()
	{
		return UpdateUiAsync(CancellationToken.None);
	}

	internal async Task UpdateUiAsync(CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken);
		try
		{
			await UpdateAsyncString(LocalizationService.GetString("Calculating"), VisualUtils.mainColor);
			List<PathItem> list = await Task.Run(() => ResolvePathItem(cancellationToken), cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			_amount = list.Sum((PathItem pathItem7) => pathItem7.GetNumber());
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				PathDetails.Clear();
				foreach (PathItem item in list)
				{
					PathDetails.Add(item);
				}
			});
			string value = ((list.Count == 0 && !string.IsNullOrWhiteSpace(_cleanUpScopeText.Operation)) ? LocalizationService.GetString("CleanUpSystemOperationReady") : FormatText(_amount));
			await UpdateAsyncString(value, VisualUtils.grayColor);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private List<PathItem> ResolvePathItem(CancellationToken cancellationToken)
	{
		List<PathItem> list = new List<PathItem>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in NameDtoHelper.ResolveStringNameDto2(_cleanUpScopeText, cancellationToken))
		{
			cancellationToken.ThrowIfCancellationRequested();
			long num = 0L;
			foreach (FileInfo item2 in NameDtoHelper.ResolveFileInfoNameDto2(_cleanUpScopeText, item, cancellationToken))
			{
				cancellationToken.ThrowIfCancellationRequested();
				if (hashSet.Add(item2.FullName))
				{
					try
					{
						num += item2.Length;
					}
					catch (IOException ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
					{
					}
					catch (Exception exception)
					{
						AppLogger.WarnString($"Failed to get cleanup preview file size: {item2}", exception);
					}
				}
			}
			list.Add(new PathItem(item, num, FormatText(num)));
		}
		return list;
	}

	private static string FormatText(double value)
	{
		double num = value / 1024.0 / 1024.0 / 1024.0;
		double num2 = value / 1024.0 / 1024.0;
		double num3 = value / 1024.0;
		if (num >= 1.0)
		{
			return Math.Round(num, 2) + " GB";
		}
		if (num2 >= 1.0)
		{
			return Math.Round(num2, 2) + " MB";
		}
		if (num3 >= 1.0)
		{
			return Math.Round(num3, 2) + " KB";
		}
		return value + " B";
	}

	private static void LaunchProcess(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && Directory.Exists(value))
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = "explorer.exe",
				Arguments = "\"" + value + "\"",
				UseShellExecute = true
			});
		}
	}
}
