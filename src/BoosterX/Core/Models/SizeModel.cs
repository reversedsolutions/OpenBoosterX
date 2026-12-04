using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class SizeModel : CleanUpService
{
	private List<string> _installLocations;

	private BitmapSource _icon;

	private bool _installLocations2;

	private double _size;

	public double Size
	{
		get
		{
			return _size;
		}
		set
		{
			SetProperty(ref _size, value, "Size", null, Array.Empty<string>());
		}
	}

	public override string Name { get; set; }

	public string PackageName { get; set; }

	public List<string> InstallLocations
	{
		get
		{
			return _installLocations;
		}
		set
		{
			_installLocations = value ?? new List<string>();
			if (!_installLocations2 && _installLocations.Count > 0)
			{
				_installLocations2 = true;
				CleanupResourcesAsync().ApplyTask(flag: false);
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
			OnPropertyChanged("Icon");
		}
	}

	public override string Description => LocalizationService.GetString("DeletedUWPAppsLeftOvers") + " \"" + (PackageName ?? Name) + "\"";

	public override bool IsPRO => true;

	public SizeModel()
	{
		Size = 0.0;
		_installLocations = new List<string>();
	}

	[SpecialName]
	protected internal override bool Validate()
	{
		return LicenseStateStore.IsProActive();
	}

	protected internal override object Compute()
	{
		return this;
	}

	protected internal override async Task UpdateAsync()
	{
		await Application.Current.Dispatcher.InvokeAsync(RemoveEntry);
	}

	private async Task CleanupResourcesAsync()
	{
		try
		{
			foreach (string installLocation in _installLocations)
			{
				if (!string.IsNullOrEmpty(installLocation) && Directory.Exists(installLocation))
				{
					BitmapSource bitmapSource = await ResolveBitmapSourceAsync(installLocation);
					if (bitmapSource != null)
					{
						Icon = bitmapSource;
						return;
					}
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to load icon for " + PackageName, exception);
		}
	}

	private async Task<BitmapSource> ResolveBitmapSourceAsync(string value)
	{
		try
		{
			string text = Directory.GetFiles(value, "*.png", SearchOption.TopDirectoryOnly).Where((string value11) => Path.GetFileName(value11).ToLowerInvariant().Contains("logo") || Path.GetFileName(value11).ToLowerInvariant().Contains("square") || Path.GetFileName(value11).ToLowerInvariant().Contains("store")).OrderBy((string value12) => Path.GetFileName(value12).Length)
				.FirstOrDefault();
			if (text == null)
			{
				try
				{
					text = Directory.GetFiles(value, "*.png", SearchOption.AllDirectories).Where((string value13) => Path.GetFileName(value13).ToLowerInvariant().Contains("logo") || Path.GetFileName(value13).ToLowerInvariant().Contains("square")).OrderBy((string value14) => Path.GetFileName(value14).Length)
						.FirstOrDefault();
				}
				catch
				{
				}
			}
			if (!string.IsNullOrEmpty(text) && File.Exists(text))
			{
				return await FileUtilsService.UpdateUiAsyncString(text);
			}
		}
		catch
		{
		}
		return null;
	}

	protected internal override async Task UpdateAsync2()
	{
		await UpdateAsyncString(LocalizationService.GetString("Calculating"), VisualUtils.mainColor);
		double num = 0.0;
		try
		{
			foreach (string installLocation in _installLocations)
			{
				try
				{
					if (Directory.Exists(installLocation))
					{
						num += ProcessUtilsHelper.CalculateValueString(installLocation);
					}
				}
				catch
				{
				}
			}
			try
			{
				foreach (string item in Directory.GetDirectories("C:\\Program Files\\WindowsApps").Where(ValidateString).Where(ContainsItem)
					.ToList())
				{
					try
					{
						num += ProcessUtilsHelper.CalculateValueString(item);
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to calculate size for " + PackageName, exception);
		}
		Size = num;
		string value = ((num >= 1024.0) ? $"{num / 1024.0:F2} GB" : $"{num:F2} MB");
		await UpdateAsyncString(value, VisualUtils.grayColor);
	}

	protected override async void RunAction()
	{
		await Task.Run((Func<Task>)UpdateAsync6);
	}

	private void RemoveEntry()
	{
		AnimationOpacityModelHandler.AnimationOpacityModel.DeletedUwpCleanModels.Remove(this);
	}

	private bool ValidateString(string value)
	{
		return Path.GetFileName(value).StartsWith(PackageName + "_");
	}

	private bool ContainsItem(string value)
	{
		return !_installLocations.Contains(value);
	}

	private async Task UpdateAsync6()
	{
		if (!_toDelete)
		{
			await UpdateAsync2();
			TweakQueueManager.GetInstance().ContainsItemType(typeof(CleanUpService2), PackageName ?? Name);
			return;
		}
		if (!LicenseStateStore.IsProActive())
		{
			await UpdateAsyncString(LocalizationService.GetString("prorequired"), VisualUtils.mainColor);
		}
		else
		{
			if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault())
			{
				_isEnabled = true;
				await UpdateAsyncString(LocalizationService.GetString("Removing"), VisualUtils.mainColor);
				await UpdateAsync4();
				_isEnabled = false;
				return;
			}
			await UpdateAsyncString(LocalizationService.GetString("willbecleaned"), VisualUtils.mainColor);
		}
		TweakQueueManager.GetInstance().ComputeString(PackageName ?? Name, GetCleanUpService22, this, flag3: true, LicenseStateStore.IsProActive());
	}

	private CleanUpService2 GetCleanUpService22()
	{
		return _cleanUpService2;
	}
}
