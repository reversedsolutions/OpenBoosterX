using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Tweaking.Modules;

public sealed partial class PowerSettings : Page
{
	public class NameItem : INotifyPropertyChanged
	{
		private string _status;

		private SolidColorBrush _statusColor;

		private double _statusOpacity;

		private PropertyChangedEventHandler _propertyChangedHandlers;

		public int ID { get; set; }

		public string Name { get; set; }

		public string Guid { get; set; }

		public bool IsActive { get; set; }

		public string Status
		{
			get
			{
				return _status;
			}
			set
			{
				_status = value;
				RunAction("Status");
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

		protected virtual void RunAction([CallerMemberName] string value = null)
		{
			if (_propertyChangedHandlers != null)
			{
				_propertyChangedHandlers(this, new PropertyChangedEventArgs(value));
			}
		}
	}

	private bool _isEnabled = true;

	private bool _isEnabled2;

	private NameItem _nameItem;
















	private bool _isEnabled3;

	public ICollectionView SettingItemsCollectionView { get; private set; }

	public PowerSettings()
	{
		InitializeComponent();
		RunAction();
		TweakingModeControllerService.GetInstance().Subscribe(RunAction);
		PageHelper.ApplyPageAsyncPage(this, UpdateButton, ResolveCollectionView, flag3: false);
		UpdateUi();
		TweaksResourceLoader.Subscribe(UpdateUi);
	}

	private void RunAction()
	{
		PowerSettingsTipRoot.Visibility = ((!TweakingModeControllerService.GetInstance().Validate()) ? Visibility.Collapsed : Visibility.Visible);
	}

	private ICollectionView ResolveCollectionView(ObservableCollection<NameBModel> observableCollection)
	{
		SettingItemsCollectionView = CollectionViewSource.GetDefaultView(observableCollection);
		if (!_isEnabled2)
		{
			_isEnabled2 = true;
			SettingItemsCollectionView.GroupDescriptions.Add(new PropertyGroupDescription("GroupName"));
			SettingItemsCollectionView.SortDescriptions.Add(new SortDescription("GroupName", ListSortDirection.Ascending));
		}
		return SettingItemsCollectionView;
	}

	private void UpdateButton_Click(object sender, RoutedEventArgs e)
	{
		PageHelper.ApplyPageAsyncPage(this, UpdateButton, ResolveCollectionView, flag3: true);
	}

	private void UpdateStatusText(bool enabled, TextBlock textBlock)
	{
		if (enabled)
		{
			VisualUtils.TextChange(textBlock, LocalizationService.GetString("enabled"), VisualUtils.redColor);
		}
		else
		{
			VisualUtils.TextChange(textBlock, LocalizationService.GetString("disabled"), VisualUtils.mainColor);
		}
	}

	private void UpdateStatusTextBoolean(bool enabled, TextBlock textBlock)
	{
		if (enabled)
		{
			VisualUtils.TextChange(textBlock, LocalizationService.GetString("enabled"), VisualUtils.mainColor);
		}
		else
		{
			VisualUtils.TextChange(textBlock, LocalizationService.GetString("disabled"), VisualUtils.redColor);
		}
	}

	private void UpdateStatusTextTextBlock(TextBlock textBlock, bool flag)
	{
		if (flag)
		{
			VisualUtils.TextChange(textBlock, LocalizationService.GetString("enableds"), VisualUtils.redColor);
		}
		else
		{
			VisualUtils.TextChange(textBlock, LocalizationService.GetString("disableds"), VisualUtils.mainColor);
		}
	}

	private void UpdateStatusText2(TextBlock textBlock, bool flag)
	{
		if (flag)
		{
			VisualUtils.TextChange(textBlock, LocalizationService.GetString("enableds"), VisualUtils.mainColor);
		}
		else
		{
			VisualUtils.TextChange(textBlock, LocalizationService.GetString("disableds"), VisualUtils.redColor);
		}
	}

	private void UpdateStatusText3(bool enabled, TextBlock textBlock)
	{
		if (_isEnabled)
		{
			if (enabled)
			{
				VisualUtils.TextChange(textBlock, LocalizationService.GetString("willbeenabled"), VisualUtils.redColor);
			}
			else
			{
				VisualUtils.TextChange(textBlock, LocalizationService.GetString("willbedisabled"), VisualUtils.mainColor);
			}
		}
	}

	private void UpdateStatusText4(bool enabled, TextBlock textBlock)
	{
		if (_isEnabled)
		{
			if (enabled)
			{
				VisualUtils.TextChange(textBlock, LocalizationService.GetString("willbeenabled"), VisualUtils.mainColor);
			}
			else
			{
				VisualUtils.TextChange(textBlock, LocalizationService.GetString("willbedisabled"), VisualUtils.redColor);
			}
		}
	}

	private void ApplyNameItem(NameItem nameItem, string text, SolidColorBrush brush)
	{
		UpdateUiAsync(nameItem, text, brush).ApplyTask(flag: false);
	}

	private async Task UpdateUiAsync(NameItem nameItem, string text, SolidColorBrush brush)
	{
		await base.Dispatcher.Invoke((Func<Task>)async delegate
		{
			while (nameItem.StatusOpacity != 0.0)
			{
				nameItem.StatusOpacity -= 0.1;
				if (nameItem.StatusOpacity < 0.05)
				{
					nameItem.StatusOpacity = 0.0;
				}
				await Task.Delay(10);
			}
			if (text != null)
			{
				nameItem.Status = text;
			}
			nameItem.StatusColor = brush;
			while (nameItem.StatusOpacity != 1.0)
			{
				nameItem.StatusOpacity += 2.0 / 15.0;
				if (nameItem.StatusOpacity > 0.95)
				{
					nameItem.StatusOpacity = 1.0;
				}
				await Task.Delay(10);
			}
		});
	}

	public async void checkallbtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync2(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[PowerSettings] checkallbtn_Click failed to apply best settings", exception);
		}
	}

