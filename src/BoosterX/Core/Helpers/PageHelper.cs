using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Controls;
using BoosterX.Modules.Tweaking;

namespace BoosterX.Core;

internal static class PageHelper
{
	internal static async Task ApplyPageAsync(Page page, Button button, bool flag2)
	{
		if (button != null)
		{
			button.IsEnabled = false;
		}
		try
		{
			page.DataContext = null;
			page.DataContext = await TweaksResourceLoader.UpdateUiAsync(page.GetType(), flag2);
		}
		finally
		{
			if (button != null)
			{
				button.IsEnabled = true;
			}
		}
	}

	internal static async Task ApplyPageAsyncPage(Page page, Button button, Func<ObservableCollection<NameBModel>, ICollectionView> selector, bool flag3)
	{
		if (button != null)
		{
			button.IsEnabled = false;
		}
		try
		{
			page.DataContext = null;
			ObservableCollection<NameBModel> observableCollection = await TweaksResourceLoader.UpdateUiAsync(page.GetType(), flag3);
			object obj = selector?.Invoke(observableCollection);
			page.DataContext = obj ?? observableCollection;
		}
		finally
		{
			if (button != null)
			{
				button.IsEnabled = true;
			}
		}
	}

	internal static Task ApplyPageAsync2(Page page)
	{
		return TweaksResourceLoader.ApplyTypeAsync(page.GetType());
	}

	internal static Task ApplyPageAsync3(Page page)
	{
		return TweaksResourceLoader.ApplyTypeAsync2(page.GetType());
	}

	internal static Task ApplyPageAsync4(Page page)
	{
		return TweaksResourceLoader.ApplyTypeAsyncType(page.GetType());
	}
}
