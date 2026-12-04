using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules.WinServices;
using Material.Icons;

namespace BoosterX.Core;

public class ServicesViewGroupNameViewModel : INotifyPropertyChanged
{
	private WinServicesCatalog.IsRedItem _servicesViewGroupName;

	private List<WinServiceWrapperViewModelService> _services = new List<WinServiceWrapperViewModelService>();

	private PropertyChangedEventHandler _propertyChangedHandlers;

	public WinServicesCatalog.IsRedItem ServicesViewGroupName
	{
		get
		{
			return _servicesViewGroupName;
		}
		set
		{
			if (!object.Equals(value, _servicesViewGroupName))
			{
				_servicesViewGroupName = value;
				RunAction("ServicesViewGroupName");
			}
		}
	}

	public List<WinServiceWrapperViewModelService> Services
	{
		get
		{
			return _services;
		}
		set
		{
			if (!object.Equals(value, _services))
			{
				_services.ForEach(ApplyWinServiceWrapperViewModelService);
				_services = value;
				_services.ForEach(ApplyWinServiceWrapperViewModelService2);
				RunAction("Services");
				RunAction("IsDefault");
				RunAction("IsDisabled");
				RunAction("HasChanges");
			}
		}
	}

	public bool HasChanges => _services.Any((WinServiceWrapperViewModelService input3) => input3.HasChanges);

	public bool HasServices => _services.Count > 0;

	public string GroupNameLoc => LocalizationService.GetString(GroupName);

	public string GroupName
	{
		get
		{
			return _servicesViewGroupName.GetText();
		}
		set
		{
			_servicesViewGroupName.SetText(value);
		}
	}

	public SolidColorBrush IsRed
	{
		get
		{
			if (!_servicesViewGroupName.IsRed)
			{
				return Brushes.White;
			}
			return VisualUtils.redColor;
		}
	}

	public MaterialIconKind Icon => _servicesViewGroupName.Icon;

	public string GroupDescriptionLoc => LocalizationService.GetString(GroupName + "Desc");

	public bool? IsDefault
	{
		get
		{
			if (!HasServices)
			{
				return true;
			}
			if (Services.All((WinServiceWrapperViewModelService input4) => !input4.IsDefault))
			{
				return true;
			}
			if (Services.All((WinServiceWrapperViewModelService input5) => input5.IsDefault))
			{
				return false;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				if (!value.Value)
				{
					RunAction2();
				}
				else
				{
					RunAction3();
				}
				RunAction("IsDefault");
			}
		}
	}

	public bool? IsDisabled
	{
		get
		{
			if (!HasServices)
			{
				return true;
			}
			if (Services.All((WinServiceWrapperViewModelService input6) => !input6.IsDisabled))
			{
				return false;
			}
			if (Services.All((WinServiceWrapperViewModelService input7) => input7.IsDisabled))
			{
				return true;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				if (!value.Value)
				{
					RunAction2();
				}
				else
				{
					RunAction3();
				}
				RunAction("IsDisabled");
			}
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

	public ServicesViewGroupNameViewModel(WinServicesCatalog.IsRedItem isRedItem, List<WinServiceWrapperViewModelService> items)
	{
		ServicesViewGroupName = isRedItem;
		Services = items;
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsDefault")
		{
			RunAction("IsDefault");
		}
		if (e.PropertyName == "IsDisabled")
		{
			RunAction("IsDisabled");
		}
		if (e.PropertyName == "HasChanges")
		{
			RunAction("HasChanges");
		}
	}

	public void RunAction2()
	{
		Services.ForEach(delegate(WinServiceWrapperViewModelService input8)
		{
			input8.WinServiceViewModel.SetNewStartMode2();
		});
	}

	public void RunAction3()
	{
		Services.ForEach(delegate(WinServiceWrapperViewModelService input9)
		{
			input9.WinServiceViewModel.SetNewStartMode();
		});
	}

	protected virtual void RunAction([CallerMemberName] string value = null)
	{
		_propertyChangedHandlers?.Invoke(this, new PropertyChangedEventArgs(value));
	}

	protected bool SetProperty<T>(ref T item, T item2, [CallerMemberName] string text2 = null)
	{
		if (EqualityComparer<T>.Default.Equals(item, item2))
		{
			return false;
		}
		item = item2;
		RunAction(text2);
		return true;
	}

	private void ApplyWinServiceWrapperViewModelService(WinServiceWrapperViewModelService input)
	{
		input.PropertyChanged -= OnPropertyChanged;
	}

	private void ApplyWinServiceWrapperViewModelService2(WinServiceWrapperViewModelService input)
	{
		input.PropertyChanged += OnPropertyChanged;
	}
}
