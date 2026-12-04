using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using BoosterX.Core;
using Material.Icons;
using Material.Icons.WPF;

namespace BoosterX.UI.Controls;

public sealed class ArticlePathButton : Button
{
	public static readonly DependencyProperty DependencyProperty = DependencyProperty.Register("ArticlePath", typeof(string), typeof(ArticlePathButton), new PropertyMetadata(null, ApplyDependencyObject));

	public string ArticlePath
	{
		get
		{
			return (string)GetValue(DependencyProperty);
		}
		set
		{
			SetValue(DependencyProperty, value);
		}
	}

	public ArticlePathButton()
	{
		SetResourceReference(FrameworkElement.StyleProperty, "WikiLinkButtonStyle");
		SetResourceReference(FrameworkElement.ToolTipProperty, "OpenWikiDetails");
		SetResourceReference(AutomationProperties.NameProperty, "OpenWikiDetails");
		base.Content = new MaterialIcon
		{
			Kind = MaterialIconKind.LinkVariant,
			Width = 16.0,
			Height = 16.0
		};
		base.Visibility = Visibility.Collapsed;
	}

	protected override void OnClick()
	{
		base.OnClick();
		WikiDocumentationHelper.LaunchProcess(ArticlePath);
	}

	private static void ApplyDependencyObject(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		((ArticlePathButton)dependencyObject).Visibility = ((!WikiDocumentationHelper.Validate((string)e.NewValue)) ? Visibility.Collapsed : Visibility.Visible);
	}
}