	private async void revertbtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync3(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[PowerSettings] revertbtn_Click failed to apply default settings", exception);
		}
	}

	public async void sredbtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync4(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[PowerSettings] sredbtn_Click failed to apply optimal settings", exception);
		}
	}

	public void UpdateUi()
	{
		_isEnabled = false;
		BackEndService.Text2 = string.Empty;
		BackEndService.List3.Clear();
		BackEndService.Expertsetsdelete("ADDORDELETEPOWERSCHEME");
		base.Dispatcher.Invoke(delegate
		{
			PowerSchemesList.Items.Clear();
		});
		string text = RegistryHelper2.ReadRegistryValue().ToLower();
		int count = 0;
		RegistryHelper2.CreateGuid().ToList().ForEach(delegate(Guid id5)
		{
			base.Dispatcher.Invoke(delegate
			{
				NameItem nameItem = new NameItem();
				int num = count;
				count = num + 1;
				nameItem.ID = num;
				nameItem.Name = RegistryHelper2.FormatText(id5);
				nameItem.Guid = id5.ToString();
				nameItem.Status = ((id5.ToString().ToLower() == text) ? LocalizationService.GetString("activescheme") : string.Empty);
				nameItem.IsActive = id5.ToString().ToLower() == text;
				nameItem.StatusOpacity = 0.0;
				nameItem.StatusColor = VisualUtils.mainColor;
				NameItem nameItem2 = nameItem;
				PowerSchemesList.Items.Add(nameItem2);
				ApplyNameItem(nameItem2, null, VisualUtils.mainColor);
			});
		});
		_isEnabled = true;
		BackEndService.RunAction(enabled: false);
		BackEndService.Text2 = string.Empty;
		BackEndService.List3.Clear();
		BackEndService.Expertsetsdelete("ADDORDELETEPOWERSCHEME");
	}

	private async void OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Button button = sender as Button;
			_nameItem = (NameItem)PowerSchemesList.Items[Convert.ToInt32(button.Tag)];
			if (_nameItem.IsActive)
			{
				ApplyNameItem(_nameItem, LocalizationService.GetString("alreadyactive"), VisualUtils.redColor);
				await Task.Delay(1000);
				ApplyNameItem(_nameItem, LocalizationService.GetString("activescheme"), VisualUtils.mainColor);
				return;
			}
			BackEndService.Expertsetsadd("ADDORDELETEPOWERSCHEME");
			BackEndService.Text2 = _nameItem.Guid;
			ApplyNameItem(_nameItem, LocalizationService.GetString("willbesetactivescheme"), VisualUtils.mainColor);
			BackEndService.RunAction(enabled: true);
			if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
			{
				BackEndService.RunAction8();
				UpdateUi();
				return;
			}
			foreach (NameItem item in (IEnumerable)PowerSchemesList.Items)
			{
				if (_nameItem != item)
				{
					ApplyNameItem(item, string.Empty, VisualUtils.mainColor);
				}
			}
			TweakQueueManager.GetInstance().RunAction2();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[PowerSettings] PSActivate_Click failed to activate power scheme", exception);
		}
	}

	private async void OnClick_2(object sender, RoutedEventArgs e)
	{
		try
		{
			Button button = sender as Button;
			_nameItem = (NameItem)PowerSchemesList.Items[Convert.ToInt32(button.Tag)];
			if (_nameItem.IsActive)
			{
				ApplyNameItem(_nameItem, LocalizationService.GetString("cantdeleteactive"), VisualUtils.redColor);
				await Task.Delay(1000);
				ApplyNameItem(_nameItem, LocalizationService.GetString("activescheme"), VisualUtils.mainColor);
				return;
			}
			BackEndService.Expertsetsadd("ADDORDELETEPOWERSCHEME");
			BackEndService.List3.Add(_nameItem.Guid);
			BackEndService.RunAction(enabled: true);
			if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
			{
				BackEndService.RunAction8();
				UpdateUi();
			}
			else
			{
				ApplyNameItem(_nameItem, LocalizationService.GetString("willbedeleted"), VisualUtils.mainColor);
				TweakQueueManager.GetInstance().RunAction2();
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[PowerSettings] PSDelete_Click failed to delete power scheme", exception);
		}
	}

}
