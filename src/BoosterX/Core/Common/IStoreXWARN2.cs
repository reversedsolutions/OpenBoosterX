using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace BoosterX.Core;

public interface IStoreXWARN2
{
	Task<BitmapImage> ResolveBitmapImageAsync(string value, CancellationToken cancellationToken);

	void DeletePath(string value);

	void DeletePath2();
}
