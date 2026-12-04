using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;
using BoosterX.Core;

namespace BoosterX.UI;

public sealed class DescriptorModel : ObservableViewModelBase
{
	public KindModel11 Descriptor { get; }

	public DescriptorModel Parent { get; set; }

	public ObservableCollection<DescriptorModel> Children { get; }

	public string Title => DisplayTitle;

	public string DisplayTitle => SettingsModel2.BuildText(Descriptor.Title);

	public bool HasChildren => Children.Count > 0;

	public bool ShowsSubmenuIndicator
	{
		get
		{
			if (!HasChildren)
			{
				return Descriptor.ShowsSubmenuIndicator;
			}
			return true;
		}
	}

	public bool IsSeparator => Descriptor.Kind == ShellVerbMode.Separator;

	public bool IsCommandBar => Descriptor.IsCommandBar;

	public bool HasShortcut => !string.IsNullOrWhiteSpace(Descriptor.ShortcutText);

	public string ShortcutText => Descriptor.ShortcutText;

	public bool IsDimmed => !Descriptor.IsEnabled;

	public string MenuMetaText
	{
		get
		{
			if (!Descriptor.IsEnabled)
			{
				return SettingsModel2.GetText70().Trim();
			}
			if (Descriptor.Kind == ShellVerbMode.NewMenuGroup)
			{
				return SettingsModel2.GetText69();
			}
			if (Descriptor.Kind == ShellVerbMode.SendToGroup)
			{
				return SettingsModel2.GetText66();
			}
			if (!string.IsNullOrWhiteSpace(Descriptor.GetText15()))
			{
				return Descriptor.GetText15();
			}
			return string.Empty;
		}
	}

	public string Subtitle
	{
		get
		{
			if (Descriptor.Kind == ShellVerbMode.NewMenuGroup)
			{
				return SettingsModel2.GetText69();
			}
			if (Descriptor.Kind == ShellVerbMode.SendToGroup)
			{
				return SettingsModel2.GetText66();
			}
			if (!string.IsNullOrWhiteSpace(Descriptor.GetText13()) && !string.IsNullOrWhiteSpace(Descriptor.GetText15()))
			{
				return Descriptor.GetText13() + " | " + Descriptor.GetText15();
			}
			return Descriptor.GetText15();
		}
	}

	public string BadgeText => SettingsModel2.FormatText3(Descriptor.Kind);

	public bool HasIcon
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Descriptor.GetText6()))
			{
				return !string.IsNullOrWhiteSpace(Descriptor.GetText7());
			}
			return true;
		}
	}

	public BitmapSource IconSource
	{
		get
		{
			if (!HasIcon)
			{
				return null;
			}
			return SystemManagerHelper5.ResolveBitmapSourceString(Descriptor.GetText6(), Descriptor.GetText7(), Descriptor.Kind);
		}
	}

	public DescriptorModel(KindModel11 kindModel11)
	{
		Descriptor = kindModel11;
		Children = new ObservableCollection<DescriptorModel>();
	}
}
