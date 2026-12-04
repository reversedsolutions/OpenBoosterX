using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Tweaking.Modules.Autoruns;
using BoosterX.Modules.Tweaking.Modules.CleanUp;
using BoosterX.Modules.Tweaking.Modules.Debloat;
using BoosterX.Modules.Tweaking.Modules.Devices;
using BoosterX.Modules.Tweaking.Modules.Interrupts;
using BoosterX.Modules.Tweaking.Modules.Networkadapter;
using BoosterX.Modules.Tweaking.Modules.Winfeatures;
using BoosterX.Modules.Tweaking.Modules.WinServices;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

internal sealed class BasicSettingsSvgService
{
	public sealed class NameItem
	{
		private Type _type;

		private Func<Task> _func;

		public string Name { get; set; }

		public DrawingImage Icon { get; set; }

		public NameItem(Type type, DrawingImage drawingImage, string text2, Func<Task> selector)
		{
			SetType(type);
			Name = text2;
			Icon = drawingImage;
			SetFunc(selector);
		}

		public new Type GetType()
		{
			return _type;
		}

		public void SetType(Type type)
		{
			_type = type;
		}

		public Func<Task> GetFunc()
		{
			return _func;
		}

		public void SetFunc(Func<Task> selector)
		{
			_func = selector;
		}
	}

	private static List<NameItem> _list = new List<NameItem>
	{
		new NameItem(typeof(BasicSettings), LocalizationService.GetDrawingImage("BasicSettingsSvg"), LocalizationService.GetString("settingsexp"), async delegate
		{
			await TweaksResourceLoader.UpdateUiAsync(typeof(BasicSettings), flag: true);
		}),
		new NameItem(typeof(NvidiaPage), LocalizationService.GetDrawingImage("NvidiaSvg"), LocalizationService.GetString("NvidiaPage"), delegate
		{
			NVIDIAPageVMServiceHandler.UpdateUi(enabled: false).RefreshCommand.Execute(null);
			return Task.CompletedTask;
		}),
		new NameItem(typeof(PowerSettings), LocalizationService.GetDrawingImage("PowerSvg"), LocalizationService.GetString("powermgmtexp"), async delegate
		{
			await TweaksResourceLoader.UpdateUiAsync(typeof(PowerSettings), flag: true);
		}),
		new NameItem(typeof(DebloatPage), LocalizationService.GetDrawingImage("WindowsSvg"), LocalizationService.GetString("uwpappsexp"), delegate
		{
			WinUwpAppsModelsModelHandler.ResolveWinUwpAppsModelsModel(enabled: true);
			return Task.CompletedTask;
		}),
		new NameItem(typeof(BoosterX.Modules.Tweaking.Modules.WinServices.WinServices), LocalizationService.GetDrawingImage("CogsSvg"), LocalizationService.GetString("servicesexp"), delegate
		{
			WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: true);
			return Task.CompletedTask;
		}),
		new NameItem(typeof(WinservicesmanagerPage), LocalizationService.GetDrawingImage("ServicesSvg"), LocalizationService.GetString("servicesexp"), delegate
		{
			WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: true);
			return Task.CompletedTask;
		}),
		new NameItem(typeof(CleanupPage), LocalizationService.GetDrawingImage("CleanUpSvg"), LocalizationService.GetString("cleanupexp"), delegate
		{
			AnimationOpacityModelHandler.ResolveAnimationOpacityModel(enabled: true);
			return Task.CompletedTask;
		}),
		new NameItem(typeof(TelemetryPage), LocalizationService.GetDrawingImage("PrivacySvg"), LocalizationService.GetString("Privacy"), async delegate
		{
			await TweaksResourceLoader.UpdateUiAsync(typeof(TelemetryPage), flag: true);
		}),
		new NameItem(typeof(RegistryTweaksPage), LocalizationService.GetDrawingImage("RegistrySvg"), LocalizationService.GetString("registrytweaksexp"), async delegate
		{
			await TweaksResourceLoader.UpdateUiAsync(typeof(RegistryTweaksPage), flag: true);
		}),
		new NameItem(typeof(InterruptsPage), LocalizationService.GetDrawingImage("InterruptsSvg"), LocalizationService.GetString("affinityexp"), delegate
		{
			DeviceViewModelsModelHandler.ResolveDeviceViewModelsModel(enabled: true);
			return Task.CompletedTask;
		}),
		new NameItem(typeof(AutorunsPage), LocalizationService.GetDrawingImage("AutorunsSvg"), LocalizationService.GetString("autorunsexp"), delegate
		{
			AutoRunsControllerService.ResolveAllAutorunsItem(enabled: true);
			return Task.CompletedTask;
		}),
		new NameItem(typeof(DevicesPage), MicrosoftXboxService.ResolveDrawingImageString("Chip"), LocalizationService.GetString("Devices"), delegate
		{
			MsiSupportedDevicesModelHandler.ResolveMsiSupportedDevicesModel(enabled: true);
			return Task.CompletedTask;
		}),
		new NameItem(typeof(TasksPage), MicrosoftXboxService.ResolveDrawingImageString("TaskAdd"), LocalizationService.GetString("Tasks"), async delegate
		{
			await TweaksResourceLoader.UpdateUiAsync(typeof(TasksPage), flag: true);
		}),
		new NameItem(typeof(FeaturesPage), MicrosoftXboxService.ResolveDrawingImageString("CogSync"), LocalizationService.GetString("Features"), async delegate
		{
			await BackupService3.RunSynchronizedAsync(enabled: true);
		}),
		new NameItem(typeof(CustomizationPage), MicrosoftXboxService.ResolveDrawingImageString("Brush"), LocalizationService.GetString("Customization"), async delegate
		{
			await TweaksResourceLoader.UpdateUiAsync(typeof(CustomizationPage), flag: true);
		}),
		new NameItem(typeof(SecurityPage), MicrosoftXboxService.ResolveDrawingImageString("Secure"), LocalizationService.GetString("Security"), async delegate
		{
			await TweaksResourceLoader.UpdateUiAsync(typeof(SecurityPage), flag: true);
		}),
		new NameItem(typeof(PlaceboPage), MicrosoftXboxService.ResolveDrawingImageString("Cancel"), LocalizationService.GetString("Depreciated"), async delegate
		{
			await TweaksResourceLoader.UpdateUiAsync(typeof(PlaceboPage), flag: true);
		}),
		new NameItem(typeof(NetworkAdapterPage), MicrosoftXboxService.ResolveDrawingImageString("Ethernet"), LocalizationService.GetString("NetworkAdapters"), delegate
		{
			NetworkAdapterControllerService.ResolveNetworkAdaptersVMService(enabled: true);
			return Task.CompletedTask;
		})
	};

	public static List<NameItem> GetNameItem()
	{
		return _list;
	}

	public static void SetNameItem(List<NameItem> items)
	{
		_list = items;
	}
}
