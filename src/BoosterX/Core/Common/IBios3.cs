using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public interface IBios3
{
	Task<SettingsModel4> ResolveSettingsModel4Async(string value, CancellationToken cancellationToken);

	Task<string> FormatTextAsync(DictionaryEntry5 dictionaryEntry5, string text, CancellationToken cancellationToken);
}
