using System;
using System.ComponentModel;
using System.Windows;

namespace BoosterX.UI;

public sealed class DesignTimeResourceDictionary : ResourceDictionary
{
	public Uri DesignTimeSource
	{
		set
		{
			if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
			{
				base.Source = value;
			}
		}
	}
}
