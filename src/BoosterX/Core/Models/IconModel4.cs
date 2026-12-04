using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class IconModel4 : CleanUpService
{
	private ManufacturerModel2 _name;

	public override string Name
	{
		get
		{
			return _name?.Name ?? string.Empty;
		}
		set
		{
		}
	}

	public string Id => _name?.Id ?? string.Empty;

	public BitmapSource Icon
	{
		get
		{
			if (_name != null)
			{
				return SystemManagerService10.ResolveBitmapSource(_name.GetText2());
			}
			return null;
		}
	}

	public override string Description
	{
		get
		{
			string[] obj = new string[15]
			{
				LocalizationService.GetString("RemoveDisconnectedDevices"),
				"\r\n\r\nID: ",
				Id,
				"\r\n",
				LocalizationService.GetString("Name"),
				": ",
				Name,
				"\r\n",
				LocalizationService.GetString("Driver"),
				": ",
				null,
				null,
				null,
				null,
				null
			};
			ManufacturerModel2 name = _name;
			string text;
			if (name != null)
			{
				text = name.DriverName;
				if (text != null)
				{
					goto IL_0087;
				}
			}
			text = string.Empty;
			goto IL_0087;
			IL_00c6:
			string text2;
			obj[14] = (string)text2;
			return string.Concat(obj);
			IL_0087:
			obj[10] = text;
			obj[11] = "\r\n";
			obj[12] = LocalizationService.GetString("Status");
			obj[13] = ": ";
			ManufacturerModel2 name2 = _name;
			if (name2 != null)
			{
				text2 = name2.Status;
				if (text2 != null)
				{
					goto IL_00c6;
				}
			}
			text2 = string.Empty;
			goto IL_00c6;
		}
	}

	public override bool IsPRO => false;

	public IconModel4(ManufacturerModel2 manufacturerModel2)
	{
		_name = manufacturerModel2;
	}

	[SpecialName]
	protected internal override bool Validate()
	{
		return true;
	}

	protected internal override object Compute()
	{
		return this;
	}

	protected internal override async Task UpdateAsync()
	{
		await Application.Current.Dispatcher.InvokeAsync(RemoveEntry);
	}

	protected override async void RunAction()
	{
		await Task.Run((Func<Task>)UpdateAsync6);
	}

	private void RemoveEntry()
	{
		AnimationOpacityModelHandler.AnimationOpacityModel.DisconnectedDevicesModels.Remove(this);
	}

	private async Task UpdateAsync6()
	{
		string text = _name?.Id;
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (!_toDelete)
			{
				await UpdateAsyncString(" ", VisualUtils.grayColor);
				TweakQueueManager.GetInstance().ContainsItemType(typeof(CleanUpService2), text);
			}
			else if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
			{
				_isEnabled = true;
				await UpdateAsyncString(LocalizationService.GetString("Removing"), VisualUtils.mainColor);
				await UpdateAsync4();
				_isEnabled = false;
			}
			else
			{
				await UpdateAsyncString(LocalizationService.GetString("willbecleared"), VisualUtils.mainColor);
				TweakQueueManager.GetInstance().ComputeString(text, GetCleanUpService22, this, flag3: false, flag4: true);
			}
		}
	}

	private CleanUpService2 GetCleanUpService22()
	{
		return _cleanUpService2;
	}
}
