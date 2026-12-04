using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;

namespace BoosterX.Core;

internal static class DoubleHelper3
{
	internal static Task ApplyDoubleAsync(Func<double> selector, Action<double> callback, Action<SolidColorBrush> callback2, Action<string> callback3, string text4, SolidColorBrush brush, CancellationToken cancellationToken)
	{
		return ApplyDoubleAsyncDouble(selector, callback, delegate
		{
			callback2(brush);
			callback3(text4);
		}, cancellationToken);
	}

	internal static async Task ApplyDoubleAsyncDouble(Func<double> selector, Action<double> callback, Action callback2, CancellationToken cancellationToken)
	{
		while (!(selector() <= 0.0))
		{
			callback(Math.Max(0.0, selector() - 0.1));
			await Task.Delay(10, cancellationToken);
		}
		callback2();
		while (selector() < 1.0)
		{
			callback(Math.Min(1.0, selector() + 2.0 / 15.0));
			await Task.Delay(10, cancellationToken);
		}
	}
}
