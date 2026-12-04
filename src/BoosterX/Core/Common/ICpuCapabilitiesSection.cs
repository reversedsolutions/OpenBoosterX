using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal interface ICpuCapabilitiesSection
{
	string GetText();

	LocalizedText GetLocalizedText();

	LocalizedText GetLocalizedText2();

	Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken);
}
